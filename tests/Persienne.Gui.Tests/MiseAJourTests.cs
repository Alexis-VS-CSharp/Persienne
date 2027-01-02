using System.Net;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>La recherche d'une version plus récente : rien sans accord, rien de visible quand elle échoue.</summary>
public sealed class MiseAJourTests : BancDeFenetre, IDisposable
{
    private const string Store = @"C:\Program Files\WindowsApps\Persienne_1.0.0.0_x64__abc\Persienne.exe";

    private readonly HttpMessageHandler _reseau = MiseAJour.Reseau;
    private readonly string _fichier = MiseAJour.Fichier;

    public MiseAJourTests() => MiseAJour.Fichier = Path.Combine(Dossier, "preferences", "mise-a-jour");

    public new void Dispose()
    {
        (MiseAJour.Reseau, MiseAJour.Fichier) = (_reseau, _fichier);
        base.Dispose();
    }

    private static FauxGitHub Brancher(FauxGitHub github)
    {
        MiseAJour.Reseau = github;
        return github;
    }

    /// <summary>La fenêtre du lancement, une fois la vérification éventuelle terminée.</summary>
    private static async Task<FenetrePrincipale> Lancer(string? executable = null)
    {
        var fenetre = new FenetrePrincipale(Array.Empty<string>());
        if (executable is not null)
        {
            fenetre.Executable = executable;
        }

        fenetre.Show();
        await fenetre.RechercheDeVersion;
        Stabiliser();
        return fenetre;
    }

    private static void Cliquer(Button bouton)
    {
        bouton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Stabiliser();
    }

    private static void CliquerALaSouris(Control controle)
    {
        controle.BringIntoView();
        Stabiliser();
        var fenetre = (Window)TopLevel.GetTopLevel(controle)!;
        var centre = controle.TranslatePoint(new Point(controle.Bounds.Width / 2, controle.Bounds.Height / 2), fenetre)!.Value;
        fenetre.MouseDown(centre, MouseButton.Left);
        fenetre.MouseUp(centre, MouseButton.Left);
        Stabiliser();
    }

    private static async Task Rechercher(FenetrePrincipale fenetre)
    {
        Cliquer(fenetre.BoutonRechercher);
        await fenetre.RechercheDeVersion;
        Stabiliser();
    }

    [AvaloniaFact]
    public async Task Nothing_is_requested_until_accepted_and_the_question_stays_until_answered()
    {
        var github = Brancher(FauxGitHub.Publie("v999.0.0"));

        var premiere = await Lancer();
        Assert.True(premiere.Invitation.IsEffectivelyVisible);
        Assert.True(premiere.BoutonOuvrirAccueil.IsEffectivelyEnabled); // non bloquante
        Assert.Empty(premiere.OwnedWindows);
        premiere.Close(); // sans avoir répondu

        var seconde = await Lancer();
        Assert.True(seconde.Invitation.IsVisible);
        Assert.False(seconde.Annonce.IsVisible);
        Cliquer(seconde.BoutonReglages);
        Assert.False(seconde.VerifierAuLancement.IsChecked);
        Assert.Empty(github.Requetes);
    }

