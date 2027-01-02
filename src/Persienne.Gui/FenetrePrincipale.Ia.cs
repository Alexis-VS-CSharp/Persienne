using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Persienne.Ia;

namespace Persienne.Gui;

/// <summary>La détection des noms et adresses par l'IA, et la relecture qu'elle impose avant l'export.</summary>
public sealed partial class FenetrePrincipale
{
    private bool _relectureRequise; // l'IA est passée sur ce document
    private bool _relectureValidee; // la liste n'a pas changé depuis la validation
    private CancellationTokenSource? _annulation;

    // Les accès au modèle, remplaçables par les tests, qui tournent sans lui.
    internal Func<bool> ModeleInstalle { get; set; } = () => ModeleIa.EstInstalle;

    internal Func<IProgress<double>, CancellationToken, Task> InstallerModele { get; set; } = ModeleIa.Installer;

    internal Action DesinstallerModele { get; set; } = ModeleIa.Desinstaller;

    internal Func<DocumentPdf, IProgress<double>, CancellationToken, IReadOnlyList<Proposition>> DetecterIa { get; set; } =
        (document, progres, annulation) =>
        {
            using var detecteur = DetecteurIa.Ouvrir(Textes.Lire("ConsigneIa"));
            return detecteur.Detecter(document, progres, annulation);
        };

    /// <summary>L'accord explicite avant le seul accès réseau de l'application.</summary>
    internal Func<Task<bool>> ConfirmerTelechargement { get; set; }

    /// <summary>La question posée avant de supprimer le modèle.</summary>
    internal Func<Task<bool>> ConfirmerDesinstallation { get; set; }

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
                    Informer(Textes.Lire("PasTelecharge"));
                    return;
                }

                var recu = Suivre(Textes.Lire("Telechargement"));
                await Task.Run(() => InstallerModele(recu, annulation.Token), annulation.Token);
            }

            var progres = Suivre(Textes.Lire("DetectionEnCours"));
            var (trouvees, sansTexte) = await Task.Run(
                () => (DetecterIa(document, progres, annulation.Token), PagesSansTexte(document)), annulation.Token);
            annulation.Token.ThrowIfCancellationRequested(); // interrompue trop tard pour que le détecteur le voie

            _relectureRequise = true;
            _relectureValidee = false;
            var ajoutees = Ajouter(trouvees);
            Actualiser(); // rien d'ajouté n'empêche pas de devoir relire
            Informer($"{Bilan(trouvees.Count, ajoutees, Textes.Lire("AucunNom"), sansTexte)} {Textes.Lire("RelisezSuite")}");
        }
        catch (OperationCanceledException)
        {
            Informer(Textes.Lire("Interrompue"));
        }
        catch (PersienneException e)
        {
            Signaler(e.Message);
        }
        catch (Exception e)
        {
            Signaler(Textes.Formater("DetectionEchouee", e.Message));
        }
        finally
        {
            _annulation = null;
            Progression.IsVisible = false;
            Bandeau.Classes.Set("occupe", false);
            Occuper(false);
        }
    }

    /// <summary>Montre une étape et rend de quoi la faire avancer, de 0 à 1.</summary>
    private Progress<double> Suivre(string etape)
    {
        Informer(etape);
        Progression.IsVisible = true;
        Bandeau.Classes.Set("occupe", true);
        HorsLigne.IsVisible = false;
        Avancement.Value = 0;
        Avancement.IsIndeterminate = true; // jusqu'à la première nouvelle : connexion, chargement du modèle
        return new Progress<double>(part =>
        {
            Avancement.IsIndeterminate = false;
            Avancement.Value = part;
        });
    }

    private Task<bool> DemanderTelechargement() => Demander(
        Textes.Lire("TelechargerTitre"),
        Textes.Formater("TelechargerQuestion", ModeleIa.Taille / 1_000_000),
        Textes.Formater("TelechargerBouton", ModeleIa.Taille / 1_000_000),
        Textes.Lire("PasMaintenant"));

    private void Valider()
    {
        _relectureValidee = true;
        Informer(Textes.Lire("RelectureValidee"));
        Actualiser();
    }
}
