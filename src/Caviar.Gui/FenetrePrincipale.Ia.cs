using Caviar.Core.Censure;
using Caviar.Core.Modele;
using Caviar.Ia;

namespace Caviar.Gui;

/// <summary>La détection des noms et adresses par l'IA, et la relecture qu'elle impose avant l'export.</summary>
public sealed partial class FenetrePrincipale
{
    private bool _relectureRequise; // l'IA est passée sur ce document
    private bool _relectureValidee; // la liste n'a pas changé depuis la validation
    private CancellationTokenSource? _annulation;

    // Les quatre accès au modèle, remplaçables par les tests, qui tournent sans lui.
    internal Func<bool> ModeleInstalle { get; set; } = () => ModeleIa.EstInstalle;

    internal Func<IProgress<double>, CancellationToken, Task> InstallerModele { get; set; } = ModeleIa.Installer;

    internal Func<DocumentPdf, IProgress<double>, CancellationToken, IReadOnlyList<Proposition>> DetecterIa { get; set; } =
        (document, progres, annulation) =>
        {
            using var detecteur = DetecteurIa.Ouvrir("relancez la détection : Caviar proposera de le télécharger");
            return detecteur.Detecter(document, progres, annulation);
        };

    /// <summary>L'accord explicite avant le seul accès réseau de l'application.</summary>
    internal Func<Task<bool>> ConfirmerTelechargement { get; set; }

    private bool RelectureAttendue => _relectureRequise && !_relectureValidee;

    private async Task DetecterNomsAsync()
    {
        if (_occupe || _document is not { } document)
        {
            return;
        }

        Occuper(true);
        using var annulation = new CancellationTokenSource();
        _annulation = annulation;
        try
        {
            if (!ModeleInstalle())
            {
                if (!await ConfirmerTelechargement())
                {
                    Informer("Le modèle d'IA n'a pas été téléchargé : la détection n'a pas eu lieu.");
                    return;
                }

                var recu = Suivre("Téléchargement du modèle d'IA…");
                await Task.Run(() => InstallerModele(recu, annulation.Token), annulation.Token);
            }

            var progres = Suivre("Détection des noms et adresses…");
            var (trouvees, sansTexte) = await Task.Run(
                () => (DetecterIa(document, progres, annulation.Token), PagesSansTexte(document)), annulation.Token);
            annulation.Token.ThrowIfCancellationRequested(); // interrompue trop tard pour que le détecteur le voie

            _relectureRequise = true;
            _relectureValidee = false;
            var ajoutees = Ajouter(trouvees);
            Actualiser(); // rien d'ajouté n'empêche pas de devoir relire
            Informer($"{Bilan(trouvees.Count, ajoutees, "Aucun nom ni adresse détecté.", sansTexte)} Relisez avant d'exporter.");
        }
        catch (OperationCanceledException)
        {
            Informer("Détection interrompue : rien n'a été ajouté.");
        }
        catch (CaviarException e)
        {
            Signaler(e.Message);
        }
        catch (Exception e)
        {
            Signaler($"La détection par IA a échoué, rien n'a été ajouté : {e.Message}");
        }
        finally
        {
            _annulation = null;
            Progression.IsVisible = false;
            Occuper(false);
        }
    }

    /// <summary>Montre une étape et rend de quoi la faire avancer, de 0 à 1.</summary>
    private Progress<double> Suivre(string etape)
    {
        Informer(etape);
        Progression.IsVisible = true;
        Avancement.Value = 0;
        Avancement.IsIndeterminate = true; // jusqu'à la première nouvelle : connexion, chargement du modèle
        return new Progress<double>(part =>
        {
            Avancement.IsIndeterminate = false;
            Avancement.Value = part;
        });
    }

    private Task<bool> DemanderTelechargement() => Demander(
        "Télécharger le modèle d'IA",
        $"La détection des noms et adresses a besoin d'un modèle d'IA d'environ {ModeleIa.Taille / 1_000_000} Mo, "
        + "à télécharger une seule fois depuis huggingface.co. Vos documents ne sont jamais envoyés : "
        + "la détection se fait entièrement sur cet ordinateur.",
        "Télécharger",
        "Pas maintenant");

    private void Valider()
    {
        _relectureValidee = true;
        Informer("Relecture validée : vous pouvez exporter la copie censurée.");
        Actualiser();
    }

    private void ActualiserRelecture()
    {
        Relecture.IsVisible = _relectureRequise;
        BoutonValider.IsEnabled = RelectureAttendue;
        ConsigneRelecture.Text = RelectureAttendue
            ? "Relisez avant d'exporter : les lignes cochées seront censurées. "
              + "Ajoutez ce qui manque (sélection, rectangle, recherche)."
            : "Relecture validée. Tout changement de la liste demandera une nouvelle validation.";
    }
}
