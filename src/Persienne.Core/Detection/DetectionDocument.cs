using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Persienne.Core.Texte;

namespace Persienne.Core.Detection;

public static class DetectionDocument
{
    /// <summary>Les propositions d'un détecteur sur toutes les pages, page après page.</summary>
    public static IReadOnlyList<Proposition> Detecter(this DocumentPdf document, IDetecteur detecteur) =>
        Enumerable.Range(1, document.NombrePages)
            .SelectMany(page => Reunir(detecteur, document.LireLectures(page)))
            .ToList();

    /// <summary>Ce que trouve chaque lecture de la page, sans redire ce qu'une précédente couvre déjà.</summary>
    private static List<Proposition> Reunir(IDetecteur detecteur, IReadOnlyList<TextePage> lectures)
    {
        var trouves = new List<Proposition>();
        foreach (var lecture in lectures)
        {
            trouves.AddRange(detecteur.Detecter(lecture).Where(p => !trouves.Any(t => Couvre(t, p))).ToList());
        }

        return trouves;
    }

    /// <summary>Chaque zone de <paramref name="b"/> tient-elle dans une zone de <paramref name="a"/>, sur la même page ?</summary>
    internal static bool Couvre(Proposition a, Proposition b) => b.Zones.All(z => a.Zones.Any(autre =>
    {
        var (dehors, dedans) = (autre.Rectangle, z.Rectangle);
        return autre.Page == z.Page && dehors.X - 0.01 <= dedans.X && dehors.Y - 0.01 <= dedans.Y
            && dehors.Droite + 0.01 >= dedans.Droite && dehors.Bas + 0.01 >= dedans.Bas;
    }));
}
