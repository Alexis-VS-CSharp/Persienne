using System.Diagnostics;
using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

public sealed class TheorieSousLinuxAttribute : TheoryAttribute
{
    public TheorieSousLinuxAttribute()
    {
        if (!OperatingSystem.IsLinux())
        {
            Skip = "Ces essais de script, avec de faux outils, ne tournent que sous Linux.";
        }
    }
}

/// <summary>packaging/linux/essayer.sh, avec de faux docker, Xvfb et xdotool.</summary>
public sealed class EssaiLinuxTests : IDisposable
{
    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-essai-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [TheorieSousLinux]
    [InlineData("Persienne", 0)]
    [InlineData("Caviar", 1)]
    public async Task The_trial_succeeds_only_when_the_Persienne_window_is_open(string titre, int attendu)
    {
        var (code, journal) = await Essayer(titre, "deb");

        Assert.True(code == attendu, journal);
        // Un échec doit montrer ce que le serveur X voyait, sinon le journal de GitHub n'apprend rien.
        Assert.Equal(attendu != 0, journal.Contains($"arbre des fenêtres : {titre}"));
    }

    // Sans architecture, c'est le x64 : le faux docker garde la commande qu'il aurait exécutée dans le conteneur.
    [TheorieSousLinux]
    [InlineData("deb", null, "Persienne-linux-x64.deb")]
    [InlineData("rpm", "x64", "Persienne-linux-x64.rpm")]
    [InlineData("deb", "arm64", "Persienne-linux-arm64.deb")]
    [InlineData("rpm", "arm64", "Persienne-linux-arm64.rpm")]
    [InlineData("appimage", "arm64", "Persienne-linux-arm64.AppImage")]
    public async Task The_trial_installs_the_package_of_the_requested_architecture(string format, string? architecture, string paquet)
    {
        var (code, journal) = await Essayer("Persienne", format, architecture);

        Assert.True(code == 0, journal);
        var commande = File.ReadAllText(Path.Combine(_dossier, "commande"));
        Assert.Contains($"/paquets/{paquet}", commande);
        Assert.All(Regex.Matches(commande, @"Persienne-linux-[\w.]+"), nom => Assert.Equal(paquet, nom.Value));
    }

    [TheorieSousLinux]
    [InlineData("armhf")]
    [InlineData("")]
    public async Task The_trial_refuses_an_unknown_architecture(string architecture)
    {
        var (code, journal) = await Essayer("Persienne", "deb", architecture);

        Assert.True(code == 2, journal);
        Assert.Contains($"« {architecture} » inconnue", journal);
    }

    private async Task<(int Code, string Journal)> Essayer(string titre, string format, string? architecture = null)
    {
        Outil("docker", """case $1 in run) printf '%s\n' "$@" > "$(dirname "$0")/commande"; echo conteneur ;; inspect) echo true ;; esac""");
        Outil("Xvfb", "");
        Outil("sleep", "");
        Outil("xwininfo", "echo \"arbre des fenêtres : $TITRE\"");
        // Comme le vrai : les options s'arrêtent au motif, et ce qui le suit est lu comme une autre commande.
        Outil("xdotool", """
            commande=$1
            shift
            if [ "$commande" = getwindowname ]; then echo "$TITRE"; exit 0; fi
            champs=
            while [[ ${1-} == --* ]]; do champs+=" $1"; shift; done
            motif=$1
            shift
            if [ $# -gt 0 ]; then echo "xdotool: Unknown command: $1" >&2; exit 1; fi
            if [[ $champs == *--name* && ! $TITRE =~ $motif ]]; then exit 1; fi
            if [[ $champs == *--class* && ! Persienne.Gui =~ $motif ]]; then exit 1; fi
            echo 512
            """);

        string[] arguments = [format, "image", _dossier];

        return await Lancer(
            _dossier,
            "packaging/linux/essayer.sh",
            architecture is null ? arguments : [.. arguments, architecture],
            new() { ["TITRE"] = titre });
    }

    private void Outil(string nom, string script) => Ecrire(Path.Combine(_dossier, nom), script);

    /// <summary>Un faux programme : un script bash, exécutable.</summary>
    internal static void Ecrire(string chemin, string script)
    {
        File.WriteAllText(chemin, $"#!/usr/bin/env bash\n{script}\n");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(chemin, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    /// <summary>Lance un script du dépôt, les faux programmes de « outils » passant avant les vrais.</summary>
    internal static async Task<(int Code, string Journal)> Lancer(
        string outils, string script, string[] arguments, Dictionary<string, string> environnement)
    {
        var racine = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(racine.FullName, "Persienne.slnx")))
        {
            racine = racine.Parent!;
        }

        var lancement = new ProcessStartInfo("bash") { RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in (string[])[Path.Combine(racine.FullName, script), .. arguments])
        {
            lancement.ArgumentList.Add(argument);
        }

        lancement.Environment["PATH"] = $"{outils}:{Environment.GetEnvironmentVariable("PATH")}";
        foreach (var (nom, valeur) in environnement)
        {
            lancement.Environment[nom] = valeur;
        }

        using var processus = Process.Start(lancement)!;
        var sortie = processus.StandardOutput.ReadToEndAsync();
        var erreur = processus.StandardError.ReadToEndAsync();
        await processus.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(1));

        return (processus.ExitCode, await sortie + await erreur);
    }
}
