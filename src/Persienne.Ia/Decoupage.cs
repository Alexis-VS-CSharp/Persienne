namespace Persienne.Ia;

/// <summary>Découpe un texte long en morceaux qui se recouvrent, à la taille que le modèle accepte.</summary>
internal static class Decoupage
{
    public const int MotsMax = 150;
    public const int JetonsMax = 400;

    // Plus grand que la plus longue entité que le modèle sait rendre (12 mots).
    public const int Recouvrement = 32;

    /// <param name="jetons">Le nombre de jetons de chaque mot.</param>
    /// <returns>Les morceaux, en indices de mots : début inclus, fin exclue.</returns>
    public static IEnumerable<(int Debut, int Fin)> Morceaux(IReadOnlyList<int> jetons)
    {
        for (var debut = 0; debut < jetons.Count;)
        {
            var fin = debut;
            for (var total = 0; fin < jetons.Count && fin - debut < MotsMax; fin++)
            {
                total += jetons[fin];
                if (total > JetonsMax && fin > debut)
                {
                    break;
                }
            }

            yield return (debut, fin);
            if (fin == jetons.Count)
            {
                yield break;
            }

            debut = Math.Max(debut + 1, fin - Recouvrement);
        }
    }

    /// <summary>
    /// Une entité qui touche une coupure est peut-être tronquée ; entière, elle se retrouve dans le morceau voisin.
    /// </summary>
    public static bool ToucheUneCoupure(int premier, int dernier, (int Debut, int Fin) morceau, int nombreMots) =>
        (premier == morceau.Debut && morceau.Debut > 0) || (dernier == morceau.Fin - 1 && morceau.Fin < nombreMots);
}
