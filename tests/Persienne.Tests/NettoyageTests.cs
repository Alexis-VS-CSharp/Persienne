using System.Text;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using iText.IO.Image;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Action;
using iText.Kernel.Pdf.Annot;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Filespec;
using iText.Kernel.Pdf.Layer;
using iText.Kernel.Pdf.Navigation;
using iText.Kernel.Pdf.Tagutils;
using Xunit;
using Path = System.IO.Path;

namespace Persienne.Tests;

/// <summary>Les informations cachées de la copie.</summary>
public sealed partial class CensureTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Removes_metadata_comments_attachments_and_hidden_traces(bool pdf2)
    {
        const string secret = "ZEBULON";
        var source = Path.Combine(_dossier, "source.pdf");
        var options = new WriterProperties().AddXmpMetadata().SetPdfVersion(pdf2 ? PdfVersion.PDF_2_0 : PdfVersion.PDF_1_7);
        using (var document = new PdfDocument(new PdfWriter(source, options)))
        {
            document.SetTagged();
            document.GetDocumentInfo().SetAuthor(secret).SetTitle(secret).SetSubject(secret).SetKeywords(secret)
                .SetCreator(secret).SetProducer(secret).SetMoreInfo("Dossier", secret);
            var page = document.AddNewPage(new PageSize(300, 400));
            var canvas = new PdfCanvas(page);
            Texte(canvas, 20, 350, "CACHE");
            Texte(canvas, 20, 300, "voisin");
            canvas.AddImageWithTransformationMatrix(Unie(4, 4, 1), 20, 0, 0, 20, 250, 20, true);
            canvas.AddImageFittedIntoRectangle(ImageDataFactory.Create(JpegBavard(secret)), new Rectangle(200, 200, 40, 40), false);

            canvas.BeginMarkedContent(PdfName.Span, Dictionnaire("ActualText", secret));
            Texte(canvas, 20, 150, "remplace");
            canvas.EndMarkedContent();

            var pointeur = new TagTreePointer(document).SetPageForTagging(page).AddTag("Figure");
            pointeur.GetProperties().SetAlternateDescription(secret).SetActualText(secret).SetExpansion(secret);
            canvas.OpenTag(pointeur.GetTagReference());
            Texte(canvas, 20, 120, "balise");
            canvas.CloseTag();

            // Un formulaire, avec son propre texte de remplacement et une liste de propriétés nommée.
            var forme = new iText.Kernel.Pdf.Xobject.PdfFormXObject(new Rectangle(0, 0, 100, 20));
            var dedans = new PdfCanvas(forme, document);
            dedans.BeginMarkedContent(PdfName.Span, Dictionnaire("ActualText", secret));
            Texte(dedans, 0, 5, "formulaire");
            dedans.EndMarkedContent();
            var proprietes = Dictionnaire("Alt", secret);
            proprietes.MakeIndirect(document);
            dedans.BeginMarkedContent(PdfName.Span, proprietes);
            dedans.EndMarkedContent();
            canvas.AddXObjectAt(forme, 20, 70);

            // Sous la zone, dans un document balisé : l'arbre de structure le désigne encore.
            page.AddAnnotation(new PdfLinkAnnotation(new Rectangle(20, 348, 50, 12))
                .SetAction(PdfAction.CreateURI("https://exemple.fr/" + secret)));

            var metadonnees = new PdfStream(Encoding.UTF8.GetBytes($"<x>{secret}</x>"));
            metadonnees.Put(PdfName.Type, PdfName.Metadata);
            metadonnees.MakeIndirect(document);
            page.GetPdfObject().Put(PdfName.Metadata, metadonnees);
            var image = page.GetResources().GetResource(PdfName.XObject).Values().OfType<PdfStream>()
                .Single(f => PdfName.Image.Equals(f.GetAsName(PdfName.Subtype)));
            image.Put(PdfName.Metadata, metadonnees);
            page.GetPdfObject().Put(new PdfName("PieceInfo"), Dictionnaire("Prive", secret));
            page.GetPdfObject().Put(new PdfName("Thumb"), new PdfStream(Encoding.ASCII.GetBytes(secret)).MakeIndirect(document));

            var note = new PdfTextAnnotation(new Rectangle(150, 350, 20, 20));
            note.SetContents(secret).SetTitle(new PdfString(secret));
            var fenetre = new PdfPopupAnnotation(new Rectangle(170, 350, 80, 40));
            note.SetPopup(fenetre);
            page.AddAnnotation(note);
            page.AddAnnotation(fenetre);
            var reponse = new PdfTextAnnotation(new Rectangle(150, 320, 20, 20));
            reponse.SetContents(secret);
            reponse.GetPdfObject().Put(PdfName.IRT, note.GetPdfObject());
            page.AddAnnotation(reponse);
            // Sans apparence : reste une annotation, mais son commentaire et son auteur partent.
            var surlignage = PdfTextMarkupAnnotation.CreateHighLight(new Rectangle(20, 298, 40, 14), [20, 312, 60, 312, 20, 298, 60, 298]);
            surlignage.SetContents(secret).SetTitle(new PdfString(secret));
            page.AddAnnotation(surlignage);
            var cachee = new PdfSquareAnnotation(new Rectangle(100, 40, 20, 20));
            cachee.SetContents(secret).SetFlags(PdfAnnotation.HIDDEN);
            page.AddAnnotation(cachee);
            var lien = new PdfLinkAnnotation(new Rectangle(20, 40, 50, 10));
            lien.SetContents(secret);
            page.AddAnnotation(lien);

            var piece = PdfFileSpec.CreateEmbeddedFileSpec(document, Encoding.ASCII.GetBytes(secret), secret, secret + ".txt", null, null);
            document.AddFileAttachment(secret, piece);
            var jointe = PdfFileSpec.CreateEmbeddedFileSpec(document, Encoding.ASCII.GetBytes(secret), secret, secret + ".csv", null, null);
            page.AddAnnotation(new PdfFileAttachmentAnnotation(new Rectangle(250, 40, 20, 20), jointe));
        }

        Assert.Contains(secret, ContenuDecompresse(source));
        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(15, 38, 80, 16))], copie);

        var tout = ContenuDecompresse(copie);
        Assert.DoesNotContain(secret, tout);
        Assert.DoesNotContain(Convert.ToHexString(Encoding.ASCII.GetBytes(secret)), tout, StringComparison.OrdinalIgnoreCase);
        var apres = DocumentPdf.Ouvrir(copie).LireTexte(1).Texte;
        Assert.All(["voisin", "remplace", "balise", "formulaire"], m => Assert.Contains(m, apres));
        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal([PdfName.Highlight, PdfName.Link], relu.GetPage(1).GetAnnotations().Select(a => a.GetSubtype()));
        var infos = relu.GetDocumentInfo();
        Assert.Null(infos.GetAuthor());
        Assert.Null(infos.GetMoreInfo("CreationDate"));
        Assert.Contains("iText", infos.GetProducer()); // exigée par la licence
    }

    [Fact]
    public void Keeps_links_bookmarks_scripts_layers_and_visible_annotations()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400));
            var canvas = new PdfCanvas(page);
            Texte(canvas, 20, 350, "Marc");
            var calque = new PdfLayer("Plan Marcel", document);
            canvas.BeginLayer(calque);
            Texte(canvas, 20, 300, "voisin");
            canvas.EndLayer();

            page.AddAnnotation(new PdfFreeTextAnnotation(new Rectangle(20, 200, 150, 20), new PdfString("ZONELIBRE")));
            var apparence = new iText.Kernel.Pdf.Xobject.PdfFormXObject(new Rectangle(0, 0, 80, 20));
            Texte(new PdfCanvas(apparence, document), 2, 5, "TAMPON");
            var tampon = new PdfStampAnnotation(new Rectangle(20, 160, 80, 20));
            tampon.SetNormalAppearance(apparence.GetPdfObject());
            page.AddAnnotation(tampon);

            page.AddAnnotation(Lien(20, PdfAction.CreateURI("https://marche.fr/marcel")));
            page.AddAnnotation(Lien(40, PdfAction.CreateGoTo("chapitre")));
            document.AddNamedDestination("chapitre", PdfExplicitDestination.CreateFit(page).GetPdfObject());
            var signets = document.GetOutlines(false);
            signets.AddOutline("Marché de Marcel").AddDestination(PdfExplicitDestination.CreateFit(page));
            signets.AddOutline("Site").AddAction(PdfAction.CreateURI("https://exemple.fr"));
            document.GetCatalog().GetNameTree(PdfName.JavaScript)
                .AddEntry("marcel", PdfAction.CreateJavaScript("app.alert('Marcel')").GetPdfObject());
            document.GetCatalog().SetOpenAction(PdfAction.CreateJavaScript("app.beep(0)"));
            page.SetAdditionalAction(PdfName.O, PdfAction.CreateJavaScript("app.beep(1)"));
        });
        var document = DocumentPdf.Ouvrir(source);
        var copie = Cible();

        document.Censurer(Zones(document, "Marc"), copie);

        var apres = DocumentPdf.Ouvrir(copie).LireTexte(1).Texte;
        Assert.All(["voisin", "ZONELIBRE", "TAMPON"], m => Assert.Contains(m, apres));
        var tout = ContenuDecompresse(copie);
        Assert.All(
            ["https://marche.fr/marcel", "https://exemple.fr", "Marché de Marcel", "Plan Marcel", "app.alert('Marcel')", "app.beep(0)", "app.beep(1)", "chapitre"],
            m => Assert.Contains(m, tout));
        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal(2, relu.GetPage(1).GetAnnotations().Count);
        Assert.Equal(["Marché de Marcel", "Site"], relu.GetOutlines(false).GetAllChildren().Select(s => s.GetTitle()));
    }

    [Fact]
    public void Masks_the_censored_words_in_bookmarks_and_removes_links_and_scripts_quoting_them()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400));
            Texte(new PdfCanvas(page), 20, 350, "Hélène Lefèvre");
            Texte(new PdfCanvas(page), 20, 300, "voisin");

            page.AddAnnotation(Lien(20, PdfAction.CreateURI("https://exemple.fr/profil/h%C3%A9l%C3%A8ne")));
            page.AddAnnotation(Lien(40, PdfAction.CreateURI("mailto:helene.lefevre@exemple.fr")));
            page.AddAnnotation(Lien(60, PdfAction.CreateURI("https://exemple.fr/?q=LEF%C8VRE")));
            page.AddAnnotation(Lien(80, PdfAction.CreateJavaScript("app.alert('Lefèvre')")));
            page.AddAnnotation(Lien(100, PdfAction.CreateGoTo("fiche-lefevre")));
            page.AddAnnotation(Lien(120, PdfAction.CreateURI("https://exemple.fr/sain")));
            document.AddNamedDestination("fiche-lefevre", PdfExplicitDestination.CreateFit(page).GetPdfObject());

            var signets = document.GetOutlines(false);
            var dossier = signets.AddOutline("Dossier HELENE LEFEVRE (2024)");
            dossier.AddDestination(PdfExplicitDestination.CreateFit(page));
            dossier.AddOutline("Courrier à Lefèvre").AddAction(PdfAction.CreateURI("tel:lefevre"));
            document.GetCatalog().GetNameTree(PdfName.JavaScript)
                .AddEntry("a", PdfAction.CreateJavaScript("var nom = 'Lefevre';").GetPdfObject());
            document.GetCatalog().GetNameTree(PdfName.JavaScript)
                .AddEntry("b", PdfAction.CreateJavaScript("app.beep(0)").GetPdfObject());
            new PdfCanvas(page).BeginLayer(new PdfLayer("Notes Hélène", document)).EndLayer();
        });
        var document = DocumentPdf.Ouvrir(source);
        var copie = Cible();

        document.Censurer(Zones(document, "Hélène Lefèvre"), copie);

        var tout = ContenuDecompresse(copie);
        Assert.All(["Hélène", "Lefèvre", "HELENE", "LEFEVRE", "helene", "lefevre", "h%C3", "LEF%C8"], m => Assert.DoesNotContain(m, tout));
        Assert.Contains("app.beep(0)", tout);
        using var relu = new PdfDocument(new PdfReader(copie));
        var signet = Assert.Single(relu.GetOutlines(false).GetAllChildren());
        Assert.Equal("Dossier ■■■■■■ ■■■■■■■ (2024)", signet.GetTitle());
        Assert.Equal("Courrier à ■■■■■■■", Assert.Single(signet.GetAllChildren()).GetTitle());
        // Restent le lien sain et celui dont seul le nom de destination citait le mot.
        var liens = relu.GetPage(1).GetAnnotations().Cast<PdfLinkAnnotation>().Select(l => l.GetAction()).ToList();
        Assert.Equal(2, liens.Count);
        Assert.NotNull(liens[0].GetAsArray(PdfName.D));
        Assert.Equal("https://exemple.fr/sain", liens[1].GetAsString(PdfName.URI).ToUnicodeString());
    }

    /// <summary>Parmi d'autres zones, y compris une autre sur la même ligne, la valeur coupée doit être reconstituée.</summary>
    [Theory]
    [InlineData("06 12\n34 56 78", "0612345678")]
    [InlineData("FR76 3000\n6000 0112\n3456 7890", "FR7630006000011234567890")]
    public void Masks_a_value_cut_across_lines_written_in_one_piece(string coupee, string entiere)
    {
        var lignes = coupee.Split('\n');
        lignes[0] = "Dupont " + lignes[0];
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400));
            var canvas = new PdfCanvas(page);
            Texte(canvas, 20, 370, "Martin");
            Texte(canvas, 20, 350, "voisin");
            for (var i = 0; i < lignes.Length; i++)
            {
                Texte(canvas, 20, 300 - (20 * i), lignes[i]);
            }

            Texte(canvas, 20, 100, "Durand");
            document.GetOutlines(false).AddOutline($"Fiche {entiere} voisin")
                .AddDestination(PdfExplicitDestination.CreateFit(page));
        });
        var document = DocumentPdf.Ouvrir(source);
        var copie = Cible();

        document.Censurer(
            [.. Zones(document, "Martin"), .. Zones(document, "Dupont"), .. Zones(document, coupee), .. Zones(document, "Durand")],
            copie);

        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal(
            $"Fiche {new string('■', entiere.Length)} voisin",
            Assert.Single(relu.GetOutlines(false).GetAllChildren()).GetTitle());
    }

    /// <summary>En colonnes, les deux morceaux ne se suivent que dans la lecture colonne par colonne.</summary>
    [Fact]
    public void Masks_a_value_cut_inside_a_column()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(600, 400));
            var canvas = new PdfCanvas(page);
            Texte(canvas, 20, 370, "Martin");
            Texte(canvas, 20, 300, "Tel : 06 12");
            Texte(canvas, 300, 300, "la ville est loin");
            Texte(canvas, 20, 285, "34 56 78 le soir");
            Texte(canvas, 300, 285, "et il pleut souvent");
            document.GetOutlines(false).AddOutline("0612345678")
                .AddDestination(PdfExplicitDestination.CreateFit(page));
        });
        var document = DocumentPdf.Ouvrir(source);
        var copie = Cible();

        document.Censurer(
            [.. Zones(document, "Martin"), .. document.Detecter(new ReperageDonnees()).SelectMany(p => p.Zones)], copie);

        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal("■■■■■■■■■■", Assert.Single(relu.GetOutlines(false).GetAllChildren()).GetTitle());
    }

    /// <summary>Une zone tracée à la main peut manquer le début d'un mot : le mot entier compte.</summary>
    [Fact]
    public void Masks_a_word_the_zone_only_partly_covers()
    {
        var source = Creer(document =>
        {
            Texte(new PdfCanvas(document.AddNewPage(new PageSize(200, 200))), 20, 100, "Dupont");
            document.GetOutlines(false).AddOutline("Dupont")
                .AddDestination(PdfExplicitDestination.CreateFit(document.GetPage(1)));
        });
        var document = DocumentPdf.Ouvrir(source);
        var mot = Assert.Single(Zones(document, "Dupont")).Rectangle;
        var copie = Cible();

        document.Censurer([new Zone(1, mot with { X = mot.X + (mot.Largeur / 2), Largeur = mot.Largeur / 2 })], copie);

        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal("■■■■■■", Assert.Single(relu.GetOutlines(false).GetAllChildren()).GetTitle());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Drops_the_content_of_previous_revisions(bool objetsCompresses)
    {
        var premiere = Path.Combine(_dossier, "v1.pdf");
        var options = new WriterProperties().SetCompressionLevel(0).SetFullCompressionMode(objetsCompresses);
        using (var document = new PdfDocument(new PdfWriter(premiere, options)))
        {
            var page = document.AddNewPage(new PageSize(200, 200));
            Texte(new PdfCanvas(page), 20, 100, "ANCIENTEXTE");
            document.GetDocumentInfo().SetAuthor("ANCIENAUTEUR");
        }

        var source = Path.Combine(_dossier, "source.pdf");
        using (var document = new PdfDocument(
            new PdfReader(premiere), new PdfWriter(source, new WriterProperties().SetCompressionLevel(0)),
            new StampingProperties().UseAppendMode()))
        {
            var page = document.GetPage(1);
            var contenu = new PdfStream().MakeIndirect(document);
            page.GetPdfObject().Put(PdfName.Contents, contenu);
            page.SetModified();
            Texte(new PdfCanvas((PdfStream)contenu, page.GetResources(), document), 20, 100, "nouveau");
            document.GetDocumentInfo().SetAuthor("autre");
        }

        var octets = Encoding.Latin1.GetString(File.ReadAllBytes(source));
        Assert.True(octets.Split("%%EOF").Length > 2);
        if (!objetsCompresses)
        {
            Assert.Contains("ANCIENTEXTE", octets);
        }

        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([], copie);

        var tout = ContenuDecompresse(copie);
        Assert.Contains("nouveau", tout);
        Assert.DoesNotContain("ANCIEN", tout);
        Assert.Equal(2, Encoding.Latin1.GetString(File.ReadAllBytes(copie)).Split("%%EOF").Length);
    }

    private static IReadOnlyList<Zone> Zones(DocumentPdf document, string passage)
    {
        var page = document.LireTexte(1);
        return page.ZonesDe(page.Texte.IndexOf(passage, StringComparison.Ordinal), passage.Length);
    }

    private static PdfLinkAnnotation Lien(float y, PdfAction action) =>
        new PdfLinkAnnotation(new Rectangle(200, y, 50, 10)).SetAction(action);

    private static PdfDictionary Dictionnaire(string cle, string valeur)
    {
        var dictionnaire = new PdfDictionary();
        dictionnaire.Put(new PdfName(cle), new PdfString(valeur));
        return dictionnaire;
    }

    /// <summary>Un JPEG avec un bloc EXIF et un commentaire.</summary>
    private static byte[] JpegBavard(string texte)
    {
        var jpeg = Jpeg(20, 20, 90);
        byte[] Segment(byte genre) =>
            [0xFF, genre, 0, (byte)(texte.Length + 2), .. Encoding.ASCII.GetBytes(texte)];
        return [.. jpeg[..2], .. Segment(0xE1), .. Segment(0xFE), .. jpeg[2..]];
    }
}
