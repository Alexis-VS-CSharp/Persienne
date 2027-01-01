using System.Globalization;
using Avalonia.Controls;

namespace Persienne.Gui;

/// <summary>L'écran Réglages : il prend la place du document, qui reste tel qu'on l'a laissé.</summary>
public sealed partial class FenetrePrincipale
{
    private void PreparerReglages()
    {
        var langues = Langues.Children.OfType<RadioButton>().ToList();

        // Le choix enregistré, même s'il attend le prochain lancement ; sans choix, la langue en cours.
        void MontrerLangue()
        {
            var code = LangueChoisie.Lire() ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            langues.ForEach(l => l.IsChecked = (string?)l.Tag == code);
        }

        foreach (var langue in langues)
        {
            langue.Click += (_, _) =>
            {
                try
                {
                    LangueChoisie.Enregistrer((string)langue.Tag!);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    Signaler(Textes.Formater("LangueNonEnregistree", LangueChoisie.Fichier, e.Message));
                    MontrerLangue(); // rien ne changera au prochain lancement : la coche revient en arrière
                }
            };
        }

        NumeroVersion.Text = VersionInstallee.Numero;
        BoutonReglages.Click += (_, _) =>
        {
            MontrerLangue();
            Reglages.IsVisible = true;
            Racine.IsVisible = false;
            // Le focus quitte le document caché, sinon Entrée dans la recherche l'analyserait encore.
            BoutonFermerReglages.Focus();
        };
        BoutonFermerReglages.Click += (_, _) => FermerReglages();
    }

    private void FermerReglages()
    {
        Racine.IsVisible = true;
        Reglages.IsVisible = false;
        BoutonReglages.Focus();
    }
}
