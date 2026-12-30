using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>
/// Le menu des thèmes. L'application est partagée par tous les tests : un test qui change de thème rétablit le bleu
/// clair lui-même, car Dispose n'est pas appelé sur le fil de l'interface.
/// </summary>
public sealed class ThemeTests : BancDeFenetre, IDisposable
{
    private readonly string _fichier = Themes.Fichier;

    public ThemeTests() => Themes.Fichier = Path.Combine(Dossier, "reglages", "theme");

    public new void Dispose()
    {
        Themes.Fichier = _fichier;
        base.Dispose();
    }

    private static void Cliquer(Window fenetre, Control controle)
    {
        var centre = controle.TranslatePoint(new Point(controle.Bounds.Width / 2, controle.Bounds.Height / 2), fenetre)!.Value;
        fenetre.MouseDown(centre, MouseButton.Left);
        fenetre.MouseUp(centre, MouseButton.Left);
        Stabiliser();
    }

    private static Color Barre(FenetrePrincipale fenetre) => ((ISolidColorBrush)fenetre.BarreOutils.Background!).Color;

    [AvaloniaFact]
    public void Theme_menu_recolours_the_window_and_remembers_the_choice()
    {
        try
        {
            var fenetre = new FenetrePrincipale();
            fenetre.Show();
            Stabiliser();
            Assert.Equal(ThemeVariant.Light, Application.Current!.RequestedThemeVariant);
            Assert.Equal(Color.Parse("#2B4BA0"), Barre(fenetre));

            Cliquer(fenetre, fenetre.BoutonTheme);
            Assert.Equal((true, true), (fenetre.ThemeBleu.IsChecked, fenetre.ModeClair.IsChecked));
            Cliquer(fenetre, fenetre.ThemeOlivier);
            Assert.Equal(Color.Parse("#465C32"), Barre(fenetre));
            Cliquer(fenetre, fenetre.ModeSombre);

            Assert.Equal(Color.Parse("#2F4122"), Barre(fenetre));
            Assert.Equal((true, false, true), (fenetre.ThemeOlivier.IsChecked, fenetre.ThemeBleu.IsChecked, fenetre.ModeSombre.IsChecked));
            Assert.Equal(Themes.OlivierSombre, Themes.Lire());
        }
        finally
        {
            Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        }
    }

    [AvaloniaFact]
    public void Missing_or_unknown_saved_theme_gives_the_default()
    {
        Assert.Equal(ThemeVariant.Light, Themes.Lire());

        Themes.Enregistrer(Themes.ArdoiseClair);
        File.WriteAllText(Themes.Fichier, "Fuchsia");

        Assert.Equal(ThemeVariant.Light, Themes.Lire());
    }

    [AvaloniaFact]
    public void Theme_is_applied_even_when_it_cannot_be_saved()
    {
        try
        {
            var obstacle = Path.Combine(Dossier, "obstacle");
            File.WriteAllText(obstacle, "un fichier là où il faudrait un dossier");
            Themes.Fichier = Path.Combine(obstacle, "theme");
            var fenetre = new FenetrePrincipale();
            fenetre.Show();
            Stabiliser();

            Cliquer(fenetre, fenetre.BoutonTheme);
            Cliquer(fenetre, fenetre.ThemeContraste);

            Assert.Equal(Themes.ContrasteClair, Application.Current!.RequestedThemeVariant);
            Assert.Contains("n'a pas pu être enregistré", fenetre.Message.Text);
        }
        finally
        {
            Application.Current!.RequestedThemeVariant = ThemeVariant.Light;
        }
    }
}
