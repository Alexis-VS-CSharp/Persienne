using System.Resources;
using Avalonia.Markup.Xaml;

namespace Persienne.Gui;

/// <summary>Les libellés de Textes.resx (anglais) et de ses traductions, dans la langue choisie par <c>Langue</c>.</summary>
internal static class Textes
{
    private static readonly ResourceManager Ressources = new(typeof(Textes));

    public static string Lire(string cle) =>
        Ressources.GetString(cle) ?? throw new InvalidOperationException($"Texte « {cle} » absent de Textes.resx.");

    public static string Formater(string cle, params object?[] valeurs) => string.Format(Lire(cle), valeurs);
}

/// <summary>Le même texte depuis le XAML : <c>{local:T Cle}</c>.</summary>
public sealed class TExtension(string cle) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) => Textes.Lire(cle);
}
