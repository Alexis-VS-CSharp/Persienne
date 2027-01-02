using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Persienne.Ia;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Xunit;
using Path = System.IO.Path;

namespace Persienne.Tests;

/// <summary>Un test qui exige le modèle installé (« persienne modele installer ») : ignoré sans lui.</summary>
public sealed class FaitAvecModeleAttribute : FactAttribute
{
    public FaitAvecModeleAttribute()
    {
        if (!ModeleIa.EstInstalle)
        {
            Skip = $"Modèle d'IA absent : lancez « {ModeleIa.CommandeInstallation} ».";
        }
    }
}

public sealed class IaTests : IDisposable
{
    private const string Nom = "Marie Dupont";
    private const string Adresse = "12 rue de la Paix, 75002 Paris";
    private const string Banal = "La réunion annuelle a permis de présenter le budget et les travaux prévus cette année.";

    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-ia-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [Fact]
    public async Task Verified_download_installs_the_model()
    {
        var cible = Path.Combine(_dossier, "modele");

        await Installer(cible, "contenu", Empreinte("contenu"));

        Assert.Equal("contenu", File.ReadAllText(Path.Combine(cible, "b.bin")));
        Assert.Equal([cible], Directory.GetDirectories(_dossier));
    }

    [Fact]
    public async Task Download_with_a_wrong_hash_is_rejected_and_leaves_nothing()
    {
        // Le premier fichier est bon, le second non : rien ne doit rester.
        var cible = Path.Combine(_dossier, "modele");

        var erreur = await Assert.ThrowsAsync<PersienneException>(() => Installer(cible, "falsifié", Empreinte("contenu")));

        Assert.Contains("SHA-256", erreur.Message);
        Assert.Empty(Directory.GetFileSystemEntries(_dossier));
    }

    [Fact]
    public void Uninstall_removes_the_model_and_download_leftovers_but_nothing_else()
    {
        var modele = Path.Combine(_dossier, "revision");
        var reste = $"{modele}.{Guid.NewGuid():N}.tmp";
        var autres = new[] { $"{modele}.mes-notes.tmp", Path.Combine(_dossier, "autre-revision") };
        foreach (var dossier in autres.Append(modele).Append(reste))
        {
            Directory.CreateDirectory(dossier);
            File.WriteAllText(Path.Combine(dossier, "b.bin"), "contenu");
        }

        var reglages = Path.Combine(_dossier, "theme");
        File.WriteAllText(reglages, "sombre");

        ModeleIa.Desinstaller(modele);
        ModeleIa.Desinstaller(modele); // déjà désinstallé : sans effet

        Assert.Equal(autres.Append(reglages).Order(), Directory.GetFileSystemEntries(_dossier).Order());
        Assert.All(autres, d => Assert.True(File.Exists(Path.Combine(d, "b.bin"))));
    }

    [Fact]
    public void Uninstall_without_any_model_folder_does_nothing()
    {
        var parent = Path.Combine(_dossier, "jamais-cree");

        ModeleIa.Desinstaller(Path.Combine(parent, "revision"));

        Assert.False(Directory.Exists(parent));
    }

