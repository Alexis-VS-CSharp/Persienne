using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

public class ReadmeTests
{
    private static readonly string[] Fichiers =
        ["README.md", "README.fr.md", "README.de.md", "README.nl.md", "README.es.md"];

    [Fact]
    public void Every_readme_links_to_the_four_others()
    {
        foreach (var fichier in Fichiers)
        {
            var liens = Liens(Lire(fichier)).ToList();
            foreach (var autre in Fichiers.Where(f => f != fichier))
                Assert.True(liens.Contains(autre), $"{fichier} ne renvoie pas vers {autre}.");
        }
    }

    [Fact]
    public void Every_relative_link_image_and_anchor_resolves()
    {
        foreach (var fichier in Fichiers)
        {
            var texte = Lire(fichier);
            var ancres = Regex.Matches(texte, "^#{1,6} (.+?)\r?$", RegexOptions.Multiline)
                .Select(t => Ancre(t.Groups[1].Value)).ToHashSet();
            foreach (var lien in Liens(texte).Where(l => !l.Contains("://")))
            {
                var existe = lien.StartsWith('#')
                    ? ancres.Contains(lien[1..])
                    : File.Exists(Path.Combine(ConfidentialiteTests.Racine(), lien));
                Assert.True(existe, $"{fichier} : le lien « {lien} » n'aboutit pas.");
            }
        }
    }

    /// <summary>Cibles des liens Markdown, et des attributs src et srcset de la bannière.</summary>
    private static IEnumerable<string> Liens(string texte) =>
        Regex.Matches(texte, @"\]\(([^)\s]+)\)|(?:src|srcset)=""([^""]+)""")
            .Select(t => t.Groups[1].Success ? t.Groups[1].Value : t.Groups[2].Value);

    /// <summary>L'ancre que GitHub donne à un titre : minuscules, ponctuation retirée, tirets.</summary>
    private static string Ancre(string titre) =>
        Regex.Replace(titre.ToLowerInvariant(), @"[^\p{L}\p{N}_\- ]", "").Replace(' ', '-');

    private static string Lire(string fichier) => File.ReadAllText(Path.Combine(ConfidentialiteTests.Racine(), fichier));
}
