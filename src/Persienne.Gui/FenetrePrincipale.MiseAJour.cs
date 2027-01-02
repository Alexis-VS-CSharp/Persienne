using Avalonia.Controls;

namespace Persienne.Gui;

/// <summary>
/// Les mises à jour : l'invitation du premier lancement, la vérification au lancement si elle est acceptée, la
/// recherche depuis les Réglages et l'annonce d'une version plus récente. Rien de tout cela pour la version du Store.
/// </summary>
public sealed partial class FenetrePrincipale
{
    /// <summary>Le programme en cours, qui dit s'il vient du Store ; remplaçable par les tests.</summary>
    internal string? Executable { get; set; } = Environment.ProcessPath;

    /// <summary>Ouvre une page dans le navigateur ; remplaçable par les tests.</summary>
    internal Func<Uri, Task<bool>> OuvrirPage { get; set; }

    /// <summary>La dernière recherche de version lancée.</summary>
    internal Task RechercheDeVersion { get; private set; } = Task.CompletedTask;

    private bool ParLeStore => MiseAJour.DuStore(Executable);

    private void PreparerMiseAJour()
    {
        BoutonRechercher.Click += (_, _) => RechercheDeVersion = RechercherAsync();
        BoutonAccepterVerification.Click += (_, _) =>
        {
            Invitation.IsVisible = false;
            EnregistrerAccord(true);
            RechercheDeVersion = VerifierEnSilenceAsync(); // accepté à l'instant, même si l'écriture a échoué
        };
        BoutonRefuserVerification.Click += (_, _) =>
        {
            Invitation.IsVisible = false;
            EnregistrerAccord(false);
        };
        // IsCheckedChanged et non Click : l'interrupteur se fait aussi glisser.
        VerifierAuLancement.IsCheckedChanged += (_, _) =>
        {
            var accord = VerifierAuLancement.IsChecked == true;
            if (accord == MiseAJour.Acceptee)
            {
                return; // l'écran montre le choix enregistré, il n'y a rien à écrire
            }

            Invitation.IsVisible = false; // la réponse est donnée ici
            if (!EnregistrerAccord(accord))
            {
                VerifierAuLancement.IsChecked = !accord;
            }
        };
        BoutonVoirMiseAJour.Click += (_, _) =>
        {
            OuvrirReglages();
            UpdateLayout(); // la section doit être placée avant qu'on y défile
            SectionMisesAJour.BringIntoView();
        };
        BoutonPageVersions.Click += async (_, _) =>
        {
            if (!await OuvrirPage(MiseAJour.Page))
            {
                Signaler(Textes.Formater("PageNonOuverte", MiseAJour.Page));
            }
        };
    }

    private void MiseAJourAuLancement()
    {
        if (ParLeStore)
        {
            return;
        }

        if (MiseAJour.Acceptee)
        {
            RechercheDeVersion = VerifierEnSilenceAsync();
        }
        else if (!MiseAJour.DejaProposee)
        {
            Invitation.IsVisible = true;
            try
            {
                MiseAJour.Enregistrer(false);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Rien à dire au lancement : la question reviendra la prochaine fois, et la réponse, elle, sera signalée.
            }
        }
    }

    private void MontrerMiseAJour()
    {
        var store = ParLeStore;
        MisesAJourStore.IsVisible = store;
        MisesAJourDirectes.IsVisible = !store;
        VerifierAuLancement.IsChecked = MiseAJour.Acceptee;
        BoutonTelecharger.IsEnabled = !_occupe;
    }

    private bool EnregistrerAccord(bool accord)
    {
        try
        {
            MiseAJour.Enregistrer(accord);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Signaler(Textes.Formater("ChoixNonEnregistre", MiseAJour.Fichier, e.Message));
            return false;
        }
    }

    /// <summary>Sans message d'échec : sans Internet, le lancement se passe comme d'habitude.</summary>
    private async Task VerifierEnSilenceAsync()
    {
        // Hors du fil d'interface : ni la fenêtre ni l'ouverture d'un PDF n'attendent le réseau.
        if (await Task.Run(MiseAJour.Derniere) is { } publication && MiseAJour.PlusRecente(publication.Version, VersionInstallee.Numero))
        {
            MontrerNouvelleVersion(publication, await Task.Run(DetecterInstallation));
        }
    }

    private async Task RechercherAsync()
    {
        BoutonRechercher.IsEnabled = false;
        Repondre(Textes.Lire("RechercheEnCours"));
        var publication = await Task.Run(MiseAJour.Derniere);
        var nouvelle = publication is not null && MiseAJour.PlusRecente(publication.Version, VersionInstallee.Numero);
        var installation = nouvelle ? await Task.Run(DetecterInstallation) : null;
        BoutonRechercher.IsEnabled = true;
        if (publication is null)
        {
            Repondre(Textes.Lire("VerificationImpossible"));
        }
        else if (installation is not null)
        {
            MontrerNouvelleVersion(publication, installation);
        }
        else
        {
            _aInstaller = null;
            Annonce.IsVisible = BoutonPageVersions.IsVisible = BoutonTelecharger.IsVisible = PrecisionZip.IsVisible = false;
            Repondre(Textes.Lire("AJour"));
        }
    }

    private void Repondre(string reponse)
    {
        ResultatRecherche.Text = reponse;
        ResultatRecherche.IsVisible = true;
    }

    private void MontrerNouvelleVersion(Publication publication, Installation installation)
    {
        if (_miseAJourInstallee)
        {
            Repondre(Textes.Lire("Relancez"));
            return;
        }

        var disponible = Textes.Formater("VersionDisponible", publication.Version);
        Repondre(disponible);
        TexteAnnonce.Text = disponible;
        Annonce.IsVisible = true;
        Proposer(installation, publication);
    }
}
