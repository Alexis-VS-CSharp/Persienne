using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Persienne.Gui;
using Xunit;
using Path = System.IO.Path;
using Point = Avalonia.Point;

namespace Persienne.Gui.Tests;

/// <summary>La détection par l'IA et la relecture obligatoire, avec un faux détecteur à la place du modèle.</summary>
public sealed class IaTests : BancDeFenetre
{
    private static void Cliquer(Window fenetre, Control controle)
    {
        var centre = controle.TranslatePoint(new Point(controle.Bounds.Width / 2, controle.Bounds.Height / 2), fenetre)!.Value;
        fenetre.MouseDown(centre, MouseButton.Left);
        fenetre.MouseUp(centre, MouseButton.Left);
        Stabiliser();
    }

    /// <summary>Propose comme noms les mots donnés, là où ils sont dans le document.</summary>
    private static void Simuler(FenetrePrincipale fenetre, params string[] noms)
    {
        fenetre.ModeleInstalle = () => true;
        fenetre.DetecterIa = (document, progres, _) =>
        {
            var texte = document.LireTexte(1);
            progres.Report(1);
            return noms.Select(nom => new Proposition(
                texte.ZonesDe(texte.Texte.IndexOf(nom, StringComparison.Ordinal), nom.Length), nom, Categorie.Nom, Origine.Ia)).ToList();
        };
    }

    private static async Task Detecter(FenetrePrincipale fenetre)
    {
        Cliquer(fenetre, fenetre.BoutonDetecter);
        await fenetre.AnalyseEnCours;
        Stabiliser();
    }

    private static CheckBox Case(FenetrePrincipale fenetre, int indice) =>
        fenetre.Liste.ContainerFromIndex(indice)!.GetVisualDescendants().OfType<CheckBox>().Single();

    /// <summary>Ni le bouton (dont dépend Ctrl+S) ni un appel direct ne doivent exporter.</summary>
    private async Task AssertBloque(FenetrePrincipale fenetre)
    {
        Assert.False(fenetre.BoutonExporter.IsEnabled);
        Assert.True(fenetre.BoutonValider.IsEffectivelyEnabled);
        var copie = Path.Combine(Dossier, "bloquee.pdf");
        await fenetre.ExporterAsync(copie);
        Assert.False(File.Exists(copie));
        Assert.StartsWith("Rien n'a été exporté", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task Export_needs_validation_again_after_any_change_of_the_list()
    {
        var fenetre = await Ouvrir(Lignes("Paul Durand", "Marie Martin"));
        Simuler(fenetre, "Paul Durand");
        Assert.False(fenetre.Relecture.IsVisible);

        await Detecter(fenetre);

        Assert.Equal("Nom", Assert.Single(fenetre.Liste.ItemsSource!.Cast<Ligne>()).Type);
        Assert.True(fenetre.Relecture.IsVisible);
        await AssertBloque(fenetre);

        Cliquer(fenetre, fenetre.BoutonValider);
        Assert.True(fenetre.BoutonExporter.IsEnabled);

        // Ajout d'un rectangle.
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 200, 200, 250, 250);
        await AssertBloque(fenetre);

        // Annulation de cet ajout : la liste a encore changé.
        Cliquer(fenetre, fenetre.BoutonValider);
        fenetre.Annuler();
        Stabiliser();
        await AssertBloque(fenetre);

        // Refus d'une proposition.
        Glisser(fenetre, 200, 200, 250, 250);
        Cliquer(fenetre, fenetre.BoutonValider);
        Cliquer(fenetre, Case(fenetre, 0));
        await AssertBloque(fenetre);

        // Ajout par une recherche.
        Cliquer(fenetre, fenetre.BoutonValider);
        fenetre.SaisieRecherche.Text = "Marie";
        Cliquer(fenetre, fenetre.BoutonChercher);
        await fenetre.AnalyseEnCours;
        Stabiliser();
        await AssertBloque(fenetre);

        // Suppression d'une zone.
        Cliquer(fenetre, fenetre.BoutonValider);
        fenetre.Supprimer();
        Stabiliser();
        await AssertBloque(fenetre);
    }

    [AvaloniaFact]
    public async Task Exported_copy_censors_accepted_and_added_zones_but_not_refused_ones()
    {
        var fenetre = await Ouvrir(Lignes("Paul Durand", "Marie Martin", "Jean Petit", "Luc Moreau"));
        Simuler(fenetre, "Paul Durand", "Marie Martin");
        await Detecter(fenetre);
        Cliquer(fenetre, Case(fenetre, 1));

        // Pendant la relecture : une recherche, puis un rectangle sur la quatrième ligne.
        fenetre.SaisieRecherche.Text = "Petit";
        Cliquer(fenetre, fenetre.BoutonChercher);
        await fenetre.AnalyseEnCours;
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 15, 100, 150, 118);
        Cliquer(fenetre, fenetre.BoutonValider);

        var copie = Path.Combine(Dossier, "copie.pdf");
        await fenetre.ExporterAsync(copie);

        var texte = Texte(copie);
        Assert.DoesNotContain("Paul Durand", texte);
        Assert.Contains("Marie Martin", texte);
        Assert.Contains("Jean", texte);
        Assert.DoesNotContain("Petit", texte);
        Assert.DoesNotContain("Moreau", texte);
    }

