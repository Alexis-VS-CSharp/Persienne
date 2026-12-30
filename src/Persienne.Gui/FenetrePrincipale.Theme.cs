using Avalonia;
using Avalonia.Controls;

namespace Persienne.Gui;

/// <summary>Le menu des thèmes : la luminosité et le jeu de couleurs, appliqués à toute l'application.</summary>
public sealed partial class FenetrePrincipale
{
    private void PreparerChoixDuTheme()
    {
        RadioButton[] couleurs = [ThemeBleu, ThemeOlivier, ThemeGlycine, ThemeBasque, ThemeArdoise, ThemeContraste];
        ThemeVariantScope[] pastilles = [PastilleBleu, PastilleOlivier, PastilleGlycine, PastilleBasque, PastilleArdoise, PastilleContraste];

        // Le rang dans Themes.Toutes : deux par jeu de couleurs, le sombre en second.
        static int Courant() => Math.Max(0, Array.IndexOf(Themes.Toutes, Application.Current!.RequestedThemeVariant));

        void Montrer()
        {
            var (jeu, sombre) = (Courant() / 2, Courant() % 2);
            (ModeClair.IsChecked, ModeSombre.IsChecked) = (sombre == 0, sombre == 1);
            for (var i = 0; i < couleurs.Length; i++)
            {
                couleurs[i].IsChecked = i == jeu;
                pastilles[i].RequestedThemeVariant = Themes.Toutes[(2 * i) + sombre]; // à la luminosité en cours
            }
        }

        void Choisir(int jeu, int sombre)
        {
            var theme = Themes.Toutes[(2 * jeu) + sombre];
            Application.Current!.RequestedThemeVariant = theme;
            Montrer();
            try
            {
                Themes.Enregistrer(theme);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Signaler($"Le thème est appliqué, mais n'a pas pu être enregistré dans « {Themes.Fichier} » : {e.Message}");
            }
        }

        ((Flyout)BoutonTheme.Flyout!).Opening += (_, _) => Montrer();
        ModeClair.Click += (_, _) => Choisir(Courant() / 2, 0);
        ModeSombre.Click += (_, _) => Choisir(Courant() / 2, 1);
        for (var i = 0; i < couleurs.Length; i++)
        {
            var jeu = i;
            couleurs[i].Click += (_, _) => Choisir(jeu, Courant() % 2);
        }
    }
}
