using System.ComponentModel;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>La mise à jour : le bon fichier, vérifié avant d'être installé. Aucun programme n'est lancé.</summary>
public sealed class InstallationTests : BancDeFenetre, IDisposable
{
    private const string Contenu = "la nouvelle version";

    private static readonly string Empreinte = "sha256:" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Contenu)));

    private static readonly string[] Publies =
    [
        "Persienne-windows-x64-setup.exe", "Persienne-windows-arm64-setup.exe", "Persienne-windows-x64.zip",
        "Persienne-linux-x64.deb", "Persienne-linux-arm64.deb", "Persienne-linux-x64.rpm", "Persienne-linux-arm64.rpm",
        "Persienne-linux-x64.AppImage", "Persienne-linux-arm64.AppImage",
    ];

    private readonly HttpMessageHandler _reseau = MiseAJour.Reseau;
    private readonly string _telechargements = MiseAJour.Telechargements;
    private readonly List<string> _lancements = [];

    public InstallationTests() => MiseAJour.Telechargements = Path.Combine(Dossier, "telechargements");

    public new void Dispose()
    {
        (MiseAJour.Reseau, MiseAJour.Telechargements) = (_reseau, _telechargements);
        base.Dispose();
    }

    private static FauxGitHub Publication(string? empreinte, Func<HttpResponseMessage>? fichier = null, string schema = "https")
    {
        var joints = string.Join(",", Publies.Select(nom =>
            $$"""{"name":"{{nom}}","browser_download_url":"{{schema}}://exemple.fr/{{nom}}","size":19000000,"digest":{{(empreinte is null ? "null" : $"\"{empreinte}\"")}}}"""));
        return new(requete => Task.FromResult(requete.RequestUri!.Host == "api.github.com"
            ? FauxGitHub.Reponse($$"""{"tag_name":"v999.0.0","assets":[{{joints}}]}""")
            : fichier?.Invoke() ?? FauxGitHub.Reponse(Contenu)));
    }

    /// <summary>Les Réglages, une fois la version plus récente trouvée ; les programmes lancés sont seulement notés.</summary>
    private async Task<FenetrePrincipale> Proposer(
        Installation installation, Architecture processeur = Architecture.X64, int code = 0, FenetrePrincipale? fenetre = null)
    {
        fenetre ??= new FenetrePrincipale();
        fenetre.Processeur = processeur;
        fenetre.DetecterInstallation = () => Task.FromResult(installation);
        fenetre.Executer = (programme, arguments) =>
        {
            _lancements.Add(string.Join(' ', [programme, .. arguments]));
            return Task.FromResult(code);
        };
        fenetre.DemarrerInstalleur = chemin => _lancements.Add(chemin);
        fenetre.Show();
        Cliquer(fenetre.BoutonReglages);
        Cliquer(fenetre.BoutonRechercher);
        await fenetre.RechercheDeVersion;
        Stabiliser();
        return fenetre;
    }

    private static async Task Installer(FenetrePrincipale fenetre)
    {
        Cliquer(fenetre.BoutonTelecharger);
        await fenetre.MiseAJourEnCours;
        Stabiliser();
    }

    private static void Cliquer(Button bouton)
    {
        bouton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Stabiliser();
    }

    private string Telecharge(string nom) => Path.Combine(Dossier, "telechargements", nom);

    private string[] Restes() => Directory.Exists(MiseAJour.Telechargements)
        ? [.. Directory.GetFiles(MiseAJour.Telechargements).Select(f => Path.GetFileName(f))]
        : [];

    private string AncienneAppImage()
    {
        var chemin = Path.Combine(Dossier, "Persienne.AppImage");
        File.WriteAllText(chemin, "ancienne");
        return chemin;
    }

    [AvaloniaTheory]
    [InlineData(nameof(ModeInstallation.Windows), Architecture.X64, "Persienne-windows-x64-setup.exe")]
    [InlineData(nameof(ModeInstallation.Windows), Architecture.Arm64, "Persienne-windows-arm64-setup.exe")]
    [InlineData(nameof(ModeInstallation.WindowsZip), Architecture.X64, "Persienne-windows-x64-setup.exe")]
    [InlineData(nameof(ModeInstallation.WindowsZip), Architecture.Arm64, "Persienne-windows-arm64-setup.exe")]
    public async Task Windows_runs_the_installer_and_closes(string nomDuMode, Architecture processeur, string nom)
    {
        var mode = Enum.Parse<ModeInstallation>(nomDuMode);
        var github = Publication(Empreinte);
        MiseAJour.Reseau = github;
        var fenetre = await Proposer(new(mode), processeur);
        var fermee = false;
        fenetre.Closed += (_, _) => fermee = true;

        Assert.Equal("Télécharger et installer (19 Mo)", fenetre.BoutonTelecharger.Content);
        Assert.Equal(mode == ModeInstallation.WindowsZip, fenetre.PrecisionZip.IsVisible);
        Assert.False(fenetre.BoutonPageVersions.IsVisible);
        Assert.Single(github.Requetes); // rien n'est téléchargé sans le clic
        Assert.Empty(Restes());

        await Installer(fenetre);

        Assert.Equal(Telecharge(nom), Assert.Single(_lancements));
        Assert.Equal(Contenu, File.ReadAllText(Telecharge(nom)));
        Assert.Equal([nom], Restes());
        Assert.True(fermee);
    }

    [AvaloniaTheory]
    [InlineData(nameof(ModeInstallation.Deb), Architecture.X64, "/usr/bin/apt-get", "Persienne-linux-x64.deb")]
    [InlineData(nameof(ModeInstallation.Deb), Architecture.Arm64, "/usr/bin/apt-get", "Persienne-linux-arm64.deb")]
    [InlineData(nameof(ModeInstallation.Rpm), Architecture.X64, "/usr/bin/dnf", "Persienne-linux-x64.rpm")]
    [InlineData(nameof(ModeInstallation.Rpm), Architecture.Arm64, "/usr/bin/dnf", "Persienne-linux-arm64.rpm")]
    public async Task A_package_is_installed_with_the_system_password_prompt(
        string nomDuMode, Architecture processeur, string outil, string nom)
    {
        var mode = Enum.Parse<ModeInstallation>(nomDuMode);
        MiseAJour.Reseau = Publication(Empreinte);
        var fenetre = await Proposer(new(mode), processeur);

        await Installer(fenetre);

        Assert.Equal($"/usr/bin/pkexec {outil} install -y {Telecharge(nom)}", Assert.Single(_lancements));
        Assert.Equal("Mise à jour installée. Fermez puis relancez Persienne.", fenetre.Message.Text);
        Assert.False(fenetre.BoutonTelecharger.IsVisible);
        Assert.True(fenetre.BoutonFermerReglages.IsEnabled);
    }

    [AvaloniaTheory]
    [InlineData(Architecture.X64, "Persienne-linux-x64.AppImage")]
    [InlineData(Architecture.Arm64, "Persienne-linux-arm64.AppImage")]
    public async Task An_app_image_is_replaced_and_made_executable(Architecture processeur, string nom)
    {
        var github = Publication(Empreinte);
        MiseAJour.Reseau = github;
        var ancienne = AncienneAppImage();
        var fenetre = await Proposer(new(ModeInstallation.AppImage, ancienne), processeur);

        await Installer(fenetre);

        Assert.EndsWith(nom, github.Requetes[^1].RequestUri!.AbsolutePath);
        Assert.Equal(Contenu, File.ReadAllText(ancienne));
        if (!OperatingSystem.IsWindows())
        {
            Assert.True(File.GetUnixFileMode(ancienne).HasFlag(UnixFileMode.UserExecute));
        }

        Assert.Equal([ancienne], Directory.GetFiles(Dossier));
        Assert.Empty(Restes());
        Assert.Empty(_lancements);
        Assert.Equal("Mise à jour installée. Fermez puis relancez Persienne.", fenetre.Message.Text);
    }

    [AvaloniaTheory]
    [InlineData(nameof(ModeInstallation.Autre), Architecture.X64)]
    [InlineData(nameof(ModeInstallation.Store), Architecture.X64)]
    [InlineData(nameof(ModeInstallation.Deb), Architecture.X86)]
    public async Task Without_a_matching_file_only_the_releases_page_is_offered(string nomDuMode, Architecture processeur)
    {
        var mode = Enum.Parse<ModeInstallation>(nomDuMode);
        MiseAJour.Reseau = Publication(Empreinte);

        var fenetre = await Proposer(new(mode), processeur);

        Assert.False(fenetre.BoutonTelecharger.IsVisible);
        Assert.True(fenetre.BoutonPageVersions.IsVisible);
    }

    [AvaloniaTheory]
    [InlineData(nameof(ModeInstallation.Windows), null)]
    [InlineData(nameof(ModeInstallation.Deb), null)]
    [InlineData(nameof(ModeInstallation.Windows), "sha256:00")]
    [InlineData(nameof(ModeInstallation.Rpm), "sha256:00")]
    [InlineData(nameof(ModeInstallation.AppImage), "sha256:00")]
    [InlineData(nameof(ModeInstallation.Deb), "md5:00")]
    public async Task A_file_without_the_published_fingerprint_is_never_run_and_is_deleted(string nomDuMode, string? empreinte)
    {
        var mode = Enum.Parse<ModeInstallation>(nomDuMode);
        MiseAJour.Reseau = Publication(empreinte);
        var ancienne = AncienneAppImage();
        var fenetre = await Proposer(new(mode, ancienne));

        await Installer(fenetre);

        Assert.Empty(_lancements);
        Assert.Empty(Restes());
        Assert.Equal("ancienne", File.ReadAllText(ancienne));
        Assert.Contains("empreinte", fenetre.Message.Text);
        Assert.Contains("rien n’a été installé", fenetre.Message.Text);
        Assert.True(fenetre.BoutonTelecharger.IsEnabled);
    }

    [AvaloniaFact]
    public async Task A_plain_http_address_is_refused()
    {
        var github = Publication(Empreinte, schema: "http");
        MiseAJour.Reseau = github;
        var fenetre = await Proposer(new(ModeInstallation.Windows));

        await Installer(fenetre);

        Assert.Single(github.Requetes);
        Assert.Empty(_lancements);
        Assert.Contains("HTTPS", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task A_failed_download_leaves_nothing_behind()
    {
        MiseAJour.Reseau = Publication(Empreinte, () => FauxGitHub.Reponse("", HttpStatusCode.NotFound));
        var fenetre = await Proposer(new(ModeInstallation.Deb));
        fenetre.ModeleInstalle = () => true;

        await Installer(fenetre);

        Assert.True(fenetre.BoutonDesinstaller.IsEnabled); // les autres boutons des Réglages sont rendus
        Assert.True(fenetre.BoutonRechercher.IsEnabled);
        Assert.Empty(_lancements);
        Assert.Empty(Restes());
        Assert.StartsWith("La nouvelle version n’a pas pu être téléchargée", fenetre.Message.Text);
        Assert.True(fenetre.BoutonTelecharger.IsEnabled);
    }

    [AvaloniaFact]
    public async Task Interrupting_removes_the_partial_file_and_frees_the_window()
    {
        var flux = new FluxSansFin();
        MiseAJour.Reseau = Publication(Empreinte, () => new(HttpStatusCode.OK) { Content = new StreamContent(flux) });
        var fenetre = await Proposer(new(ModeInstallation.Windows));

        Cliquer(fenetre.BoutonTelecharger);
        await flux.Attend.Task;
        Stabiliser();
        Assert.True(fenetre.BoutonInterrompre.IsEffectivelyVisible);
        Assert.False(fenetre.BoutonTelecharger.IsEnabled);
        Assert.False(fenetre.BoutonFermerReglages.IsEnabled);
        Assert.Equal(["Persienne-windows-x64-setup.exe.partiel"], Restes());

        Cliquer(fenetre.BoutonInterrompre);
        await fenetre.MiseAJourEnCours;

        Assert.Empty(Restes());
        Assert.Empty(_lancements);
        Assert.Equal("Téléchargement interrompu. Rien n’a été installé.", fenetre.Message.Text);
        Assert.True(fenetre.BoutonTelecharger.IsEnabled);
        Assert.True(fenetre.BoutonFermerReglages.IsEnabled);
    }

    [AvaloniaTheory]
    [InlineData(nameof(ModeInstallation.Deb), 126, "sudo apt install")]
    [InlineData(nameof(ModeInstallation.Rpm), 1, "sudo dnf install")]
    public async Task A_refused_password_or_failed_install_keeps_the_file_and_says_what_to_do(
        string nomDuMode, int code, string commande)
    {
        var mode = Enum.Parse<ModeInstallation>(nomDuMode);
        MiseAJour.Reseau = Publication(Empreinte);
        var fenetre = await Proposer(new(mode), code: code);

        await Installer(fenetre);

        var chemin = Telecharge(Assert.Single(Restes()));
        Assert.Contains($"code de sortie {code}", fenetre.Message.Text);
        Assert.Contains($"{commande} \"{chemin}\"", fenetre.Message.Text);
        Assert.True(fenetre.BoutonTelecharger.IsEnabled);
    }

    [AvaloniaFact]
    public async Task Missing_pkexec_keeps_the_file_and_says_what_to_do()
    {
        MiseAJour.Reseau = Publication(Empreinte);
        var fenetre = await Proposer(new(ModeInstallation.Deb));
        fenetre.Executer = (_, _) => throw new Win32Exception("pkexec introuvable");

        await Installer(fenetre);

        Assert.Single(Restes());
        Assert.Contains("pkexec introuvable", fenetre.Message.Text);
        Assert.Contains("sudo apt install", fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task An_app_image_that_cannot_be_replaced_keeps_the_download()
    {
        MiseAJour.Reseau = Publication(Empreinte);
        var absente = Path.Combine(Dossier, "dossier-absent", "Persienne.AppImage");
        var fenetre = await Proposer(new(ModeInstallation.AppImage, absente));

        await Installer(fenetre);

        var nom = Assert.Single(Restes());
        Assert.Contains("La version actuelle reste en place", fenetre.Message.Text);
        Assert.Contains(Telecharge(nom), fenetre.Message.Text);
    }

    [AvaloniaFact]
    public async Task An_installer_that_cannot_start_keeps_the_application_open()
    {
        MiseAJour.Reseau = Publication(Empreinte);
        var fenetre = await Proposer(new(ModeInstallation.Windows));
        fenetre.DemarrerInstalleur = _ => throw new Win32Exception("refusé");
        var fermee = false;
        fenetre.Closed += (_, _) => fermee = true;

        await Installer(fenetre);

        Assert.False(fermee);
        Assert.Contains(Telecharge(Assert.Single(Restes())), fenetre.Message.Text);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Unexported_zones_are_asked_about_before_closing(bool abandon)
    {
        MiseAJour.Reseau = Publication(Empreinte);
        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        await fenetre.OuvrirAsync(Lignes("camille@exemple.fr"));
        fenetre.Ajouter([new Proposition([new Zone(1, new RectanglePdf(20, 80, 60, 12))], "x", Categorie.Nom, Origine.Manuelle)]);
        var questions = 0;
        fenetre.ConfirmerPerte = () =>
        {
            questions++;
            return Task.FromResult(abandon);
        };
        var fermee = false;
        fenetre.Closed += (_, _) => fermee = true;
        await Proposer(new(ModeInstallation.Windows), fenetre: fenetre);

        await Installer(fenetre);

        Assert.Equal(1, questions);
        Assert.Equal(abandon, fermee);
        Assert.Equal(abandon ? 1 : 0, _lancements.Count);
    }

    [Theory]
    [InlineData(true, "Persienne.exe", true, nameof(ModeInstallation.Windows))]
    [InlineData(true, "Persienne.exe", false, nameof(ModeInstallation.WindowsZip))]
    [InlineData(true, "Persienne.Gui.exe", false, nameof(ModeInstallation.Autre))]
    [InlineData(false, "Persienne.Gui", false, nameof(ModeInstallation.Autre))]
    public async Task The_installation_is_recognised_from_the_files_beside_it(
        bool windows, string nom, bool desinstalleur, string attendu)
    {
        if (desinstalleur)
        {
            File.WriteAllText(Path.Combine(Dossier, "unins000.exe"), "");
        }

        var installation = await Installation.Detecter(windows, Path.Combine(Dossier, nom), _ => null, (_, _) => Task.FromResult(0));

        Assert.Equal(attendu, installation.Mode.ToString());
    }

    [Theory]
    [InlineData("/usr/lib/persienne/Persienne.Gui", "/usr/bin/dpkg", null, nameof(ModeInstallation.Deb))]
    [InlineData("/usr/lib/persienne/Persienne.Gui", "/usr/bin/rpm", null, nameof(ModeInstallation.Rpm))]
    [InlineData("/usr/lib/persienne/Persienne.Gui", null, null, nameof(ModeInstallation.Autre))]
    [InlineData("/home/c/persienne/Persienne.Gui", "/usr/bin/dpkg", null, nameof(ModeInstallation.Autre))]
    [InlineData("/tmp/.mount_P/usr/lib/persienne/Persienne.Gui", null, "/tmp/.mount_P", nameof(ModeInstallation.AppImage))]
    [InlineData("/home/c/persienne/Persienne.Gui", null, "/tmp/.mount_autre", nameof(ModeInstallation.Autre))] // variables héritées
    public async Task The_linux_format_comes_from_the_package_manager_or_the_app_image(
        string executable, string? proprietaire, string? montage, string attendu)
    {
        var installation = await Installation.Detecter(
            false, executable,
            nom => montage is null ? null : nom == "APPIMAGE" ? "/home/c/Persienne.AppImage" : montage,
            (programme, _) => programme == proprietaire ? Task.FromResult(0)
                : programme == "/usr/bin/rpm" ? throw new Win32Exception() : Task.FromResult(1));

        Assert.Equal(attendu, installation.Mode.ToString());
    }

    [Fact]
    public async Task The_store_version_is_recognised_first()
    {
        var installation = await Installation.Detecter(
            true, @"C:\Program Files\WindowsApps\P\Persienne.exe", _ => null, (_, _) => Task.FromResult(0));

        Assert.Equal(ModeInstallation.Store, installation.Mode);
        Assert.Null(installation.Fichier(Architecture.X64));
    }

    /// <summary>Un premier morceau, puis plus rien jusqu'à l'interruption.</summary>
    private sealed class FluxSansFin : MemoryStream
    {
        private bool _premier = true;

        public TaskCompletionSource Attend { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (_premier)
            {
                _premier = false;
                buffer.Span[0] = 1;
                return 1;
            }

            Attend.TrySetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return 0;
        }
    }
}
