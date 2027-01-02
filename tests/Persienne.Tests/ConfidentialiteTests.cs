using System.Text.RegularExpressions;
using Xunit;

namespace Persienne.Tests;

/// <summary>CONFIDENTIALITE.md et ses traductions, suivis à la main.</summary>
public sealed class ConfidentialiteTests
{
    // L'anglais garde le nom sans suffixe : l'adresse de CONFIDENTIALITE.md est celle donnée au Store.
    private static readonly string[] Suffixes = ["", ".fr", ".de", ".nl", ".es"];

    public static TheoryData<string> Politiques => Documents("CONFIDENTIALITE");

    [Theory]
    [MemberData(nameof(Politiques))]
    public void Each_document_links_to_the_other_languages_and_its_own_readme(string document)
    {
        var parties = document.Split('.');
        var (nom, suffixe) = (parties[0], parties.Length == 3 ? "." + parties[1] : "");
        var texte = Lire(document);
        var liens = texte.Split('\n')[0];

        Assert.All(Suffixes.Where(s => s != suffixe), autre => Assert.Contains($"]({nom}{autre}.md)", liens));
        Assert.Contains($"[README](README{suffixe}.md)", texte);
    }

    // Publiés avec le dépôt : aucune adresse à collecter.
    [Theory]
    [MemberData(nameof(Politiques))]
    public void The_public_documents_carry_no_email_address(string document) =>
        Assert.DoesNotMatch(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+", Lire(document));

    private static TheoryData<string> Documents(string nom) => new(Suffixes.Select(s => $"{nom}{s}.md"));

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
