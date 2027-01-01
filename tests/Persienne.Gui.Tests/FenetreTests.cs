using System.Reflection;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Avalonia;
using Xunit;
using Path = System.IO.Path;
using Point = Avalonia.Point;

namespace Persienne.Gui.Tests;

public sealed class FenetreTests : BancDeFenetre
{
    [AvaloniaFact]
    public async Task Drawn_rectangle_is_removed_from_the_exported_copy_and_the_source_is_intact()
    {
        var source = Lignes("PAGESECRET", "voisin");
        var avant = File.ReadAllBytes(source);
        var fenetre = await Ouvrir(source);
        fenetre.OutilRectangle.IsChecked = true;

        Glisser(fenetre, 15, 35, 130, 55); // la première ligne, à 50 points du haut
        var copie = Path.Combine(Dossier, fenetre.NomPropose);
        await fenetre.ExporterAsync(copie);

        Assert.StartsWith("Copie censurée enregistrée et vérifiée", fenetre.Message.Text);
        Assert.Equal("source-censure.pdf", Path.GetFileName(copie));
        Assert.DoesNotContain("PAGESECRET", Texte(copie));
        Assert.Contains("voisin", Texte(copie));
        Assert.Equal(avant, File.ReadAllBytes(source));
    }

    [AvaloniaTheory]
    [InlineData(2.0)]
    [InlineData(0.6)]
    public async Task Selected_text_gives_exactly_its_zones_at_another_zoom(double zoom)
    {
        var fenetre = await Ouvrir(Lignes("Bonjour Marie Dupont et", "Paul Durand merci"));
        fenetre.Zoom = zoom;
        fenetre.Defilement.Offset = default; // le zoom garde le centre : on remonte là où sont les lignes
        Stabiliser();
        var page = DocumentPdf.Ouvrir(Path.Combine(Dossier, "source.pdf")).LireTexte(1);
        var debut = page.Texte.IndexOf("Marie", StringComparison.Ordinal);
        var fin = page.Texte.IndexOf("Durand", StringComparison.Ordinal) + "Durand".Length;
        var premier = page.Rectangles[debut]!.Value;
        var dernier = page.Rectangles[fin - 1]!.Value;

        // Du bord gauche du premier caractère au bord droit du dernier.
        Glisser(fenetre, premier.X + 0.5, premier.Y + 5, dernier.Droite - 0.5, dernier.Y + 5);

        var proposition = Assert.Single(fenetre.Propositions);
        Assert.Equal("Marie Dupont et\nPaul Durand", proposition.Texte);
        Assert.Equal(page.ZonesDe(debut, fin - debut), proposition.Zones);
        Assert.Equal(2, proposition.Zones.Count);
    }

    [AvaloniaFact]
    public async Task Selection_backwards_gives_the_same_text_and_exports_without_it()
    {
        var fenetre = await Ouvrir(Lignes("Bonjour Marie Dupont"));
        var page = DocumentPdf.Ouvrir(Path.Combine(Dossier, "source.pdf")).LireTexte(1);
        var premier = page.Rectangles[8]!.Value;
        var dernier = page.Rectangles[12]!.Value;

        Glisser(fenetre, dernier.Droite - 0.5, dernier.Y + 5, premier.X + 0.5, premier.Y + 5);

        Assert.Equal("Marie", Assert.Single(fenetre.Propositions).Texte);
        var copie = Path.Combine(Dossier, "copie.pdf");
        await fenetre.ExporterAsync(copie);
        var reste = Texte(copie);
        Assert.DoesNotContain("Marie", reste);
        Assert.Contains("Bonjour", reste);
        Assert.Contains("Dupont", reste);
    }

