using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;

namespace Persienne.Gui;

internal enum Outil
{
    Texte,
    Rectangle,
}

/// <summary>Une censure telle que le panneau la montre.</summary>
/// <param name="Entete">« Page 2 » sur la première ligne d'une page, sinon nul.</param>
internal sealed record Ligne(int Indice, bool Accepte, int Page, string Texte, string Type, string? Entete = null);

public sealed partial class FenetrePrincipale : Window
{
    private static readonly FilePickerFileType Pdf = new("Document PDF") { Patterns = ["*.pdf"] };

    private DocumentPdf? _document;
    private string _chemin = "";
    private List<Proposition> _propositions = [];
    private readonly Stack<List<Proposition>> _historique = new();
    private readonly Stack<List<Proposition>> _annulees = new();
    private readonly List<Vignette> _vignettes = [];
    private bool _etroite;
    private bool _nonExporte;
    private bool _miseAJour;
    private bool _occupe;
    private bool _fermetureConfirmee;
    private bool _enFermeture; // la question posée est celle de la fermeture, et non d'un autre document
    private double _zoom = 1;

    public FenetrePrincipale()
    {
        InitializeComponent();
        PreparerChoixDuTheme();
        ConfirmerPerte = DemanderConfirmation;

        BoutonOuvrir.Click += async (_, _) => await ChoisirDocument();
        BoutonOuvrirAccueil.Click += async (_, _) => await ChoisirDocument();
        BoutonExporter.Click += async (_, _) => await ChoisirDestination();
        BoutonReduire.Click += (_, _) => Zoom /= 1.25;
        BoutonAgrandir.Click += (_, _) => Zoom *= 1.25;
        BoutonAjuster.Click += (_, _) => Zoom = ZoomAjuste;
        BoutonAnnuler.Click += (_, _) => Annuler();
        BoutonRetablir.Click += (_, _) => Retablir();
        BoutonPagePrecedente.Click += (_, _) => AllerPage(PageCourante - 1);
        BoutonPageSuivante.Click += (_, _) => AllerPage(PageCourante + 1);
        Vignettes.SelectionChanged += (_, _) =>
        {
            if (!_miseAJour && Vignettes.SelectedIndex >= 0)
            {
                AllerPage(Vignettes.SelectedIndex + 1);
            }
        };
        Defilement.ScrollChanged += (_, _) => ActualiserPage();
        foreach (var filtre in new[] { FiltreToutes, FiltreAcceptees, FiltreRefusees })
        {
            filtre.Click += (_, _) => Actualiser();
        }

        SizeChanged += (_, e) =>
        {
            if (e.NewSize.Width < 900 != _etroite)
            {
                _etroite = !_etroite;
                Actualiser();
            }
        };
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
            // Une ligne seulement : ni sa case, ni sa corbeille, ni la barre de défilement.
            if (e.Source is Visual v && v.FindAncestorOfType<ListBoxItem>(includeSelf: true) is not null
                && v.FindAncestorOfType<Button>(includeSelf: true) is null)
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

    /// <summary>L'indice de la proposition choisie, ou -1 ; la liste, triée et filtrée, a ses propres rangs.</summary>
    internal int Choisie => (Liste.SelectedItem as Ligne)?.Indice ?? -1;

    internal int PageCourante { get; private set; } = 1;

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
        catch (PersienneException e)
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
            Informer($"Copie censurée enregistrée et vérifiée : {destination}", "succes");
        }
        catch (PersienneException e)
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
            MontrerDansLaListe(_propositions.Count - 1); // la zone est là où la personne vient de la tracer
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
        catch (PersienneException e)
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

    /// <summary>La case d'une ligne refuse la censure, ou la rétablit ; sa corbeille la supprime.</summary>
    private void Cocher(object? sender, RoutedEventArgs e)
    {
        if (e.Source is CheckBox { DataContext: Ligne ligne })
        {
            Modifier([.. _propositions.Select((p, i) => i == ligne.Indice ? p with { Accepte = !ligne.Accepte } : p)]);
            ChoisirSansDefiler(ligne.Indice);
            if (Liste.SelectedItem is { } choisie)
            {
                Liste.ScrollIntoView(choisie);
            }
        }
        else if (e.Source is Button { DataContext: Ligne aSupprimer })
        {
            ChoisirSansDefiler(aSupprimer.Indice);
            Supprimer();
        }
    }

