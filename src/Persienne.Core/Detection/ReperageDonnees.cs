using System.Text.RegularExpressions;
using Persienne.Core.Modele;
using Persienne.Core.Texte;

namespace Persienne.Core.Detection;

/// <summary>
/// Les données sensibles reconnaissables à leur forme, et à leur clé de contrôle quand elles en ont une.
/// Tout se calcule sur place ; les noms et adresses n'en font pas partie.
/// </summary>
public sealed class ReperageDonnees : IDetecteur
{
    // Ni lettre ni chiffre de part et d'autre : on ne découpe pas un numéro dans une référence plus longue.
    private const string Avant = @"(?<![\p{L}\p{N}])";
    private const string Apres = @"(?![\p{L}\p{N}])";

    // Entre deux groupes, retour à la ligne compris.
    private const string S = @"[\s.\-‐‑–]?";

    // Sans retour à la ligne, pour les numéros dont rien ne dit où ils s'arrêtent.
    private const string H = @"[\p{Zs}\t.\-‐‑–]?";

    /// <summary>
    /// À longueur égale, la première règle l'emporte. Chaque présentation a sa règle : une seule, gourmande,
    /// avalerait le nombre qui suit et manquerait la valeur.
    /// </summary>
    private static readonly (Categorie Categorie, Regex Motif, Func<string, bool> Valide)[] Regles =
    [
        Regle(Categorie.Email,
            @"[\p{L}\p{M}\p{N}._%+\-'’]+@(?:[\p{L}\p{M}\p{N}\-]+\.)+\p{L}{2,}", _ => true),
        Regle(Categorie.SecuriteSociale,
            $"[123478]{S}[0-9]{{2}}{S}[0-9]{{2}}{S}(?:2[ABab]|[0-9]{{2}}){S}[0-9]{{3}}{S}[0-9]{{3}}{S}[0-9]{{2}}", CleSecu),
        Regle(Categorie.Siret, $"[0-9]{{3}}{S}[0-9]{{3}}{S}[0-9]{{3}}{S}[0-9]{{5}}", Luhn),
        Regle(Categorie.CarteBancaire, "[2-6][0-9]{12,18}", Luhn),
        Regle(Categorie.CarteBancaire, $"[2-6][0-9]{{3}}(?:{S}[0-9]{{4}}){{3}}", Luhn),
        Regle(Categorie.CarteBancaire, $"[2-6][0-9]{{3}}(?:{S}[0-9]{{4}}){{3}}{S}[0-9]{{3}}", Luhn),
        Regle(Categorie.CarteBancaire, $"[2-6][0-9]{{3}}(?:{S}[0-9]{{4}}){{2}}{S}[0-9]{{1,3}}", Luhn),
        Regle(Categorie.CarteBancaire, $"3[0-9]{{3}}{S}[0-9]{{6}}{S}[0-9]{{4,5}}", Luhn), // American Express, Diners
        Regle(Categorie.Telephone, $"0[1-9](?:{S}[0-9]{{2}}){{4}}", _ => true),
        Regle(Categorie.Telephone, $@"(?:\+|00)33{S}(?:\(0\){S})?[1-9](?:{S}[0-9]{{2}}){{4}}", _ => true),
        Regle(Categorie.Telephone, $@"\+[1-9](?:{H}\(?{H}[0-9]\)?){{6,14}}", _ => true),
        // Suivi de « 00… », c'est le début d'un SIRET (ici à clé fausse) ; aucun code postal ne commence ainsi.
        Regle(Categorie.Siren, $"[0-9]{{3}}(?:{H}[0-9]{{3}}){{2}}(?!{H}00[0-9]{{3}}{Apres})", Luhn),
    ];

    private static readonly Regex DebutIban = new(Avant + "[A-Z]{2}[0-9]{2}", RegexOptions.CultureInvariant);

