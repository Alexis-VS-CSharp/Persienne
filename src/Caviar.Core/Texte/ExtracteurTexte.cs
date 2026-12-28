using System.Text;
using Caviar.Core.Modele;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace Caviar.Core.Texte;

/// <summary>
/// Texte positionné d'une page, y compris le texte invisible (couche OCR d'un scan) et les calques masqués.
/// </summary>
internal static class ExtracteurTexte
{
    /// <summary>Un caractère : son contour affiché, et sa place le long et en travers de sa ligne.</summary>
    internal sealed record Glyphe(
        string Texte, (double X, double Y)[] Coins, RectanglePdf Rectangle,
        int Angle, double Travers, double Debut, double Fin, double Corps);

    public static List<Glyphe> Glyphes(PdfPage page)
    {
        var ecoute = new Ecoute(new GeometriePage(page));
        new PdfCanvasProcessor(ecoute).ProcessPageContent(page);
        return ecoute.Glyphes;
    }

    public static TextePage Lire(PdfPage page, int numero)
    {
        var texte = new StringBuilder();
        var rectangles = new List<RectanglePdf?>();

        foreach (var ligne in Lignes(Glyphes(page)))
        {
            if (texte.Length > 0)
            {
                Ajouter("\n", null);
            }

            Glyphe? precedent = null;
            foreach (var g in ligne.OrderBy(g => g.Debut))
            {
                // Beaucoup de PDF n'écrivent pas les espaces : on les déduit de l'écart.
                if (precedent is not null && g.Debut - precedent.Fin > 0.15 * g.Corps
                    && !string.IsNullOrWhiteSpace(precedent.Texte) && !string.IsNullOrWhiteSpace(g.Texte))
                {
                    Ajouter(" ", null);
                }

                Ajouter(g.Texte, g.Rectangle);
                precedent = g;
            }
        }

        return new TextePage(numero, texte.ToString(), rectangles);

        void Ajouter(string s, RectanglePdf? r)
        {
            texte.Append(s);
            rectangles.AddRange(Enumerable.Repeat(r, s.Length)); // une ligature donne plusieurs caractères
        }
    }

    private static IEnumerable<List<Glyphe>> Lignes(List<Glyphe> glyphes)
    {
        List<Glyphe>? ligne = null;
        foreach (var g in glyphes.OrderBy(g => g.Angle).ThenBy(g => g.Travers))
        {
            if (ligne is null || g.Angle != ligne[0].Angle || g.Travers - ligne[0].Travers > 0.5 * ligne[0].Corps)
            {
                if (ligne is not null)
                {
                    yield return ligne;
                }

                ligne = [];
            }

            ligne.Add(g);
        }

        if (ligne is not null)
        {
            yield return ligne;
        }
    }

    private sealed class Ecoute(GeometriePage geometrie) : IEventListener
    {
        public List<Glyphe> Glyphes { get; } = [];

        public void EventOccurred(IEventData data, EventType type)
        {
            if (data is not TextRenderInfo morceau)
            {
                return;
            }

            foreach (var c in morceau.GetCharacterRenderInfos())
            {
                var texte = c.GetText();
                if (string.IsNullOrEmpty(texte))
                {
                    continue;
                }

                var bas = c.GetDescentLine();
                var haut = c.GetAscentLine();
                (double X, double Y)[] coins =
                [
                    Point(bas.GetStartPoint()), Point(bas.GetEndPoint()),
                    Point(haut.GetEndPoint()), Point(haut.GetStartPoint()),
                ];
                var x = coins.Min(p => p.X);
                var y = coins.Min(p => p.Y);
                var rectangle = new RectanglePdf(x, y, coins.Max(p => p.X) - x, coins.Max(p => p.Y) - y);

                var debut = Point(c.GetBaseline().GetStartPoint());
                var fin = Point(c.GetBaseline().GetEndPoint());
                var angle = Math.Atan2(fin.Y - debut.Y, fin.X - debut.X);
                var (cos, sin) = (Math.Cos(angle), Math.Sin(angle));
                Glyphes.Add(new Glyphe(
                    texte, coins, rectangle,
                    (int)Math.Round(angle * 180 / Math.PI),
                    (debut.Y * cos) - (debut.X * sin),
                    (debut.X * cos) + (debut.Y * sin),
                    (fin.X * cos) + (fin.Y * sin),
                    Math.Sqrt(Math.Pow(coins[3].X - coins[0].X, 2) + Math.Pow(coins[3].Y - coins[0].Y, 2))));
            }
        }

        public ICollection<EventType> GetSupportedEvents() => [EventType.RENDER_TEXT];

        private (double X, double Y) Point(iText.Kernel.Geom.Vector v) =>
            geometrie.VersAffichage(v.Get(0), v.Get(1));
    }
}