    [AvaloniaFact]
    public async Task Selection_down_one_column_does_not_take_the_other()
    {
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(400, 400)));
            for (var i = 0; i < 4; i++)
            {
                Ecrire(canvas, 20, 350 - (15 * i), $"gauche {i} texte");
                Ecrire(canvas, 220, 350 - (15 * i), $"droite {i} texte");
            }
        });
        var fenetre = await Ouvrir(source);

        Glisser(fenetre, 21, 46, 95, 61);

        var texte = Assert.Single(fenetre.Propositions).Texte;
        Assert.StartsWith("gauche 0", texte);
        Assert.DoesNotContain("droite", texte);

        // Le long d'une ligne, comme dans un tableau, on traverse au contraire les deux colonnes.
        Glisser(fenetre, 21, 46, 299, 46);
        Assert.Equal("gauche 0 texte droite 0 texte", fenetre.Propositions[^1].Texte);
    }

    [AvaloniaFact]
    public async Task Selection_follows_a_rotated_page()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400)).SetRotation(180);
            Ecrire(new PdfCanvas(page), 20, 350, "ALPHA BETA");
        });
        var fenetre = await Ouvrir(source);
        var texte = DocumentPdf.Ouvrir(source).LireTexte(1);
        var premier = texte.Rectangles[0]!.Value;
        var dernier = texte.Rectangles[4]!.Value;

        // À l'envers, le texte se lit de droite à gauche.
        Glisser(fenetre, premier.Droite - 0.5, premier.Y + 5, dernier.X + 0.5, dernier.Y + 5);

        Assert.Equal("ALPHA", Assert.Single(fenetre.Propositions).Texte);
    }

    [AvaloniaFact]
    public async Task Image_page_takes_rectangles_only()
    {
        var fenetre = await Ouvrir(Scan());

        Glisser(fenetre, 50, 50, 150, 100);
        Assert.Empty(fenetre.Propositions);
        Assert.Contains("outil Rectangle", fenetre.Message.Text);

        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 150, 100, 50, 50);
        var zone = Assert.Single(Assert.Single(fenetre.Propositions).Zones);
        Assert.Equal(50, zone.Rectangle.X, 0.5);
        Assert.Equal(100, zone.Rectangle.Largeur, 0.5);

        var copie = Path.Combine(Dossier, "copie.pdf");
        await fenetre.ExporterAsync(copie);
        Assert.True(File.Exists(copie), fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task Zones_can_be_picked_deleted_and_undone()
    {
        var fenetre = await Ouvrir(Scan());
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 10, 10, 60, 40);
        Glisser(fenetre, 100, 100, 160, 140);
        Assert.Equal(2, fenetre.Propositions.Count);
        Assert.Equal(1, fenetre.Choisie);

        Glisser(fenetre, 30, 20, 30, 20); // un clic sur la première la choisit, sans en tracer une autre
        Assert.Equal(0, fenetre.Choisie);
        fenetre.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.None);
        Assert.Equal(100, Assert.Single(fenetre.Propositions).Zones[0].Rectangle.X, 0.5);

        fenetre.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        Assert.Equal(2, fenetre.Propositions.Count);
        fenetre.Annuler();
        fenetre.Annuler();
        Assert.Empty(fenetre.Propositions);
        Assert.False(fenetre.BoutonExporter.IsEnabled);
    }

    [AvaloniaFact]
    public async Task Opening_another_document_asks_before_losing_zones()
    {
        var fenetre = await Ouvrir(Scan());
        var autre = Lignes("autre");
        var demandes = 0;
        var accepter = false;
        fenetre.ConfirmerPerte = () =>
        {
            demandes++;
            return Task.FromResult(accepter);
        };
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 10, 10, 60, 40);

        await fenetre.OuvrirAsync(autre);
        Assert.Equal((1, "Persienne — scan.pdf"), (demandes, fenetre.Title));
        Assert.Single(fenetre.Propositions);

        accepter = true;
        await fenetre.OuvrirAsync(autre);
        Assert.Equal((2, "Persienne — source.pdf"), (demandes, fenetre.Title));
        Assert.Empty(fenetre.Propositions);
    }

    [AvaloniaFact]
    public async Task Exported_zones_are_not_asked_about()
    {
        var fenetre = await Ouvrir(Scan());
        fenetre.ConfirmerPerte = () => throw new InvalidOperationException("aucune question attendue");
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 10, 10, 60, 40);
        await fenetre.ExporterAsync(Path.Combine(Dossier, "copie.pdf"));

        await fenetre.OuvrirAsync(Lignes("autre"));

        Assert.Equal("Persienne — source.pdf", fenetre.Title);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task File_given_at_launch_is_displayed_and_left_intact(bool relatif)
    {
        var source = Creer(document => document.AddNewPage(new PageSize(300, 400)), "relevé de l'été.pdf");
        var avant = File.ReadAllBytes(source);
        var argument = relatif ? Path.GetRelativePath(Environment.CurrentDirectory, source) : source;

        var fenetre = await Lancer([argument, "ignoré.pdf"]);

        Assert.Equal("Persienne — relevé de l'été.pdf", fenetre.Title);
        Assert.Equal("relevé de l'été.pdf", fenetre.NomDocument.Text);
        Assert.Single(fenetre.VuesPages);
        Assert.Equal(avant, File.ReadAllBytes(source));
    }

    [AvaloniaTheory]
    [InlineData("absent.pdf", null, "Impossible de lire")]
    [InlineData("abîmé.pdf", "ceci n'est pas un PDF", "illisible")]
    public async Task Bad_file_given_at_launch_shows_the_error_in_an_open_window(string nom, string? contenu, string message)
    {
        var chemin = Path.Combine(Dossier, nom);
        if (contenu is not null)
        {
            File.WriteAllText(chemin, contenu);
        }

        var fenetre = await Lancer([chemin]);

        Assert.True(fenetre.IsVisible);
        Assert.Contains(message, fenetre.Message.Text);
        Assert.Empty(fenetre.VuesPages);
        Assert.True(fenetre.BoutonOuvrirAccueil.IsEffectivelyVisible);
        Assert.True(fenetre.BoutonOuvrirAccueil.IsEffectivelyEnabled);
    }

    [AvaloniaTheory]
    [InlineData(null)]
    [InlineData]
    [InlineData("")]
    public async Task Launch_without_a_file_shows_the_home_screen(params string[]? arguments)
    {
        var temoin = new FenetrePrincipale();
        temoin.Show();

        var fenetre = await Lancer(arguments);

        Assert.Equal(temoin.Title, fenetre.Title);
        Assert.Equal(temoin.Message.Text, fenetre.Message.Text);
        Assert.Empty(fenetre.VuesPages);
        Assert.True(fenetre.BoutonOuvrirAccueil.IsEffectivelyVisible);
    }

    private static async Task<FenetrePrincipale> Lancer(string[]? arguments)
    {
        var fenetre = new FenetrePrincipale(arguments);
        fenetre.Show();
        await fenetre.OuvertureAuLancement;
        Stabiliser();
        return fenetre;
    }

    // Windows affiche ce titre dans « Ouvrir avec » ; sans lui, ce serait « Persienne.Gui ».
    [Fact]
    public void The_application_is_named_Persienne_for_the_system()
    {
        var assemblage = typeof(FenetrePrincipale).Assembly;

        Assert.Equal("Persienne", assemblage.GetCustomAttribute<AssemblyTitleAttribute>()!.Title);
        Assert.Equal("Persienne", assemblage.GetCustomAttribute<AssemblyProductAttribute>()!.Product);
    }

    [AvaloniaFact]
    public async Task Errors_from_the_engine_are_shown_and_keep_the_document()
    {
        var protege = Path.Combine(Dossier, "protege.pdf");
        var options = new WriterProperties().SetStandardEncryption(
            "secret"u8.ToArray(), "maitre"u8.ToArray(), 0, EncryptionConstants.ENCRYPTION_AES_128);
        using (var document = new PdfDocument(new PdfWriter(protege, options)))
        {
            document.AddNewPage();
        }

        var abime = Path.Combine(Dossier, "abime.pdf");
        File.WriteAllText(abime, "ceci n'est pas un PDF");
        var source = Lignes("texte");
        var fenetre = await Ouvrir(source);

        await fenetre.OuvrirAsync(protege);
        Assert.Contains("protégé par un mot de passe", fenetre.Message.Text);
        await fenetre.OuvrirAsync(abime);
        Assert.Contains("illisible", fenetre.Message.Text);
        Assert.Equal("Persienne — source.pdf", fenetre.Title);

        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 10, 10, 60, 60);
        var avant = File.ReadAllBytes(source);
        await fenetre.ExporterAsync(source);
        Assert.Contains("fichier d'origine", fenetre.Message.Text);
        Assert.Equal(avant, File.ReadAllBytes(source));
    }

    [AvaloniaFact]
    public async Task Closing_asks_before_losing_zones()
    {
        var fenetre = await Ouvrir(Scan());
        fenetre.OutilRectangle.IsChecked = true;
        Glisser(fenetre, 10, 10, 60, 40);

        // La vraie boîte de dialogue : Échap garde le document.
        var reponse = fenetre.ConfirmerPerte();
        Stabiliser();
        Assert.Single(fenetre.OwnedWindows).KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Stabiliser();
        Assert.False(await reponse);

        var accepter = false;
        fenetre.ConfirmerPerte = () => Task.FromResult(accepter);
        fenetre.Close();
        Stabiliser();
        Assert.True(fenetre.IsVisible);

        accepter = true;
        fenetre.Close();
        Stabiliser();
        Assert.False(fenetre.IsVisible);
    }

    [AvaloniaFact]
    public async Task Home_screen_offers_drag_and_drop_only_where_it_works()
    {
        var fenetre = await Ouvrir(Scan());

        // Avalonia 11.3 ne reçoit pas les fichiers déposés sous X11.
        var attendu = OperatingSystem.IsLinux() ? "Ouvrez un PDF" : "Glissez un PDF ici";
        Assert.Equal(attendu, fenetre.FindControl<TextBlock>("TitreAccueil")!.Text);
    }

    [AvaloniaFact]
    public async Task Dropped_file_is_opened()
    {
        var fenetre = await Ouvrir(Scan());
        var fichier = await fenetre.StorageProvider.TryGetFileFromPathAsync(Lignes("depose"));
        Assert.NotNull(fichier);
        var donnees = new DataTransfer();
        donnees.Add(DataTransferItem.CreateFile(fichier));
        var milieu = new Point(300, 300);

        fenetre.DragDrop(milieu, RawDragEventType.DragEnter, donnees, DragDropEffects.Copy);
        fenetre.DragDrop(milieu, RawDragEventType.Drop, donnees, DragDropEffects.Copy);
        for (var essai = 0; essai < 100 && fenetre.Title != "Persienne — source.pdf"; essai++)
        {
            await Task.Delay(50);
            Stabiliser();
        }

        Assert.Equal("Persienne — source.pdf", fenetre.Title);
    }

    [AvaloniaFact]
    public async Task Fit_to_width_and_new_size_redraw_the_page()
    {
        var fenetre = await Ouvrir(Lignes("texte"));
        var vue = fenetre.VuesPages.Single();
        await vue.RenduEnCours;

        fenetre.BoutonAjuster.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Stabiliser();
        await vue.RenduEnCours;

        Assert.Equal(fenetre.Defilement.Viewport.Width - 40, vue.Bounds.Width, 1.0);
        Assert.True(vue.ImagePrete, fenetre.Message.Text);
    }

    /// <summary>Le rendu PDFium et les zones doivent parler du même repère, y compris page tournée et recadrée.</summary>
    [AvaloniaTheory]
    [InlineData(0)]
    [InlineData(90)]
    public async Task Rendered_page_shows_the_text_where_the_zones_are(int rotation)
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400)).SetRotation(rotation);
            page.SetCropBox(new Rectangle(10, 20, 250, 350));
            Ecrire(new PdfCanvas(page), 60, 300, "MMMMMMMM");
        });
        var fenetre = await Ouvrir(source);
        var vue = fenetre.VuesPages.Single();
        await vue.RenduEnCours;
        Stabiliser();
        Assert.True(vue.ImagePrete, fenetre.Message.Text);

        var zone = DocumentPdf.Ouvrir(source).LireTexte(1).ZonesDe(0, 8).Single().Rectangle;
        var coin = vue.TranslatePoint(default, fenetre)!.Value;
        using var capture = fenetre.CaptureRenderedFrame()!;
        using var memoire = new MemoryStream();
        capture.Save(memoire);
        using var image = SkiaSharp.SKBitmap.Decode(memoire.ToArray());

        int Sombres(RectanglePdf r)
        {
            var total = 0;
            for (var x = (int)(coin.X + (r.X * fenetre.Echelle)); x < (int)(coin.X + (r.Droite * fenetre.Echelle)); x++)
            {
                for (var y = (int)(coin.Y + (r.Y * fenetre.Echelle)); y < (int)(coin.Y + (r.Bas * fenetre.Echelle)); y++)
                {
                    total += image.GetPixel(x, y).Red < 100 ? 1 : 0;
                }
            }

            return total;
        }

        Assert.True(Sombres(zone) > 50, "le texte n'est pas dessiné dans sa zone");
        Assert.Equal(0, Sombres(zone with { X = zone.X + (zone.Largeur * 1.2), Y = zone.Y + (zone.Hauteur * 1.2), Largeur = 10, Hauteur = 10 }));
    }
}
