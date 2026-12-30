using System.Text;
using Persienne.Core.Modele;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace Persienne.Core.Texte;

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

    /// <summary>La page lue ligne par ligne, sur toute sa largeur.</summary>
    public static TextePage Lire(PdfPage page, int numero) => Composer(Lignes(Glyphes(page)), numero);

    /// <summary>
    /// La lecture ligne par ligne puis, si la page a des colonnes, la lecture colonne par colonne. Il faut chercher
    /// dans les deux : rien ne distingue sûrement des colonnes de texte, où une phrase continue en dessous,
    /// d'un tableau, où elle continue à côté.
    /// </summary>
    public static IReadOnlyList<TextePage> Lectures(PdfPage page, int numero)
    {
        var lignes = Lignes(Glyphes(page)).ToList();
        var parLignes = Composer(lignes, numero);
        var parColonnes = Composer(Colonnes(lignes), numero);
        return parColonnes.Texte == parLignes.Texte ? [parLignes] : [parLignes, parColonnes];
    }

    private static TextePage Composer(IEnumerable<List<Glyphe>> lignes, int numero)
    {
        var texte = new StringBuilder();
        var rectangles = new List<RectanglePdf?>();

        foreach (var ligne in lignes)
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

    /// <summary>Largeur minimale d'une gouttière entre deux colonnes, en corps.</summary>
    private const double Gouttiere = 0.8;

    /// <summary>Les lignes découpées aux gouttières, puis remises à la suite colonne par colonne.</summary>
    private static IEnumerable<List<Glyphe>> Colonnes(List<List<Glyphe>> lignes)
    {
        var segments = lignes.SelectMany((_, i) => Segments(lignes, i)).ToList();
        var dessus = segments.Select(s => Voisin(s, 1)).ToList();
        var dessous = segments.Select(s => Voisin(s, -1)).ToList();
        var places = segments.Select((s, i) => (s, i)).ToDictionary(p => p.s, p => p.i);

        // Deux segments ne s'enchaînent que s'ils sont seuls l'un pour l'autre : un titre sur toute la largeur
        // ne doit pas avaler la première colonne avant la seconde.
        for (var i = 0; i < segments.Count; i++)
        {
            if (dessus[i] is { } d && dessous[places[d]] == segments[i])
            {
                continue;
            }

            for (var s = segments[i]; s is not null;)
            {
                yield return s;
                var suivant = dessous[places[s]];
                s = suivant is not null && dessus[places[suivant]] == s ? suivant : null;
            }
        }

        // Le segment le plus proche au-dessus (sens 1) ou au-dessous (-1), à l'aplomb ; nul s'il y en a plusieurs.
        List<Glyphe>? Voisin(List<Glyphe> segment, int sens)
        {
            var (g, debut, fin) = (segment[0], segment.Min(c => c.Debut), segment.Max(c => c.Fin));
            var candidats = segments
                .Select(s => (Segment: s, Ecart: (g.Travers - s[0].Travers) * sens))
                .Where(c => c.Segment[0].Angle == g.Angle && c.Ecart > 0.5 * g.Corps && c.Ecart <= 2.5 * g.Corps
                    && c.Segment.Min(x => x.Debut) < fin && c.Segment.Max(x => x.Fin) > debut)
                .ToList();
            if (candidats.Count == 0)
            {
                return null;
            }

            var proche = candidats.Min(c => c.Ecart);
            var proches = candidats.Where(c => c.Ecart - proche <= 0.5 * g.Corps).ToList();
            return proches.Count == 1 ? proches[0].Segment : null;
        }
    }

    private static IEnumerable<List<Glyphe>> Segments(List<List<Glyphe>> lignes, int i)
    {
        var segment = new List<Glyphe>();
        var fin = double.MaxValue;
        foreach (var g in lignes[i].Where(g => !string.IsNullOrWhiteSpace(g.Texte)).OrderBy(g => g.Debut))
        {
            if (g.Debut - fin > Gouttiere * g.Corps && EstGouttiere(lignes, i, fin, g.Debut))
            {
                yield return segment;
                segment = [];
                fin = g.Fin;
            }

            fin = segment.Count == 0 ? g.Fin : Math.Max(fin, g.Fin);
            segment.Add(g);
        }

        if (segment.Count > 0)
        {
            yield return segment;
        }
    }

    /// <summary>
    /// Un blanc n'est une gouttière que s'il se prolonge jusqu'à une autre ligne ayant du texte des deux côtés :
    /// les grands espaces d'un texte justifié ne s'alignent pas.
    /// </summary>
    private static bool EstGouttiere(List<List<Glyphe>> lignes, int i, double gauche, double droite)
    {
        var modele = lignes[i][0];
        var minimum = Gouttiere * modele.Corps;
        foreach (var sens in (int[])[-1, 1])
        {
            var (a, b) = (gauche, droite);
            for (var j = i + sens; j >= 0 && j < lignes.Count; j += sens)
            {
                if (lignes[j][0].Angle != modele.Angle
                    || Math.Abs(lignes[j][0].Travers - lignes[j - sens][0].Travers) > 2.5 * modele.Corps)
                {
                    break;
                }

                var encres = lignes[j].Where(g => !string.IsNullOrWhiteSpace(g.Texte)).ToList();
                // Ce que la ligne laisse libre du couloir : on en garde la partie la plus large.
                var (libreA, libreB, curseur) = (a, a, a);
                var obstacles = encres.Where(g => g.Fin > a && g.Debut < b).OrderBy(g => g.Debut).Select(g => (g.Debut, g.Fin));
                foreach (var (debut, fin) in obstacles.Append((b, b))) // le bord droit ferme le dernier blanc
                {
                    if (debut - curseur > libreB - libreA)
                    {
                        (libreA, libreB) = (curseur, debut);
                    }

                    curseur = Math.Max(curseur, fin);
                }

                if (libreB - libreA < minimum)
                {
                    break;
                }

                (a, b) = (libreA, libreB);
                if (encres.Any(g => g.Fin <= a) && encres.Any(g => g.Debut >= b))
                {
                    return true;
                }
            }
        }

        return false;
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
