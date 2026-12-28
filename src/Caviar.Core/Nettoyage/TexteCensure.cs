using System.Text;
using System.Text.RegularExpressions;
using Caviar.Core.Modele;
using Caviar.Core.Texte;

namespace Caviar.Core.Nettoyage;

/// <summary>Ce que les zones ont retiré des pages, pour le chercher dans le reste du fichier.</summary>
internal sealed class TexteCensure
{
    private const double Tolerance = 0.1;

    /// <summary>Mots trop courants pour désigner à eux seuls un passage de plusieurs mots.</summary>
    private static readonly HashSet<string> Courants =
        [
            "les", "des", "une", "aux", "sur", "par", "pour", "dans", "avec", "son", "ses", "ces", "nos", "vos", "est",
            "qui", "que", "mme", "mlle", "monsieur", "madame",
        ];

    private readonly HashSet<string> _motifs = [];
    private Regex? _recherche;

    private Regex? Recherche => _motifs.Count == 0 ? null : _recherche ??= new Regex(
        // Mot entier : « Marc » ne touche ni « marché » ni « Marcel ».
        $@"(?<![\p{{L}}\p{{N}}])(?:{string.Join('|', _motifs.OrderByDescending(m => m.Length))})(?![\p{{L}}\p{{N}}])",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Retient le passage couvert, et chacun des mots qu'il touche, même en partie : une zone tracée à la souris
    /// peut manquer la première lettre d'un nom.
    /// </summary>
    public void Relever(TextePage page, IReadOnlyCollection<Zone> zones)
    {
        var couverts = page.Rectangles.Select(r => r is { } c && zones.Any(z => Recouvre(c, z.Rectangle))).ToArray();
        var debut = Array.IndexOf(couverts, true);
        if (debut < 0)
        {
            return;
        }

        var passage = new StringBuilder();
        for (var i = debut; i <= Array.LastIndexOf(couverts, true); i++)
        {
            // Les espaces déduits de la mise en page n'ont pas de rectangle.
            passage.Append(couverts[i] || page.Rectangles[i] is null ? page.Texte[i] : ' ');
        }

        var mots = Regex.Matches(page.Texte, @"\S+")
            .Where(m => Enumerable.Range(m.Index, m.Length).Any(i => couverts[i]))
            .Select(m => m.Value)
            .ToList();
        // Le passage entier, ligne par ligne et morceau par morceau : deux zones éloignées n'en font pas un seul.
        foreach (var morceau in passage.ToString().Split(["  ", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            Ajouter(morceau, 2);
        }

        Ajouter(passage.ToString(), 2);
        foreach (var mot in mots)
        {
            Ajouter(mot, mots.Count == 1 ? 2 : 3);
        }
    }

    public bool Cite(string? texte) =>
        texte is not null && Recherche is { } recherche && recherche.IsMatch(Normalisation.Normaliser(texte).Texte);

    /// <summary>Le texte avec des « ■ » à la place des passages censurés.</summary>
    public string Masquer(string texte)
    {
        if (Recherche is not { } recherche)
        {
            return texte;
        }

        var (normalise, origine) = Normalisation.Normaliser(texte);
        var masque = texte.ToCharArray();
        foreach (Match trouve in recherche.Matches(normalise))
        {
            var fin = trouve.Index + trouve.Length;
            // Jusqu'au caractère d'origine suivant, pour emporter les accents écrits à part.
            var jusqua = fin < origine.Count ? origine[fin] : texte.Length;
            for (var i = origine[trouve.Index]; i < jusqua; i++)
            {
                if (!char.IsWhiteSpace(masque[i]))
                {
                    masque[i] = '■';
                }
            }
        }

        return new string(masque);
    }

    private void Ajouter(string passage, int minimum)
    {
        var mots = Regex.Matches(Normalisation.Normaliser(passage).Texte, @"[\p{L}\p{N}]+")
            .Select(m => m.Value)
            .ToList();
        var lettres = mots.Sum(m => m.Length);
        if (lettres < minimum || (minimum > 2 && mots.Count == 1 && Courants.Contains(mots[0])))
        {
            return;
        }

        // Les séparateurs sont libres : « Jean Dupont » se retrouve dans « jean.dupont » comme dans « JeanDupont ».
        if (_motifs.Add(string.Join(@"[^\p{L}\p{N}]*", mots)))
        {
            _recherche = null;
        }
    }

    private static bool Recouvre(RectanglePdf a, RectanglePdf b) =>
        Math.Min(a.Droite, b.Droite) - Math.Max(a.X, b.X) > Tolerance && Math.Min(a.Bas, b.Bas) - Math.Max(a.Y, b.Y) > Tolerance;
}