    [Fact]
    public void Uninstall_that_is_refused_says_why_and_keeps_the_model_whole()
    {
        var parent = Path.Combine(_dossier, "modeles");
        var modele = Path.Combine(parent, "revision");
        Directory.CreateDirectory(modele);
        var fichier = Path.Combine(modele, "b.bin");
        File.WriteAllText(fichier, "contenu");

        // Sous Windows, un fichier ouvert sans partage ; ailleurs, un dossier parent sans droit d'écriture.
        using var verrou = OperatingSystem.IsWindows() ? File.Open(fichier, FileMode.Open, FileAccess.Read, FileShare.None) : null;
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(parent, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        }

        try
        {
            var erreur = Assert.Throws<PersienneException>(() => ModeleIa.Desinstaller(modele));

            Assert.Contains(modele, erreur.Message);
            Assert.DoesNotContain("modele installer", erreur.Message);
            Assert.True(File.Exists(fichier));
        }
        finally
        {
            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(parent, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
        }
    }

    [Fact]
    public void Chunks_overlap_and_cover_every_word()
    {
        // Des mots de 1 à 16 jetons : les deux limites, en mots et en jetons, sont atteintes.
        var jetons = Enumerable.Range(0, 1000).Select(i => i < 500 ? 1 : 16).ToList();

        var morceaux = Decoupage.Morceaux(jetons).ToList();

        Assert.Equal(0, morceaux[0].Debut);
        Assert.Equal(jetons.Count, morceaux[^1].Fin);
        Assert.All(morceaux, m => Assert.True(m.Fin - m.Debut <= Decoupage.MotsMax
            && jetons.Skip(m.Debut).Take(m.Fin - m.Debut).Sum() <= Decoupage.JetonsMax));
        // Toute entité de 12 mots est entière et loin des coupures dans au moins un morceau.
        for (var premier = 0; premier + 11 < jetons.Count; premier++)
        {
            Assert.Contains(morceaux, m => premier >= m.Debut && premier + 11 < m.Fin
                && !Decoupage.ToucheUneCoupure(premier, premier + 11, m, jetons.Count));
        }
    }

    [Fact]
    public void Empty_text_has_no_chunk() => Assert.Empty(Decoupage.Morceaux([]));

    [Fact]
    public void Plan_is_readable_json_that_reads_back()
    {
        var chemin = Path.Combine(_dossier, "plan.json");
        var zone = new Zone(2, new RectanglePdf(1, 2, 3, 4));

        new PlanCensure("été.pdf", [new([zone], "Hélène", Categorie.Nom, Origine.Ia)]).Ecrire(chemin);

        var json = File.ReadAllText(chemin);
        Assert.Contains("\"texte\": \"Hélène\"", json);
        Assert.Contains("\"categorie\": \"Nom\"", json);
        Assert.DoesNotContain("droite", json);
        var lu = JsonSerializer.Deserialize<PlanCensure>(json, PlanCensure.Format)!;
        Assert.Equal(("été.pdf", zone), (lu.Document, Assert.Single(Assert.Single(lu.Propositions).Zones)));
    }

    [Fact]
    public async Task Detect_without_the_model_says_how_to_install_it()
    {
        var plan = Path.Combine(_dossier, "plan.json");

        var (code, _, erreur) = await Lancer(Path.Combine(_dossier, "vide"), "detecter", Pdf([Nom]), "--ia", "-o", plan);

        Assert.Equal(1, code);
        Assert.Contains("n'est pas installé", erreur);
        Assert.Contains("persienne modele installer", erreur);
        Assert.False(File.Exists(plan));
    }

    [Fact]
    public async Task Missing_model_message_and_its_instruction_are_translated()
    {
        var plan = Path.Combine(_dossier, "plan.json");

        var (code, _, erreur) = await LancerEn("de", Path.Combine(_dossier, "vide"), "detecter", Pdf([Nom]), "--ia", "-o", plan);

        Assert.NotEqual(0, code);
        Assert.Contains("Das KI-Modell ist nicht installiert", erreur);
        Assert.Contains("persienne modele installer", erreur);
        Assert.Contains("hren Sie", erreur); // « führen Sie », l'encodage de la console variant d'un système à l'autre
    }

    [Fact]
    public void Engine_failure_message_only_speaks_of_the_current_system()
    {
        var windows = DetecteurIa.MoteurAbsent(windows: true, Architecture.X64);
        Assert.Contains("Visual C++", windows);
        Assert.Contains("(x64)", windows);
        Assert.Contains("https://aka.ms/vs/17/release/vc_redist.x64.exe", windows);
        Assert.DoesNotContain("arm64", windows, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Linux", windows);
        Assert.DoesNotContain("Alpine", windows);

        var arm = DetecteurIa.MoteurAbsent(windows: true, Architecture.Arm64);
        Assert.Contains("(ARM64)", arm);
        Assert.Contains("https://aka.ms/vs/17/release/vc_redist.arm64.exe", arm);
        Assert.DoesNotContain("x64", arm);

        Assert.Contains("libonnxruntime.so", DetecteurIa.MoteurAbsent(windows: false, Architecture.X64));
    }

    [Fact]
    public async Task Censor_command_refuses_the_ai_option()
    {
        var source = Pdf([Nom]);

        var (code, _, erreur) = await Lancer(null, "censurer", source, "--ia");

        Assert.Equal(2, code);
        Assert.Contains("n'accepte pas --ia", erreur);
        Assert.Equal([source], Directory.GetFiles(_dossier));
    }

    [FaitAvecModele]
    public async Task Detect_writes_a_plan_and_no_pdf()
    {
        var source = Pdf([$"Madame {Nom} habite au {Adresse}."]);
        var plan = Path.Combine(_dossier, "plan.json");

        var (code, _, erreur) = await Lancer(null, "detecter", source, "--ia", "-o", plan);

        Assert.True(code == 0, erreur);
        Assert.Equal([plan, source], Directory.GetFiles(_dossier).Order(StringComparer.Ordinal));
        var lu = JsonSerializer.Deserialize<PlanCensure>(File.ReadAllText(plan), PlanCensure.Format)!;
        Assert.Equal("source.pdf", lu.Document);
        // Le modèle prend la civilité avec le nom (« Madame Marie Dupont »).
        Assert.Contains(lu.Propositions, p => p.Texte.EndsWith(Nom, StringComparison.Ordinal) && p.Categorie == Categorie.Nom && p.Origine == Origine.Ia);
        Assert.Contains(lu.Propositions, p => p.Texte == Adresse && p.Categorie == Categorie.Adresse);
        Assert.All(lu.Propositions, p => Assert.True(Assert.Single(p.Zones).Rectangle.Largeur > 0));
    }

    [FaitAvecModele]
    public void Finds_name_and_address_far_into_a_long_document()
    {
        // Deux pages : la seconde, longue, demande plusieurs morceaux ; l'adresse y passe à la ligne.
        var lignes = Enumerable.Repeat(Banal, 45).ToList();
        lignes[30] = $"Le dossier a été transmis à {Nom} pour signature.";
        lignes[43] = "Le courrier sera envoyé au 12 rue de la Paix,";
        lignes[44] = "75002 Paris, avant la fin du mois.";
        var document = DocumentPdf.Ouvrir(Pdf(Enumerable.Repeat(Banal, 45).ToList(), lignes));
        var progres = new List<double>();
        using var detecteur = DetecteurIa.Ouvrir();

        var propositions = detecteur.Detecter(document, new Suivi(progres.Add));

        var nom = Assert.Single(propositions, p => p.Categorie == Categorie.Nom);
        Assert.Equal((Nom, 2), (nom.Texte, nom.Zones[0].Page));
        var adresse = Assert.Single(propositions, p => p.Categorie == Categorie.Adresse);
        Assert.Equal(Adresse, adresse.Texte);
        Assert.Equal(2, adresse.Zones.Count);
        Assert.True(progres.Count > 3, $"{progres.Count} morceaux seulement");
        Assert.Equal(progres.Order(), progres);
        Assert.Equal(1, progres[^1]);
    }

    [FaitAvecModele]
    public void Follows_each_column_and_reports_each_value_once_per_page()
    {
        // Le nom et l'adresse passent à la ligne dans la colonne de gauche. Deux pages identiques :
        // ce que la première couvre ne doit pas faire taire la seconde.
        var colonnes = DetectionTests.DeuxColonnes(
            0,
            ["Le dossier a été transmis à Marie", "Dupont pour signature. Il faudra", "envoyer le courrier au 12 rue de", "la Paix, 75002 Paris, sans délai."],
            ["La réunion annuelle a permis de", "présenter le budget et les travaux", "prévus cette année, qui ont tous", "été approuvés par les membres."]);
        var chemin = Path.Combine(_dossier, "colonnes.pdf");
        using (var pdf = new PdfDocument(new PdfWriter(chemin)))
        {
            colonnes(new PdfCanvas(pdf.AddNewPage()));
            colonnes(new PdfCanvas(pdf.AddNewPage()));
        }

        using var detecteur = DetecteurIa.Ouvrir();

        var propositions = detecteur.Detecter(DocumentPdf.Ouvrir(chemin));

        foreach (var page in (int[])[1, 2])
        {
            var trouves = propositions.Where(p => p.Zones[0].Page == page).ToList();
            Assert.Single(trouves, p => p.Texte == Nom && p.Categorie == Categorie.Nom && p.Zones.Count == 2);
            Assert.Single(trouves, p => p.Texte == Adresse && p.Categorie == Categorie.Adresse && p.Zones.Count == 2);
            Assert.Equal(trouves.Count, trouves.Select(p => string.Join(';', p.Zones)).Distinct().Count());
        }
    }

    [FaitAvecModele]
    public void Detection_can_be_cancelled()
    {
        var document = DocumentPdf.Ouvrir(Pdf(Enumerable.Repeat(Banal, 45).ToList()));
        using var detecteur = DetecteurIa.Ouvrir();
        using var annulation = new CancellationTokenSource();
        var appels = 0;

        Assert.Throws<OperationCanceledException>(() => detecteur.Detecter(
            document, new Suivi(_ => { appels++; annulation.Cancel(); }), annulation.Token));

        Assert.Equal(1, appels);
    }

    private static string Empreinte(string texte) =>
        Convert.ToHexStringLower(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(texte)));

    /// <summary>Installe deux fichiers « contenu » ; le serveur simulé sert <paramref name="second"/> pour le second.</summary>
    private static async Task Installer(string cible, string second, string empreinteAttendue)
    {
        using var client = new HttpClient(new Serveur(second));
        var taille = System.Text.Encoding.UTF8.GetByteCount(second);
        await ModeleIa.Installer(
            client, cible,
            [new("a.bin", "a", 7, Empreinte("contenu")), new("b.bin", "b", taille, empreinteAttendue)],
            null, CancellationToken.None);
    }

    private string Pdf(params IReadOnlyList<string>[] pages)
    {
        var chemin = Path.Combine(_dossier, "source.pdf");
        using var document = new PdfDocument(new PdfWriter(chemin));
        var police = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
        foreach (var lignes in pages)
        {
            var canvas = new PdfCanvas(document.AddNewPage(PageSize.A4));
            for (var i = 0; i < lignes.Count; i++)
            {
                canvas.BeginText().SetFontAndSize(police, 11).MoveText(40, 800 - (i * 17)).ShowText(lignes[i]).EndText();
            }
        }

        return chemin;
    }

    /// <summary>Lance la vraie ligne de commande, avec au besoin un autre dossier de modèles.</summary>
    internal static Task<(int Code, string Sortie, string Erreur)> Lancer(string? modeles, params string[] arguments) =>
        LancerEn("fr", modeles, arguments);

    /// <summary>La langue est toujours transmise : sinon le processus prendrait celle de la machine.</summary>
    internal static async Task<(int Code, string Sortie, string Erreur)> LancerEn(
        string langue, string? modeles, params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Persienne.dll"));
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        start.Environment["PERSIENNE_LANGUE"] = langue;
        if (modeles is not null)
        {
            start.Environment["PERSIENNE_MODELES"] = modeles;
        }

        using var app = Process.Start(start)!;
        using var delai = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var sortie = app.StandardOutput.ReadToEndAsync(delai.Token);
        var erreur = app.StandardError.ReadToEndAsync(delai.Token);
        await app.WaitForExitAsync(delai.Token);
        return (app.ExitCode, await sortie, await erreur);
    }

    private sealed class Suivi(Action<double> action) : IProgress<double>
    {
        public void Report(double value) => action(value);
    }

    private sealed class Serveur(string second) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(request.RequestUri!.AbsolutePath.EndsWith("/a", StringComparison.Ordinal) ? "contenu" : second),
            });
    }
}
