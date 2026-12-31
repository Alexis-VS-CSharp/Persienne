using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

/// <summary>GUIDE-STORE.md et CONFIDENTIALITE.md, suivis à la main : ils ne doivent pas s'écarter de la publication.</summary>
public sealed class GuideStoreTests
{
    [Fact]
    public void The_guide_names_what_the_workflow_reads_and_produces()
    {
        var workflow = Lire(".github", "workflows", "publication.yml");
        var guide = Lire("GUIDE-STORE.md");
        var variables = Regex.Matches(workflow, @"vars\.(STORE_\w+)").Select(m => m.Groups[1].Value).ToList();

        Assert.NotEmpty(variables);
        Assert.All(variables, variable => Assert.Contains($"`{variable}`", guide));
        foreach (var nom in new[] { "store-windows", "essai-store", "Persienne-windows-store.msixbundle" })
        {
            Assert.Contains(nom, workflow);
            Assert.Contains(nom, guide);
        }
    }

    // Publiés avec le dépôt : aucune adresse à collecter.
    [Theory]
    [InlineData("GUIDE-STORE.md")]
    [InlineData("CONFIDENTIALITE.md")]
    public void The_public_documents_carry_no_email_address(string document) =>
        Assert.DoesNotMatch(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+", Lire(document));

    private static string Lire(params string[] chemin) => File.ReadAllText(Path.Combine([Racine(), .. chemin]));

    internal static string Racine()
    {
        var racine = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(racine.FullName, "Persienne.slnx")))
        {
            racine = racine.Parent ?? throw new InvalidOperationException("Persienne.slnx introuvable au-dessus des tests.");
        }

        return racine.FullName;
    }
}
