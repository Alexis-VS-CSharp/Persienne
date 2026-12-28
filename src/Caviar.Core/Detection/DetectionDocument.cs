using Caviar.Core.Censure;
using Caviar.Core.Modele;

namespace Caviar.Core.Detection;

public static class DetectionDocument
{
    /// <summary>Les propositions d'un détecteur sur toutes les pages, dans l'ordre du document.</summary>
    public static IReadOnlyList<Proposition> Detecter(this DocumentPdf document, IDetecteur detecteur) =>
        Enumerable.Range(1, document.NombrePages)
            .SelectMany(page => detecteur.Detecter(document.LireTexte(page)))
            .ToList();
}
