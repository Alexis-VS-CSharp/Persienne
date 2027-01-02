using System.Globalization;
using Avalonia.Controls;
using Persienne.Core.Modele;
using Persienne.Ia;

namespace Persienne.Gui;

/// <summary>L'écran Réglages : il prend la place du document, qui reste tel qu'on l'a laissé.</summary>
public sealed partial class FenetrePrincipale
{
    private void PreparerReglages()
    {
        foreach (var langue in Langues.Children.OfType<RadioButton>())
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
        BoutonReglages.Click += (_, _) => OuvrirReglages();
        BoutonFermerReglages.Click += (_, _) => FermerReglages();
        BoutonDesinstaller.Click += async (_, _) => await DesinstallerAsync();
    }

    private void OuvrirReglages()
    {
        MontrerLangue();
        MontrerModele();
        MontrerMiseAJour();
        Reglages.IsVisible = true;
        Racine.IsVisible = false;
        // Le focus quitte le document caché, sinon Entrée dans la recherche l'analyserait encore.
        BoutonFermerReglages.Focus();
    }

    // Le choix enregistré, même s'il attend le prochain lancement ; sans choix, la langue en cours.
    private void MontrerLangue()
    {
        var code = LangueChoisie.Lire() ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        foreach (var langue in Langues.Children.OfType<RadioButton>())
        {
            langue.IsChecked = (string?)langue.Tag == code;
        }
    }

    private void MontrerModele()
    {
        var installe = ModeleInstalle();
        EtatModele.Text = Textes.Formater(installe ? "ModeleInstalle" : "ModeleAbsent", ModeleIa.Taille / 1_000_000);
        BoutonDesinstaller.IsEnabled = installe && !_occupe;
    }

    private async Task DesinstallerAsync()
    {
        if (_occupe)
        {
            return; // une détection ou un téléchargement se sert du modèle
        }

        Occuper(true);
        BoutonDesinstaller.IsEnabled = false;
        try
        {
            if (await ConfirmerDesinstallation())
            {
                await Task.Run(DesinstallerModele);
                Informer(Textes.Lire("Desinstallee"));
            }
        }
        catch (PersienneException e)
        {
            Signaler(e.Message);
        }
        finally
        {
            Occuper(false);
            MontrerModele();
            BoutonFermerReglages.Focus();
        }
    }

    private Task<bool> DemanderDesinstallation() => Demander(
        Textes.Lire("DesinstallerTitre"),
        Textes.Formater("DesinstallerQuestion", ModeleIa.Taille / 1_000_000),
        Textes.Lire("DesinstallerBouton"),
        Textes.Lire("Conserver"),
        danger: true);

    private void FermerReglages()
    {
        Racine.IsVisible = true;
        Reglages.IsVisible = false;
        BoutonReglages.Focus();
    }
}
