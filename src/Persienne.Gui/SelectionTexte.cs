using Avalonia;
using Persienne.Core.Modele;
using Persienne.Core.Texte;

namespace Persienne.Gui;

/// <summary>La sélection à la souris, comme dans un éditeur : du caractère de départ à celui d'arrivée.</summary>
internal static class SelectionTexte
{
    /// <summary>
    /// Les points sont en points PDF, dans le repère de la page affichée. Sur une page en colonnes, la lecture
    /// qui sélectionne le moins de caractères est la bonne : celle par colonnes quand on descend une colonne,
    /// celle par lignes quand on suit une ligne de tableau.
    /// </summary>
    public static Proposition? Entre(IReadOnlyList<TextePage> lectures, Point depart, Point arrivee) =>
        lectures.Select(page => Lire(page, depart, arrivee))
            .OfType<(Proposition Proposition, int Caracteres)>()
            .OrderBy(s => s.Caracteres) // tri stable : à égalité, la lecture par lignes
            .Select(s => s.Proposition)
            .FirstOrDefault();

    private static (Proposition, int)? Lire(TextePage page, Point depart, Point arrivee)
    {
        if (Curseur(page, depart) is not { } a || Curseur(page, arrivee) is not { } b)
        {
            return null;
        }

        var (debut, fin) = (Math.Min(a, b), Math.Max(a, b));
        while (debut < fin && char.IsWhiteSpace(page.Texte[debut]))
        {
            debut++;
        }

        while (fin > debut && char.IsWhiteSpace(page.Texte[fin - 1]))
        {
            fin--;
        }

        var zones = page.ZonesDe(debut, fin - debut);
        return zones.Count == 0
            ? null
            : (new Proposition(zones, page.Texte[debut..fin], Categorie.Autre, Origine.Manuelle), fin - debut);
    }

    /// <summary>La position entre deux caractères la plus proche d'un point ; nulle si la page n'a pas de texte.</summary>
    private static int? Curseur(TextePage page, Point p)
    {
        var proche = -1;
        var ecart = double.MaxValue;
        for (var i = 0; i < page.Rectangles.Count; i++)
        {
            if (page.Rectangles[i] is { } r)
            {
                var dx = Math.Max(Math.Max(r.X - p.X, p.X - r.Droite), 0);
                var dy = Math.Max(Math.Max(r.Y - p.Y, p.Y - r.Bas), 0);
                if ((dx * dx) + (dy * dy) < ecart)
                {
                    (proche, ecart) = (i, (dx * dx) + (dy * dy));
                }
            }
        }

        if (proche < 0)
        {
            return null;
        }

        // Le sens d'écriture de la ligne, qui peut être verticale ou à l'envers.
        var debutLigne = page.Texte.LastIndexOf('\n', proche) + 1;
        var finLigne = page.Texte.IndexOf('\n', proche) is var n and >= 0 ? n : page.Texte.Length;
        var ligne = page.Rectangles.Skip(debutLigne).Take(finLigne - debutLigne).OfType<RectanglePdf>().ToList();
        var sens = Centre(ligne[^1]) - Centre(ligne[0]);
        if (sens == default)
        {
            sens = new Point(1, 0);
        }

        var rectangle = page.Rectangles[proche]!.Value;
        var depuisCentre = p - Centre(rectangle);
        var apres = (depuisCentre.X * sens.X) + (depuisCentre.Y * sens.Y) > 0;

        // Les caractères d'une ligature partagent leur rectangle : on ne la coupe pas.
        var borne = proche;
        var pas = apres ? 1 : -1;
        while (borne + pas >= 0 && borne + pas < page.Rectangles.Count && page.Rectangles[borne + pas] == rectangle)
        {
            borne += pas;
        }

        return apres ? borne + 1 : borne;
    }

    private static Point Centre(RectanglePdf r) => new(r.X + (r.Largeur / 2), r.Y + (r.Hauteur / 2));
}
