using Persienne.Core.Modele;
using Persienne.Core.Texte;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace Persienne.Core.Censure;

/// <summary>
/// Relit la copie écrite : aucun texte ne doit rester dans les zones, et les pixels d'image qu'elles
/// couvrent doivent être à zéro. Le calcul ne doit rien à pdfSweep.
/// </summary>
internal static class Verificateur
{
    private const double Tolerance = 0.1;

    public static void Verifier(string chemin, IReadOnlyCollection<Zone> zones)
    {
        using var document = new PdfDocument(new PdfReader(chemin));
        foreach (var page in zones.GroupBy(z => z.Page))
        {
            var pdf = document.GetPage(page.Key);
            var glyphes = ExtracteurTexte.Glyphes(pdf).Where(g => !string.IsNullOrWhiteSpace(g.Texte));
            if (glyphes.Any(g => page.Any(z => Touche(g.Coins, z.Rectangle))))
            {
                throw Echec($"du texte subsiste page {page.Key}");
            }

            var geometrie = new GeometriePage(pdf);
            var images = new Images(page.Select(z => geometrie.VersPdf(z.Rectangle)).ToList(), page.Key);
            new PdfCanvasProcessor(images).ProcessPageContent(pdf);
        }
    }

    private static PersienneException Echec(string quoi) =>
        new($"La vérification a échoué : {quoi} sous une zone censurée. Aucune copie n'a été écrite.");

    /// <summary>Axes séparateurs : le contour d'un caractère penché est moins large que son cadre droit.</summary>
    private static bool Touche((double X, double Y)[] coins, RectanglePdf r)
    {
        (double X, double Y)[] zone = [(r.X, r.Y), (r.Droite, r.Y), (r.Droite, r.Bas), (r.X, r.Bas)];
        return new[] { zone, coins }.All(forme => Enumerable.Range(0, 4).All(i =>
        {
            var (ax, ay) = (forme[(i + 1) % 4].Y - forme[i].Y, forme[i].X - forme[(i + 1) % 4].X);
            var norme = Math.Sqrt((ax * ax) + (ay * ay));
            if (norme == 0)
            {
                return true;
            }

            var a = coins.Select(p => ((p.X * ax) + (p.Y * ay)) / norme).ToList();
            var b = zone.Select(p => ((p.X * ax) + (p.Y * ay)) / norme).ToList();
            return Math.Min(a.Max(), b.Max()) - Math.Max(a.Min(), b.Min()) > Tolerance;
        }));
    }

    private sealed class Images(List<Rectangle> zones, int page) : IEventListener
    {
        public void EventOccurred(IEventData data, EventType type)
        {
            if (data is not ImageRenderInfo rendu)
            {
                return;
            }

            var m = rendu.GetImageCtm();
            var flux = rendu.GetImage().GetPdfObject();
            Controler(flux, m);
            foreach (var cle in (PdfName[])[PdfName.SMask, PdfName.Mask])
            {
                if (flux.Get(cle) is PdfStream masque)
                {
                    Controler(masque, m);
                }
            }
        }

        public ICollection<EventType> GetSupportedEvents() => [EventType.RENDER_IMAGE];

        private void Controler(PdfStream image, Matrix m)
        {
            double a = m.Get(Matrix.I11), b = m.Get(Matrix.I12), c = m.Get(Matrix.I21),
                d = m.Get(Matrix.I22), e = m.Get(Matrix.I31), f = m.Get(Matrix.I32);
            var det = (a * d) - (b * c);
            if (det == 0)
            {
                return;
            }

            var l = image.GetAsNumber(PdfName.Width).IntValue();
            var h = image.GetAsNumber(PdfName.Height).IntValue();
            (byte[] Donnees, int BitsParPixel)? echantillons = null; // décodés seulement si une zone touche

            foreach (var zone in zones)
            {
                double[] xs = [zone.GetLeft() + Tolerance, zone.GetRight() - Tolerance];
                double[] ys = [zone.GetBottom() + Tolerance, zone.GetTop() - Tolerance];
                var coins = xs.SelectMany(x => ys.Select(y => (
                    U: ((d * (x - e)) - (c * (y - f))) / det,
                    V: ((a * (y - f)) - (b * (x - e))) / det))).ToList();

                var colonneFin = Math.Min(l - 1, (int)(coins.Max(p => p.U) * l));
                var rangeeFin = Math.Min(h - 1, (int)((1 - coins.Min(p => p.V)) * h));
                for (var j = Math.Max(0, (int)((1 - coins.Max(p => p.V)) * h)); j <= rangeeFin; j++)
                {
                    for (var i = Math.Max(0, (int)(coins.Min(p => p.U) * l)); i <= colonneFin; i++)
                    {
                        // Seul compte un pixel dont le centre est dans la zone.
                        var (u, v) = ((i + 0.5) / l, 1 - ((j + 0.5) / h));
                        var (x, y) = ((a * u) + (c * v) + e, (b * u) + (d * v) + f);
                        if (x <= xs[0] || x >= xs[1] || y <= ys[0] || y >= ys[1])
                        {
                            continue;
                        }

                        var (donnees, bits) = echantillons ??= Echantillons.Lire(image);
                        var ligne = ((l * bits) + 7) / 8;
                        for (var bit = i * bits; bit < (i + 1) * bits; bit++)
                        {
                            if ((donnees[(j * ligne) + (bit / 8)] & (0x80 >> (bit % 8))) != 0)
                            {
                                throw Echec($"des pixels d'image subsistent page {page}");
                            }
                        }
                    }
                }
            }
        }
    }
}
