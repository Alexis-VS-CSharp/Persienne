using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

/// <summary>Les langues de l'installeur, de l'entrée de menu Linux et des notes de version.</summary>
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
