using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>L'écran Réglages : son ouverture, la langue et la version. Les thèmes sont dans ThemeTests.</summary>
public sealed class ReglagesTests : BancDeFenetre, IDisposable
{
    private readonly string _fichier = LangueChoisie.Fichier;

    public ReglagesTests() => LangueChoisie.Fichier = Path.Combine(Dossier, "reglages", "langue");

    public new void Dispose()
    {
        LangueChoisie.Fichier = _fichier;
        base.Dispose();
    }

    private static void Cliquer(Button bouton)
    {
        bouton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Stabiliser();
    }

    private static void Choisir(RadioButton choix)
    {
        choix.BringIntoView();
        Stabiliser();
        var fenetre = (Window)TopLevel.GetTopLevel(choix)!;
        var centre = choix.TranslatePoint(new Point(choix.Bounds.Width / 2, choix.Bounds.Height / 2), fenetre)!.Value;
        fenetre.MouseDown(centre, MouseButton.Left);
        fenetre.MouseUp(centre, MouseButton.Left);
        Stabiliser();
    }

    private static RadioButton Langue(FenetrePrincipale fenetre, string code) =>
        fenetre.Langues.Children.OfType<RadioButton>().Single(l => (string?)l.Tag == code);

    private static string[] Cochees(FenetrePrincipale fenetre) =>
        fenetre.Langues.Children.OfType<RadioButton>().Where(l => l.IsChecked == true).Select(l => (string)l.Content!).ToArray();

    [AvaloniaFact]
    public void Settings_open_without_a_document_and_close_back_to_the_welcome()
    {
        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        Stabiliser();

        Cliquer(fenetre.BoutonReglages);
        Assert.True(fenetre.Reglages.IsEffectivelyVisible);
        Assert.False(fenetre.Accueil.IsEffectivelyVisible);
        Assert.Empty(fenetre.OwnedWindows); // dans la fenêtre principale, pas une autre

        Cliquer(fenetre.BoutonFermerReglages);
        Assert.False(fenetre.Reglages.IsEffectivelyVisible);
        Assert.True(fenetre.Accueil.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task Settings_leave_the_document_and_its_zones_untouched()
    {
        var fenetre = await Ouvrir(Lignes("camille@exemple.fr", "06 12 34 56 78"));
        Cliquer(fenetre.BoutonReperer);
        await fenetre.AnalyseEnCours;
        fenetre.Liste.SelectedIndex = 1;
        fenetre.Zoom = 3;
        fenetre.Defilement.Offset = new Vector(40, 120);
        Stabiliser();
        var zones = fenetre.Propositions.ToArray();
        var (choisie, defilement) = (fenetre.Choisie, fenetre.Defilement.Offset);
        Assert.Equal(2, zones.Length);

        // Le curseur était dans la recherche : ses touches ne doivent plus atteindre le document caché.
        fenetre.SaisieRecherche.Text = "camille";
        fenetre.SaisieRecherche.Focus();
        Cliquer(fenetre.BoutonReglages);
        Assert.False(fenetre.SaisieRecherche.IsEffectivelyVisible);
        foreach (var (touche, modificateur) in new[]
        {
            (PhysicalKey.Enter, RawInputModifiers.None), (PhysicalKey.Delete, RawInputModifiers.None),
            (PhysicalKey.Z, RawInputModifiers.Control), (PhysicalKey.Y, RawInputModifiers.Control),
            (PhysicalKey.S, RawInputModifiers.Control), (PhysicalKey.O, RawInputModifiers.Control),
        })
        {
            // Entrée sur le bouton qui a le focus fermerait les Réglages : on la donne à la section des langues.
            if (touche == PhysicalKey.Enter)
            {
                Langue(fenetre, "fr").Focus();
            }

            fenetre.KeyPressQwerty(touche, modificateur);
            fenetre.KeyReleaseQwerty(touche, modificateur);
            Stabiliser();
        }

        Assert.True(fenetre.Reglages.IsEffectivelyVisible);
        Assert.Equal(zones, fenetre.Propositions);
        Cliquer(fenetre.BoutonFermerReglages);

        Assert.True(fenetre.Lecture.IsEffectivelyVisible && fenetre.Panneau.IsEffectivelyVisible);
        Assert.Equal(zones, fenetre.Propositions);
        Assert.Equal((choisie, defilement), (fenetre.Choisie, fenetre.Defilement.Offset));

        // Une fois fermés, les raccourcis reprennent.
        fenetre.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
        Stabiliser();
        Assert.Empty(fenetre.Propositions);
    }

    [AvaloniaFact]
    public void Chosen_language_is_checked_saved_and_used_at_the_next_start()
    {
        var (avant, defaut) = (CultureInfo.CurrentUICulture, CultureInfo.DefaultThreadCurrentUICulture);
        var variable = Environment.GetEnvironmentVariable("PERSIENNE_LANGUE");
        try
        {
            Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", null);
            var fenetre = new FenetrePrincipale();
            fenetre.Show();
            Cliquer(fenetre.BoutonReglages);
            Assert.Equal(["Français"], Cochees(fenetre)); // sans choix, la langue en cours
            Assert.Equal(["English", "Français", "Deutsch", "Nederlands", "Español"],
                fenetre.Langues.Children.OfType<RadioButton>().Select(l => (string)l.Content!));

            Choisir(Langue(fenetre, "de"));

            Assert.Equal("de", LangueChoisie.Lire());
            Assert.Equal("fr", CultureInfo.CurrentUICulture.Name); // au prochain lancement seulement
            Cliquer(fenetre.BoutonFermerReglages);
            Cliquer(fenetre.BoutonReglages);
            Assert.Equal(["Deutsch"], Cochees(fenetre));

            Program.AppliquerLangue();
            Assert.Equal("de", CultureInfo.CurrentUICulture.Name);
            Assert.Equal("Einstellungen", Textes.Lire("Reglages"));

            Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", "nl");
            Program.AppliquerLangue();
            Assert.Equal("nl", CultureInfo.CurrentUICulture.Name);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", variable);
            CultureInfo.CurrentUICulture = avant;
            CultureInfo.DefaultThreadCurrentUICulture = defaut;
        }
    }

    [AvaloniaFact]
    public void Missing_or_unknown_saved_language_is_ignored()
    {
        Assert.Null(LangueChoisie.Lire());

        LangueChoisie.Enregistrer("es");
        Assert.Equal("es", LangueChoisie.Lire());
        File.WriteAllText(LangueChoisie.Fichier, "klingon");

        Assert.Null(LangueChoisie.Lire());
    }

    [AvaloniaFact]
    public void Language_that_cannot_be_saved_is_reported_and_not_checked()
    {
        var obstacle = Path.Combine(Dossier, "obstacle");
        File.WriteAllText(obstacle, "un fichier là où il faudrait un dossier");
        LangueChoisie.Fichier = Path.Combine(obstacle, "langue");
        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        Cliquer(fenetre.BoutonReglages);

        Choisir(Langue(fenetre, "es"));

        Assert.Contains("n’a pas pu être enregistrée", fenetre.Message.Text);
        Assert.Equal(["Français"], Cochees(fenetre));
    }

    [AvaloniaFact]
    public void Installed_version_is_shown_without_the_commit()
    {
        Assert.Equal("1.2.3", VersionInstallee.SansCommit("1.2.3+689a28d9e7ed"));
        Assert.Equal("1.2.3-beta", VersionInstallee.SansCommit("1.2.3-beta"));

        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        Cliquer(fenetre.BoutonReglages);

        Assert.Matches(@"^\d+\.\d+\.\d+[^+]*$", fenetre.NumeroVersion.Text);
    }
}
