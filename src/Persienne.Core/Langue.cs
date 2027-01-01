using System.Globalization;

namespace Persienne.Core;

/// <summary>
/// La langue des textes. Elle ne change que la culture d'interface : les formats de données (plan JSON,
/// <c>--zone</c>) restent en culture invariante.
/// </summary>
public static class Langue
{
    /// <summary>Les langues traduites ; la première, celle des ressources neutres, sert pour toutes les autres.</summary>
    public static IReadOnlyList<string> Prises { get; } = ["en", "fr", "de", "nl", "es"];

    /// <summary>
    /// À appeler au démarrage : PERSIENNE_LANGUE si elle est définie, sinon la langue choisie, sinon la langue
    /// d'interface du système.
    /// </summary>
    /// <param name="choisie">Le choix enregistré par l'application ; la ligne de commande n'en a pas.</param>
    public static void Appliquer(string? choisie = null)
    {
        var culture = Choisir(Environment.GetEnvironmentVariable("PERSIENNE_LANGUE"), CultureInfo.CurrentUICulture, choisie);
        CultureInfo.CurrentUICulture = culture;
        // Pour les fils qui ne reçoivent pas le contexte de celui-ci.
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    internal static CultureInfo Choisir(string? demandee, CultureInfo systeme, string? choisie = null)
    {
        var code = !string.IsNullOrEmpty(demandee) ? demandee.ToLowerInvariant()
            : choisie is not null && Prises.Contains(choisie) ? choisie
            : systeme.TwoLetterISOLanguageName;
        return CultureInfo.GetCultureInfo(Prises.Contains(code) ? code : Prises[0]);
    }
}