    /// <summary>Accepte ou refuse d'un coup les résultats ; les zones tracées à la main ne bougent pas.</summary>
    private void AccepterTout(bool accepte) => Modifier(
        [.. _propositions.Select(p => p.Origine == Origine.Manuelle ? p : p with { Accepte = accepte })]);

    /// <summary>Choisit dans la liste la zone qui est sous un point de la page, en points PDF.</summary>
    internal void Choisir(int page, Point p) =>
        MontrerDansLaListe(_propositions.FindLastIndex(proposition => proposition.Zones.Any(z =>
            z.Page == page && p.X >= z.Rectangle.X && p.X <= z.Rectangle.Droite && p.Y >= z.Rectangle.Y && p.Y <= z.Rectangle.Bas)));

    /// <summary>Choisit une zone désignée dans la page, même si le filtre la cachait.</summary>
    private void MontrerDansLaListe(int i)
    {
        ChoisirSansDefiler(i);
        if (i >= 0 && Choisie != i)
        {
            FiltreToutes.IsChecked = true;
            Actualiser();
            ChoisirSansDefiler(i);
        }

        if (Liste.SelectedItem is { } choisie)
        {
            Liste.ScrollIntoView(choisie);
        }
    }

    /// <summary>Seul un choix fait dans la liste amène la page à sa zone.</summary>
    private void ChoisirSansDefiler(int i)
    {
        _miseAJour = true;
        Liste.SelectedItem = Liste.Items.OfType<Ligne>().FirstOrDefault(l => l.Indice == i);
        _miseAJour = false;
    }

    internal void Supprimer()
    {
        var i = Choisie;
        if (i < 0)
        {
            return;
        }

        var rang = Liste.SelectedIndex;
        Modifier([.. _propositions.Where((_, j) => j != i)]);
        Liste.SelectedIndex = Math.Min(rang, Liste.ItemCount - 1);
    }

    internal void Annuler() => Reprendre(_historique, _annulees);

    internal void Retablir() => Reprendre(_annulees, _historique);

    /// <summary>Reprend l'état d'une pile et range l'état courant dans l'autre.</summary>
    private void Reprendre(Stack<List<Proposition>> depuis, Stack<List<Proposition>> vers)
    {
        if (depuis.TryPop(out var etat))
        {
            vers.Push(_propositions);
            _propositions = etat;
            _nonExporte = true;
            _relectureValidee = false;
            Actualiser();
        }
    }

    internal void Informer(string message) => Informer(message, null);

    internal void Signaler(string erreur) => Informer(erreur, "erreur");

    private void Informer(string message, string? ton)
    {
        Message.Text = message;
        Bandeau.Classes.Set("succes", ton == "succes");
        Bandeau.Classes.Set("erreur", ton == "erreur");
    }

