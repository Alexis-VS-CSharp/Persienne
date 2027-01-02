using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Threading;
using Persienne.Core.Modele;

namespace Persienne.Gui;

/// <summary>Le téléchargement et l'installation d'une nouvelle version, depuis les Réglages et sur un clic seulement.</summary>
public sealed partial class FenetrePrincipale
{
    private (Installation Installation, FichierPublie Fichier)? _aInstaller;
    private bool _miseAJourInstallee; // il ne reste qu'à relancer

    // Le système, remplaçable par les tests, qui n'installent rien.
    internal Architecture Processeur { get; set; } = RuntimeInformation.ProcessArchitecture;

    internal Func<Task<Installation>> DetecterInstallation { get; set; }

    /// <summary>Lance un programme, attend sa fin et rend son code de sortie.</summary>
    internal Func<string, string[], Task<int>> Executer { get; set; } = async (programme, arguments) =>
    {
        using var processus = Process.Start(new ProcessStartInfo(programme, arguments))!;
        await processus.WaitForExitAsync();
        return processus.ExitCode;
    };

    /// <summary>Lance l'installeur de Windows sans l'attendre : il remplace l'application, qui se ferme.</summary>
    internal Action<string> DemarrerInstalleur { get; set; } = chemin => Process.Start(chemin).Dispose();

    /// <summary>La dernière mise à jour lancée.</summary>
    internal Task MiseAJourEnCours { get; private set; } = Task.CompletedTask;

    private Task<Installation> DetecterCetteInstallation() =>
        Installation.Detecter(OperatingSystem.IsWindows(), Executable, Environment.GetEnvironmentVariable, Executer);

    private void PreparerInstallation()
    {
        BoutonTelecharger.Click += (_, _) => MiseAJourEnCours = MettreAJourAsync();
    }

    /// <summary>Propose de télécharger le fichier de cette installation ; à défaut, la page des versions.</summary>
    private void Proposer(Installation installation, Publication publication)
    {
        var nom = installation.Fichier(Processeur);
        _aInstaller = publication.Fichiers.FirstOrDefault(f => f.Nom == nom) is { } fichier ? (installation, fichier) : null;
        BoutonTelecharger.IsVisible = _aInstaller is not null;
        BoutonPageVersions.IsVisible = _aInstaller is null;
        PrecisionZip.IsVisible = _aInstaller is not null && installation.Mode == ModeInstallation.WindowsZip;
        if (_aInstaller is { } choix)
        {
            BoutonTelecharger.Content = Textes.Formater("TelechargerInstaller", choix.Fichier.Taille / 1_000_000);
        }
    }

    private async Task MettreAJourAsync()
    {
        if (_occupe || ParLeStore || _aInstaller is not var (installation, fichier))
        {
            return;
        }

        Occuper(true);
        BloquerReglages(true);
        using var annulation = new CancellationTokenSource();
        _annulation = annulation;
        var fermer = false;
        try
        {
            var recu = Suivre(Textes.Lire("TelechargementVersion"));
            var chemin = await Task.Run(() => MiseAJour.Telecharger(fichier, recu, annulation.Token), annulation.Token);
            annulation.Token.ThrowIfCancellationRequested();

            // Plus rien à interrompre : une installation coupée en route abîmerait l'application.
            _annulation = null;
            Progression.IsVisible = false;
            Bandeau.Classes.Set("occupe", false);
            fermer = await InstallerAsync(installation, chemin);
        }
        catch (OperationCanceledException)
        {
            Informer(Textes.Lire("MiseAJourInterrompue"));
        }
        catch (PersienneException e)
        {
            Signaler(e.Message);
            BoutonPageVersions.IsVisible = true;
        }
        finally
        {
            _annulation = null;
            Progression.IsVisible = false;
            Bandeau.Classes.Set("occupe", false);
            Occuper(false);
            BloquerReglages(false); // après : l'état du bouton « Désinstaller » en dépend
            BoutonFermerReglages.Focus();
        }

        if (fermer)
        {
            _fermetureConfirmee = true;
            Dispatcher.UIThread.Post(Close);
        }
    }

    // Occuper() ne désactive que le document : les Réglages bloquent leurs propres boutons.
    private void BloquerReglages(bool bloques)
    {
        BoutonTelecharger.IsEnabled = BoutonRechercher.IsEnabled = BoutonFermerReglages.IsEnabled = !bloques;
        MontrerModele(); // « Désinstaller » suit déjà Occuper()
    }

    /// <summary>Installe le fichier vérifié ; vrai s'il faut maintenant fermer l'application.</summary>
    private async Task<bool> InstallerAsync(Installation installation, string chemin)
    {
        if (installation.Mode is ModeInstallation.Windows or ModeInstallation.WindowsZip)
        {
            if (PerteAVenir)
            {
                _enFermeture = true;
                var abandon = await ConfirmerPerte();
                _enFermeture = false;
                if (!abandon)
                {
                    Informer(Textes.Formater("MiseAJourReportee", chemin));
                    return false;
                }
            }

            try
            {
                DemarrerInstalleur(chemin);
                return true;
            }
            catch (Win32Exception e)
            {
                Signaler(Textes.Formater("MiseAJourEchouee", e.Message, chemin));
                return false;
            }
        }

        Informer(Textes.Lire("InstallationEnCours"));
        if (installation.Mode == ModeInstallation.AppImage)
        {
            try
            {
                await Task.Run(() => Remplacer(installation.AppImage!, chemin));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Signaler(Textes.Formater("MiseAJourEchouee", e.Message, chemin));
                return false;
            }
        }
        else
        {
            var (outil, commande) = installation.Mode == ModeInstallation.Deb ? ("/usr/bin/apt-get", "apt") : ("/usr/bin/dnf", "dnf");
            string? echec;
            try
            {
                var code = await Executer("/usr/bin/pkexec", [outil, "install", "-y", chemin]);
                echec = code == 0 ? null : Textes.Formater("CodeDeSortie", code);
            }
            catch (Win32Exception e)
            {
                echec = e.Message;
            }

            if (echec is not null)
            {
                Signaler(Textes.Formater("PaquetNonInstalle", echec, chemin, $"sudo {commande} install \"{chemin}\""));
                return false;
            }
        }

        _miseAJourInstallee = true;
        BoutonTelecharger.IsVisible = false;
        Informer(Textes.Lire("Relancez"), "succes");
        Repondre(Textes.Lire("Relancez"));
        try
        {
            File.Delete(chemin);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // La mise à jour est faite : un fichier resté là sera écrasé par le prochain téléchargement.
        }

        return false;
    }

    /// <summary>La copie se fait à côté, puis un renommage la met en place : l'AppImage n'est jamais à moitié écrite.</summary>
    private static void Remplacer(string appImage, string nouveau)
    {
        var provisoire = $"{appImage}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.Copy(nouveau, provisoire);
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(provisoire,
                    File.GetUnixFileMode(appImage) | UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute);
            }

            File.Move(provisoire, appImage, overwrite: true);
        }
        finally
        {
            File.Delete(provisoire); // sans effet après le renommage
        }
    }
}
