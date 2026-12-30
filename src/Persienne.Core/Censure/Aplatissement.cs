using iText.Forms;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Annot;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Xobject;
using iText.Layout.Element;

namespace Persienne.Core.Censure;

/// <summary>
/// Verse dans le contenu des pages les champs remplis et les annotations visibles, pour que la recherche
/// les voie et que la censure les retire. Notes, pièces jointes et liens restent des annotations.
/// </summary>
internal static class Aplatissement
{
    private static readonly HashSet<PdfName> Visibles =
    [
        PdfName.FreeText, PdfName.Stamp, PdfName.Highlight, PdfName.Underline, PdfName.StrikeOut,
        PdfName.Squiggly, PdfName.Square, PdfName.Circle, PdfName.Line, PdfName.Polygon, PdfName.PolyLine,
        PdfName.Ink, PdfName.Caret, PdfName.Watermark, PdfName.Widget,
    ];

    public static byte[] Aplatir(byte[] octets)
    {
        var sortie = new MemoryStream();
        using (var document = new PdfDocument(new PdfReader(new MemoryStream(octets)), new PdfWriter(sortie)))
        {
            PdfAcroForm.GetAcroForm(document, false)?.FlattenFields();
            for (var i = 1; i <= document.GetNumberOfPages(); i++)
            {
                Aplatir(document.GetPage(i));
            }
        }

        return sortie.ToArray();
    }

    private static void Aplatir(PdfPage page)
    {
        var document = page.GetDocument();
        var aVerser = new List<(PdfAnnotation Annotation, PdfStream? Apparence)>();
        foreach (var annotation in page.GetAnnotations())
        {
            var invisible = (annotation.GetFlags() & (PdfAnnotation.HIDDEN | PdfAnnotation.NO_VIEW)) != 0;
            if (invisible || !Visibles.Contains(annotation.GetSubtype()))
            {
                continue;
            }

            var normale = annotation.GetPdfObject().GetAsDictionary(PdfName.AP)?.Get(PdfName.N);
            if (normale is PdfDictionary etats and not PdfStream)
            {
                normale = etats.GetAsStream(annotation.GetPdfObject().GetAsName(PdfName.AS) ?? new PdfName("Off"));
            }

            // Sans apparence, seul le texte d'une zone de texte est à récupérer ; le reste ne porte aucun texte.
            if (normale is PdfStream || PdfName.FreeText.Equals(annotation.GetSubtype()))
            {
                aVerser.Add((annotation, normale as PdfStream));
            }
        }

        if (aVerser.Count == 0)
        {
            return;
        }

        // Isole l'état graphique laissé par le contenu existant.
        new PdfCanvas(page.NewContentStreamBefore(), page.GetResources(), document).SaveState();
        var canvas = new PdfCanvas(page.NewContentStreamAfter(), page.GetResources(), document);
        canvas.GetContentStream().GetOutputStream().WriteString("Q\n");

        foreach (var (annotation, apparence) in aVerser)
        {
            var cadre = annotation.GetRectangle().ToRectangle();
            if (apparence is null)
            {
                Ecrire(canvas, cadre, annotation);
            }
            else
            {
                Poser(canvas, cadre, apparence);
            }

            Retirer(page, annotation);
        }
    }

    /// <summary>Place une apparence dans son cadre, comme le ferait un lecteur (PDF 32000, 12.5.5).</summary>
    private static void Poser(PdfCanvas canvas, Rectangle cadre, PdfStream apparence)
    {
        var boite = apparence.GetAsArray(PdfName.BBox)?.ToRectangle();
        if (boite is null)
        {
            return;
        }

        var m = apparence.GetAsArray(PdfName.Matrix)?.ToDoubleArray() ?? [1, 0, 0, 1, 0, 0];
        double[] xs = [boite.GetLeft(), boite.GetRight()];
        double[] ys = [boite.GetBottom(), boite.GetTop()];
        var coins = xs.SelectMany(x => ys.Select(y => (X: (m[0] * x) + (m[2] * y) + m[4], Y: (m[1] * x) + (m[3] * y) + m[5]))).ToList();
        var (gauche, bas) = (coins.Min(c => c.X), coins.Min(c => c.Y));
        var (largeur, hauteur) = (coins.Max(c => c.X) - gauche, coins.Max(c => c.Y) - bas);
        if (largeur <= 0 || hauteur <= 0)
        {
            return;
        }

        apparence.Put(PdfName.Subtype, PdfName.Form);
        var (ex, ey) = (cadre.GetWidth() / largeur, cadre.GetHeight() / hauteur);
        canvas.AddXObjectWithTransformationMatrix(
            new PdfFormXObject(apparence), (float)ex, 0, 0, (float)ey,
            (float)(cadre.GetLeft() - (gauche * ex)), (float)(cadre.GetBottom() - (bas * ey)));
    }

    private static void Ecrire(PdfCanvas canvas, Rectangle cadre, PdfAnnotation annotation)
    {
        var texte = annotation.GetContents()?.ToUnicodeString();
        if (!string.IsNullOrEmpty(texte))
        {
            using var zone = new iText.Layout.Canvas(canvas, cadre);
            zone.Add(new Paragraph(texte).SetFontSize(12).SetMargin(0));
        }
    }

    private static void Retirer(PdfPage page, PdfAnnotation annotation)
    {
        var objet = annotation.GetPdfObject();
        foreach (var autre in page.GetAnnotations())
        {
            var dictionnaire = autre.GetPdfObject();
            // La fenêtre de commentaire et les réponses retiendraient l'annotation, et son texte, dans le fichier.
            if (dictionnaire == objet.GetAsDictionary(PdfName.Popup))
            {
                page.RemoveAnnotation(autre);
            }
            else if (dictionnaire.GetAsDictionary(PdfName.IRT) == objet)
            {
                dictionnaire.Remove(PdfName.IRT);
                dictionnaire.Remove(PdfName.RT);
            }
        }

        page.RemoveAnnotation(annotation);
    }
}
