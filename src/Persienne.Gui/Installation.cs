using System.Runtime.InteropServices;

namespace Persienne.Gui;

internal enum ModeInstallation
{
    /// <summary>Construction de développement ou copie inconnue : rien à installer, la page des versions reste.</summary>
    Autre,
    Store,
    Windows,
    WindowsZip,
    AppImage,
    Deb,
    Rpm,
}

/// <summary>Comment Persienne est installé, ce qui décide du fichier à télécharger pour le mettre à jour.</summary>
/// <param name="AppImage">Le fichier à remplacer, en mode AppImage seulement.</param>
internal sealed record Installation(ModeInstallation Mode, string? AppImage = null)
{
    /// <param name="variable">Lit une variable d'environnement.</param>
    /// <param name="executer">Lance un programme et rend son code de sortie.</param>
    public static async Task<Installation> Detecter(bool windows, string? executable, Func<string, string?> variable,
        Func<string, string[], Task<int>> executer)
    {
        if (executable is null)
        {
            return new(ModeInstallation.Autre);
        }

        if (MiseAJour.DuStore(executable))
        {
            return new(ModeInstallation.Store);
        }

        if (windows)
        {
            if (File.Exists(Path.Combine(Path.GetDirectoryName(executable)!, "unins000.exe")))
            {
                return new(ModeInstallation.Windows);
            }

            // La publication renomme Persienne.Gui.exe : une construction de développement garde ce nom.
            return new(Path.GetFileName(executable).Equals("Persienne.exe", StringComparison.OrdinalIgnoreCase)
                ? ModeInstallation.WindowsZip
                : ModeInstallation.Autre);
        }

        // APPIMAGE s'hérite d'un programme parent, lui-même une AppImage : sans la seconde condition, la mise à jour
        // écraserait son fichier.
        if (variable("APPIMAGE") is { Length: > 0 } appImage && variable("APPDIR") is { Length: > 0 } montage
            && executable.StartsWith(montage.TrimEnd('/') + "/", StringComparison.Ordinal))
        {
            return new(ModeInstallation.AppImage, appImage);
        }

        if (executable.StartsWith("/usr/lib/persienne/", StringComparison.Ordinal))
        {
            // Chemins absolus : un nom seul serait d'abord cherché dans le dossier courant, qui peut être celui d'un PDF reçu.
            if (await Reussit("/usr/bin/dpkg", "-S"))
            {
                return new(ModeInstallation.Deb);
            }

            if (await Reussit("/usr/bin/rpm", "-qf"))
            {
                return new(ModeInstallation.Rpm);
            }
        }

        return new(ModeInstallation.Autre);

        async Task<bool> Reussit(string programme, string option)
        {
            try
            {
                return await executer(programme, [option, executable]) == 0;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return false; // l'outil n'est pas là : ce n'est pas ce format
            }
        }
    }

    /// <summary>Le nom du fichier publié qui met cette installation à jour, ou nul s'il n'y en a pas.</summary>
    public string? Fichier(Architecture processeur)
    {
        var arch = processeur switch
        {
            Architecture.X64 => "x64",
            Architecture.Arm64 => "arm64",
            _ => null,
        };
        return arch is null ? null : Mode switch
        {
            ModeInstallation.Windows or ModeInstallation.WindowsZip => $"Persienne-windows-{arch}-setup.exe",
            ModeInstallation.AppImage => $"Persienne-linux-{arch}.AppImage",
            ModeInstallation.Deb => $"Persienne-linux-{arch}.deb",
            ModeInstallation.Rpm => $"Persienne-linux-{arch}.rpm",
            _ => null,
        };
    }
}