    public IEnumerable<Proposition> Detecter(TextePage page)
    {
        var trouves = Ibans(page.Texte).ToList();
        foreach (var (categorie, motif, valide) in Regles)
        {
            trouves.AddRange(motif.Matches(page.Texte)
                .Select(m => m.Groups["valeur"])
                .Where(v => valide(v.Value))
                .Select(v => (categorie, v.Index, v.Length)));
        }

        // Seul est écarté ce qu'un autre couvre en entier : deux valeurs qui se chevauchent sont toutes deux gardées.
        var gardes = new List<(Categorie Categorie, int Debut, int Longueur)>();
        foreach (var t in trouves.OrderByDescending(t => t.Longueur)) // tri stable : l'ordre des règles départage
        {
            if (!gardes.Any(g => g.Debut <= t.Debut && g.Debut + g.Longueur >= t.Debut + t.Longueur))
            {
                gardes.Add(t);
            }
        }

        return gardes.OrderBy(g => g.Debut).Select(g => new Proposition(
            page.ZonesDe(g.Debut, g.Longueur), page.Texte.Substring(g.Debut, g.Longueur), g.Categorie, Origine.Reperage))
            .ToList();
    }

    // La recherche avant (?=…) essaie chaque position : une valeur refusée n'en masque pas une autre commencée dedans.
    private static (Categorie, Regex, Func<string, bool>) Regle(Categorie categorie, string motif, Func<string, bool> valide) =>
        (categorie, new Regex($"{Avant}(?=(?<valeur>{motif}){Apres})", RegexOptions.CultureInvariant), valide);

    /// <summary>
    /// La longueur d'un IBAN dépend du pays : on retient le plus long passage, de 15 à 34 caractères,
    /// dont la clé modulo 97 est juste.
    /// </summary>
    private static IEnumerable<(Categorie Categorie, int Debut, int Longueur)> Ibans(string texte)
    {
        foreach (Match depart in DebutIban.Matches(texte))
        {
            var compact = "";
            var fin = 0;
            for (var i = depart.Index; i < texte.Length && compact.Length < 34; i++)
            {
                if (char.IsAsciiLetterUpper(texte[i]) || char.IsAsciiDigit(texte[i]))
                {
                    compact += texte[i];
                    var finDeMot = i + 1 == texte.Length || !char.IsLetterOrDigit(texte[i + 1]);
                    if (finDeMot && compact.Length >= 15 && Modulo97(compact[4..] + compact[..4]) == 1)
                    {
                        fin = i + 1;
                    }
                }
                // Un seul séparateur entre deux caractères.
                else if (!(char.IsWhiteSpace(texte[i]) || texte[i] is '-' or '.') || !char.IsLetterOrDigit(texte[i - 1]))
                {
                    break;
                }
            }

            if (fin > 0)
            {
                yield return (Categorie.Iban, depart.Index, fin - depart.Index);
            }
        }
    }

    /// <summary>Le reste modulo 97 d'une suite de chiffres et de majuscules, où A vaut 10 et Z 35.</summary>
    private static int Modulo97(string valeur) => valeur.Aggregate(0, (reste, c) =>
        char.IsAsciiDigit(c) ? ((reste * 10) + c - '0') % 97 : ((reste * 100) + c - 'A' + 10) % 97);

    private static bool CleSecu(string valeur)
    {
        var compact = string.Concat(valeur.Where(char.IsLetterOrDigit)).ToUpperInvariant();
        // La Corse (2A, 2B) compte comme les départements 19 et 18.
        var numero = compact[..13].Replace("2A", "19").Replace("2B", "18");
        return numero.All(char.IsAsciiDigit) && int.Parse(compact[13..]) == 97 - Modulo97(numero);
    }

    private static bool Luhn(string valeur)
    {
        var chiffres = valeur.Where(char.IsAsciiDigit).Select(c => c - '0').Reverse().ToList();
        var somme = chiffres.Select((c, i) => i % 2 == 0 ? c : c < 5 ? c * 2 : (c * 2) - 9).Sum();
        // Une suite de zéros a une clé juste, mais n'identifie personne.
        return somme > 0 && somme % 10 == 0;
    }
}
