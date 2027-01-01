using System.Diagnostics;
using System.Xml.Linq;
using Xunit;

namespace Persienne.Tests;

/// <summary>packaging/windows/store/construire.sh, avec un faux makeappx et un faux makepri.</summary>
public sealed class PaquetStoreTests : IDisposable
{
    private static readonly XNamespace Paquet = "http://schemas.microsoft.com/appx/manifest/foundation/windows10";

    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-store-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [TheorieSousLinux]
    [InlineData(null, "Persienne")]
    [InlineData("", "Persienne")]
    [InlineData("Persienne & vous", "Persienne & vous")]
    public async Task The_manifest_carries_the_escaped_identity_of_the_variables(string? nom, string nomAttendu)
    {
        const string identite = "12345Alexis.Persienne&Co";
        const string editeur = """CN=A & B <"C"> 'D'""";
        const string affiche = "Alexis Martin & Fils <FR>";

        var (code, journal) = await Construire("1.2.3", identite, editeur, affiche, nom);

        Assert.True(code == 0, journal);
        Assert.DoesNotContain("::warning::", journal);
        foreach (var architecture in new[] { "x64", "arm64" })
        {
            var manifeste = Manifeste(architecture);
            var declaration = manifeste.Element(Paquet + "Identity")!;
            Assert.Equal(identite, declaration.Attribute("Name")!.Value);
            Assert.Equal(editeur, declaration.Attribute("Publisher")!.Value);
            Assert.Equal("1.2.3.0", declaration.Attribute("Version")!.Value);
            Assert.Equal(architecture, declaration.Attribute("ProcessorArchitecture")!.Value);
            var proprietes = manifeste.Element(Paquet + "Properties")!;
            Assert.Equal(affiche, proprietes.Element(Paquet + "PublisherDisplayName")!.Value);
            Assert.Equal(nomAttendu, proprietes.Element(Paquet + "DisplayName")!.Value);

            // Chaque image citée par le manifeste, et l'exécutable, sont dans le dossier empaqueté.
            var contenu = File.ReadAllLines(Path.Combine(_dossier, $"contenu-{architecture}"));
            var cites = manifeste.Descendants().Attributes()
                .Where(a => a.Name.LocalName.EndsWith("Logo") || a.Name.LocalName == "Executable")
                .Select(a => a.Value)
                .Append(proprietes.Element(Paquet + "Logo")!.Value)
                .ToList();
            Assert.Equal(4, cites.Count);
            Assert.All(cites, fichier => Assert.Contains(fichier, contenu));
        }

        Assert.Equal(["arm64.msix", "x64.msix"], File.ReadAllLines(Path.Combine(_dossier, "lot")));
        Assert.Contains("bundle /o /bv 1.2.3.0 ", File.ReadAllText(Path.Combine(_dossier, "appels")));
        // Il ne reste que le paquet : les copies de l'application sont supprimées.
        Assert.Equal(
            [Path.Combine(_dossier, "sortie", "Persienne-windows-store.msixbundle")],
            Directory.GetFileSystemEntries(Path.Combine(_dossier, "sortie")));
    }