    [AvaloniaFact]
    public async Task Review_is_required_even_when_nothing_is_detected_and_reset_by_another_document()
    {
        var fenetre = await Ouvrir(Lignes("Bonjour"));
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 200, 200, 250, 250);
        Simuler(fenetre);

        await Detecter(fenetre);

        Assert.StartsWith("Aucun nom ni adresse détecté.", fenetre.Message.Text);
        await AssertBloque(fenetre);

        fenetre.ConfirmerPerte = () => Task.FromResult(true);
        await fenetre.OuvrirAsync(Lignes("Autre"));
        Stabiliser();
        Assert.False(fenetre.Relecture.IsVisible);
        Glisser(fenetre, 200, 200, 250, 250);
        Assert.True(fenetre.BoutonExporter.IsEnabled);
    }

    [AvaloniaFact]
    public async Task Missing_model_is_downloaded_only_after_consent()
    {
        var fenetre = await Ouvrir(Lignes("Paul"));
        Simuler(fenetre, "Paul");
        var installations = 0;
        fenetre.ModeleInstalle = () => false;
        fenetre.InstallerModele = (_, _) =>
        {
            installations++;
            return Task.CompletedTask;
        };

        // La vraie question, à laquelle on répond non.
        Cliquer(fenetre, fenetre.BoutonDetecter);
        var question = Assert.Single(fenetre.OwnedWindows);
        var texte = question.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        Assert.Contains(texte, t => t.Contains($"{Persienne.Ia.ModeleIa.Taille / 1_000_000} Mo") && t.Contains("ne sont jamais envoyés"));
        Cliquer(question, question.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "Pas maintenant")));
        await fenetre.AnalyseEnCours;
        Assert.Equal(0, installations);
        Assert.Empty(fenetre.Propositions);
        Assert.False(fenetre.Relecture.IsVisible);

        fenetre.ConfirmerTelechargement = () => Task.FromResult(true);
        await Detecter(fenetre);
        Assert.Equal(1, installations);
        Assert.Single(fenetre.Propositions);
    }

    /// <summary>Les Réglages ouverts, sur un faux modèle installé que la suppression fait disparaître.</summary>
    private static Func<int> OuvrirReglages(FenetrePrincipale fenetre)
    {
        var suppressions = 0;
        fenetre.ModeleInstalle = () => suppressions == 0;
        fenetre.DesinstallerModele = () => suppressions++;
        Cliquer(fenetre, fenetre.BoutonReglages);
        return () => suppressions;
    }

    private static async Task Jusqua(Func<bool> condition)
    {
        for (var i = 0; i < 500 && !condition(); i++)
        {
            await Task.Delay(10);
            Stabiliser();
        }

        Assert.True(condition());
    }

    /// <summary>Clique à la souris le bouton de désinstallation, plus bas que la fenêtre tant qu'on n'a pas défilé.</summary>
    private static void Desinstaller(FenetrePrincipale fenetre)
    {
        fenetre.BoutonDesinstaller.BringIntoView();
        Stabiliser();
        Cliquer(fenetre, fenetre.BoutonDesinstaller);
    }

    private static void Repondre(FenetrePrincipale fenetre, string bouton)
    {
        var question = Assert.Single(fenetre.OwnedWindows);
        Cliquer(question, question.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, bouton)));
    }

    [AvaloniaFact]
    public async Task Uninstall_needs_a_confirmation_and_the_next_detection_asks_to_download_again()
    {
        var fenetre = await Ouvrir(Lignes("Paul Durand"));
        Simuler(fenetre, "Paul Durand");
        await Detecter(fenetre);
        var zones = fenetre.Propositions.ToArray();
        var suppressions = OuvrirReglages(fenetre);
        var mo = Persienne.Ia.ModeleIa.Taille / 1_000_000;
        Assert.Equal($"Le modèle d’IA est installé ({mo} Mo).", fenetre.EtatModele.Text);

        // Refus par le bouton, par Échap puis par Entrée : rien n'est supprimé.
        foreach (var touche in new PhysicalKey?[] { null, PhysicalKey.Escape, PhysicalKey.Enter })
        {
            Desinstaller(fenetre);
            if (touche is { } t)
            {
                var question = Assert.Single(fenetre.OwnedWindows);
                question.KeyPressQwerty(t, RawInputModifiers.None);
                Stabiliser();
            }
            else
            {
                Repondre(fenetre, "Conserver");
            }

            await Jusqua(() => fenetre.BoutonDesinstaller.IsEffectivelyEnabled);
            Assert.Equal(0, suppressions());
        }

        Desinstaller(fenetre);
        Repondre(fenetre, "Désinstaller");
        await Jusqua(() => fenetre.Message.Text == "L’IA locale a été désinstallée.");

        Assert.Equal(1, suppressions());
        Assert.False(fenetre.BoutonDesinstaller.IsEffectivelyEnabled);
        Assert.StartsWith("Le modèle d’IA n’est pas installé", fenetre.EtatModele.Text);

        Cliquer(fenetre, fenetre.BoutonFermerReglages);
        Assert.Equal(zones, fenetre.Propositions);
        Assert.True(fenetre.Relecture.IsVisible);
        var demandes = 0;
        fenetre.ConfirmerTelechargement = () => Task.FromResult(++demandes < 0);
        await Detecter(fenetre);
        Assert.Equal(1, demandes);
    }

    [AvaloniaFact]
    public async Task Failed_uninstall_says_why_and_leaves_the_application_usable()
    {
        var fenetre = await Ouvrir(Lignes("Paul"));
        OuvrirReglages(fenetre);
        fenetre.DesinstallerModele = () => throw new PersienneException("Le fichier est utilisé.");
        fenetre.ConfirmerDesinstallation = () => Task.FromResult(true);

        Desinstaller(fenetre);
        await Jusqua(() => fenetre.Message.Text == "Le fichier est utilisé.");

        Assert.True(fenetre.BoutonDesinstaller.IsEffectivelyEnabled); // on peut réessayer
        Cliquer(fenetre, fenetre.BoutonFermerReglages);
        Assert.True(fenetre.BoutonDetecter.IsEffectivelyEnabled);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Download_and_detection_can_be_interrupted(bool pendantLeTelechargement)
    {
        var fenetre = await Ouvrir(Lignes("Paul"));
        var commence = new TaskCompletionSource();
        async Task Attendre(CancellationToken annulation)
        {
            commence.SetResult();
            await Task.Delay(Timeout.Infinite, annulation);
        }

        fenetre.ModeleInstalle = () => !pendantLeTelechargement;
        fenetre.ConfirmerTelechargement = () => Task.FromResult(true);
        fenetre.InstallerModele = (_, annulation) => Attendre(annulation);
        fenetre.DetecterIa = (_, _, annulation) =>
        {
            Attendre(annulation).GetAwaiter().GetResult();
            return [];
        };

        Cliquer(fenetre, fenetre.BoutonDetecter);
        await commence.Task;
        Stabiliser();
        Assert.True(fenetre.Progression.IsVisible);
        Assert.False(fenetre.BoutonDetecter.IsEffectivelyEnabled);
        Cliquer(fenetre, fenetre.BoutonInterrompre);
        await fenetre.AnalyseEnCours;
        Stabiliser();

        Assert.False(fenetre.Progression.IsVisible);
        Assert.False(fenetre.Relecture.IsVisible);
        Assert.True(fenetre.BoutonDetecter.IsEffectivelyEnabled);
        Assert.StartsWith("Détection interrompue", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task Failed_detection_says_why_and_adds_nothing()
    {
        var fenetre = await Ouvrir(Lignes("Paul"));
        fenetre.ModeleInstalle = () => true;
        fenetre.DetecterIa = (_, _, _) => throw new PersienneException("Le moteur d'IA ne se charge pas.");

        await Detecter(fenetre);

        Assert.Equal("Le moteur d'IA ne se charge pas.", fenetre.Message.Text);
        Assert.Empty(fenetre.Propositions);
        Assert.False(fenetre.Relecture.IsVisible);
        Assert.False(fenetre.Progression.IsVisible);
    }

    [AvaloniaFact]
    public async Task Missing_model_message_does_not_send_to_the_command_line()
    {
        var fenetre = await Ouvrir(Lignes("Paul"));
        fenetre.ModeleInstalle = () => true; // le vrai détecteur, lui, ne trouvera rien
        var avant = Environment.GetEnvironmentVariable("PERSIENNE_MODELES");
        Environment.SetEnvironmentVariable("PERSIENNE_MODELES", Path.Combine(Dossier, "vide"));
        try
        {
            await Detecter(fenetre);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PERSIENNE_MODELES", avant);
        }

        Assert.Contains("relancez la détection", fenetre.Message.Text);
        Assert.DoesNotContain("modele installer", fenetre.Message.Text);
    }
}
