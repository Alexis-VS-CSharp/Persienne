using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using Persienne.Core.Texte;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.Tokenizers;

namespace Persienne.Ia;

/// <summary>
/// Repère les noms de personnes et les adresses postales avec GLiNER, sur la machine.
/// Ses propositions sont à relire : il peut en oublier et en inventer.
/// </summary>
public sealed partial class DetecteurIa : IDetecteur, IDisposable
{
    // Constantes du modèle (gliner_config.json, added_tokens.json).
    private const long Cls = 1, Sep = 2, Inconnu = 3, Ent = 250103, SepEtiquettes = 250104;
    private const int LargeurMax = 12;
    private const int JetonsParMotMax = 16; // seul le premier sert au modèle
    private const float Seuil = 0.5f;

    private static readonly (string Etiquette, Categorie Categorie)[] Categories =
    [
        ("person", Categorie.Nom),
        ("address", Categorie.Adresse),
    ];

    private readonly SentencePieceTokenizer _vocabulaire;
    private readonly InferenceSession _session;

    private DetecteurIa(SentencePieceTokenizer vocabulaire, InferenceSession session)
    {
        _vocabulaire = vocabulaire;
        _session = session;
    }

    /// <summary>Charge le modèle installé (quelques secondes). Aucun accès réseau.</summary>
    /// <param name="telecharger">
    /// Comment obtenir le modèle, pour les messages d'erreur ; par défaut, la ligne de commande.
    /// </param>
    public static DetecteurIa Ouvrir(string telecharger = $"lancez « {ModeleIa.CommandeInstallation} »")
    {
        if (!ModeleIa.EstInstalle)
        {
            throw new PersienneException(
                $"Le modèle d'IA n'est pas installé. Pour le télécharger (environ {ModeleIa.Taille / 1_000_000} Mo, une seule fois), {telecharger}.");
        }

        try
        {
            // Sous Windows, ONNX Runtime émet sinon des événements de télémétrie.
            OrtEnv.Instance().DisableTelemetryEvents();
        }
        catch (Exception e) when (e is TypeInitializationException or DllNotFoundException)
        {
            throw new PersienneException(MoteurAbsent(OperatingSystem.IsWindows(), RuntimeInformation.ProcessArchitecture), e);
        }

        try
        {
            using var flux = File.OpenRead(Path.Combine(ModeleIa.Dossier, ModeleIa.Vocabulaire));
            var vocabulaire = SentencePieceTokenizer.Create(flux, addBeginningOfSentence: false);
            // Sans cela, ONNX Runtime affiche des avertissements sur l'optimisation de ce modèle, sans effet sur le résultat.
            using var options = new SessionOptions { LogSeverityLevel = OrtLoggingLevel.ORT_LOGGING_LEVEL_ERROR };
            return new DetecteurIa(vocabulaire, new InferenceSession(Path.Combine(ModeleIa.Dossier, ModeleIa.Reseau), options));
        }
        catch (Exception e)
        {
            throw new PersienneException(
                $"Le modèle d'IA de « {ModeleIa.Dossier} » ne se charge pas ({e.Message}). Supprimez ce dossier, puis {telecharger}.", e);
        }
    }

    internal static string MoteurAbsent(bool windows, Architecture architecture)
    {
        if (!windows)
        {
            // La bibliothèque fournie par Microsoft exige glibc : Alpine (musl) doit fournir la sienne.
            return "Le moteur d'IA (ONNX Runtime) ne se charge pas sur ce système. Sous Linux avec musl (Alpine), la bibliothèque « libonnxruntime.so » 1.30 de la distribution doit être trouvable.";
        }

        // Le runtime à installer est celui du processus : un Persienne x64 en émulation sur ARM veut le x64.
        var (nom, fichier) = architecture == Architecture.Arm64 ? ("ARM64", "arm64") : ("x64", "x64");
        return $"Le moteur d'IA (ONNX Runtime) ne se charge pas sur ce système. Il manque peut-être un composant de Windows : installez « Microsoft Visual C++ Redistributable » ({nom}), depuis https://aka.ms/vs/17/release/vc_redist.{fichier}.exe, puis relancez Persienne.";
    }

    public IEnumerable<Proposition> Detecter(TextePage page) => Detecter([page]);

    /// <summary>
    /// Tout le document, les pages en colonnes lues de deux façons. La progression va de 0 à 1 ;
    /// l'annulation agit entre deux morceaux.
    /// </summary>
    public IReadOnlyList<Proposition> Detecter(
        DocumentPdf document, IProgress<double>? progres = null, CancellationToken annulation = default) =>
        Detecter(
            Enumerable.Range(1, document.NombrePages)
                .SelectMany(i =>
                {
                    annulation.ThrowIfCancellationRequested();
                    return document.LireLectures(i);
                })
                .ToList(),
            progres, annulation);

