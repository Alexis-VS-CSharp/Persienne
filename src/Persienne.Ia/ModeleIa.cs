using System.Security.Cryptography;
using Persienne.Core.Modele;

namespace Persienne.Ia;

/// <summary>
/// Le modèle d'IA sur la machine : son dossier et son unique téléchargement, le seul accès réseau de Persienne,
/// et sa suppression.
/// </summary>
public static class ModeleIa
{
    public const string CommandeInstallation = "persienne modele installer";

    // Version ONNX de urchade/gliner_multi_pii-v1 (Apache-2.0). Ce dépôt-ci n'affiche pas de licence.
    private const string Depot = "https://huggingface.co/onnx-community/gliner_multi_pii-v1/resolve/";
    private const string Revision = "2e0397a7e8a250d76c37122232b3cbde42c8d629";

    internal const string Reseau = "model_q4f16.onnx";
    internal const string Vocabulaire = "spm.model";

    // La variante la plus légère qui passe les exemples français. Celles en 8 bits (int8, uint8, 349 Mo) donnent à des
    // noms et adresses évidents des scores de 0,3 à 0,5, et les manquent dans un texte long.
    private static readonly Fichier[] Fichiers =
    [
        new(Reseau, "onnx/model_q4f16.onnx", 471_795_362, "a15335d32a5c4e13a89e470aa19593a0ebdd14847c1d6e8350afc7f825607d16"),
        new(Vocabulaire, "spm.model", 4_305_025, "13c8d666d62a7bc4ac8f040aab68e942c861f93303156cc28f5c7e885d86d6e3"),
    ];

    /// <summary>Taille totale à télécharger, en octets.</summary>
    public static long Taille => Fichiers.Sum(f => f.Taille);

    /// <summary>
    /// Dans les données de l'utilisateur ; la variable d'environnement PERSIENNE_MODELES le remplace.
    /// </summary>
    public static string Dossier => Path.Combine(
        Environment.GetEnvironmentVariable("PERSIENNE_MODELES") is { Length: > 0 } choisi
            ? Path.GetFullPath(choisi)
            : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
                "Persienne", "modeles"),
        Revision);

    public static bool EstInstalle => Complet(Dossier, Fichiers);

    /// <summary>Télécharge le modèle s'il manque. La progression va de 0 à 1.</summary>
    public static async Task Installer(IProgress<double>? progres = null, CancellationToken annulation = default)
    {
        // Le délai par défaut (100 s) ne borne que l'attente des en-têtes avec ResponseHeadersRead.
        using var client = new HttpClient();
        await Installer(client, Dossier, Fichiers, progres, annulation);
    }

    /// <summary>
    /// Tout est téléchargé et vérifié à côté, puis le dossier est renommé : il n'existe jamais de modèle à moitié installé.
    /// </summary>
    internal static async Task Installer(
        HttpClient client, string dossier, IReadOnlyList<Fichier> fichiers, IProgress<double>? progres, CancellationToken annulation)
    {
        if (Complet(dossier, fichiers))
        {
            return;
        }

        var provisoire = dossier + $".{Guid.NewGuid():N}.tmp";
        try
        {
            Directory.CreateDirectory(provisoire);
            long recu = 0;
            var total = fichiers.Sum(f => f.Taille);
            var tampon = new byte[1 << 20];
            foreach (var fichier in fichiers)
            {
                using var reponse = await client.GetAsync(
                    new Uri($"{Depot}{Revision}/{fichier.Source}"), HttpCompletionOption.ResponseHeadersRead, annulation);
                reponse.EnsureSuccessStatusCode();
                using var empreinte = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                await using (var entree = await reponse.Content.ReadAsStreamAsync(annulation))
                await using (var sortie = File.Create(Path.Combine(provisoire, fichier.Nom)))
                {
                    int lus;
                    while ((lus = await entree.ReadAsync(tampon, annulation)) > 0)
                    {
                        empreinte.AppendData(tampon, 0, lus);
                        await sortie.WriteAsync(tampon.AsMemory(0, lus), annulation);
                        recu += lus;
                        progres?.Report(Math.Min(1, (double)recu / total));
                    }
                }

                var obtenue = Convert.ToHexStringLower(empreinte.GetHashAndReset());
                if (obtenue != fichier.Sha256)
                {
                    throw new PersienneException(
                        Textes.Formater("TelechargementRejete", fichier.Nom, obtenue, fichier.Sha256));
                }
            }

            // Reste d'une installation incomplète (fichier effacé à la main, par exemple).
            if (Directory.Exists(dossier))
            {
                Directory.Delete(dossier, recursive: true);
            }

            Directory.Move(provisoire, dossier);
        }
        catch (Exception e) when (e is HttpRequestException or IOException or UnauthorizedAccessException
            || (e is OperationCanceledException && !annulation.IsCancellationRequested))
        {
            throw new PersienneException(Textes.Formater("InstallationImpossible", dossier, e.Message), e);
        }
        finally
        {
            if (Directory.Exists(provisoire))
            {
                Directory.Delete(provisoire, recursive: true);
            }
        }
    }

    /// <summary>
    /// Supprime le modèle et les restes de téléchargement. Le dossier parent reste : PERSIENNE_MODELES peut désigner un
    /// dossier de la personne.
    /// </summary>
    public static void Desinstaller() => Desinstaller(Dossier);

    internal static void Desinstaller(string dossier)
    {
        var enCours = dossier;
        try
        {
            // Renommé d'abord : sous Windows, un fichier ouvert ailleurs refuse le renommage et le modèle reste entier,
            // au lieu d'être à moitié supprimé.
            if (Directory.Exists(dossier))
            {
                Directory.Move(dossier, dossier + $".{Guid.NewGuid():N}.tmp");
            }

            var parent = Path.GetDirectoryName(dossier)!;
            if (!Directory.Exists(parent))
            {
                return;
            }

            var prefixe = Path.GetFileName(dossier) + ".";
            foreach (var reste in Directory.GetDirectories(parent, prefixe + "*.tmp"))
            {
                if (Guid.TryParseExact(Path.GetFileName(reste)[prefixe.Length..^".tmp".Length], "N", out _))
                {
                    enCours = reste;
                    Directory.Delete(reste, recursive: true);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new PersienneException(Textes.Formater("DesinstallationImpossible", enCours, e.Message), e);
        }
    }

    private static bool Complet(string dossier, IReadOnlyList<Fichier> fichiers) => fichiers.All(f =>
        new FileInfo(Path.Combine(dossier, f.Nom)) is { Exists: true } present && present.Length == f.Taille);

    internal sealed record Fichier(string Nom, string Source, long Taille, string Sha256);
}
