using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Persienne.Core.Modele;
using Persienne.Gui;
using iText.IO.Image;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Xunit;
using Path = System.IO.Path;
using Point = Avalonia.Point;

namespace Persienne.Gui.Tests;

/// <summary>La recherche d'un mot et le repérage des données sensibles, depuis la fenêtre.</summary>
public sealed class AnalyseTests : BancDeFenetre
{
    /// <summary>Une page de texte par tableau de lignes ; un tableau vide donne une page faite d'une image.</summary>
    private string Pages(params string[][] pages) => Creer(document =>
    {
        foreach (var lignes in pages)
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(300, 400)));
            if (lignes.Length == 0)
            {
                var pixels = Enumerable.Repeat((byte)100, 100).ToArray();
                canvas.AddImageFittedIntoRectangle(ImageDataFactory.Create(10, 10, 1, 8, pixels, null), new Rectangle(0, 0, 300, 400), false);
            }

            for (var i = 0; i < lignes.Length; i++)
            {
                Ecrire(canvas, 20, 350 - (20 * i), lignes[i]);
            }
        }
    });

    private static void Cliquer(FenetrePrincipale fenetre, Control controle)
    {
        var centre = controle.TranslatePoint(new Point(controle.Bounds.Width / 2, controle.Bounds.Height / 2), fenetre)!.Value;
        fenetre.MouseDown(centre, MouseButton.Left);
        fenetre.MouseUp(centre, MouseButton.Left);
        Stabiliser();
    }

    private static async Task Chercher(FenetrePrincipale fenetre, string mot)
    {
        fenetre.SaisieRecherche.Text = mot;
        Cliquer(fenetre, fenetre.BoutonChercher);
        await fenetre.AnalyseEnCours;
        Stabiliser();
    }

    private static async Task Reperer(FenetrePrincipale fenetre)
    {
        Cliquer(fenetre, fenetre.BoutonReperer);
        await fenetre.AnalyseEnCours;
        Stabiliser();
    }

    private static List<Ligne> Panneau(FenetrePrincipale fenetre) => fenetre.Liste.ItemsSource!.Cast<Ligne>().ToList();

    private static CheckBox Case(FenetrePrincipale fenetre, int indice) =>
        fenetre.Liste.ContainerFromIndex(indice)!.GetVisualDescendants().OfType<CheckBox>().Single();

    [AvaloniaFact]
    public async Task Zone_list_starts_right_under_the_filters_after_results_are_added()
    {
        var fenetre = await Ouvrir(Pages(["Contact : jean.dupont@exemple.fr", "Tel. 06 12 34 56 78", "IBAN FR76 3000 6000 0112 3456 7890 189"]));
        Glisser(fenetre, 20, 354, 120, 354); // la ligne qui porte « Page 1 » est plus haute que les suivantes

        await Reperer(fenetre);

        Assert.Equal(4, Panneau(fenetre).Count);
        var premiere = fenetre.Liste.ContainerFromIndex(0)!;
        Assert.Equal(0, premiere.TranslatePoint(default, fenetre.Liste)!.Value.Y);
    }

    [AvaloniaFact]
    public async Task Refused_occurrence_is_the_only_one_left_in_the_exported_copy()
    {
        var fenetre = await Ouvrir(Pages(["Hélène arrive", "Marcel reste"], ["chez HELENE ce soir"], ["merci helene"]));

        await Chercher(fenetre, "Helene");

        Assert.Equal(
            [("Page 1", "Mot recherché"), ("Page 2", "Mot recherché"), ("Page 3", "Mot recherché")],
            Panneau(fenetre).Select(l => (l.Entete, l.Type)));
        Cliquer(fenetre, Case(fenetre, 1));
        Assert.False(fenetre.Propositions[1].Accepte);
        Assert.False(Case(fenetre, 1).IsChecked);
        Assert.Equal("Mot recherché, refusée", Panneau(fenetre)[1].Type);
        Assert.Equal("2 sur 3", fenetre.Compte.Text);

        var copie = Path.Combine(Dossier, "copie.pdf");
        await fenetre.ExporterAsync(copie);

        Assert.DoesNotContain("Hélène", Texte(copie, 1));
        Assert.Contains("HELENE", Texte(copie, 2));
        Assert.DoesNotContain("helene", Texte(copie, 3));
        Assert.Contains("Marcel reste", Texte(copie, 1));
    }

    [AvaloniaFact]
    public async Task Detection_lists_sensitive_data_with_category_text_and_page()
    {
        var fenetre = await Ouvrir(Pages(
            ["jean.dupont@exemple.fr", "06 12 34 56 78", "FR76 3000 6000 0112 3456 7890 189"],
            ["4111 1111 1111 1111", "2 55 08 14 168 025 38", "SIREN 732 829 320", "SIRET 732 829 320 00074"]));

        await Reperer(fenetre);

        Assert.Equal(
            [
                (1, "E-mail", "jean.dupont@exemple.fr"),
                (1, "Téléphone", "06 12 34 56 78"),
                (1, "IBAN", "FR76 3000 6000 0112 3456 7890 189"),
                (2, "Carte bancaire", "4111 1111 1111 1111"),
                (2, "Numéro de sécurité sociale", "2 55 08 14 168 025 38"),
                (2, "SIREN", "732 829 320"),
                (2, "SIRET", "732 829 320 00074"),
            ],
            Panneau(fenetre).Select(l => (l.Page, l.Type, l.Texte)));
        Assert.StartsWith("7 résultat(s) ajouté(s)", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task All_results_are_refused_or_restored_at_once_without_touching_drawn_zones()
    {
        var fenetre = await Ouvrir(Pages(["Paul et Paul"]));
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 200, 200, 250, 250);
        await Chercher(fenetre, "Paul");

        Cliquer(fenetre, fenetre.BoutonToutRefuser);
        Assert.Equal([true, false, false], fenetre.Propositions.Select(p => p.Accepte));

        Cliquer(fenetre, fenetre.BoutonToutAccepter);
        Assert.All(fenetre.Propositions, p => Assert.True(p.Accepte));

        fenetre.Annuler();
        Assert.Equal([true, false, false], fenetre.Propositions.Select(p => p.Accepte));
    }

    /// <summary>Trié par page et filtré, le panneau n'a plus l'ordre des propositions : la case et la corbeille doivent viser juste.</summary>
    [AvaloniaFact]
    public async Task Sorted_and_filtered_list_still_acts_on_the_right_zone()
    {
        var fenetre = await Ouvrir(Pages(["Paul", "Marie"], ["Paul"]));
        await Chercher(fenetre, "Paul");
        await Chercher(fenetre, "Marie"); // ajoutée en dernier, mais listée avant la page 2
        Assert.Equal(["Paul", "Marie", "Paul"], Panneau(fenetre).Select(l => l.Texte));
        Assert.Equal(["Page 1", null, "Page 2"], Panneau(fenetre).Select(l => l.Entete));

        Cliquer(fenetre, Case(fenetre, 1));
        Assert.Equal([true, true, false], fenetre.Propositions.Select(p => p.Accepte));

        Cliquer(fenetre, fenetre.FiltreRefusees);
        Assert.Equal("Marie", Assert.Single(Panneau(fenetre)).Texte);
        Assert.Equal(2, fenetre.Choisie);
        Cliquer(fenetre, fenetre.Liste.ContainerFromIndex(0)!.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("supprimer")));
        Assert.Equal(["Paul", "Paul"], fenetre.Propositions.Select(p => p.Texte));

        // Une zone cliquée dans la page se montre même si le filtre la cachait.
        var zone = fenetre.Propositions[0].Zones[0].Rectangle;
        fenetre.Choisir(1, new Point(zone.X + 1, zone.Y + 1));
        Assert.Equal(0, fenetre.Choisie);
        Assert.True(fenetre.FiltreToutes.IsChecked);

        fenetre.Annuler();
        Assert.Equal(3, fenetre.Propositions.Count);
        fenetre.KeyPressQwerty(PhysicalKey.Y, RawInputModifiers.Control);
        Assert.Equal(2, fenetre.Propositions.Count);
    }

    [AvaloniaFact]
    public async Task Page_controls_follow_the_scroll_and_scans_are_flagged()
    {
        var fenetre = await Ouvrir(Pages(["un"], ["deux"], []));
        Assert.Equal("Page 1 sur 3", fenetre.LibellePage.Text);

        Cliquer(fenetre, fenetre.BoutonPageSuivante);
        Assert.Equal((2, 1), (fenetre.PageCourante, fenetre.Vignettes.SelectedIndex));
        Assert.False(fenetre.PageScannee.IsVisible);

        Cliquer(fenetre, fenetre.Vignettes.ContainerFromIndex(2)!);
        await fenetre.VuesPages.Last().RenduEnCours;
        Stabiliser();
        Assert.Equal(3, fenetre.PageCourante);
        Assert.True(fenetre.PageScannee.IsVisible);
    }

    [AvaloniaFact]
    public async Task Nothing_to_export_once_every_result_is_refused()
    {
        var fenetre = await Ouvrir(Pages(["Paul"]));
        await Chercher(fenetre, "Paul");

        Cliquer(fenetre, fenetre.BoutonToutRefuser);

        Assert.False(fenetre.BoutonExporter.IsEnabled);
    }

    [AvaloniaFact]
    public async Task Searching_again_does_not_duplicate_and_keeps_the_refusal()
    {
        var fenetre = await Ouvrir(Pages(["Paul Durand"]));
        await Chercher(fenetre, "Paul");
        Cliquer(fenetre, Case(fenetre, 0));

        await Chercher(fenetre, "paul");

        Assert.False(Assert.Single(fenetre.Propositions).Accepte);
        Assert.StartsWith("Aucun nouveau résultat", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task No_result_is_said_and_image_pages_are_named()
    {
        var fenetre = await Ouvrir(Pages(["Bonjour"], []));

        await Chercher(fenetre, "absent");
        Assert.Equal(
            "Aucune occurrence de « absent » trouvée. Les images et les pages scannées ne sont pas analysées."
            + " Page(s) sans texte : 2 — à censurer avec l'outil Rectangle.",
            fenetre.Message.Text);

        await Reperer(fenetre);
        Assert.StartsWith("Aucune donnée sensible repérée. Les images", fenetre.Message.Text);

        await Chercher(fenetre, "  ");
        Assert.StartsWith("La recherche est vide", fenetre.Message.Text);
        Assert.Empty(fenetre.Propositions);
    }

    [AvaloniaFact]
    public async Task Keys_typed_in_the_search_box_do_not_touch_the_zones()
    {
        var fenetre = await Ouvrir(Pages(["Paul"]));
        await Chercher(fenetre, "Paul");
        fenetre.SaisieRecherche.Focus();

        fenetre.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.None);
        fenetre.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        Stabiliser();
        Assert.Single(fenetre.Propositions);

        // Entrée lance la recherche.
        fenetre.SaisieRecherche.Text = "absent";
        fenetre.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        await fenetre.AnalyseEnCours;
        Assert.StartsWith("Aucune occurrence", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task Clicking_a_result_brings_its_page_into_view_even_when_already_chosen()
    {
        var fenetre = await Ouvrir(Pages(["Paul"], ["rien"], ["rien"], ["Paul"]));
        await Chercher(fenetre, "Paul");
        double Defile() => fenetre.Defilement.Offset.Y;

        var ligne = fenetre.Liste.ContainerFromIndex(1)!; // déjà choisie : c'est la dernière ajoutée
        Assert.Equal(1, fenetre.Choisie);
        Assert.Equal(0, Defile());
        Cliquer(fenetre, ligne.GetVisualDescendants().OfType<TextBlock>().First());
        Assert.True(Defile() > 500, $"défilement : {Defile()}");

        Cliquer(fenetre, fenetre.Liste.ContainerFromIndex(0)!.GetVisualDescendants().OfType<TextBlock>().First());
        Assert.True(Defile() < 200, $"défilement : {Defile()}");
    }
}
