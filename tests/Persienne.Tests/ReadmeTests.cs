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

    [Theory]
    [InlineData("README.md", "en-us")]
    [InlineData("README.fr.md", "fr")]
    [InlineData("README.de.md", "de")]
    [InlineData("README.nl.md", "nl")]
    [InlineData("README.es.md", "es")]
    public void Every_readme_offers_the_store_badge_before_the_direct_downloads(string fichier, string langue)
    {
        var texte = Lire(fichier);
        var bouton = texte.IndexOf("<a href=\"https://apps.microsoft.com/detail/9nw4k8wnr379\">", StringComparison.Ordinal);
        var versions = texte.IndexOf("/releases>", StringComparison.Ordinal);

        Assert.True(bouton >= 0 && bouton < versions, $"{fichier} : pas de bouton Microsoft Store avant les téléchargements.");
        Assert.Contains($"src=\"https://get.microsoft.com/images/{langue}%20dark.svg\"", texte);
    }

    // GitHub fait de « height » un simple plafond (height: auto) : le badge restait à sa taille
    // d'origine, 44 px de haut, flou. Seule « width » l'agrandit. Le badge allemand est plus large.
    [Theory]
    [InlineData("README.md", 234)]
    [InlineData("README.fr.md", 234)]
    [InlineData("README.de.md", 266)]
    [InlineData("README.nl.md", 234)]
    [InlineData("README.es.md", 234)]
    public void The_store_badge_is_enlarged_by_its_width(string fichier, int largeur)
    {
        var image = Regex.Match(Lire(fichier), "<img src=\"https://get\\.microsoft\\.com/[^>]*>").Value;

        Assert.Contains($"width=\"{largeur}\"", image);
        Assert.DoesNotContain("height=", image);
    }

    [Theory]
    [InlineData("README.md", "From the Microsoft Store")]
    [InlineData("README.fr.md", "Depuis le Microsoft Store")]
    [InlineData("README.de.md", "Aus dem Microsoft Store")]
    [InlineData("README.nl.md", "Uit de Microsoft Store")]
    [InlineData("README.es.md", "Desde Microsoft Store")]
    public void No_readme_repeats_the_store_button_in_a_section_of_its_own(string fichier, string titre) =>
        Assert.DoesNotContain($"# {titre}", Lire(fichier));

    /// <summary>Cibles des liens Markdown, et des attributs src et srcset de la bannière.</summary>
    private static IEnumerable<string> Liens(string texte) =>
        Regex.Matches(texte, @"\]\(([^)\s]+)\)|(?:src|srcset)=""([^""]+)""")
            .Select(t => t.Groups[1].Success ? t.Groups[1].Value : t.Groups[2].Value);

    /// <summary>L'ancre que GitHub donne à un titre : minuscules, ponctuation retirée, tirets.</summary>
    private static string Ancre(string titre) =>
        Regex.Replace(titre.ToLowerInvariant(), @"[^\p{L}\p{N}_\- ]", "").Replace(' ', '-');

    private static string Lire(string fichier) => File.ReadAllText(Path.Combine(ConfidentialiteTests.Racine(), fichier));
}
