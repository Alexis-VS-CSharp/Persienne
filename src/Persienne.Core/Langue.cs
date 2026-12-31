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
    /// À appeler au démarrage : PERSIENNE_LANGUE si elle est définie, sinon la langue d'interface du système.
    /// </summary>
    public static void Appliquer()
    {
        var culture = Choisir(Environment.GetEnvironmentVariable("PERSIENNE_LANGUE"), CultureInfo.CurrentUICulture);
        CultureInfo.CurrentUICulture = culture;
        // Pour les fils qui ne reçoivent pas le contexte de celui-ci.
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    internal static CultureInfo Choisir(string? demandee, CultureInfo systeme)
    {
        var code = string.IsNullOrEmpty(demandee) ? systeme.TwoLetterISOLanguageName : demandee.ToLowerInvariant();
        return CultureInfo.GetCultureInfo(Prises.Contains(code) ? code : Prises[0]);
    }
}