    [TheorieSousLinux]
    [InlineData("x64")]
    [InlineData("arm64")]
    public async Task The_package_describes_itself_in_five_languages_English_first(string architecture)
    {
        var descriptions = new Dictionary<string, string>
        {
            ["en-US"] = "Redact a PDF document on your own computer.",
            ["fr-FR"] = "Censurer un document PDF sur son ordinateur.",
            ["de-DE"] = "Ein PDF-Dokument auf dem eigenen Computer schwärzen.",
            ["nl-NL"] = "Een PDF-document op uw eigen computer zwartlakken.",
            ["es-ES"] = "Censurar un documento PDF en su propio ordenador.",
        };

        var (code, journal) = await Construire("1.2.3", null, null, null);

        Assert.True(code == 0, journal);
        var manifeste = Manifeste(architecture);
        Assert.Equal(
            descriptions.Keys,
            manifeste.Element(Paquet + "Resources")!.Elements().Select(r => r.Attribute("Language")!.Value));
        var visuel = manifeste.Descendants().Single(e => e.Name.LocalName == "VisualElements");
        Assert.Equal("ms-resource:Description", visuel.Attribute("Description")!.Value);

        // Le paquet embarque le resources.pri que makepri a fait pour son architecture…
        Assert.Contains("resources.pri", File.ReadAllLines(Path.Combine(_dossier, $"contenu-{architecture}")));
        Assert.Equal($"pri {architecture}", File.ReadAllText(Path.Combine(_dossier, $"pri-{architecture}")).Trim());

        // … à partir des cinq textes et des images citées par le manifeste.
        var indexe = Path.Combine(_dossier, $"index-{architecture}");
        Assert.Equal(
            descriptions.Keys.Order(),
            Directory.GetDirectories(Path.Combine(indexe, "Strings")).Select(Path.GetFileName).Order());
        foreach (var (langue, description) in descriptions)
        {
            var textes = XDocument.Load(Path.Combine(indexe, "Strings", langue, "Resources.resw")).Root!;
            var donnee = textes.Elements("data").Single(d => d.Attribute("name")!.Value == "Description");
            Assert.Equal(description, donnee.Element("value")!.Value);
        }

        foreach (var image in new[] { "StoreLogo.png", "Square150x150Logo.png", "Square44x44Logo.png" })
        {
            Assert.True(File.Exists(Path.Combine(indexe, image)), image);
        }

        // Un seul resources.pri pour les cinq langues : pas de section <packaging>, et l'anglais par défaut.
        var configuration = XDocument.Load(Path.Combine(_dossier, "priconfig.xml")).Root!;
        Assert.Empty(configuration.Descendants("packaging"));
        var defaut = configuration.Descendants("qualifier").Single(q => q.Attribute("name")!.Value == "Language");
        Assert.Equal("en-US", defaut.Attribute("value")!.Value);
    }

    [TheorieSousLinux]
    [InlineData("x64")]
    [InlineData("arm64")]
    public async Task The_package_declares_that_it_opens_PDF_files(string architecture)
    {
        var (code, journal) = await Construire("1.2.3", null, null, null);

        Assert.True(code == 0, journal);
        XNamespace uap = "http://schemas.microsoft.com/appx/manifest/uap/windows10";
        var extension = Manifeste(architecture).Element(Paquet + "Applications")!.Element(Paquet + "Application")!
            .Element(Paquet + "Extensions")!.Elements(uap + "Extension").Single();
        Assert.Equal("windows.fileTypeAssociation", extension.Attribute("Category")!.Value);
        var types = extension.Element(uap + "FileTypeAssociation")!.Element(uap + "SupportedFileTypes")!;
        Assert.Equal([".pdf"], types.Elements(uap + "FileType").Select(t => t.Value));
    }

    [TheorieSousLinux]
    [InlineData("1.0.0-beta.2", "1.0.0.0", "suffixe « -beta.2 »")]
    [InlineData("0.4.2", "0.4.2.0", "au moins 1")]
    [InlineData("01.08.009", "1.8.9.0", null)]
    public async Task The_version_ends_with_zero_and_warns_about_what_the_Store_cannot_take(string version, string attendue, string? avertissement)
    {
        var (code, journal) = await Construire(version, "Identite", "CN=Editeur", "Editeur");

        Assert.True(code == 0, journal);
        Assert.Equal(attendue, Manifeste("x64").Element(Paquet + "Identity")!.Attribute("Version")!.Value);
        if (avertissement is null)
        {
            Assert.DoesNotContain("::warning::", journal);
        }
        else
        {
            Assert.Contains("::warning::", journal);
            Assert.Contains(avertissement, journal);
        }
    }

    [TheorieSousLinux]
    [InlineData(null)]
    [InlineData("")]
    public async Task Without_any_identity_a_trial_package_is_built_with_a_warning(string? vide)
    {
        var (code, journal) = await Construire("1.2.3", vide, vide, vide);

        Assert.True(code == 0, journal);
        Assert.Contains("::warning::Paquet d'essai, que Partner Center refusera", journal);
        var declaration = Manifeste("arm64").Element(Paquet + "Identity")!;
        Assert.Equal("Persienne.Essai", declaration.Attribute("Name")!.Value);
        Assert.Equal("CN=Persienne Essai", declaration.Attribute("Publisher")!.Value);
    }

