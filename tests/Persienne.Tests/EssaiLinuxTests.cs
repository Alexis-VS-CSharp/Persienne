using System.Diagnostics;
using Xunit;

namespace Persienne.Tests;

public sealed class TheorieSousLinuxAttribute : TheoryAttribute
{
    public TheorieSousLinuxAttribute()
    {
        if (!OperatingSystem.IsLinux())
        {
            Skip = "Script propre au job Linux de la publication.";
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
        Outil("docker", """case $1 in run) echo conteneur ;; inspect) echo true ;; esac""");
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

        var racine = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(racine.FullName, "Persienne.slnx")))
        {
            racine = racine.Parent!;
        }

        var lancement = new ProcessStartInfo("bash") { RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in new[] { Path.Combine(racine.FullName, "packaging/linux/essayer.sh"), "deb", "image", _dossier })
        {
            lancement.ArgumentList.Add(argument);
        }

        lancement.Environment["PATH"] = $"{_dossier}:{Environment.GetEnvironmentVariable("PATH")}";
        lancement.Environment["TITRE"] = titre;

        using var processus = Process.Start(lancement)!;
        var sortie = processus.StandardOutput.ReadToEndAsync();
        var erreur = processus.StandardError.ReadToEndAsync();
        await processus.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(1));

        var journal = await sortie + await erreur;
        Assert.True(processus.ExitCode == attendu, journal);
        // Un échec doit montrer ce que le serveur X voyait, sinon le journal de GitHub n'apprend rien.
        Assert.Equal(attendu != 0, journal.Contains($"arbre des fenêtres : {titre}"));
    }

    private void Outil(string nom, string script)
    {
        var chemin = Path.Combine(_dossier, nom);
        File.WriteAllText(chemin, $"#!/usr/bin/env bash\n{script}\n");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(chemin, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }
}
