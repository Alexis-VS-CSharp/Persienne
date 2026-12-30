using Persienne.Core.Modele;
using Persienne.Core.Texte;
using iText.Kernel.Exceptions;
using iText.Kernel.Pdf;

namespace Persienne.Core.Censure;

/// <summary>
/// Un PDF ouvert pour être censuré. Le fichier est lu une fois, puis aplati en mémoire ;
/// il n'est jamais modifié.
/// </summary>
public sealed class DocumentPdf
{
    private readonly string _source;
    private readonly byte[] _contenu;

    private DocumentPdf(string source, byte[] contenu, IReadOnlyList<(double, double)> tailles)
    {
        _source = source;
        _contenu = contenu;
        TaillesPages = tailles;
    }

    /// <summary>Largeur et hauteur affichées de chaque page, en points.</summary>
    public IReadOnlyList<(double Largeur, double Hauteur)> TaillesPages { get; }

    public int NombrePages => TaillesPages.Count;

    /// <summary>Le PDF aplati, celui sur lequel les zones sont placées : à afficher tel quel.</summary>
    public ReadOnlyMemory<byte> Contenu => _contenu;

    public static DocumentPdf Ouvrir(string chemin)
    {
        var source = Path.GetFullPath(chemin);
        byte[] octets;
        try
        {
            octets = File.ReadAllBytes(source);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new PersienneException($"Impossible de lire « {chemin} » : vérifiez que le fichier existe et que vous y avez accès.", e);
        }

        const string protege = "est protégé par un mot de passe. Enregistrez-en une copie sans protection, puis réessayez.";
        try
        {
            using (var lecture = new PdfReader(new MemoryStream(octets)))
            using (var essai = new PdfDocument(lecture))
            {
                // Y compris la seule protection des droits, sans mot de passe à l'ouverture.
                if (lecture.IsEncrypted())
                {
                    throw new PersienneException($"« {chemin} » {protege}");
                }

                if (essai.GetNumberOfPages() == 0)
                {
                    throw new PersienneException($"« {chemin} » est illisible : il ne contient aucune page.");
                }
            }

            var contenu = Aplatissement.Aplatir(octets);
            using var document = new PdfDocument(new PdfReader(new MemoryStream(contenu)));
            var tailles = Enumerable.Range(1, document.GetNumberOfPages())
                .Select(i => new GeometriePage(document.GetPage(i)))
                .Select(g => (g.Largeur, g.Hauteur))
                .ToList();
            return new DocumentPdf(source, contenu, tailles);
        }
        catch (BadPasswordException e)
        {
            throw new PersienneException($"« {chemin} » {protege}", e);
        }
        catch (Exception e) when (e is not PersienneException)
        {
            throw new PersienneException($"« {chemin} » est illisible : ce n'est pas un PDF valide, ou il est abîmé ({e.Message}).", e);
        }
    }

    public TextePage LireTexte(int page) => Extraire(page, ExtracteurTexte.Lire);

    /// <summary>Pour chercher : une page en colonnes se lit de deux façons (voir <see cref="ExtracteurTexte.Lectures"/>).</summary>
    internal IReadOnlyList<TextePage> LireLectures(int page) => Extraire(page, ExtracteurTexte.Lectures);

    private T Extraire<T>(int page, Func<PdfPage, int, T> lire)
    {
        VerifierPage(page);
        using var document = new PdfDocument(new PdfReader(new MemoryStream(_contenu)));
        return lire(document.GetPage(page), page);
    }

    /// <summary>
    /// Écrit une copie censurée, puis la relit. Si un contenu subsiste sous une zone, rien n'est écrit
    /// à <paramref name="destination"/>.
    /// </summary>
    public void Censurer(IReadOnlyCollection<Zone> zones, string destination) =>
        Censurer(zones, destination, chemin => Censeur.Ecrire(_contenu, zones, chemin));

    /// <summary>L'écriture est remplaçable pour éprouver la vérification, qui, elle, ne l'est pas.</summary>
    internal void Censurer(IReadOnlyCollection<Zone> zones, string destination, Action<string> ecrire)
    {
        foreach (var zone in zones)
        {
            Valider(zone);
        }

        var cible = Path.GetFullPath(destination);
        if (EstLaSource(cible))
        {
            throw new PersienneException($"« {destination} » est le fichier d'origine, qui n'est jamais modifié. Choisissez un autre nom pour la copie.");
        }

        // Fichier provisoire à côté de la cible : la copie n'y apparaît qu'une fois vérifiée.
        var provisoire = Path.Combine(Path.GetDirectoryName(cible)!, $".persienne-{Guid.NewGuid():N}.tmp");
        try
        {
            ecrire(provisoire);
            Verificateur.Verifier(provisoire, zones);
            File.Move(provisoire, cible, overwrite: true);
        }
        catch (Exception e) when (e is not PersienneException)
        {
            throw new PersienneException($"La censure a échoué, aucune copie n'a été écrite : {e.Message}", e);
        }
        finally
        {
            // File.Delete lèverait sur un dossier absent, et masquerait l'erreur d'origine.
            if (File.Exists(provisoire))
            {
                File.Delete(provisoire);
            }
        }
    }

    /// <summary>Le chemin désigne-t-il le fichier ouvert, directement ou par des liens symboliques ?</summary>
    public bool EstLaSource(string chemin)
    {
        var casse = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return string.Equals(Resoudre(Path.GetFullPath(chemin)), Resoudre(_source), casse);
    }

    // Dossier par dossier : un lien peut se trouver au milieu du chemin, pas seulement au bout.
    private static string Resoudre(string chemin)
    {
        var parent = Path.GetDirectoryName(chemin);
        if (parent is null)
        {
            return chemin;
        }

        var complet = Path.Combine(Resoudre(parent), Path.GetFileName(chemin));
        FileSystemInfo entree = Directory.Exists(complet) ? new DirectoryInfo(complet) : new FileInfo(complet);
        return entree.LinkTarget is null ? complet : entree.ResolveLinkTarget(returnFinalTarget: true)?.FullName ?? complet;
    }

    private void VerifierPage(int page)
    {
        if (page < 1 || page > NombrePages)
        {
            throw new PersienneException($"La page {page} n'existe pas : le document a {NombrePages} page(s).");
        }
    }

    private void Valider(Zone zone)
    {
        VerifierPage(zone.Page);
        var r = zone.Rectangle;
        var (largeur, hauteur) = TaillesPages[zone.Page - 1];
        // Les comparaisons sont écrites pour refuser aussi NaN.
        if (!(r.Largeur > 0 && r.Hauteur > 0 && r.X < largeur && r.Y < hauteur && r.Droite > 0 && r.Bas > 0))
        {
            throw new PersienneException(
                $"Zone invalide page {zone.Page} ({r.X} ; {r.Y} ; {r.Largeur} × {r.Hauteur}) : elle doit avoir une taille positive et toucher la page ({largeur} × {hauteur} points).");
        }
    }
}
