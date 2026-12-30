using System.Text;
using BitMiracle.LibJpeg.Classic;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using iText.Forms;
using iText.Forms.Fields;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Annot;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Kernel.Pdf.Xobject;
using Xunit;
using Path = System.IO.Path;

namespace Persienne.Tests;

public sealed partial class CensureTests : IDisposable
{
    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [Fact]
    public void Removes_text_from_page_form_xobject_field_and_annotation()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(300, 400));
            var canvas = new PdfCanvas(page);
            Texte(canvas, 20, 350, "PAGESECRET");
            Texte(canvas, 200, 350, "voisin");

            var forme = new PdfFormXObject(new Rectangle(0, 0, 100, 20));
            Texte(new PdfCanvas(forme, document), 0, 5, "FORMSECRET");
            canvas.AddXObjectAt(forme, 20, 295);

            var champ = new TextFormFieldBuilder(document, "nom")
                .SetWidgetRectangle(new Rectangle(20, 250, 120, 20)).CreateText();
            champ.SetValue("CHAMPSECRET");
            PdfAcroForm.GetAcroForm(document, true).AddField(champ, page);

            // Apparence décalée et à une autre échelle que son cadre : elle doit y être ramenée.
            var apparence = new PdfFormXObject(new Rectangle(500, 500, 60, 10));
            Texte(new PdfCanvas(apparence, document), 500, 502, "NOTESECRET", 8);
            var note = new PdfFreeTextAnnotation(new Rectangle(20, 200, 120, 20), new PdfString("NOTESECRET"));
            note.SetNormalAppearance(apparence.GetPdfObject());
            page.AddAnnotation(note);
            page.AddAnnotation(new PdfFreeTextAnnotation(new Rectangle(20, 150, 150, 20), new PdfString("NUSECRET")));
        });
        var document = DocumentPdf.Ouvrir(source);
        var avant = document.LireTexte(1);
        string[] secrets = ["PAGESECRET", "FORMSECRET", "CHAMPSECRET", "NOTESECRET", "NUSECRET"];
        var zones = secrets.SelectMany(s =>
        {
            var debut = avant.Texte.IndexOf(s, StringComparison.Ordinal);
            Assert.True(debut >= 0, $"{s} absent du texte avant censure : {avant.Texte}");
            return avant.ZonesDe(debut, s.Length);
        }).ToList();
        // L'annotation est bien tombée dans son cadre (x 20 à 140, à 180–200 points du haut).
        var cadre = zones[3].Rectangle;
        Assert.InRange(cadre.X, 19, 22);
        Assert.InRange(cadre.Y, 178, 200);

        var copie = Cible();
        document.Censurer(zones, copie);

        var apres = DocumentPdf.Ouvrir(copie).LireTexte(1).Texte;
        Assert.Contains("voisin", apres);
        var tout = ContenuDecompresse(copie);
        Assert.Contains("voisin", tout);
        Assert.All(secrets, s => Assert.DoesNotContain(s, tout));
        Assert.All(secrets, s => Assert.DoesNotContain(Convert.ToHexString(Encoding.ASCII.GetBytes(s)), tout, StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("rgb")]
    [InlineData("gris")]
    [InlineData("jpeg")]
    [InlineData("transparence")]
    [InlineData("en ligne")]
    [InlineData("retournée")]
    [InlineData("fax")]
    [InlineData("pochoir")]
    [InlineData("objet gris")]
    [InlineData("dans un formulaire")]
    public void Erases_scanned_pixels_and_paints_a_black_rectangle(string genre)
    {
        // 100 × 100 pixels sur 200 × 200 points : 1 pixel pour 2 points.
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(200, 200)));
            var image = genre switch
            {
                "jpeg" => ImageDataFactory.Create(Jpeg(100, 100, 200)),
                "gris" or "en ligne" or "objet gris" => Unie(100, 100, 1),
                "fax" or "pochoir" => Fax(),
                _ => Unie(100, 100, 3),
            };
            if (genre == "transparence")
            {
                var masque = Unie(100, 100, 1);
                masque.MakeMask();
                image.SetImageMask(masque);
            }

            var retournee = genre == "retournée";
            if (genre == "pochoir")
            {
                var pochoir = new PdfImageXObject(image);
                pochoir.GetPdfObject().Put(PdfName.ImageMask, PdfBoolean.TRUE);
                pochoir.GetPdfObject().Remove(PdfName.ColorSpace);
                canvas.AddXObjectWithTransformationMatrix(pochoir, 200, 0, 0, 200, 0, 0);
            }
            else if (genre == "dans un formulaire")
            {
                var forme = new PdfFormXObject(new Rectangle(0, 0, 200, 200));
                new PdfCanvas(forme, document).AddImageFittedIntoRectangle(image, new Rectangle(0, 0, 200, 200), false);
                canvas.AddXObjectAt(forme, 0, 0);
            }
            else if (genre == "objet gris")
            {
                canvas.AddXObjectFittedIntoRectangle(new PdfImageXObject(image), new Rectangle(0, 0, 200, 200));
            }
            else
            {
                canvas.AddImageWithTransformationMatrix(image, 200, 0, 0, retournee ? -200 : 200, 0, retournee ? 200 : 0, genre == "en ligne");
            }

            // La couche de texte d'un scan passé à l'OCR : invisible, mais extractible.
            canvas.SetTextRenderingMode(PdfCanvasConstants.TextRenderingMode.INVISIBLE);
            Texte(canvas, 15, 110, "OCRSECRET");
        });
        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(11, 71, 58, 28))], copie);

        var (images, noirs) = Rendu(copie, 1);
        var (pixels, parPixel) = Assert.Single(images);
        Assert.DoesNotContain("OCRSECRET", ContenuDecompresse(copie));
        // Zone : colonnes 5,5 à 34,5 et rangées 35,5 à 49,5 depuis le haut (50,5 à 64,5 si l'image est retournée).
        var bas = genre == "retournée" ? 15 : 0;
        foreach (var (x, y) in new[] { (6, 36 + bas), (20, 42 + bas), (33, 48 + bas) })
        {
            Assert.All(Enumerable.Range(0, parPixel), c => Assert.Equal(0, pixels[(((y * 100) + x) * parPixel) + c]));
        }

        foreach (var (x, y) in new[] { (1, 1), (50, 42), (20, 70) })
        {
            // Hors zone, l'image d'origine, et non le leurre gris présenté à pdfSweep.
            var (rangee, origine) = (genre == "retournée" && y == 42 ? y + 15 : y, genre is "fax" or "pochoir" ? 1 : 200);
            Assert.InRange(pixels[((rangee * 100) + x) * parPixel], origine == 1 ? 1 : 198, origine == 1 ? 1 : 202);
        }

        var noir = Assert.Single(noirs);
        Assert.Equal((10.5f, 100.5f, 59f, 29f), (noir.GetX(), noir.GetY(), noir.GetWidth(), noir.GetHeight()));
    }

    [Fact]
    public void Censoring_a_shared_image_leaves_the_other_page_and_no_third_copy()
    {
        var source = Creer(document =>
        {
            var image = new PdfImageXObject(Unie(100, 100, 3));
            for (var i = 0; i < 2; i++)
            {
                new PdfCanvas(document.AddNewPage(new PageSize(200, 200)))
                    .AddXObjectFittedIntoRectangle(image, new Rectangle(0, 0, 200, 200));
            }

            new PdfCanvas(document.AddNewPage(new PageSize(200, 200)))
                .AddImageFittedIntoRectangle(ImageDataFactory.Create(Jpeg(40, 40, 90)), new Rectangle(0, 0, 200, 200), false);
        });
        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(10, 70, 60, 30))], copie);

        Assert.Contains((byte)0, Assert.Single(Rendu(copie, 1).Images).Pixels);
        Assert.All(Assert.Single(Rendu(copie, 2).Images).Pixels, p => Assert.Equal(200, p));
        Assert.Contains((byte)200, Assert.Single(Rendu(copie, 1).Images).Pixels);
        // Une image d'une page non censurée garde son format : le JPEG n'est ni décodé ni perdu.
        using (var intacte = new PdfDocument(new PdfReader(copie)))
        {
            var flux = intacte.GetPage(3).GetResources().GetResource(PdfName.XObject).Values().OfType<PdfStream>().Single();
            var image = new PdfImageXObject(flux);
            Assert.Equal(Jpeg(40, 40, 90), image.GetImageBytes(true));
        }

        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal(3, Objets(relu).OfType<PdfStream>().Count(f => PdfName.Image.Equals(f.GetAsName(PdfName.Subtype))));
    }

    [Theory]
    // Page 200 × 300 tournée de 90° : affichée en 300 × 200, le point PDF (50, 100) est en (100, 50).
    [InlineData(90, false, 95, 47, 20, 55, 47, 95, 55, 20)]
    // CropBox (50, 60) → (250, 360) : le point PDF (100, 300) est en (50, 60).
    [InlineData(0, true, 48, 48, 55, 16, 98, 296, 55, 16)]
    public void Places_zones_on_rotated_and_cropped_pages(int rotation, bool rogne, double x, double y, double l, double h, float nx, float ny, float nl, float nh)
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(rogne ? 300 : 200, rogne ? 400 : 300));
            if (rogne)
            {
                page.SetCropBox(new Rectangle(50, 60, 200, 300));
            }

            page.SetRotation(rotation);
            var canvas = new PdfCanvas(page);
            Texte(canvas, rogne ? 100 : 50, rogne ? 300 : 100, "SECRET");
            Texte(canvas, rogne ? 100 : 50, 200, "voisin");
        });
        var document = DocumentPdf.Ouvrir(source);
        var zone = new Zone(1, new RectanglePdf(x, y, l, h));
        var avant = document.LireTexte(1);
        var lu = Assert.Single(avant.ZonesDe(avant.Texte.IndexOf("SECRET", StringComparison.Ordinal), 6)).Rectangle;
        Assert.True(lu.X >= x && lu.Y >= y && lu.Droite <= x + l && lu.Bas <= y + h, $"Texte lu en {lu}");
        var copie = Cible();

        document.Censurer([zone], copie);

        var noir = Assert.Single(Rendu(copie, 1).Noirs);
        Assert.Equal((nx - 0.5f, ny - 0.5f, nl + 1, nh + 1), (noir.GetX(), noir.GetY(), noir.GetWidth(), noir.GetHeight()));
        var apres = DocumentPdf.Ouvrir(copie).LireTexte(1).Texte;
        Assert.DoesNotContain("SECRET", apres);
        Assert.Contains("voisin", apres);
    }

    [Fact]
    public void Reads_words_in_visual_order_with_deduced_spaces()
    {
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage());
            Texte(canvas, 100, 700, "Dupont");
            Texte(canvas, 50, 700, "Marie");
            Texte(canvas, 50, 680, "Lyon");
        });

        Assert.Equal("Marie Dupont\nLyon", DocumentPdf.Ouvrir(source).LireTexte(1).Texte);
    }

    [Fact]
    public void Removes_the_original_from_resources_shared_between_pages()
    {
        var source = Creer(document =>
        {
            var forme = new PdfFormXObject(new Rectangle(0, 0, 100, 20));
            Texte(new PdfCanvas(forme, document), 0, 5, "SECRET");
            var page = document.AddNewPage(new PageSize(200, 200));
            new PdfCanvas(page).AddXObjectAt(forme, 10, 10);
            var ressources = page.GetResources().GetPdfObject().MakeIndirect(document);
            page.GetPdfObject().Put(PdfName.Resources, ressources);
            // La seconde page liste le formulaire sans le dessiner.
            document.AddNewPage(new PageSize(200, 200)).GetPdfObject().Put(PdfName.Resources, ressources);
        });
        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(0, 150, 100, 50))], copie);

        Assert.DoesNotContain("SECRET", ContenuDecompresse(copie));
    }

    [Theory]
    [InlineData("jpx")]
    [InlineData("en ligne")]
    public void Refuses_in_french_an_image_it_cannot_erase(string genre)
    {
        // GDI+ sait retoucher les images en ligne : le refus ne vaut que hors de Windows.
        if (genre == "en ligne" && OperatingSystem.IsWindows())
        {
            return;
        }

        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(200, 200)));
            if (genre == "en ligne")
            {
                canvas.AddImageWithTransformationMatrix(Unie(20, 20, 3), 200, 0, 0, 200, 0, 0, true);
                return;
            }

            var image = new PdfImageXObject(Unie(100, 100, 1));
            image.GetPdfObject().SetData([1, 2, 3]);
            image.GetPdfObject().Put(PdfName.Filter, PdfName.JPXDecode);
            canvas.AddXObjectFittedIntoRectangle(image, new Rectangle(0, 0, 200, 200));
        });

        var erreur = Assert.Throws<PersienneException>(
            () => DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(10, 70, 60, 30))], Cible()));

        Assert.Contains(genre == "jpx" ? "JPXDecode" : "en entier", erreur.Message);
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [Fact]
    public void Keeps_links_and_removes_comment_notes()
    {
        var source = Creer(document =>
        {
            var page = document.AddNewPage(new PageSize(200, 200));
            Texte(new PdfCanvas(page), 20, 100, "SECRET");
            page.AddAnnotation(new PdfLinkAnnotation(new Rectangle(20, 20, 50, 10)));
            // Celui-ci est sous la zone : il part avec ce qu'elle couvre.
            page.AddAnnotation(new PdfLinkAnnotation(new Rectangle(20, 98, 50, 12))
                .SetAction(iText.Kernel.Pdf.Action.PdfAction.CreateURI("mailto:LIENSECRET@exemple.fr")));
            page.AddAnnotation(new PdfTextAnnotation(new Rectangle(150, 150, 20, 20)).SetContents("note"));
        });
        var copie = Cible();

        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(15, 85, 80, 25))], copie);

        Assert.DoesNotContain("LIENSECRET", ContenuDecompresse(copie));
        using var relu = new PdfDocument(new PdfReader(copie));
        Assert.Equal([PdfName.Link], relu.GetPage(1).GetAnnotations().Select(a => a.GetSubtype()));
    }

    /// <summary>La vérification ne doit pas refuser ce que pdfSweep a bien censuré, où que tombe la zone.</summary>
    [Fact]
    public void Verification_accepts_any_zone_over_varied_text()
    {
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(300, 300)));
            var times = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.TIMES_ITALIC);
            for (var i = 0; i < 12; i++)
            {
                Texte(canvas, 10, 20 + (i * 13), "Ligne serrée, jambages gpqy ÉÀ — 0123456789 (suite)", 11);
            }

            canvas.BeginText().SetFontAndSize(times, 30).SetTextMatrix(0.8f, 0.6f, -0.6f, 0.8f, 40, 180)
                .SetCharacterSpacing(2).SetHorizontalScaling(70).ShowText("Texte penché AVATAR").EndText();
        });
        var document = DocumentPdf.Ouvrir(source);
        var hasard = new Random(1);

        for (var i = 0; i < 300; i++)
        {
            document.Censurer(
                [new Zone(1, new RectanglePdf(hasard.NextDouble() * 280, hasard.NextDouble() * 280, 0.3 + (hasard.NextDouble() * 60), 0.3 + (hasard.NextDouble() * 30)))],
                Cible());
        }
    }

    [Fact]
    public void Never_modifies_the_original()
    {
        var source = Creer(document => Texte(new PdfCanvas(document.AddNewPage(new PageSize(200, 200))), 20, 100, "SECRET"));
        var octets = File.ReadAllBytes(source);
        var document = DocumentPdf.Ouvrir(source);
        Zone[] zones = [new(1, new RectanglePdf(15, 85, 80, 25))];

        document.Censurer(zones, Cible());
        Assert.Throws<PersienneException>(() => document.Censurer(zones, source));
        Assert.Throws<PersienneException>(() => document.Censurer(zones, Path.Combine(_dossier, ".", Path.GetFileName(source))));
        if (!OperatingSystem.IsWindows()) // créer un lien y demande des droits particuliers
        {
            var lien = Path.Combine(_dossier, "lien.pdf");
            File.CreateSymbolicLink(lien, source);
            Assert.Throws<PersienneException>(() => document.Censurer(zones, lien));
        }

        Assert.Equal(octets, File.ReadAllBytes(source));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Leaves_no_copy_when_verification_finds_remaining_content(bool enImage)
    {
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(200, 200)));
            if (enImage)
            {
                canvas.AddImageFittedIntoRectangle(Unie(100, 100, 3), new Rectangle(0, 0, 200, 200), false);
            }
            else
            {
                Texte(canvas, 20, 100, "SECRET");
            }
        });
        var document = DocumentPdf.Ouvrir(source);

        // Une écriture défaillante, qui ne censure rien.
        var erreur = Assert.Throws<PersienneException>(() => document.Censurer(
            [new Zone(1, new RectanglePdf(15, 85, 80, 25))], Cible(), chemin => File.Copy(source, chemin)));

        Assert.Contains(enImage ? "pixels" : "texte subsiste", erreur.Message);
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [Fact]
    public void Refuses_protected_unreadable_and_invalid_input_in_french()
    {
        var protege = Path.Combine(_dossier, "protege.pdf");
        var chiffrement = new WriterProperties().SetStandardEncryption(
            "secret"u8.ToArray(), "maitre"u8.ToArray(), 0, EncryptionConstants.ENCRYPTION_AES_128);
        using (var document = new PdfDocument(new PdfWriter(protege, chiffrement)))
        {
            document.AddNewPage();
        }

        var illisible = Path.Combine(_dossier, "illisible.pdf");
        File.WriteAllText(illisible, "ceci n'est pas un PDF");

        Assert.Contains("mot de passe", Assert.Throws<PersienneException>(() => DocumentPdf.Ouvrir(protege)).Message);
        Assert.Contains("illisible", Assert.Throws<PersienneException>(() => DocumentPdf.Ouvrir(illisible)).Message);
        Assert.Contains("Impossible de lire", Assert.Throws<PersienneException>(() => DocumentPdf.Ouvrir(Cible())).Message);
        var valide = DocumentPdf.Ouvrir(Creer(d => d.AddNewPage()));
        Assert.Throws<PersienneException>(() => valide.Censurer([new Zone(2, new RectanglePdf(0, 0, 1, 1))], Cible()));
        Assert.Throws<PersienneException>(() => valide.Censurer([new Zone(1, new RectanglePdf(0, 0, double.NaN, 1))], Cible()));
        Assert.False(File.Exists(Cible()));
        var ailleurs = Path.Combine(_dossier, "absent", "copie.pdf");
        Assert.Throws<PersienneException>(() => valide.Censurer([], ailleurs));
        valide.Censurer([], Cible()); // rien à censurer : une copie tout de même
        Assert.True(File.Exists(Cible()));
    }

    /// <summary>Un fond coloré est découpé exactement à la zone : un carré plus petit laisse un liseré blanc.</summary>
    [Fact]
    public void Black_box_covers_the_hole_cut_in_a_colored_background()
    {
        var source = Creer(document =>
        {
            var canvas = new PdfCanvas(document.AddNewPage(new PageSize(600, 800)));
            canvas.SetFillColor(new DeviceRgb(10, 15, 20)).Rectangle(0, 600, 600, 200).Fill();
        });
        var copie = Cible();

        // Des coordonnées hors de la grille au demi-point, comme en donne un tracé à la souris.
        DocumentPdf.Ouvrir(source).Censurer([new Zone(1, new RectanglePdf(40.9, 20.8, 100.13, 10.77))], copie);

        var carre = Assert.Single(Rendu(copie, 1).Noirs);
        // Il déborde un peu du trou : deux bords confondus laissent encore un filet clair à l'écran.
        Assert.True(carre.GetLeft() <= 40.9f - 0.4f, $"gauche : {carre.GetLeft()}");
        Assert.True(carre.GetRight() >= 141.03f + 0.4f, $"droite : {carre.GetRight()}");
        Assert.True(carre.GetBottom() <= 768.43f - 0.4f, $"bas : {carre.GetBottom()}");
        Assert.True(carre.GetTop() >= 779.2f + 0.4f, $"haut : {carre.GetTop()}");
    }

    private string Cible() => Path.Combine(_dossier, "copie.pdf");

    private string Creer(Action<PdfDocument> remplir)
    {
        var chemin = Path.Combine(_dossier, "source.pdf");
        using var document = new PdfDocument(new PdfWriter(chemin));
        remplir(document);
        return chemin;
    }

    private static void Texte(PdfCanvas canvas, double x, double y, string texte, float corps = 12) =>
        canvas.BeginText().SetFontAndSize(PdfFontFactory.CreateFont(), corps).MoveText(x, y).ShowText(texte).EndText();

    private static ImageData Unie(int largeur, int hauteur, int composantes) => ImageDataFactory.Create(
        largeur, hauteur, composantes, 8, Enumerable.Repeat((byte)200, largeur * hauteur * composantes).ToArray(), null);

    /// <summary>Une page blanche en noir et blanc, compressée comme un fax.</summary>
    private static ImageData Fax()
    {
        var blanc = new byte[13 * 100]; // pour l'encodeur, 0 est le blanc (échantillon 1 une fois décodé)
        return ImageDataFactory.Create(100, 100, false, iText.IO.Image.RawImageData.CCITTG4, 0, iText.IO.Codec.CCITTG4Encoder.Compress(blanc, 100, 100), null);
    }

    private static byte[] Jpeg(int largeur, int hauteur, byte valeur)
    {
        var sortie = new MemoryStream();
        var jpeg = new jpeg_compress_struct(new jpeg_error_mgr());
        jpeg.jpeg_stdio_dest(sortie);
        (jpeg.Image_width, jpeg.Image_height, jpeg.Input_components) = (largeur, hauteur, 3);
        jpeg.In_color_space = J_COLOR_SPACE.JCS_RGB;
        jpeg.jpeg_set_defaults();
        jpeg.jpeg_start_compress(true);
        byte[][] ligne = [Enumerable.Repeat(valeur, largeur * 3).ToArray()];
        for (var y = 0; y < hauteur; y++)
        {
            jpeg.jpeg_write_scanlines(ligne, 1);
        }

        jpeg.jpeg_finish_compress();
        return sortie.ToArray();
    }

    private static IEnumerable<PdfObject> Objets(PdfDocument document) =>
        Enumerable.Range(1, document.GetNumberOfPdfObjects() - 1).Select(document.GetPdfObject).Where(o => o is not null);

    /// <summary>Tous les objets du fichier, flux décompressés compris.</summary>
    private static string ContenuDecompresse(string chemin)
    {
        using var document = new PdfDocument(new PdfReader(chemin));
        var tout = new StringBuilder(Encoding.Latin1.GetString(File.ReadAllBytes(chemin)));
        foreach (var objet in Objets(document))
        {
            tout.AppendLine(objet is PdfStream flux ? Encoding.Latin1.GetString(flux.GetBytes(true)) : "");
            Chaines(objet, tout);
        }

        return tout.ToString();
    }

    /// <summary>Les chaînes et les noms d'un objet, y compris dans ses tableaux et dictionnaires directs.</summary>
    private static void Chaines(PdfObject objet, StringBuilder tout)
    {
        var enfants = objet switch
        {
            PdfDictionary d => d.KeySet().SelectMany(k => new[] { k, d.Get(k, false) }),
            PdfArray a => Enumerable.Range(0, a.Size()).Select(i => a.Get(i, false)),
            _ => [],
        };
        foreach (var enfant in enfants)
        {
            if (enfant is PdfString chaine)
            {
                tout.AppendLine(chaine.ToUnicodeString());
            }
            else if (enfant is PdfName nom)
            {
                tout.AppendLine(nom.GetValue());
            }
            else if (enfant is PdfDictionary or PdfArray && enfant.GetIndirectReference() is null)
            {
                Chaines(enfant, tout);
            }
        }
    }

    /// <summary>Les images dessinées sur une page et les rectangles remplis en noir.</summary>
    private static (List<(byte[] Pixels, int ParPixel)> Images, List<Rectangle> Noirs) Rendu(string chemin, int page)
    {
        using var document = new PdfDocument(new PdfReader(chemin));
        var ecoute = new Ecoute();
        new PdfCanvasProcessor(ecoute).ProcessPageContent(document.GetPage(page));
        return (ecoute.Images, ecoute.Noirs);
    }

    private sealed class Ecoute : IEventListener
    {
        public List<(byte[], int)> Images { get; } = [];

        public List<Rectangle> Noirs { get; } = [];

        public void EventOccurred(IEventData data, EventType type)
        {
            if (data is ImageRenderInfo image)
            {
                var flux = image.GetImage().GetPdfObject();
                var pixels = flux.GetBytes(true);
                var surface = flux.GetAsNumber(PdfName.Width).IntValue() * flux.GetAsNumber(PdfName.Height).IntValue();
                if (flux.GetAsNumber(PdfName.BitsPerComponent)?.IntValue() == 1 || flux.GetAsBoolean(PdfName.ImageMask)?.GetValue() == true)
                {
                    // Un octet par pixel, comme les autres ; lignes de 13 octets pour 100 pixels.
                    pixels = Enumerable.Range(0, surface).Select(i => (byte)((pixels[(i / 100 * 13) + (i % 100 / 8)] >> (7 - (i % 100 % 8))) & 1)).ToArray();
                }

                Images.Add((pixels, pixels.Length / surface));
            }
            else if (data is PathRenderInfo trace && (trace.GetOperation() & PathRenderInfo.FILL) != 0
                     && trace.GetFillColor().GetColorValue().All(v => v == 0))
            {
                var points = trace.GetPath().GetSubpaths().SelectMany(s => s.GetPiecewiseLinearApproximation()).ToList();
                if (points.Count > 0)
                {
                    var (x, y) = ((float)points.Min(p => p.GetX()), (float)points.Min(p => p.GetY()));
                    Noirs.Add(new Rectangle(x, y, (float)points.Max(p => p.GetX()) - x, (float)points.Max(p => p.GetY()) - y));
                }
            }
        }

        public ICollection<EventType> GetSupportedEvents() => [EventType.RENDER_IMAGE, EventType.RENDER_PATH];
    }
}
