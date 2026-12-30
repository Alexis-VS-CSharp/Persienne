using System.Globalization;
using System.Text;

namespace Persienne.Core.Texte;

/// <summary>Comparer des textes sans tenir compte des majuscules ni des accents.</summary>
internal static class Normalisation
{
    /// <summary>
    /// Le texte en minuscules, sans accents ni ligatures. <c>Origine[i]</c> est la position, dans le texte reçu,
    /// du caractère qui a donné <c>Texte[i]</c>.
    /// </summary>
    public static (string Texte, List<int> Origine) Normaliser(string source)
    {
        var texte = new StringBuilder();
        var origine = new List<int>();
        for (var i = 0; i < source.Length;)
        {
            // Un caractère isolé d'une paire de substitution ferait échouer Normalize.
            Rune.DecodeFromUtf16(source.AsSpan(i), out var rune, out var longueur);
            foreach (var c in rune.ToString().Normalize(NormalizationForm.FormKD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    texte.Append(char.ToLowerInvariant(c));
                    origine.Add(i);
                }
            }

            i += longueur;
        }

        return (texte.ToString(), origine);
    }
}
