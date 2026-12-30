using System.Text.RegularExpressions;
using Persienne.Core.Modele;
using Persienne.Core.Texte;

namespace Persienne.Core.Nettoyage;

/// <summary>Ce que les zones ont retiré des pages, pour le chercher dans le reste du fichier.</summary>
internal sealed class TexteCensure
{
    private const double Tolerance = 0.1;

    /// <summary>Longueur au-delà de laquelle des zones recollées ne sont plus une même valeur coupée.</summary>
    private const int LongueurValeur = 200;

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

        // Les espaces déduits de la mise en page n'ont pas de rectangle.
        var visible = string.Concat(page.Texte.Select((c, i) => couverts[i] || page.Rectangles[i] is null ? c : ' '));
        var passage = visible[debut..(Array.LastIndexOf(couverts, true) + 1)];

        var mots = Regex.Matches(page.Texte, @"\S+")
            .Where(m => Enumerable.Range(m.Index, m.Length).Any(i => couverts[i]))
            .Select(m => m.Value)
            .ToList();
        // Le passage entier, ligne par ligne et morceau par morceau : deux zones éloignées n'en font pas un seul.
        foreach (var morceau in passage.Split(["  ", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            Ajouter(morceau, 2);
        }

        Ajouter(passage, 2);
        Recoller(page, zones, couverts, visible);
        foreach (var mot in mots)
        {
            Ajouter(mot, mots.Count == 1 ? 2 : 3);
        }
    }

    /// <summary>
    /// Une valeur coupée en fin de ligne a une zone par ligne, parmi d'autres : on recolle les zones qui se suivent
    /// dans la lecture sans lettre ni chiffre resté visible entre elles.
    /// </summary>
    private void Recoller(TextePage page, IReadOnlyCollection<Zone> zones, bool[] couverts, string visible)
    {
        var plages = zones
            .Select(z => Enumerable.Range(0, couverts.Length)
                .Where(i => page.Rectangles[i] is { } c && Recouvre(c, z.Rectangle))
                .ToList())
            .Where(p => p.Count > 0)
            .Select(p => (Debut: p[0], Fin: p[^1]))
            .OrderBy(p => p.Debut)
            .ToList();
        for (var i = 0; i < plages.Count; i++)
        {
            var (debut, fin) = plages[i];
            foreach (var suivante in plages.Skip(i + 1).Where(p => p.Fin - debut < LongueurValeur))
            {
                if (Enumerable.Range(fin, Math.Max(0, suivante.Debut - fin))
                    .Any(k => !couverts[k] && char.IsLetterOrDigit(page.Texte[k])))
                {
                    break;
                }

                fin = Math.Max(fin, suivante.Fin);
                Ajouter(visible[debut..(fin + 1)], 2);
            }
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
