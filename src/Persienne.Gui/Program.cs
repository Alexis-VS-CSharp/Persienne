using Avalonia;
using Persienne.Core;

namespace Persienne.Gui;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        Langue.Appliquer();
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
}
