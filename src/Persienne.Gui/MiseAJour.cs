using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Persienne.Core.Modele;

namespace Persienne.Gui;

/// <summary>Un fichier joint à une publication. <c>Digest</c> vaut « sha256:… » quand GitHub le donne.</summary>
internal sealed record FichierPublie(string Nom, Uri Adresse, long Taille, string? Digest);

/// <summary>La dernière version publiée : son numéro, sans le « v », et ses fichiers.</summary>
internal sealed record Publication(string Version, IReadOnlyList<FichierPublie> Fichiers);

/// <summary>La recherche d'une version plus récente sur GitHub, faite seulement à la demande ou avec l'accord de la personne.</summary>
internal static class MiseAJour
{
    public static Uri Page { get; } = new("https://github.com/Alexis-VS-CSharp/Persienne/releases");

    private static readonly Uri Api = new("https://api.github.com/repos/Alexis-VS-CSharp/Persienne/releases/latest");

    private static readonly JsonSerializerOptions Format = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Par où passe la requête ; remplaçable par les tests. Sans témoins : rien ne suit d'une requête à l'autre.</summary>
    internal static HttpMessageHandler Reseau { get; set; } = new HttpClientHandler { UseCookies = false };

    /// <summary>Où l'accord est retenu ; remplaçable par les tests.</summary>
    internal static string Fichier { get; set; } = Preferences.Chemin("mise-a-jour");

    /// <summary>La vérification au lancement est désactivée tant que « oui » n'est pas écrit.</summary>
    internal static bool Acceptee => Preferences.Lire(Fichier) == "oui";

    /// <summary>
    /// La question revient tant qu'elle n'a pas reçu de réponse. « non » n'en est pas une : les versions précédentes
    /// l'écrivaient au seul affichage de la question.
    /// </summary>
    internal static bool DejaRepondu => Preferences.Lire(Fichier) is "oui" or "refus";

    /// <exception cref="IOException">Ou <see cref="UnauthorizedAccessException"/> : à signaler à l'écran.</exception>
    internal static void Enregistrer(bool accord) => Preferences.Ecrire(Fichier, accord ? "oui" : "refus");

    /// <summary>Où vont les fichiers téléchargés : pas /tmp, souvent trop petit ; remplaçable par les tests.</summary>
    internal static string Telechargements { get; set; } = Preferences.Chemin("telechargements");

