using Avalonia;
using Persienne.Core;

namespace Persienne.Gui;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppliquerLangue(); // avant tout chargement de texte
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>PERSIENNE_LANGUE, sinon la langue choisie dans les Réglages, sinon celle du système.</summary>
    internal static void AppliquerLangue() => Langue.Appliquer(LangueChoisie.Lire());

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
