using Persienne.Core.Modele;

namespace Persienne.Core.Texte;

/// <summary>
/// Le texte d'une page dans l'ordre de lecture. <c>Rectangles[i]</c> est celui de <c>Texte[i]</c> ;
/// il est nul pour les espaces et retours à la ligne déduits de la mise en page.
/// </summary>
public sealed record TextePage(int Numero, string Texte, IReadOnlyList<RectanglePdf?> Rectangles)
{
    /// <summary>Les zones qui couvrent un passage : une par ligne.</summary>
    public IReadOnlyList<Zone> ZonesDe(int debut, int longueur)
    {
        var zones = new List<Zone>();
        RectanglePdf? ligne = null;
        for (var i = debut; i < debut + longueur; i++)
        {
            if (Texte[i] == '\n')
            {
                Ajouter();
            }
            else if (Rectangles[i] is { } r)
            {
                ligne = ligne?.Union(r) ?? r;
            }
        }

        Ajouter();
        return zones;

        void Ajouter()
        {
            if (ligne is { } r)
            {
                zones.Add(new Zone(Numero, r));
            }

            ligne = null;
        }
    }
}