    [AvaloniaFact]
    public async Task A_refusal_written_by_merely_showing_the_question_is_not_an_answer()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(MiseAJour.Fichier)!);
        File.WriteAllText(MiseAJour.Fichier, "non"); // ce qu'écrivait le seul affichage de la question

        Assert.True((await Lancer()).Invitation.IsVisible);
    }

    [AvaloniaFact]
    public async Task Refusing_keeps_the_application_offline()
    {
        var github = Brancher(FauxGitHub.Publie("v999.0.0"));
        var fenetre = await Lancer();

        Cliquer(fenetre.BoutonRefuserVerification);
        await fenetre.RechercheDeVersion;

        Assert.False(fenetre.Invitation.IsVisible);
        Assert.False((await Lancer()).Invitation.IsVisible);
        Assert.Empty(github.Requetes);
    }

    [AvaloniaFact]
    public async Task Accepting_checks_now_and_at_each_following_start_and_announces_the_newer_version()
    {
        var github = Brancher(FauxGitHub.Publie("v999.0.0"));
        var premiere = await Lancer();

        Cliquer(premiere.BoutonAccepterVerification);
        await premiere.RechercheDeVersion;
        Stabiliser();

        Assert.False(premiere.Invitation.IsVisible);
        var requete = Assert.Single(github.Requetes);
        Assert.Equal("https://api.github.com/repos/Alexis-VS-CSharp/Persienne/releases/latest", requete.RequestUri!.AbsoluteUri);
        Assert.Equal("Persienne", requete.Headers.UserAgent.ToString());
        Assert.Equal(HttpMethod.Get, requete.Method);
        Assert.Null(requete.Content);
        Assert.True(premiere.Annonce.IsEffectivelyVisible);
        Assert.Equal("La version 999.0.0 est disponible.", premiere.TexteAnnonce.Text);
        premiere.Close();

        var seconde = await Lancer();
        Assert.Equal(2, github.Requetes.Count);
        Assert.False(seconde.Invitation.IsVisible);
        Assert.True(seconde.Annonce.IsEffectivelyVisible);

        Cliquer(seconde.BoutonVoirMiseAJour);
        Assert.True(seconde.Reglages.IsVisible);
        Assert.True(seconde.VerifierAuLancement.IsChecked);
        Assert.Equal("La version 999.0.0 est disponible.", seconde.ResultatRecherche.Text);
        var bas = seconde.SectionMisesAJour.TranslatePoint(new Point(0, seconde.SectionMisesAJour.Bounds.Height), seconde.DefilementReglages)!.Value.Y;
        Assert.InRange(bas, 0, seconde.DefilementReglages.Bounds.Height);
    }

    [AvaloniaFact]
    public async Task A_slow_network_delays_neither_the_window_nor_the_file_to_open()
    {
        var reponse = new TaskCompletionSource<HttpResponseMessage>();
        Brancher(new FauxGitHub(_ => reponse.Task));
        MiseAJour.Enregistrer(true);

        var fenetre = new FenetrePrincipale([Lignes("camille@exemple.fr")]);
        fenetre.Show();
        await fenetre.OuvertureAuLancement;
        Stabiliser();

        Assert.False(fenetre.RechercheDeVersion.IsCompleted);
        Assert.Single(fenetre.VuesPages);
        Assert.True(fenetre.BoutonReperer.IsEffectivelyEnabled);

        reponse.SetResult(FauxGitHub.Reponse(FauxGitHub.Publication("v999.0.0")));
        await fenetre.RechercheDeVersion;
        Stabiliser();
        Assert.True(fenetre.Annonce.IsEffectivelyVisible);
    }

    public static TheoryData<string, HttpStatusCode> Echecs => new()
    {
        { "", HttpStatusCode.OK },
        { "<html>portail du wifi</html>", HttpStatusCode.OK },
        { "null", HttpStatusCode.OK },
        { "[]", HttpStatusCode.OK },
        { "{}", HttpStatusCode.OK },
        { """{"tag_name":"nightly"}""", HttpStatusCode.OK },
        { """{"tag_name":12}""", HttpStatusCode.OK },
        { """{"message":"API rate limit exceeded"}""", HttpStatusCode.Forbidden },
        { """{"tag_name":"v999.0.0"}""", HttpStatusCode.InternalServerError },
    };

    [AvaloniaTheory]
    [MemberData(nameof(Echecs))]
    public Task An_unusable_answer_is_silent_at_start_and_said_when_asked(string corps, HttpStatusCode code) =>
        VerifierEchec(new FauxGitHub(_ => Task.FromResult(FauxGitHub.Reponse(corps, code))));

    [AvaloniaFact]
    public Task Being_offline_is_silent_at_start_and_said_when_asked() =>
        VerifierEchec(new FauxGitHub(_ => throw new HttpRequestException("hors ligne")));

    [AvaloniaFact]
    public Task A_timeout_is_silent_at_start_and_said_when_asked() =>
        VerifierEchec(new FauxGitHub(_ => throw new TaskCanceledException()));

    private static async Task VerifierEchec(FauxGitHub github)
    {
        Brancher(github);
        MiseAJour.Enregistrer(true);
        var temoin = new FenetrePrincipale();

        var fenetre = await Lancer();

        Assert.Single(github.Requetes);
        Assert.Equal(temoin.Message.Text, fenetre.Message.Text);
        Assert.False(fenetre.Annonce.IsVisible);
        Assert.False(fenetre.Invitation.IsVisible);
        Cliquer(fenetre.BoutonReglages);
        Assert.False(fenetre.ResultatRecherche.IsVisible);

        await Rechercher(fenetre);

        Assert.StartsWith("Vérification impossible.", fenetre.ResultatRecherche.Text);
        Assert.True(fenetre.ResultatRecherche.IsEffectivelyVisible);
        Assert.True(fenetre.BoutonRechercher.IsEnabled);
        Assert.False(fenetre.BoutonPageVersions.IsVisible);
    }

    [AvaloniaFact]
    public async Task Search_button_works_with_the_start_check_disabled()
    {
        var fenetre = new FenetrePrincipale();
        var ouvertes = new List<Uri>();
        fenetre.OuvrirPage = page =>
        {
            ouvertes.Add(page);
            return Task.FromResult(ouvertes.Count == 1);
        };
        fenetre.Show();
        Cliquer(fenetre.BoutonReglages);

        Brancher(FauxGitHub.Publie($"v{VersionInstallee.Numero}"));
        await Rechercher(fenetre);
        Assert.Equal("Persienne est à jour.", fenetre.ResultatRecherche.Text);
        Assert.False(fenetre.BoutonPageVersions.IsVisible);

        Brancher(FauxGitHub.Publie("v999.0.0"));
        await Rechercher(fenetre);
        Assert.Equal("La version 999.0.0 est disponible.", fenetre.ResultatRecherche.Text);
        Assert.True(fenetre.BoutonPageVersions.IsEffectivelyVisible);
        Assert.False(MiseAJour.Acceptee);

        Cliquer(fenetre.BoutonPageVersions);
        Assert.Equal("https://github.com/Alexis-VS-CSharp/Persienne/releases", Assert.Single(ouvertes).AbsoluteUri);
        Cliquer(fenetre.BoutonPageVersions); // le navigateur refuse : l'adresse est donnée
        Assert.Contains("https://github.com/Alexis-VS-CSharp/Persienne/releases", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task The_switch_is_remembered_from_one_start_to_the_next()
    {
        var github = Brancher(FauxGitHub.Publie("v0.0.1"));
        var premiere = await Lancer();
        Cliquer(premiere.BoutonReglages);

        CliquerALaSouris(premiere.VerifierAuLancement);

        Assert.True(MiseAJour.Acceptee);
        Assert.False(premiere.Invitation.IsVisible);
        Assert.Empty(github.Requetes); // pour le prochain lancement ; le bouton est là pour tout de suite

        var seconde = await Lancer();
        Assert.Single(github.Requetes);
        Assert.False(seconde.Annonce.IsVisible); // plus ancienne : rien à annoncer
        Cliquer(seconde.BoutonReglages);
        Assert.True(seconde.VerifierAuLancement.IsChecked);
        CliquerALaSouris(seconde.VerifierAuLancement);

        await Lancer();
        Assert.Single(github.Requetes);
    }

    [AvaloniaFact]
    public void A_choice_that_cannot_be_saved_is_reported_and_the_switch_goes_back()
    {
        var obstacle = Path.Combine(Dossier, "obstacle");
        File.WriteAllText(obstacle, "un fichier là où il faudrait un dossier");
        MiseAJour.Fichier = Path.Combine(obstacle, "mise-a-jour");
        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        Cliquer(fenetre.BoutonReglages);

        CliquerALaSouris(fenetre.VerifierAuLancement);

        Assert.False(fenetre.VerifierAuLancement.IsChecked);
        Assert.Contains("n’a pas pu être enregistré", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task Store_version_shows_its_number_and_never_asks_nor_requests()
    {
        var github = Brancher(FauxGitHub.Publie("v999.0.0"));

        var premiere = await Lancer(Store);
        Assert.False(premiere.Invitation.IsVisible);
        MiseAJour.Enregistrer(true); // un accord laissé par une autre installation ne change rien
        var fenetre = await Lancer(Store);
        Cliquer(fenetre.BoutonReglages);
        fenetre.DefilementReglages.ScrollToEnd();
        Stabiliser();

        Assert.Empty(github.Requetes);
        Assert.False(fenetre.Annonce.IsVisible);
        Assert.Equal(VersionInstallee.Numero, fenetre.NumeroVersion.Text);
        Assert.True(fenetre.NumeroVersion.IsEffectivelyVisible);
        Assert.True(fenetre.MisesAJourStore.IsEffectivelyVisible);
        Assert.Equal("Les mises à jour passent par le Microsoft Store.", fenetre.MisesAJourStore.Text);
        Assert.False(fenetre.BoutonRechercher.IsEffectivelyVisible);
        Assert.False(fenetre.VerifierAuLancement.IsEffectivelyVisible);
    }

    [AvaloniaTheory]
    [InlineData("1.2.3", "1.2.3", false)]
    [InlineData("v1.2.3", "1.2.3", false)]
    [InlineData("1.2.2", "1.2.3", false)]
    [InlineData("0.9.9", "1.0.0", false)]
    [InlineData("1.2.4", "1.2.3", true)]
    [InlineData("1.10.0", "1.9.0", true)] // numériquement, pas comme du texte
    [InlineData("2.0.0", "1.99.99", true)]
    [InlineData("1.2.3", "1.2.3-beta", true)]
    [InlineData("1.2.3-beta", "1.2.3", false)]
    [InlineData("1.2.3-beta", "1.2.3-beta", false)]
    [InlineData("1.2.4-beta", "1.2.3", true)]
    [InlineData("1.2.3-beta.10", "1.2.3-beta.2", true)]
    [InlineData("1.2.3-rc", "1.2.3-beta", true)]
    [InlineData("1.2.3-beta", "1.2.3-beta.1", false)]
    [InlineData("1.2.3+abc", "1.2.3", false)]
    [InlineData("nightly", "1.2.3", false)]
    [InlineData("99999999999.0.0", "1.2.3", false)]
    public void Versions_are_compared_numerically(string publiee, string installee, bool plusRecente) =>
        Assert.Equal(plusRecente, MiseAJour.PlusRecente(publiee, installee));

    [AvaloniaFact]
    public async Task Release_files_are_listed_with_their_size_and_digest()
    {
        Brancher(new FauxGitHub(_ => Task.FromResult(FauxGitHub.Reponse("""
            {"tag_name":"v1.4.0","assets":[
              {"name":"Persienne-linux-x64.deb","browser_download_url":"https://exemple.fr/p.deb","size":42,"digest":"sha256:abc"},
              {"name":"ancien.zip","browser_download_url":"https://exemple.fr/a.zip","size":7,"digest":null},
              {"name":"sans-adresse"}, null]}
            """))));

        var publication = await MiseAJour.Derniere();

        Assert.Equal("1.4.0", publication!.Version);
        Assert.Equal(
        [
            new FichierPublie("Persienne-linux-x64.deb", new Uri("https://exemple.fr/p.deb"), 42, "sha256:abc"),
            new FichierPublie("ancien.zip", new Uri("https://exemple.fr/a.zip"), 7, null),
        ], publication.Fichiers);
    }
}
