using System.Text.RegularExpressions;
using System.Xml.Linq;
using Persienne.Core;
using Xunit;

namespace Persienne.Tests;

/// <summary>Tous les .resx de src/, y compris ceux à venir : les cinq langues disent les mêmes choses.</summary>
public sealed class RessourcesTests
{
    private static readonly string Sources = Path.Combine(ConfidentialiteTests.Racine(), "src");

    [Fact]
    public void Every_key_exists_in_the_five_languages_with_the_same_placeholders()
    {
        // « Textes.fr.resx » et « Textes.resx » (l'anglais) forment un même groupe.
        var groupes = Directory.EnumerateFiles(Sources, "*.resx", SearchOption.AllDirectories)
            .Where(f => !Path.GetRelativePath(Sources, f).Split(Path.DirectorySeparatorChar).Any(d => d is "bin" or "obj"))
            .GroupBy(f => Regex.Replace(Path.GetRelativePath(Sources, f), @"(\.[a-z]{2}(-[A-Za-z]+)?)?\.resx$", ""))
            .ToList();
        var attendus = Langue.Prises.Select(code => code == Langue.Prises[0] ? ".resx" : $".{code}.resx").Order().ToList();
        var erreurs = new List<string>();

        Assert.Contains(groupes, g => g.Key.StartsWith("Persienne.Core", StringComparison.Ordinal));
        Assert.Contains(groupes, g => g.Key.StartsWith("Persienne.Ia", StringComparison.Ordinal));
        foreach (var groupe in groupes)
        {
            var presents = groupe.Select(f => Path.GetFileName(f)[Path.GetFileName(groupe.Key).Length..]).Order().ToList();
            if (!presents.SequenceEqual(attendus))
            {
                erreurs.Add($"{groupe.Key} : fichiers {string.Join(' ', presents)} au lieu de {string.Join(' ', attendus)}.");
                continue;
            }

            var fichiers = groupe.ToDictionary(f => Path.GetFileName(f), Textes);
            var neutre = fichiers[Path.GetFileName(groupe.Key) + ".resx"];
            foreach (var cle in fichiers.Values.SelectMany(t => t.Keys).Distinct())
            {
                foreach (var (nom, textes) in fichiers)
                {
                    if (!textes.TryGetValue(cle, out var valeur) || string.IsNullOrWhiteSpace(valeur))
                    {
                        erreurs.Add($"{nom} ({groupe.Key}) : « {cle} » manque ou est vide.");
                    }
                    else if (neutre.TryGetValue(cle, out var anglais) && Emplacements(valeur) != Emplacements(anglais))
                    {
                        erreurs.Add($"{nom} ({groupe.Key}) : « {cle} » a les emplacements [{Emplacements(valeur)}] au lieu de [{Emplacements(anglais)}].");
                    }
                }
            }
        }

        Assert.True(erreurs.Count == 0, string.Join('\n', erreurs));
    }

    /// <summary>Une clé mal tapée dans un message d'erreur rare ne se verrait qu'à l'exécution.</summary>
    [Theory]
    [InlineData("Persienne.Core")]
    [InlineData("Persienne")]
    [InlineData("Persienne.Ia")]
    [InlineData("Persienne.Gui")]
    public void Every_key_read_by_the_code_exists(string projet)
    {
        var dossier = Path.Combine(Sources, projet);
        var cles = Textes(Path.Combine(dossier, "Textes.resx"));
        var lues = Directory.EnumerateFiles(dossier, "*.cs", SearchOption.AllDirectories)
            .SelectMany(f => Regex.Matches(File.ReadAllText(f), @"Textes\.(?:Lire|Formater)\(\s*""(\w+)""").Select(m => m.Groups[1].Value))
            .Distinct()
            .ToList();

        Assert.NotEmpty(lues);
        Assert.All(lues, cle => Assert.Contains(cle, cles.Keys));
    }

    // Les entrées typées (images, fichiers) ne sont pas des textes à traduire.
    private static Dictionary<string, string> Textes(string fichier) => XDocument.Load(fichier).Root!
        .Elements("data")
        .Where(d => d.Attribute("type") is null && d.Attribute("mimetype") is null)
        .ToDictionary(d => d.Attribute("name")!.Value, d => d.Element("value")?.Value ?? "");

    /// <summary>Les numéros des {0}, {1}… d'un texte, sans compter les accolades doublées.</summary>
    private static string Emplacements(string texte) => string.Join(' ', Regex
        .Matches(texte.Replace("{{", "").Replace("}}", ""), @"\{(\d+)[^}]*\}")
        .Select(m => m.Groups[1].Value).Distinct().Order());
}