    private void Modifier(List<Proposition> propositions)
    {
        _historique.Push(_propositions);
        _annulees.Clear();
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
        _annulees.Clear();
        FiltreToutes.IsChecked = true;
        _nonExporte = false;
        _relectureRequise = _relectureValidee = false;

        foreach (var page in VuesPages)
        {
            page.Liberer();
        }

        _vignettes.ForEach(v => v.Liberer());
        _vignettes.Clear();
        Pages.Children.Clear();
        var contenu = document.Contenu.ToArray();
        for (var i = 1; i <= document.NombrePages; i++)
        {
            var numero = i;
            Pages.Children.Add(new VuePage(this, numero, contenu, document.TaillesPages[numero - 1], () => document.LireLectures(numero)));
            _vignettes.Add(new Vignette(this, numero, contenu, document.TaillesPages[numero - 1]));
        }

        Vignettes.ItemsSource = _vignettes.Select((v, i) => new Border
        {
            Classes = { "ligne", "page" },
            Padding = new Thickness(7, 4, 7, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
            Child = new StackPanel
            {
                Spacing = 4,
                Children =
                {
                    v,
                    new TextBlock { Text = $"{i + 1}", FontSize = 12, FontWeight = FontWeight.SemiBold, TextAlignment = TextAlignment.Center },
                },
            },
        }).ToList();

        Title = $"Persienne — {Path.GetFileName(chemin)}";
        NomDocument.Text = Path.GetFileName(chemin);
        Informer($"{document.NombrePages} page(s). Tracez sur la page ce qui doit être censuré.");
        Actualiser();
        UpdateLayout(); // la largeur disponible n'est connue qu'une fois le volet et le panneau en place
        Zoom = Math.Min(1, ZoomAjuste);
        Defilement.Offset = default;
        ActualiserPage();
    }

    private void Actualiser()
    {
        var choisie = Choisie;
        _miseAJour = true;
        Liste.ItemsSource = Lignes();
        // Choisir ou montrer une ligne avant la mise en page la place d'après une hauteur estimée : un vide reste en tête.
        Liste.UpdateLayout();
        ChoisirSansDefiler(Math.Min(choisie, _propositions.Count - 1));
        var acceptees = _propositions.Count(p => p.Accepte);
        Relecture.IsVisible = RelectureAttendue;
        Compte.Text = $"{acceptees} sur {_propositions.Count}";
        FiltreToutes.Content = Filtre("Toutes", _propositions.Count);
        FiltreAcceptees.Content = Filtre("À censurer", acceptees);
        FiltreRefusees.Content = Filtre("Refusées", _propositions.Count - acceptees);

        var ouvert = _document is not null;
        Accueil.IsVisible = !ouvert;
        OutilsDocument.IsVisible = Lecture.IsVisible = Panneau.IsVisible = ouvert;
        Volet.IsVisible = ouvert && !_etroite;
        Panneau.Width = _etroite ? 272 : 316;
        BoutonReperer.Classes.Set("etroit", _etroite);
        BoutonDetecter.Classes.Set("etroit", _etroite);
        MentionIa.IsVisible = NomDocument.IsVisible = !_etroite;
        LibelleExport.Text = _etroite ? "Exporter…" : "Exporter la copie censurée…";
        HorsLigne.IsVisible = !_etroite && !Progression.IsVisible;

        BoutonExporter.IsEnabled = ouvert && acceptees > 0 && !RelectureAttendue;
        Cadenas.IsVisible = !BoutonExporter.IsEnabled;
        BoutonToutAccepter.IsEnabled = _propositions.Any(p => p.Origine != Origine.Manuelle && !p.Accepte);
        BoutonToutRefuser.IsEnabled = _propositions.Any(p => p.Origine != Origine.Manuelle && p.Accepte);
        BoutonAnnuler.IsEnabled = _historique.Count > 0;
        BoutonRetablir.IsEnabled = _annulees.Count > 0;
        Redessiner();
    }

    private string Filtre(string nom, int nombre) => _etroite ? nom : $"{nom} {nombre}";

    /// <summary>Les lignes que le filtre laisse voir, page par page.</summary>
    private List<Ligne> Lignes()
    {
        var lignes = _propositions.Select(Decrire)
            .Where(l => FiltreAcceptees.IsChecked == true ? l.Accepte : FiltreRefusees.IsChecked != true || !l.Accepte)
            .OrderBy(l => l.Page) // tri stable : dans une page, l'ordre d'ajout
            .ToList();
        return [.. lignes.Select((l, i) => i > 0 && lignes[i - 1].Page == l.Page ? l : l with { Entete = $"Page {l.Page}" })];
    }

    private static Ligne Decrire(Proposition p, int indice) => new(
        indice, p.Accepte, p.Zones[0].Page,
        p.Texte.Length == 0 ? "Zone sans texte" : p.Texte.ReplaceLineEndings(" "),
        Libelle(p) + (p.Accepte ? "" : ", refusée"));

    private static string Libelle(Proposition p) => p.Categorie switch
    {
        Categorie.Email => "E-mail",
        Categorie.Telephone => "Téléphone",
        Categorie.Iban => "IBAN",
        Categorie.CarteBancaire => "Carte bancaire",
        Categorie.SecuriteSociale => "Numéro de sécurité sociale",
        Categorie.Siren => "SIREN",
        Categorie.Siret => "SIRET",
        Categorie.Nom => "Nom",
        Categorie.Adresse => "Adresse",
        _ when p.Origine == Origine.Recherche => "Mot recherché",
        _ => p.Texte.Length == 0 ? "Rectangle tracé à la main" : "Texte sélectionné",
    };

    private void Redessiner()
    {
        foreach (var page in VuesPages)
        {
            page.InvalidateVisual();
        }

        _vignettes.ForEach(v => v.InvalidateVisual());
    }

    /// <summary>La page courante est la dernière commencée au-dessus du milieu de la vue.</summary>
    internal void ActualiserPage()
    {
        var milieu = Defilement.Offset.Y + (Defilement.Viewport.Height / 2);
        PageCourante = Math.Max(1, VuesPages.Count(v => v.Bounds.Y + Pages.Margin.Top < milieu));
        LibellePage.Text = $"Page {PageCourante} sur {_vignettes.Count}";
        PageScannee.IsVisible = VuesPages.ElementAtOrDefault(PageCourante - 1)?.SansTexte == true;
        if (Vignettes.SelectedIndex != PageCourante - 1)
        {
            _miseAJour = true;
            Vignettes.SelectedIndex = PageCourante - 1;
            _miseAJour = false;
        }
    }

    private void AllerPage(int numero)
    {
        if (VuesPages.ElementAtOrDefault(numero - 1) is { } page)
        {
            Defilement.Offset = Defilement.Offset.WithY(page.Bounds.Y);
            ActualiserPage(); // la dernière page peut ne pas pouvoir monter jusqu'en haut
        }
    }

    private void MontrerChoisie()
    {
        Redessiner();
        if (!_miseAJour && Choisie >= 0)
        {
            var zone = _propositions[Choisie].Zones[0];
            var r = zone.Rectangle;
            VuesPages.ElementAt(zone.Page - 1).BringIntoView(
                new Rect(r.X * Echelle, r.Y * Echelle, r.Largeur * Echelle, r.Hauteur * Echelle)
                    .Inflate(new Thickness(0, 20, 0, 80))); // au-dessus des commandes flottantes
        }
    }

    // Un demi-pixel de moins : un arrondi au-dessus ferait paraître la barre horizontale.
    private double ZoomAjuste => _document is { } document
        ? (Defilement.Viewport.Width - Pages.Margin.Left - Pages.Margin.Right - 0.5) / (document.TaillesPages.Max(t => t.Largeur) * 96 / 72)
        : 1;

    private void Occuper(bool occupe)
    {
        _occupe = occupe;
        Racine.IsEnabled = !occupe;
        Pages.Opacity = occupe ? 0.7 : 1;
        HorsLigne.IsVisible = !_etroite && !Progression.IsVisible;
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
        else if (controle && e.Key == Key.Y && !saisie)
        {
            Retablir();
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
        _enFermeture = true;
        _fermetureConfirmee = await ConfirmerPerte();
        _enFermeture = false;
        Occuper(false);
        if (_fermetureConfirmee)
        {
            Dispatcher.UIThread.Post(Close); // pas depuis la fermeture que l'on vient d'annuler
        }
    }

    private Task<bool> DemanderConfirmation() => Demander(
        _enFermeture ? "Fermer sans exporter ?" : "Abandonner les zones ?",
        $"{_propositions.Count} zone(s) marquée(s) dans « {Path.GetFileName(_chemin)} » n'ont pas été exportées. Elles seront perdues.",
        "Abandonner les zones",
        "Revenir au document",
        danger: true);

    /// <summary>Une question à deux réponses ; Entrée et Échap choisissent le refus, sans conséquence.</summary>
    private async Task<bool> Demander(string titre, string question, string accepter, string refuser, bool danger = false)
    {
        var dialogue = new Window
        {
            Title = "Persienne",
            Icon = Icon,
            Width = 440,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
        };
        dialogue[!BackgroundProperty] = new DynamicResourceExtension("Panneau");
        var oui = new Button { Content = accepter, Height = 40, Classes = { danger ? "danger" : "fort" } };
        var non = new Button { Content = refuser, Height = 40, IsDefault = true, IsCancel = true };
        non.Classes.Set("fort", danger); // l'action mise en avant ne perd jamais de travail
        oui.Click += (_, _) => dialogue.Close(true);
        non.Click += (_, _) => dialogue.Close(false);
        dialogue.Content = new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = titre, FontSize = 18, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap },
                new TextBlock { Text = question, FontSize = 14, LineHeight = 21, TextWrapping = TextWrapping.Wrap },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Margin = new Thickness(0, 8, 0, 0),
                    Children = { danger ? oui : non, danger ? non : oui },
                },
            },
        };
        Voile.IsVisible = true;
        try
        {
            return await dialogue.ShowDialog<bool>(this);
        }
        finally
        {
            Voile.IsVisible = false;
        }
    }
}
