using System.Text.Json.Nodes;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Xunit;
using Path = System.IO.Path;

namespace Persienne.Tests;

/// <summary>La ligne de commande, lancée dans un vrai processus.</summary>
public sealed class CliTests : IDisposable
{
    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-cli-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [Fact]
    public async Task Censor_removes_words_sensitive_data_and_zones_and_keeps_the_rest()
    {
        var source = Pdf("Marc arrive au marché.", "Contact : jean@exemple.fr", "Code secret 4217", "Une ligne banale.");
        var origine = File.ReadAllBytes(source);
        var sortie = Chemin("copie.pdf");
        // La troisième ligne, comme sur un scan : seul un rectangle la désigne.
        var (code, _, erreur) = await Lancer(
            "censurer", source, "-o", sortie, "--mot", "marc", "--mot", "arrive", "--auto", "--zone", "1,40,126,200,18.5");

        Assert.True(code == 0, erreur);
        var texte = Texte(sortie);
        Assert.DoesNotContain("Marc", texte);
        Assert.DoesNotContain("arrive", texte);
        Assert.DoesNotContain("exemple", texte);
        Assert.DoesNotContain("4217", texte);
        Assert.Contains("au marché.", texte);
        Assert.Contains("Contact :", texte);
        Assert.Contains("Une ligne banale.", texte);
        Assert.Equal(origine, File.ReadAllBytes(source));
    }

    [Fact]
    public async Task Detect_writes_a_plan_and_censor_applies_only_accepted_and_added_entries()
    {
        var source = Pdf("Marc et Paul.", "Contact : jean@exemple.fr", "Code secret 4217");
        var plan = Chemin("plan.json");

        // « marc » deux fois : le doublon ne doit pas survivre au refus.
        var (code, _, erreur) = await Lancer("detecter", source, "--mot", "marc", "--mot", "Marc", "--mot", "Paul", "--auto", "-o", plan);

        Assert.True(code == 0, erreur);
        Assert.Equal([plan, source], Directory.GetFiles(_dossier).Order());
        var json = JsonNode.Parse(File.ReadAllText(plan))!;
        var propositions = json["propositions"]!.AsArray();
        Assert.Equal(["Marc", "Paul", "jean@exemple.fr"], propositions.Select(p => (string)p!["texte"]!));
        Assert.All(propositions, p => Assert.True((bool)p!["accepte"]!));
        Assert.Equal("Email", (string)propositions[2]!["categorie"]!);
        Assert.Equal(1, (int)propositions[0]!["zones"]![0]!["page"]!);

        propositions[1]!["accepte"] = false;
        propositions.Add(JsonNode.Parse(
            """{ "zones": [ { "page": 1, "rectangle": { "x": 40, "y": 126, "largeur": 200, "hauteur": 18 } } ] }"""));
        File.WriteAllText(plan, json.ToJsonString());
        var sortie = Chemin("copie.pdf");

        (code, _, erreur) = await Lancer("censurer", source, "--plan", plan, "-o", sortie);

        Assert.True(code == 0, erreur);
        var texte = Texte(sortie);
        Assert.DoesNotContain("Marc", texte);
        Assert.DoesNotContain("exemple", texte);
        Assert.DoesNotContain("4217", texte);
        Assert.Contains("Paul.", texte);
    }

