using System.Resources;

namespace Persienne.Core;

/// <summary>Les messages de Textes.resx (anglais) et de ses traductions, dans la langue choisie par <c>Langue</c>.</summary>
internal static class Textes
{
    private static readonly ResourceManager Ressources = new(typeof(Textes));

    public static string Lire(string cle) =>
        Ressources.GetString(cle) ?? throw new InvalidOperationException($"Texte « {cle} » absent de Textes.resx.");

    public static string Formater(string cle, params object?[] valeurs) => string.Format(Lire(cle), valeurs);
}