    /// <summary>
    /// Télécharge un fichier publié et rend son chemin. Il n'y prend son nom qu'une fois son SHA-256 reconnu : un
    /// fichier partiel, ou qui ne correspond pas, est supprimé. La progression va de 0 à 1.
    /// </summary>
    /// <exception cref="PersienneException">Le message à montrer.</exception>
    internal static async Task<string> Telecharger(FichierPublie fichier, IProgress<double>? progres, CancellationToken annulation)
    {
        if (fichier.Digest is not { } attendue || !attendue.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
        {
            throw new PersienneException(Textes.Formater("EmpreinteAbsente", fichier.Nom));
        }

        if (fichier.Adresse.Scheme != Uri.UriSchemeHttps)
        {
            throw new PersienneException(Textes.Formater("AdresseRefusee", fichier.Adresse));
        }

        var chemin = Path.GetFullPath(Path.Combine(Telechargements, fichier.Nom));
        var partiel = chemin + ".partiel";
        try
        {
            Directory.CreateDirectory(Telechargements);
            // Le délai par défaut (100 s) ne borne que l'attente des en-têtes avec ResponseHeadersRead.
            using var client = new HttpClient(Reseau, disposeHandler: false);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Persienne");
            using var reponse = await client.GetAsync(fichier.Adresse, HttpCompletionOption.ResponseHeadersRead, annulation);
            reponse.EnsureSuccessStatusCode();
            using var empreinte = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using (var entree = await reponse.Content.ReadAsStreamAsync(annulation))
            await using (var sortie = File.Create(partiel))
            {
                var tampon = new byte[1 << 20];
                long recu = 0;
                int lus;
                while ((lus = await entree.ReadAsync(tampon, annulation)) > 0)
                {
                    empreinte.AppendData(tampon, 0, lus);
                    await sortie.WriteAsync(tampon.AsMemory(0, lus), annulation);
                    recu += lus;
                    progres?.Report(Math.Min(1, (double)recu / Math.Max(1, fichier.Taille)));
                }
            }

            if (!Convert.ToHexString(empreinte.GetHashAndReset()).Equals(attendue["sha256:".Length..], StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(chemin); // un téléchargement précédent de même nom n'a plus à être proposé
                throw new PersienneException(Textes.Formater("EmpreinteDifferente", fichier.Nom));
            }

            File.Move(partiel, chemin, overwrite: true);
            return chemin;
        }
        catch (Exception e) when (e is HttpRequestException or IOException or UnauthorizedAccessException
            || (e is OperationCanceledException && !annulation.IsCancellationRequested))
        {
            throw new PersienneException(Textes.Formater("TelechargementEchoue", e.Message), e);
        }
        finally
        {
            if (File.Exists(partiel))
            {
                File.Delete(partiel);
            }
        }
    }

    /// <summary>La version du Microsoft Store, installée sous « WindowsApps », est mise à jour par le Store.</summary>
    internal static bool DuStore(string? executable) =>
        executable?.Contains(@"\WindowsApps\", StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>La dernière publication, ou nul si elle n'a pas pu être connue : hors ligne, refus de l'API, réponse illisible.</summary>
    internal static async Task<Publication?> Derniere()
    {
        try
        {
            using var client = new HttpClient(Reseau, disposeHandler: false) { Timeout = TimeSpan.FromSeconds(15) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Persienne"); // exigé par l'API ; ne désigne ni la personne ni sa machine
            var reponse = JsonSerializer.Deserialize<Reponse>(await client.GetStringAsync(Api), Format);
            if (reponse?.TagName is not { } etiquette || Lire(etiquette) is null)
            {
                return null;
            }

            var fichiers = new List<FichierPublie>();
            foreach (var joint in reponse.Assets ?? [])
            {
                if (joint is { Name: { } nom, BrowserDownloadUrl: { } adresse } && Uri.TryCreate(adresse, UriKind.Absolute, out var uri))
                {
                    fichiers.Add(new(nom, uri, joint.Size, joint.Digest));
                }
            }

            return new(etiquette.TrimStart('v'), fichiers);
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException or IOException
            or JsonException or InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>Faux aussi quand l'un des deux n'est pas un numéro « X.Y.Z » : rien à proposer.</summary>
    internal static bool PlusRecente(string publiee, string installee)
    {
        if (Lire(publiee) is not { } p || Lire(installee) is not { } i)
        {
            return false;
        }

        var ordre = p.Numero.CompareTo(i.Numero);
        return (ordre != 0 ? ordre : ComparerSuffixes(p.Suffixe, i.Suffixe)) > 0;
    }

    private static (Version Numero, string? Suffixe)? Lire(string texte)
    {
        var lu = Regex.Match(texte, @"^v?(\d+\.\d+\.\d+)(?:-([0-9A-Za-z.-]+))?(?:\+.*)?$");
        return lu.Success && Version.TryParse(lu.Groups[1].Value, out var numero)
            ? (numero, lu.Groups[2].Success ? lu.Groups[2].Value : null)
            : null;
    }

    /// <summary>L'ordre de SemVer : « beta.2 » avant « beta.10 », et toute version à suffixe avant la même sans.</summary>
    private static int ComparerSuffixes(string? a, string? b)
    {
        if (a is null || b is null)
        {
            return (a is null).CompareTo(b is null);
        }

        var (x, y) = (a.Split('.'), b.Split('.'));
        for (var i = 0; i < Math.Min(x.Length, y.Length); i++)
        {
            var ordre = int.TryParse(x[i], out var m) && int.TryParse(y[i], out var n)
                ? m.CompareTo(n)
                : string.CompareOrdinal(x[i], y[i]);
            if (ordre != 0)
            {
                return ordre;
            }
        }

        return x.Length.CompareTo(y.Length);
    }

    private sealed record Reponse(string? TagName, List<Joint?>? Assets);

    private sealed record Joint(string? Name, string? BrowserDownloadUrl, long Size, string? Digest);
}