    [TheorieSousLinux]
    [InlineData(null, "CN=Editeur", "Editeur", "STORE_IDENTITE")]
    [InlineData("Identite", "", "Editeur", "STORE_EDITEUR")]
    [InlineData("Identite", "CN=Editeur", null, "STORE_EDITEUR_AFFICHE")]
    [InlineData("Identite", null, null, "STORE_EDITEUR STORE_EDITEUR_AFFICHE")]
    public async Task An_incomplete_identity_is_refused(string? identite, string? editeur, string? affiche, string manquantes)
    {
        var (code, journal) = await Construire("1.2.3", identite, editeur, affiche);

        Assert.True(code == 1, journal);
        Assert.Contains($"il manque {manquantes}. ", journal);
        Assert.False(File.Exists(Path.Combine(_dossier, "appels")), journal);
    }

    private string FauxOutil(string nom, string script)
    {
        var chemin = Path.Combine(_dossier, nom);
        File.WriteAllText(chemin, script.ReplaceLineEndings("\n"));
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(chemin, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        return chemin;
    }

    private XElement Manifeste(string architecture) =>
        XDocument.Load(Path.Combine(_dossier, $"manifeste-{architecture}.xml")).Root!;

    private async Task<(int Code, string Journal)> Construire(
        string version, string? identite, string? editeur, string? affiche, string? nom = null)
    {
        // Comme le vrai : pack lit le dossier /d et écrit le paquet /p ; bundle réunit les paquets de /d.
        var makeappx = FauxOutil("makeappx", """
            #!/usr/bin/env bash
            outil=$(dirname "$0")
            echo "$*" >> "$outil/appels"
            commande=$1
            shift
            while [ $# -gt 0 ]; do
              case $1 in /d) dossier=$2; shift ;; /p) paquet=$2; shift ;; esac
              shift
            done
            if [ "$commande" = pack ]; then
              cp "$dossier/AppxManifest.xml" "$outil/manifeste-$dossier.xml"
              ls "$dossier" > "$outil/contenu-$dossier"
              if [ -f "$dossier/resources.pri" ]; then cp "$dossier/resources.pri" "$outil/pri-$dossier"; fi
            else
              ls "$dossier" > "$outil/lot"
            fi
            echo paquet > "$paquet"
            """);
        // Comme le vrai : new indexe le dossier /pr selon la configuration /cf et écrit le .pri /of.
        // Il garde ce qu'il a lu ; le manifeste /mn, dans le dossier de son architecture, doit exister.
        var makepri = FauxOutil("makepri", """
            #!/usr/bin/env bash
            set -e
            outil=$(dirname "$0")
            while [ $# -gt 0 ]; do
              case $1 in
                /pr) racine=$2; shift ;;
                /cf) configuration=$2; shift ;;
                /mn) manifeste=$2; shift ;;
                /of) sortie=$2; shift ;;
              esac
              shift
            done
            test -f "$manifeste"
            arch=$(dirname "$manifeste")
            cp "$configuration" "$outil/priconfig.xml"
            cp -R "$racine" "$outil/index-$arch"
            echo "pri $arch" > "$sortie"
            """);

        var racine = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(racine.FullName, "Persienne.slnx")))
        {
            racine = racine.Parent!;
        }

        var lancement = new ProcessStartInfo("bash") { RedirectStandardOutput = true, RedirectStandardError = true };
        lancement.ArgumentList.Add(Path.Combine(racine.FullName, "packaging/windows/store/construire.sh"));
        foreach (var architecture in new[] { "x64", "arm64" })
        {
            var application = Directory.CreateDirectory(Path.Combine(_dossier, architecture)).FullName;
            File.WriteAllText(Path.Combine(application, "Persienne.exe"), architecture);
            lancement.ArgumentList.Add(application);
        }

        lancement.ArgumentList.Add(version);
        lancement.ArgumentList.Add(Path.Combine(_dossier, "sortie"));
        lancement.Environment["MAKEAPPX"] = makeappx;
        lancement.Environment["MAKEPRI"] = makepri;
        foreach (var (variable, valeur) in new[]
        {
            ("STORE_IDENTITE", identite), ("STORE_EDITEUR", editeur), ("STORE_EDITEUR_AFFICHE", affiche), ("STORE_NOM", nom),
        })
        {
            // Une valeur nulle retire aussi celle qu'aurait l'environnement des tests.
            lancement.Environment[variable] = valeur;
        }

        using var processus = Process.Start(lancement)!;
        var sortie = processus.StandardOutput.ReadToEndAsync();
        var erreur = processus.StandardError.ReadToEndAsync();
        await processus.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(1));

        return (processus.ExitCode, await sortie + await erreur);
    }
}
