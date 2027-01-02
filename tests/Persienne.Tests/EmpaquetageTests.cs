using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

/// <summary>L'installeur et l'entrée de menu Linux (association aux PDF, langues) et les notes de version.</summary>
public sealed class EmpaquetageTests
{
    [Fact]
    public void The_installer_follows_Windows_among_five_languages_English_first()
    {
        var installeur = Lire("packaging/windows/persienne.iss");

        Assert.Equal(
            ["en", "fr", "de", "nl", "es"],
            Regex.Matches(installeur, "^Name: \"(\\w+)\"; MessagesFile:", RegexOptions.Multiline).Select(m => m.Groups[1].Value));
        Assert.Contains("\nShowLanguageDialog=no\n", installeur);
        Assert.Contains("\nUsePreviousLanguage=no\n", installeur);
    }

    [Fact]
    public void The_Linux_menu_entry_is_commented_in_five_languages()
    {
        var entree = Lire("packaging/linux/persienne.desktop");

        Assert.Equal(
            ["Comment", "Comment[fr]", "Comment[de]", "Comment[nl]", "Comment[es]"],
            Regex.Matches(entree, @"^(Comment(\[\w+\])?)=.+$", RegexOptions.Multiline).Select(m => m.Groups[1].Value));
    }

    [Fact]
    public void The_Linux_menu_entry_opens_the_PDF_it_is_given_without_becoming_the_default()
    {
        var lignes = Lire("packaging/linux/persienne.desktop").Split('\n');

        Assert.Contains("Exec=persienne %f", lignes);
        Assert.Contains("MimeType=application/pdf;", lignes);
        // Le .deb, le .rpm et l'AppImage : la personne choisit elle-même son lecteur par défaut.
        Assert.All(
            ["persienne.desktop", "nfpm.yaml", "construire.sh"],
            fichier => Assert.DoesNotMatch("mimeapps|xdg-mime|xdg-settings", Lire($"packaging/linux/{fichier}")));
    }

    [Fact]
    public void The_installer_offers_Persienne_for_PDF_files_without_becoming_the_default()
    {
        var installeur = Lire("packaging/windows/persienne.iss");
        var cles = Regex.Matches(installeur, "^Root: HKA; Subkey: \"([^\"]+)\"(.*)$", RegexOptions.Multiline)
            .Select(m => (Cle: m.Groups[1].Value, Suite: m.Groups[2].Value))
            .ToList();

        Assert.Contains("\nChangesAssociations=yes\n", installeur);
        // Aucune entrée écrite autrement, que les vérifications ci-dessous ne verraient pas.
        Assert.Equal(Regex.Matches(installeur, "^Root:", RegexOptions.Multiline).Count, cles.Count);
        Assert.Contains(cles, c => c.Cle == @"Software\Classes\Persienne.pdf\shell\open\command"
            && c.Suite.Contains(@"ValueData: """"""{app}\Persienne.exe"""" """"%1"""""""));
        Assert.Contains(cles, c => c.Cle == @"Software\Classes\.pdf\OpenWithProgids"
            && c.Suite.Contains("ValueName: \"Persienne.pdf\"") && c.Suite.Contains("uninsdeletevalue"));
        Assert.Contains(cles, c => c.Cle == @"Software\Persienne\Capabilities\FileAssociations"
            && c.Suite.Contains("ValueName: \".pdf\"; ValueData: \"Persienne.pdf\""));
        Assert.Contains(cles, c => c.Cle == @"Software\RegisteredApplications"
            && c.Suite.Contains(@"ValueData: ""Software\Persienne\Capabilities""") && c.Suite.Contains("uninsdeletevalue"));
        // La valeur par défaut de .pdf, et le choix de la personne, restent intacts.
        Assert.DoesNotContain(cles, c => c.Cle.EndsWith(@"\.pdf", StringComparison.OrdinalIgnoreCase) || c.Cle.Contains("UserChoice"));
        // La désinstallation retire nos clés entières.
        Assert.All(
            [@"Software\Classes\Persienne.pdf", @"Software\Persienne\Capabilities"],
            cle => Assert.Contains(cles, c => c.Cle == cle && Regex.IsMatch(c.Suite, @"\buninsdeletekey\b")));
        // La description que Windows affiche est traduite dans les cinq langues de l'installeur.
        Assert.Equal(
            ["en", "fr", "de", "nl", "es"],
            Regex.Matches(installeur, @"^(\w\w)\.Description=.+$", RegexOptions.Multiline).Select(m => m.Groups[1].Value));
    }

    // Windows retient le nom lu au premier lancement, et le garde quand le programme est remplacé au même endroit.
    [Fact]
    public void The_installer_makes_Windows_forget_the_name_it_kept_from_an_older_version()
    {
        Assert.Contains(
            """
            Root: HKA; Subkey: "Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\MuiCache"; ValueType: none; ValueName: "{app}\Persienne.exe.FriendlyAppName"; Flags: deletevalue dontcreatekey
            """,
            Lire("packaging/windows/persienne.iss"));
    }

    [Fact]
    public void The_release_notes_say_everything_in_five_languages_English_first()
    {
        var publication = Lire(".github/workflows/publication.yml");
        var notes = Regex.Match(publication, @"cat > notes\.md <<FIN\n(.*?)\n +FIN\n", RegexOptions.Singleline).Groups[1].Value;

        var parties = notes.Split("<summary>");
        Assert.Equal(
            ["Français", "Deutsch", "Nederlands", "Español"],
            parties.Skip(1).Select(p => p[..p.IndexOf("</summary>", StringComparison.Ordinal)]));
        // Le heredoc n'est pas protégé : bash exécuterait ce qui est entre accents graves.
        Assert.DoesNotContain('`', notes);
        var fichiers = Regex.Matches(publication, @"^ +dist/(Persienne-\S+) \\$", RegexOptions.Multiline)
            .Select(m => m.Groups[1].Value)
            .ToList();
        Assert.Equal(10, fichiers.Count);
        foreach (var (partie, readme) in parties.Zip(["README.md", "README.fr.md", "README.de.md", "README.nl.md", "README.es.md"]))
        {
            Assert.All(fichiers, fichier => Assert.Contains(fichier, partie));
            Assert.All(
                ["sudo apt install", "sudo dnf install", "glibc 2.28", "uname -m", "AGPL v3", "/tree/$GITHUB_SHA", $"/blob/$GITHUB_SHA/{readme}"],
                attendu => Assert.Contains(attendu, partie));
        }
    }

    private static string Lire(string chemin)
    {
        var racine = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(racine.FullName, "Persienne.slnx")))
        {
            racine = racine.Parent!;
        }

        return File.ReadAllText(Path.Combine(racine.FullName, chemin)).ReplaceLineEndings("\n");
    }
}