    [Theory]
    [InlineData("censurer")]
    [InlineData("detecter")]
    public async Task Output_identical_to_the_input_is_refused(string commande)
    {
        var source = Pdf("Marc.");
        var origine = File.ReadAllBytes(source);

        var (code, _, erreur) = await Lancer(commande, source, "--mot", "Marc", "-o", Path.Combine(_dossier, ".", "source.pdf"));

        Assert.Equal(1, code);
        Assert.Contains(commande == "censurer" ? "jamais modifié" : "fichier JSON", erreur);
        Assert.Equal(origine, File.ReadAllBytes(source));
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [Theory]
    [InlineData("censurer")]
    [InlineData("detecter")]
    public async Task Output_reaching_the_input_through_a_linked_folder_is_refused(string commande)
    {
        // Sous Windows, créer un lien symbolique demande des droits que la machine de test peut ne pas avoir.
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var source = Pdf("Marc.");
        var origine = File.ReadAllBytes(source);
        var lien = Chemin("lien");
        Directory.CreateSymbolicLink(lien, _dossier);

        var (code, _, erreur) = await Lancer(commande, source, "--mot", "Marc", "-o", Path.Combine(lien, "source.pdf"));

        Assert.True(code == 1, erreur);
        Assert.Equal(origine, File.ReadAllBytes(source));
    }

    [Theory]
    [InlineData("censurer", "absent.pdf", null)]
    [InlineData("detecter", "absent.pdf", null)]
    [InlineData("censurer", "source.pdf", "absent.json")]
    public async Task Missing_file_is_reported_and_nothing_is_written(string commande, string document, string? plan)
    {
        var source = Pdf("Marc.");
        string[] quoi = plan is null ? ["--mot", "Marc"] : ["--plan", Chemin(plan)];

        var (code, _, erreur) = await Lancer([commande, Chemin(document), "-o", Chemin("sortie"), .. quoi]);

        Assert.Equal(1, code);
        Assert.Contains("vérifiez que le fichier existe", erreur);
        Assert.Contains("absent", erreur);
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [Theory]
    [InlineData("""{ "propositions": [ { "zones": [], "acepte": false } ] }""", "mal écrit")]
    [InlineData("""{ "propositions": [ }""", "mal écrit")]
    [InlineData("""{ "propositions": [ { "texte": "Marc" } ] }""", "incomplet")]
    [InlineData("null", "incomplet")]
    [InlineData("""{ "propositions": [ { "zones": [ { "page": 9 } ] } ] }""", "La page 9 n'existe pas")]
    public async Task Broken_plan_is_reported(string contenu, string message)
    {
        var source = Pdf("Marc.");
        var plan = Chemin("plan.json");
        File.WriteAllText(plan, contenu);

        var (code, _, erreur) = await Lancer("censurer", source, "--plan", plan, "-o", Chemin("copie.pdf"));

        Assert.Equal(1, code);
        Assert.Contains(message, erreur);
        Assert.False(File.Exists(Chemin("copie.pdf")));
    }

    [Theory]
    [InlineData("censurer")]
    [InlineData("detecter")]
    public async Task Nothing_to_censor_writes_nothing_and_says_so(string commande)
    {
        var source = Pdf("Une ligne banale.");

        var (code, _, erreur) = await Lancer(commande, source, "--mot", "Marc", "--auto", "-o", Chemin("sortie"));

        Assert.Equal(1, code);
        Assert.Contains("« Marc » est introuvable", erreur);
        Assert.Contains("Rien à censurer", erreur);
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [Theory]
    [InlineData("censurer a.pdf -o b.pdf", "quoi censurer")]
    [InlineData("detecter a.pdf -o b.json", "quoi détecter")]
    [InlineData("censurer a.pdf --auto", "-o <fichier>")]
    [InlineData("censurer -o b.pdf --auto", "Il manque le document")]
    [InlineData("censurer a.pdf c.pdf -o b.pdf --auto", "Un seul document")]
    [InlineData("censurer a.pdf -o b.pdf --mot", "Il manque une valeur")]
    [InlineData("censurer a.pdf -o b.pdf --zone 1,2,3,4", "Zone illisible")]
    [InlineData("censurer a.pdf -o b.pdf --tout", "Option non reconnue")]
    [InlineData("detecter a.pdf -o b.json --zone 1,2,3,4,5", "Option non reconnue")]
    [InlineData("effacer a.pdf", "Commande non reconnue")]
    public async Task Wrong_command_line_is_explained(string commande, string message)
    {
        var (code, _, erreur) = await Lancer(commande.Split(' '));

        Assert.Equal(2, code);
        Assert.Contains(message, erreur);
    }

    [Theory]
    [InlineData("en", "The original file is never modified.", "Unrecognised command", "Help: ")]
    [InlineData("fr", "Le fichier d'origine n'est jamais modifié.", "Commande non reconnue", "L'aide : ")]
    [InlineData("de", "Die Originaldatei wird nie ver", "Unbekannter Befehl", "Hilfe: ")]
    [InlineData("nl", "Het oorspronkelijke bestand wordt nooit gewijzigd.", "Onbekende opdracht", "Help: ")]
    [InlineData("es", "El archivo original nunca se modifica.", "Orden no reconocida", "Ayuda: ")]
    [InlineData("it", "The original file is never modified.", "Unrecognised command", "Help: ")]
    public async Task Help_and_usage_errors_follow_the_language_but_commands_and_options_do_not(
        string langue, string phrase, string erreurAttendue, string renvoi)
    {
        var (code, aide, _) = await IaTests.LancerEn(langue, null, "--help");

        Assert.Equal(0, code);
        // Les phrases cherchées dans l'aide évitent les accents : l'encodage de la console varie d'un système à l'autre.
        Assert.Contains(phrase.Split('é')[0], aide);
        Assert.All(
            [
                "persienne censurer ", "persienne detecter ", "persienne modele installer", "--mot ", "--auto", "--ia", "--zone ",
                "--plan ", " -o ", "\"accepte\": false",
                """{ "zones": [ { "page": 1, "rectangle": { "x": 50, "y": 60, "largeur": 120, "hauteur": 14 } } ] }""",
            ],
            invariant => Assert.Contains(invariant, aide));

        (code, _, var erreur) = await IaTests.LancerEn(langue, null, "effacer");

        Assert.Equal(2, code);
        Assert.Contains(erreurAttendue, erreur);
        Assert.Contains(renvoi, erreur);
        Assert.Contains("persienne --help", erreur);
    }

    private static Task<(int Code, string Sortie, string Erreur)> Lancer(params string[] arguments) =>
        IaTests.Lancer(null, arguments);

    private string Chemin(string nom) => Path.Combine(_dossier, nom);

    private static string Texte(string chemin) => DocumentPdf.Ouvrir(chemin).LireTexte(1).Texte;

    // Une page A4, une ligne tous les 40 points à partir du haut : la n-ième a sa base à 60 + 40 n.
    private string Pdf(params string[] lignes)
    {
        var chemin = Chemin("source.pdf");
        using var document = new PdfDocument(new PdfWriter(chemin));
        var canvas = new PdfCanvas(document.AddNewPage(PageSize.A4));
        var police = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        for (var i = 0; i < lignes.Length; i++)
        {
            canvas.BeginText().SetFontAndSize(police, 12)
                .MoveText(50, PageSize.A4.GetHeight() - 60 - 40 * i).ShowText(lignes[i]).EndText();
        }

        return chemin;
    }
}
