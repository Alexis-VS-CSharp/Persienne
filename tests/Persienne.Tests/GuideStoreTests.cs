using System.Text.RegularExpressions;
using System.Xml.Linq;
using Persienne.Ia;
using Xunit;

namespace Persienne.Tests;

/// <summary>GUIDE-STORE.md et CONFIDENTIALITE.md, suivis à la main : ils ne doivent pas s'écarter de la publication.</summary>
public sealed class GuideStoreTests
{
    // L'anglais garde le nom sans suffixe : l'adresse de CONFIDENTIALITE.md est celle donnée au Store.
    private static readonly string[] Suffixes = ["", ".fr", ".de", ".nl", ".es"];

    public static TheoryData<string> Guides => Documents("GUIDE-STORE");

    public static TheoryData<string> Politiques => Documents("CONFIDENTIALITE");

    [Theory]
    [MemberData(nameof(Guides))]
    public void Each_guide_names_what_the_workflow_reads_and_produces(string document)
    {
        var workflow = Lire(".github", "workflows", "publication.yml");
        var guide = Lire(document);
        var variables = Regex.Matches(workflow, @"vars\.(STORE_\w+)").Select(m => m.Groups[1].Value).ToList();

        Assert.NotEmpty(variables);
        Assert.All(variables, variable => Assert.Contains($"`{variable}`", guide));
        foreach (var nom in new[] { "store-windows", "essai-store", "Persienne-windows-store.msixbundle" })
        {
            Assert.Contains(nom, workflow);
            Assert.Contains(nom, guide);
        }
    }

    // Le paquet déclare cinq langues : Partner Center attend une fiche pour chacune.
    [Theory]
    [MemberData(nameof(Guides))]
    public void Each_guide_gives_a_store_listing_in_every_language(string document)
    {
        var guide = Lire(document);

        Assert.All(new[] { "en-US", "fr-FR", "de-DE", "nl-NL", "es-ES" }, langue =>
        {
            Assert.Contains($"`{langue}`", guide);
            Assert.Contains($"({langue})** — **Description**", guide);
            Assert.Contains($"({langue})** — **Additional license terms**", guide);
        });
    }

    // Les testeurs de Microsoft lisent l'anglais, et l'interface suit la langue de Windows : la note cite les libellés neutres.
    [Theory]
    [MemberData(nameof(Guides))]
    public void Each_guide_gives_testers_the_english_labels(string document)
    {
        var note = Regex.Match(Lire(document), @"```text\r?\n(No account needed\..*?)```", RegexOptions.Singleline).Groups[1].Value;
        var anglais = XDocument.Load(Path.Combine(Racine(), "src", "Persienne.Gui", "Textes.resx"))
            .Root!.Elements("data").ToDictionary(e => (string)e.Attribute("name")!, e => (string)e.Element("value")!);
        var attendus = new[] { "OuvrirBouton", "Rectangle", "ExporterCopie", "Detecter", "TelechargerBouton", "ValiderRelecture" }
            .Select(cle => string.Format(anglais[cle], ModeleIa.Taille / 1_000_000));

        // Tout ce qui est entre guillemets est un libellé, et chaque étape du parcours y est.
        Assert.Equal(attendus.Order(), Regex.Matches(note, "\"([^\"]+)\"").Select(m => m.Groups[1].Value).Distinct().Order());
        Assert.Contains("follows the Windows display language", note);
    }

    [Theory]
    [MemberData(nameof(Guides))]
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
    [MemberData(nameof(Guides))]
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