    /// <param name="pages">Des lectures : une même page peut y figurer deux fois, sans que ses trouvailles soient redites.</param>
    public IReadOnlyList<Proposition> Detecter(
        IReadOnlyList<TextePage> pages, IProgress<double>? progres = null, CancellationToken annulation = default)
    {
        var preparees = pages.Select(page =>
        {
            annulation.ThrowIfCancellationRequested();
            var mots = Mot().Matches(page.Texte).ToList();
            var jetons = mots.Select(m => Jetons(m.Value)).ToList();
            var morceaux = Decoupage.Morceaux(jetons.Select(j => j.Length).ToList()).ToList();
            return (Page: page, Mots: mots, Jetons: jetons, Morceaux: morceaux);
        }).ToList();

        var propositions = new List<Proposition>();
        var total = preparees.Sum(p => p.Morceaux.Count);
        var faits = 0;
        foreach (var (page, mots, jetons, morceaux) in preparees)
        {
            var candidats = new List<Candidat>();
            foreach (var morceau in morceaux)
            {
                annulation.ThrowIfCancellationRequested();
                candidats.AddRange(Inferer(jetons, morceau)
                    .Where(c => !Decoupage.ToucheUneCoupure(c.Premier, c.Dernier, morceau, mots.Count)));
                progres?.Report((double)++faits / total);
            }

            // Le plus sûr d'abord ; les chevauchements (dont les doublons du recouvrement) sont écartés.
            var retenus = new List<Candidat>();
            foreach (var c in candidats.OrderByDescending(c => c.Score))
            {
                if (retenus.All(r => c.Dernier < r.Premier || c.Premier > r.Dernier))
                {
                    retenus.Add(c);
                }
            }

            foreach (var c in retenus.OrderBy(c => c.Premier))
            {
                var debut = mots[c.Premier].Index;
                var longueur = mots[c.Dernier].Index + mots[c.Dernier].Length - debut;
                var zones = page.ZonesDe(debut, longueur);
                if (zones.Count > 0)
                {
                    var texte = page.Texte.Substring(debut, longueur).Replace('\n', ' ');
                    var proposition = new Proposition(zones, texte, c.Categorie, Origine.Ia);
                    if (!propositions.Any(p => DetectionDocument.Couvre(p, proposition)))
                    {
                        propositions.Add(proposition);
                    }
                }
            }
        }

        // Sans texte (un scan), aucun morceau n'a fait avancer la progression.
        if (total == 0)
        {
            progres?.Report(1);
        }

        return propositions;
    }

    public void Dispose() => _session.Dispose();

    // Le découpage en mots avec lequel GLiNER a été entraîné.
    [GeneratedRegex(@"\w+(?:[-_]\w+)*|\S")]
    private static partial Regex Mot();

    private long[] Jetons(string mot)
    {
        // Un PDF peut contenir un demi-caractère Unicode, que Normalize refuse.
        var propre = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(mot)).Normalize(NormalizationForm.FormKC);
        var jetons = _vocabulaire.EncodeToIds(propre).Take(JetonsParMotMax).Select(id => (long)id).ToArray();
        return jetons.Length > 0 ? jetons : [Inconnu];
    }

    private List<Candidat> Inferer(List<long[]> jetons, (int Debut, int Fin) morceau)
    {
        // Entrée : [CLS] <<ENT>> person <<ENT>> address <<SEP>> mot mot… [SEP]
        var entree = new List<long> { Cls };
        foreach (var (etiquette, _) in Categories)
        {
            entree.Add(Ent);
            entree.AddRange(Jetons(etiquette));
        }

        entree.Add(SepEtiquettes);

        // Pour chaque jeton, le numéro (à partir de 1) du mot du texte qu'il commence, sinon 0.
        var debuts = new List<long>(new long[entree.Count]);
        var nombre = morceau.Fin - morceau.Debut;
        for (var i = 0; i < nombre; i++)
        {
            var mot = jetons[morceau.Debut + i];
            entree.AddRange(mot);
            debuts.Add(i + 1);
            debuts.AddRange(new long[mot.Length - 1]);
        }

        entree.Add(Sep);
        debuts.Add(0);

        // Tous les passages possibles : (premier mot, dernier mot), LargeurMax par mot de départ.
        var passages = new long[nombre * LargeurMax * 2];
        var valides = new bool[nombre * LargeurMax];
        for (var i = 0; i < valides.Length; i++)
        {
            var premier = i / LargeurMax;
            var dernier = premier + (i % LargeurMax);
            valides[i] = dernier < nombre;
            passages[2 * i] = premier;
            passages[(2 * i) + 1] = dernier;
        }

        var longueur = entree.Count;
        using var ids = OrtValue.CreateTensorValueFromMemory(entree.ToArray(), [1, longueur]);
        using var attention = OrtValue.CreateTensorValueFromMemory(Enumerable.Repeat(1L, longueur).ToArray(), [1, longueur]);
        using var mots = OrtValue.CreateTensorValueFromMemory(debuts.ToArray(), [1, longueur]);
        using var taille = OrtValue.CreateTensorValueFromMemory(new long[] { nombre }, [1, 1]);
        using var indices = OrtValue.CreateTensorValueFromMemory(passages, [1, valides.Length, 2]);
        using var masque = OrtValue.CreateTensorValueFromMemory(valides, [1, valides.Length]);
        using var options = new RunOptions();
        using var sorties = _session.Run(
            options,
            new Dictionary<string, OrtValue>
            {
                ["input_ids"] = ids,
                ["attention_mask"] = attention,
                ["words_mask"] = mots,
                ["text_lengths"] = taille,
                ["span_idx"] = indices,
                ["span_mask"] = masque,
            },
            _session.OutputNames);

        // Scores [1, mots, LargeurMax, catégories], avant sigmoïde.
        var scores = sorties[0].GetTensorDataAsSpan<float>();
        var candidats = new List<Candidat>();
        for (var i = 0; i < valides.Length; i++)
        {
            for (var k = 0; k < Categories.Length; k++)
            {
                var score = 1 / (1 + MathF.Exp(-scores[(i * Categories.Length) + k]));
                if (valides[i] && score > Seuil)
                {
                    var premier = morceau.Debut + (i / LargeurMax);
                    candidats.Add(new Candidat(premier, premier + (i % LargeurMax), Categories[k].Categorie, score));
                }
            }
        }

        return candidats;
    }

    private readonly record struct Candidat(int Premier, int Dernier, Categorie Categorie, float Score);
}
