using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Caviar.Core.Censure;
using Caviar.Core.Detection;
using Caviar.Core.Modele;

namespace Caviar.Gui;

internal enum Outil
{
    Texte,
    Rectangle,
}

/// <summary>Une censure telle que le panneau la montre.</summary>
internal sealed record Ligne(int Indice, bool Accepte, string Titre, string Detail);

public sealed partial class FenetrePrincipale : Window
{
    private static readonly FilePickerFileType Pdf = new("Document PDF") { Patterns = ["*.pdf"] };

    private DocumentPdf? _document;
    private string _chemin = "";
    private List<Proposition> _propositions = [];
    private readonly Stack<List<Proposition>> _historique = new();
    private bool _nonExporte;
    private bool _miseAJour;
    private bool _occupe;
    private bool _fermetureConfirmee;
    private double _zoom = 1;

    public FenetrePrincipale()
    {
        InitializeComponent();
        ConfirmerPerte = DemanderConfirmation;

        BoutonOuvrir.Click += async (_, _) => await ChoisirDocument();
        BoutonExporter.Click += async (_, _) => await ChoisirDestination();
        BoutonReduire.Click += (_, _) => Zoom /= 1.25;
        BoutonAgrandir.Click += (_, _) => Zoom *= 1.25;
        BoutonAjuster.Click += (_, _) => AjusterALaLargeur();
        BoutonAnnuler.Click += (_, _) => Annuler();
        BoutonSupprimer.Click += (_, _) => Supprimer();
        BoutonChercher.Click += (_, _) => AnalyseEnCours = ChercherAsync();
        BoutonReperer.Click += (_, _) => AnalyseEnCours = RepererAsync();
        SaisieRecherche.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                AnalyseEnCours = ChercherAsync();
            }
        };
        BoutonDetecter.Click += (_, _) => AnalyseEnCours = DetecterNomsAsync();
        BoutonInterrompre.Click += (_, _) => _annulation?.Cancel();
        BoutonValider.Click += (_, _) => Valider();
        ConfirmerTelechargement = DemanderTelechargement;
        BoutonToutAccepter.Click += (_, _) => AccepterTout(true);
        BoutonToutRefuser.Click += (_, _) => AccepterTout(false);
        Liste.AddHandler(Button.ClickEvent, Cocher);
        Liste.SelectionChanged += (_, _) => MontrerChoisie();
        // Recliquer la ligne déjà choisie ramène aussi à son occurrence.
        Liste.Tapped += (_, e) =>
        {
            // Une ligne seulement : ni sa case, ni la barre de défilement.
            if (e.Source is Visual v && v.FindAncestorOfType<ListBoxItem>(includeSelf: true) is not null
                && v.FindAncestorOfType<CheckBox>(includeSelf: true) is null)
            {
                MontrerChoisie();
            }
        };
        Defilement.AddHandler(PointerWheelChangedEvent, Molette, RoutingStrategies.Tunnel);
        AddHandler(KeyDownEvent, Raccourci, RoutingStrategies.Tunnel);
        AddHandler(DragDrop.DragOverEvent, (_, e) =>
            e.DragEffects = !_occupe && e.DataTransfer.Contains(DataFormat.File) ? DragDropEffects.Copy : DragDropEffects.None);
        AddHandler(DragDrop.DropEvent, async (_, e) =>
        {
            if (e.DataTransfer.TryGetFiles()?.FirstOrDefault()?.TryGetLocalPath() is { } chemin)
            {
                await OuvrirAsync(chemin);
            }
        });
        Actualiser();
    }

    /// <summary>Demande avant de perdre des zones non exportées ; remplaçable par les tests.</summary>
    internal Func<Task<bool>> ConfirmerPerte { get; set; }

    /// <summary>La dernière recherche ou le dernier repérage lancé.</summary>
    internal Task AnalyseEnCours { get; private set; } = Task.CompletedTask;

    internal IReadOnlyList<Proposition> Propositions => _propositions;

    internal int Choisie => Liste.SelectedIndex;

    internal Outil Outil => OutilRectangle.IsChecked == true ? Outil.Rectangle : Outil.Texte;

    /// <summary>1 pour la taille réelle : un point PDF vaut 1/72 de pouce, un pixel d'écran 1/96.</summary>
    internal double Zoom
    {
        get => _zoom;
        set
        {
            var ancien = Echelle;
            _zoom = Math.Clamp(value, 0.25, 4);
            LibelleZoom.Text = $"{Math.Round(_zoom * 100)} %";
            var centre = new Vector(Defilement.Viewport.Width / 2, Defilement.Viewport.Height / 2);
            var position = ((Defilement.Offset + centre) * (Echelle / ancien)) - centre;
            foreach (var page in VuesPages)
            {
                page.InvalidateMeasure();
                page.Rendre();
            }

            UpdateLayout(); // la nouvelle étendue doit être connue avant de replacer le défilement
            Defilement.Offset = new Vector(Math.Max(0, position.X), Math.Max(0, position.Y));
        }
    }

    internal double Echelle => _zoom * 96 / 72;

    internal IEnumerable<VuePage> VuesPages => Pages.Children.OfType<VuePage>();

    private bool PerteAVenir => _nonExporte && _propositions.Count > 0;

    /// <summary>Remplace le document courant ; il reste en place si le nouveau ne s'ouvre pas.</summary>
    internal async Task OuvrirAsync(string chemin)
    {
        if (_occupe)
        {
            return;
        }

        Occuper(true);
        Informer($"Ouverture de « {chemin} »…");
        try
        {
            var document = await Task.Run(() => DocumentPdf.Ouvrir(chemin));
            if (PerteAVenir && !await ConfirmerPerte())
            {
                Informer("Le document courant est conservé.");
                return;
            }

            Afficher(document, chemin);
        }
        catch (CaviarException e)
        {
            Signaler(e.Message);
        }
        finally
        {
            Occuper(false);
        }
    }

    internal async Task ExporterAsync(string destination)
    {
        if (_occupe || _document is not { } document)
        {
            return;
        }

        if (RelectureAttendue)
        {
            Signaler("Rien n'a été exporté : relisez la liste, puis cliquez sur « Valider la relecture ».");
            return;
        }

        var zones = _propositions.Where(p => p.Accepte).SelectMany(p => p.Zones).ToList();
        Occuper(true);
        Informer("Censure et vérification de la copie en cours…");
        try
        {
            await Task.Run(() => document.Censurer(zones, destination));
            _nonExporte = false;
            Informer($"Copie censurée enregistrée et vérifiée : {destination}", Brushes.DarkGreen);
        }
        catch (CaviarException e)
        {
            Signaler(e.Message);
        }
        finally
        {
            Occuper(false);
        }
    }

    /// <summary>
    /// Ajoute des censures à la liste, en une seule action annulable, et rend leur nombre. Une proposition
    /// d'un détecteur qui désigne un passage déjà listé est écartée : en double, la refuser ne suffirait pas.
    /// </summary>
    internal int Ajouter(IReadOnlyList<Proposition> propositions)
    {
        List<Proposition> toutes = [.. _propositions];
        foreach (var p in propositions)
        {
            if (p.Origine == Origine.Manuelle || !toutes.Any(autre => autre.Zones.SequenceEqual(p.Zones)))
            {
                toutes.Add(p);
            }
        }

        var ajoutees = toutes.Count - _propositions.Count;
        if (ajoutees > 0)
        {
            Modifier(toutes);
            ChoisirSansDefiler(_propositions.Count - 1); // la zone est là où la personne vient de la tracer
            Liste.ScrollIntoView(Liste.SelectedIndex);
        }

        return ajoutees;
    }

    private async Task ChercherAsync()
    {
        var expression = SaisieRecherche.Text ?? "";
        await AnalyserAsync(() => new RechercheMot(expression), $"Aucune occurrence de « {expression.Trim()} » trouvée.");
    }

    private Task RepererAsync() => AnalyserAsync(() => new ReperageDonnees(), "Aucune donnée sensible repérée.");

    private async Task AnalyserAsync(Func<IDetecteur> creer, string rien)
    {
        if (_occupe || _document is not { } document)
        {
            return;
        }

        Occuper(true);
        Informer("Analyse du texte en cours…");
        try
        {
            var (trouvees, sansTexte) = await Task.Run(() => (document.Detecter(creer()), PagesSansTexte(document)));
            Informer(Bilan(trouvees.Count, Ajouter(trouvees), rien, sansTexte));
        }
        catch (CaviarException e)
        {
            Signaler(e.Message);
        }
        catch (Exception e)
        {
            Signaler($"L'analyse du texte a échoué, rien n'a été ajouté : {e.Message}");
        }
        finally
        {
            Occuper(false);
        }
    }

    private static List<int> PagesSansTexte(DocumentPdf document) => Enumerable.Range(1, document.NombrePages)
        .Where(page => document.LireTexte(page).Rectangles.All(r => r is null))
        .ToList();

    private static string Bilan(int trouvees, int ajoutees, string rien, List<int> sansTexte)
    {
        var bilan = trouvees == 0 ? rien
            : ajoutees == 0 ? $"Aucun nouveau résultat : {trouvees} trouvé(s), déjà dans la liste."
            : $"{ajoutees} résultat(s) ajouté(s) à la liste.";
        var images = sansTexte.Count == 0 ? ""
            : $" Page(s) sans texte : {string.Join(", ", sansTexte)} — à censurer avec l'outil Rectangle.";
        return $"{bilan} Les images et les pages scannées ne sont pas analysées.{images}";
    }

    /// <summary>La case d'une ligne : refuse la censure, ou la rétablit.</summary>
    private void Cocher(object? sender, RoutedEventArgs e)
    {
        if (e.Source is CheckBox { DataContext: Ligne ligne })
        {
            Modifier([.. _propositions.Select((p, i) => i == ligne.Indice ? p with { Accepte = !ligne.Accepte } : p)]);
            ChoisirSansDefiler(ligne.Indice);
            Liste.ScrollIntoView(ligne.Indice);
        }
    }

    /// <summary>Accepte ou refuse d'un coup les résultats ; les zones tracées à la main ne bougent pas.</summary>
    private void AccepterTout(bool accepte) => Modifier(
        [.. _propositions.Select(p => p.Origine == Origine.Manuelle ? p : p with { Accepte = accepte })]);

    /// <summary>Choisit dans la liste la zone qui est sous un point de la page, en points PDF.</summary>
    internal void Choisir(int page, Point p) =>
        ChoisirSansDefiler(_propositions.FindLastIndex(proposition => proposition.Zones.Any(z =>
            z.Page == page && p.X >= z.Rectangle.X && p.X <= z.Rectangle.Droite && p.Y >= z.Rectangle.Y && p.Y <= z.Rectangle.Bas)));

    /// <summary>Seul un choix fait dans la liste amène la page à sa zone.</summary>
    private void ChoisirSansDefiler(int i)
    {
        _miseAJour = true;
        Liste.SelectedIndex = i;
        _miseAJour = false;
    }

    internal void Supprimer()
    {
        var i = Choisie;
        if (i < 0)
        {
            return;
        }

        Modifier([.. _propositions.Where((_, j) => j != i)]);
        Liste.SelectedIndex = Math.Min(i, _propositions.Count - 1);
    }

    internal void Annuler()
    {
        if (_historique.TryPop(out var avant))
        {
            _propositions = avant;
            _nonExporte = true;
            _relectureValidee = false;
            Actualiser();
        }
    }

    internal void Informer(string message) => Informer(message, null);

    internal void Signaler(string erreur) => Informer(erreur, Brushes.Firebrick);

    private void Informer(string message, IBrush? fond)
    {
        Message.Text = message;
        Bandeau.Background = fond;
        if (fond is null)
        {
            Message.ClearValue(SelectableTextBlock.ForegroundProperty);
        }
        else
        {
            Message.Foreground = Brushes.White;
        }
    }

    private void Modifier(List<Proposition> propositions)
    {
        _historique.Push(_propositions);
        _propositions = propositions;
        _nonExporte = true;
        _relectureValidee = false;
        Informer("");
        Actualiser();
    }

    private void Afficher(DocumentPdf document, string chemin)
    {
        (_document, _chemin) = (document, chemin);
        _propositions = [];
        _historique.Clear();
        _nonExporte = false;
        _relectureRequise = _relectureValidee = false;

        foreach (var page in VuesPages)
        {
            page.Liberer();
        }

        Pages.Children.Clear();
        var contenu = document.Contenu.ToArray();
        for (var i = 1; i <= document.NombrePages; i++)
        {
            var numero = i;
            Pages.Children.Add(new VuePage(this, numero, contenu, document.TaillesPages[numero - 1], () => document.LireLectures(numero)));
        }

        Defilement.Offset = default;
        Zoom = 1;
        Title = $"Caviar — {Path.GetFileName(chemin)}";
        Informer($"{document.NombrePages} page(s). Tracez sur la page ce qui doit être censuré.");
        Actualiser();
    }

    private void Actualiser()
    {
        var choisie = Liste.SelectedIndex;
        _miseAJour = true;
        Liste.ItemsSource = _propositions.Select(Decrire).ToList();
        ChoisirSansDefiler(Math.Min(choisie, _propositions.Count - 1));
        var acceptees = _propositions.Count(p => p.Accepte);
        ActualiserRelecture();
        TitreZones.Text = acceptees == _propositions.Count
            ? $"Zones à censurer ({acceptees})"
            : $"Zones à censurer ({acceptees} sur {_propositions.Count})";
        Accueil.IsVisible = _document is null;
        BoutonExporter.IsEnabled = _document is not null && acceptees > 0 && !RelectureAttendue;
        SaisieRecherche.IsEnabled = BoutonChercher.IsEnabled = BoutonReperer.IsEnabled = BoutonDetecter.IsEnabled = _document is not null;
        BoutonToutAccepter.IsEnabled = _propositions.Any(p => p.Origine != Origine.Manuelle && !p.Accepte);
        BoutonToutRefuser.IsEnabled = _propositions.Any(p => p.Origine != Origine.Manuelle && p.Accepte);
        BoutonAnnuler.IsEnabled = _historique.Count > 0;
        BoutonSupprimer.IsEnabled = Choisie >= 0;
        BoutonReduire.IsEnabled = BoutonAgrandir.IsEnabled = BoutonAjuster.IsEnabled = _document is not null;
        Redessiner();
    }

    private static Ligne Decrire(Proposition p, int indice)
    {
        var texte = p.Texte.ReplaceLineEndings(" ");
        var detail = texte.Length == 0 ? "" : $"« {(texte.Length > 60 ? texte[..60] + "…" : texte)} »";
        var refus = p.Accepte ? "" : " (refusé)";
        return new Ligne(indice, p.Accepte, $"Page {p.Zones[0].Page} — {Libelle(p)}{refus}", detail);
    }

    private static string Libelle(Proposition p) => p.Categorie switch
    {
        Categorie.Email => "E-mail",
        Categorie.Telephone => "Téléphone",
        Categorie.Iban => "IBAN",
        Categorie.CarteBancaire => "Carte bancaire",
        Categorie.SecuriteSociale => "Sécurité sociale",
        Categorie.Siren => "SIREN",
        Categorie.Siret => "SIRET",
        Categorie.Nom => "Nom",
        Categorie.Adresse => "Adresse",
        _ when p.Origine == Origine.Recherche => "Mot recherché",
        _ => p.Texte.Length == 0 ? "Rectangle" : "Texte sélectionné",
    };

    private void Redessiner()
    {
        foreach (var page in VuesPages)
        {
            page.InvalidateVisual();
        }
    }

    private void MontrerChoisie()
    {
        BoutonSupprimer.IsEnabled = Choisie >= 0;
        Redessiner();
        if (!_miseAJour && Choisie >= 0)
        {
            var zone = _propositions[Choisie].Zones[0];
            var r = zone.Rectangle;
            VuesPages.ElementAt(zone.Page - 1).BringIntoView(
                new Rect(r.X * Echelle, r.Y * Echelle, r.Largeur * Echelle, r.Hauteur * Echelle));
        }
    }

    private void AjusterALaLargeur()
    {
        if (_document is { } document)
        {
            var largeur = document.TaillesPages.Max(t => t.Largeur) * 96 / 72;
            Zoom = (Defilement.Viewport.Width - Pages.Margin.Left - Pages.Margin.Right) / largeur;
        }
    }

    private void Occuper(bool occupe)
    {
        _occupe = occupe;
        Racine.IsEnabled = !occupe;
    }

    private async Task ChoisirDocument()
    {
        var fichiers = await StorageProvider.OpenFilePickerAsync(new() { Title = "Ouvrir un PDF", FileTypeFilter = [Pdf] });
        if (fichiers.Count > 0)
        {
            if (fichiers[0].TryGetLocalPath() is { } chemin)
            {
                await OuvrirAsync(chemin);
            }
            else
            {
                Signaler($"« {fichiers[0].Name} » n'est pas un fichier de cet ordinateur : copiez-le d'abord sur le disque.");
            }
        }
    }

    /// <summary>Le nom proposé pour la copie, à côté de l'original.</summary>
    internal string NomPropose => $"{Path.GetFileNameWithoutExtension(_chemin)}-censure.pdf";

    private async Task ChoisirDestination()
    {
        var dossier = Path.GetDirectoryName(Path.GetFullPath(_chemin))!;
        var fichier = await StorageProvider.SaveFilePickerAsync(new()
        {
            Title = "Exporter la copie censurée",
            SuggestedFileName = NomPropose,
            SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(dossier),
            DefaultExtension = "pdf",
            FileTypeChoices = [Pdf],
            ShowOverwritePrompt = true,
        });
        if (fichier is not null)
        {
            if (fichier.TryGetLocalPath() is { } chemin)
            {
                await ExporterAsync(chemin);
            }
            else
            {
                Signaler("La copie ne peut être enregistrée que sur cet ordinateur : choisissez un dossier du disque.");
            }
        }
    }

    private void Molette(object? sender, PointerWheelEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Delta.Y != 0)
        {
            Zoom *= e.Delta.Y > 0 ? 1.1 : 1 / 1.1;
            e.Handled = true;
        }
    }

    private async void Raccourci(object? sender, KeyEventArgs e)
    {
        if (_occupe)
        {
            return;
        }

        var controle = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        var saisie = e.Source is TextBox; // Suppr et Ctrl+Z y corrigent le texte, pas les zones
        if (e.Key == Key.Delete && !saisie)
        {
            Supprimer();
        }
        else if (controle && e.Key == Key.Z && !saisie)
        {
            Annuler();
        }
        else if (controle && e.Key == Key.O)
        {
            e.Handled = true;
            await ChoisirDocument();
        }
        else if (controle && e.Key == Key.S && BoutonExporter.IsEnabled)
        {
            e.Handled = true;
            await ChoisirDestination();
        }
    }

    protected override async void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        if (_fermetureConfirmee || (!_occupe && !PerteAVenir))
        {
            return;
        }

        e.Cancel = true;
        if (_occupe)
        {
            _annulation?.Cancel(); // une détection ou un téléchargement s'arrête, on peut alors refermer
            return; // un export interrompu laisserait un fichier provisoire
        }

        Occuper(true);
        _fermetureConfirmee = await ConfirmerPerte();
        Occuper(false);
        if (_fermetureConfirmee)
        {
            Dispatcher.UIThread.Post(Close); // pas depuis la fermeture que l'on vient d'annuler
        }
    }

    private Task<bool> DemanderConfirmation() => Demander(
        "Zones non exportées",
        $"{_propositions.Count} zone(s) n'ont pas été exportées et seront perdues.",
        "Abandonner les zones",
        "Revenir au document");

    /// <summary>Une question à deux réponses ; Entrée et Échap choisissent le refus, sans conséquence.</summary>
    private async Task<bool> Demander(string titre, string question, string accepter, string refuser)
    {
        var dialogue = new Window
        {
            Title = titre,
            SizeToContent = SizeToContent.WidthAndHeight,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };
        var oui = new Button { Content = accepter };
        var non = new Button { Content = refuser, IsDefault = true, IsCancel = true };
        oui.Click += (_, _) => dialogue.Close(true);
        non.Click += (_, _) => dialogue.Close(false);
        dialogue.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 16,
            Children =
            {
                new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap, MaxWidth = 460 },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Children = { oui, non },
                },
            },
        };
        return await dialogue.ShowDialog<bool>(this);
    }
}
