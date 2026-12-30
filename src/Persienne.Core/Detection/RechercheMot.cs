using System.Text.RegularExpressions;
using Persienne.Core.Modele;
using Persienne.Core.Texte;

namespace Persienne.Core.Detection;

/// <summary>
/// Toutes les occurrences d'un mot ou d'une expression, sans tenir compte des majuscules ni des accents.
/// Seuls les mots entiers comptent : « Marc » ne touche ni « marché » ni « Marcel ».
/// </summary>
public sealed class RechercheMot : IDetecteur
{
    private readonly Regex _motif;

    public RechercheMot(string expression)
    {
        var mots = Normalisation.Normaliser(expression).Texte.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (mots.Length == 0)
        {
            throw new PersienneException("La recherche est vide : saisissez un mot ou une expression.");
        }

        // Une limite n'a de sens que du côté où l'expression finit par une lettre ou un chiffre : « @exemple » suit un nom.
        var avant = char.IsLetterOrDigit(mots[0][0]) ? @"(?<![\p{L}\p{N}])" : "";
        var apres = char.IsLetterOrDigit(mots[^1][^1]) ? @"(?![\p{L}\p{N}])" : "";
        // « \s+ » : l'expression peut passer à la ligne.
        _motif = new Regex(
            avant + string.Join(@"\s+", mots.Select(m => string.Concat(m.Select(Motif)))) + apres,
            RegexOptions.CultureInvariant);
    }

    public IEnumerable<Proposition> Detecter(TextePage page)
    {
        var (texte, origine) = Normalisation.Normaliser(page.Texte);
        foreach (Match trouve in _motif.Matches(texte))
        {
            var debut = origine[trouve.Index];
            var fin = trouve.Index + trouve.Length;
            // Jusqu'au caractère d'origine suivant, pour emporter les accents écrits à part.
            var longueur = (fin < origine.Count ? origine[fin] : page.Texte.Length) - debut;
            yield return new Proposition(
                page.ZonesDe(debut, longueur), page.Texte.Substring(debut, longueur), Categorie.Autre, Origine.Recherche);
        }
    }

    private static string Motif(char c) => c switch
    {
        '\'' or '’' or '‘' => "['’‘]",
        // Un mot composé peut être coupé après son trait d'union.
        '-' or '‐' or '–' => @"[\-‐–]\n?",
        _ => Regex.Escape(c.ToString()),
    };
}
