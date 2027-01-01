using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Persienne.Gui;

public sealed class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime bureau)
        {
            RequestedThemeVariant = Themes.Lire();
            bureau.MainWindow = new FenetrePrincipale(bureau.Args);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
