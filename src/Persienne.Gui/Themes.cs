using Avalonia.Styling;

namespace Persienne.Gui;

/// <summary>Les six jeux de couleurs, chacun en clair et en sombre ; leurs valeurs sont dans App.axaml.</summary>
public static class Themes
{
    public static readonly ThemeVariant OlivierClair = new("OlivierClair", ThemeVariant.Light);
    public static readonly ThemeVariant OlivierSombre = new("OlivierSombre", ThemeVariant.Dark);
    public static readonly ThemeVariant GlycineClair = new("GlycineClair", ThemeVariant.Light);
    public static readonly ThemeVariant GlycineSombre = new("GlycineSombre", ThemeVariant.Dark);
    public static readonly ThemeVariant BasqueClair = new("BasqueClair", ThemeVariant.Light);
    public static readonly ThemeVariant BasqueSombre = new("BasqueSombre", ThemeVariant.Dark);
    public static readonly ThemeVariant ArdoiseClair = new("ArdoiseClair", ThemeVariant.Light);
    public static readonly ThemeVariant ArdoiseSombre = new("ArdoiseSombre", ThemeVariant.Dark);
    public static readonly ThemeVariant ContrasteClair = new("ContrasteClair", ThemeVariant.Light);
    public static readonly ThemeVariant ContrasteSombre = new("ContrasteSombre", ThemeVariant.Dark);

    /// <summary>Dans l'ordre du menu, le clair puis le sombre ; « Bleu volet », le thème par défaut, est Light et Dark.</summary>
    internal static readonly ThemeVariant[] Toutes =
    [
        ThemeVariant.Light, ThemeVariant.Dark, OlivierClair, OlivierSombre, GlycineClair, GlycineSombre,
        BasqueClair, BasqueSombre, ArdoiseClair, ArdoiseSombre, ContrasteClair, ContrasteSombre,
    ];

    /// <summary>Où le thème choisi est retenu ; remplaçable par les tests.</summary>
    internal static string Fichier { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
        "Persienne", "theme");

    internal static void Enregistrer(ThemeVariant theme)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Fichier)!);
        File.WriteAllText(Fichier, theme.Key.ToString());
    }

    /// <summary>Le thème retenu, ou le bleu clair : une préférence illisible n'empêche pas de démarrer.</summary>
    internal static ThemeVariant Lire()
    {
        try
        {
            var nom = File.ReadAllText(Fichier).Trim();
            return Array.Find(Toutes, t => t.Key.ToString() == nom) ?? ThemeVariant.Light;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return ThemeVariant.Light;
        }
    }
}
