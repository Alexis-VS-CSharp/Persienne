using System.Globalization;
using Persienne.Core;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using Persienne.Ia;

const string aide = """
    Persienne censure un PDF : ce qui est sous les carrés noirs est retiré de la copie.
    Le fichier d'origine n'est jamais modifié.

    Utilisation :
      persienne censurer <entrée.pdf> -o <sortie.pdf> [options]
          Écrit une copie censurée. Options, à cumuler (au moins une) :
            --mot <texte>   toutes les occurrences du mot entier (répétable)
            --auto          les données sensibles : e-mails, téléphones, IBAN, cartes,
                            numéros de sécurité sociale, SIREN et SIRET
            --zone page,x,y,largeur,hauteur
                            un rectangle, en points, origine en haut à gauche (répétable).
                            Seul moyen de censurer une page scannée.
            --plan <plan.json>
                            les propositions acceptées d'un plan relu
      persienne detecter <entrée.pdf> [--mot <texte>] [--auto] [--ia] -o <plan.json>
          Écrit les propositions dans un plan à relire, sans rien censurer.
          --ia propose les noms et les adresses.
          Dans le plan, mettez "accepte": false pour refuser une proposition. Pour ajouter une zone :
            { "zones": [ { "page": 1, "rectangle": { "x": 50, "y": 60, "largeur": 120, "hauteur": 14 } } ] }
      persienne modele installer
          Télécharge le modèle d'IA (une seule fois). Ensuite tout fonctionne hors ligne.

    « censurer » n'a pas d'option --ia : les propositions de l'IA passent toujours par le plan,
    que vous relisez avant « censurer --plan ».
    """;

Langue.Appliquer();

try
{
    switch (args)
    {
        case [] or ["--help" or "-h" or "aide"] or ["censurer" or "detecter", "--help" or "-h"]:
            Console.WriteLine(aide);
            return 0;
        case ["modele", "installer"]:
            await Installer();
            return 0;
        case ["censurer", ..] when args.Contains("--ia"):
            Console.Error.WriteLine(
                "« censurer » n'accepte pas --ia : les propositions de l'IA sont à relire. Lancez « persienne detecter <document.pdf> --ia -o <plan.json> », relisez le plan, puis « censurer --plan ».");
            return 2;
        case ["censurer", .. var suite]:
            return Censurer(Demande.Lire(suite, "--mot", "--auto", "--zone", "--plan"));
        case ["detecter", .. var suite]:
            return Detecter(Demande.Lire(suite, "--mot", "--auto", "--ia"));
        default:
            throw new UsageException($"Commande non reconnue : « {string.Join(' ', args)} ».");
    }
}
catch (UsageException e)
{
    Console.Error.WriteLine($"{e.Message}\nL'aide : « persienne --help ».");
    return 2;
}
catch (PersienneException e)
{
    Console.Error.WriteLine(e.Message);
    return 1;
}

static async Task Installer()
{
    if (ModeleIa.EstInstalle)
    {
        Console.WriteLine($"Le modèle est déjà installé dans « {ModeleIa.Dossier} ».");
        return;
    }

    Console.WriteLine($"Téléchargement du modèle ({ModeleIa.Taille / 1_000_000} Mo)…");
    var dernier = 0;
    await ModeleIa.Installer(new Suivi(part =>
    {
        if ((int)(part * 10) > dernier)
        {
            dernier = (int)(part * 10);
            Console.WriteLine($"  {dernier * 10} %");
        }
    }));
    Console.WriteLine($"Modèle installé dans « {ModeleIa.Dossier} ».");
}

static int Censurer(Demande demande)
{
    if (demande is { Mots.Count: 0, Auto: false, Zones.Count: 0, Plan: null })
    {
        throw new UsageException("Rien n'indique quoi censurer : ajoutez --mot, --auto, --zone ou --plan.");
    }

    var document = DocumentPdf.Ouvrir(demande.Source);
    var zones = demande.Zones.ToList();
    if (demande.Plan is not null)
    {
        zones.AddRange(PlanCensure.Lire(demande.Plan).Propositions.Where(p => p.Accepte).SelectMany(p => p.Zones));
    }

    zones.AddRange(Chercher(document, demande).SelectMany(p => p.Zones));
    if (zones.Count == 0)
    {
        return RienACensurer();
    }

    document.Censurer(zones, demande.Sortie);
    Console.WriteLine($"Copie censurée écrite dans « {demande.Sortie} » ({zones.Count} zone(s)).");
    return 0;
}

static int Detecter(Demande demande)
{
    if (demande is { Mots.Count: 0, Auto: false, Ia: false })
    {
        throw new UsageException("Rien n'indique quoi détecter : ajoutez --mot, --auto ou --ia.");
    }

    var document = DocumentPdf.Ouvrir(demande.Source);
    // Le plan ne doit jamais écraser le document.
    if (string.Equals(Path.GetExtension(demande.Sortie), ".pdf", StringComparison.OrdinalIgnoreCase)
        || document.EstLaSource(demande.Sortie))
    {
        throw new PersienneException($"« {demande.Sortie} » : le plan est un fichier JSON, donnez-lui un nom en .json.");
    }

    var propositions = Chercher(document, demande);
    if (demande.Ia)
    {
        using var detecteur = DetecteurIa.Ouvrir();
        propositions.AddRange(detecteur.Detecter(document));
    }

    // Un passage trouvé deux fois à l'identique n'apparaît qu'une fois : le refuser suffit alors à le garder.
    propositions = propositions
        .DistinctBy(p => string.Join(';', p.Zones))
        .OrderBy(p => p.Zones[0].Page)
        .ToList();
    if (propositions.Count == 0)
    {
        return RienACensurer();
    }

    new PlanCensure(Path.GetFileName(demande.Source), propositions).Ecrire(demande.Sortie);
    Console.WriteLine($"{propositions.Count} proposition(s) écrite(s) dans « {demande.Sortie} ». Relisez ce plan : la détection peut oublier ou se tromper.");
    return 0;
}

// Les mots et les données sensibles. Un mot introuvable est signalé : une faute de frappe ne doit pas passer inaperçue.
static List<Proposition> Chercher(DocumentPdf document, Demande demande)
{
    var trouves = new List<Proposition>();
    foreach (var mot in demande.Mots)
    {
        var occurrences = document.Detecter(new RechercheMot(mot));
        if (occurrences.Count == 0)
        {
            Console.Error.WriteLine($"Attention : « {mot} » est introuvable dans le texte du document.");
        }

        trouves.AddRange(occurrences);
    }

    if (demande.Auto)
    {
        trouves.AddRange(document.Detecter(new ReperageDonnees()));
    }

    return trouves;
}

// Code non nul : un script ne doit pas croire qu'un fichier a été écrit.
static int RienACensurer()
{
    Console.Error.WriteLine("Rien à censurer : aucun fichier n'a été écrit. Sur une page scannée, sans texte, utilisez --zone.");
    return 1;
}

/// <summary>Ce que demandent « censurer » et « detecter ».</summary>
file sealed record Demande(
    string Source, string Sortie, IReadOnlyList<string> Mots, bool Auto, bool Ia, IReadOnlyList<Zone> Zones, string? Plan)
{
    public static Demande Lire(string[] arguments, params string[] permises)
    {
        string? source = null, sortie = null, plan = null;
        var mots = new List<string>();
        var zones = new List<Zone>();
        bool auto = false, ia = false;
        for (var i = 0; i < arguments.Length; i++)
        {
            var option = arguments[i];
            if (option.StartsWith('-') && option != "-o" && !permises.Contains(option))
            {
                throw new UsageException($"Option non reconnue : « {option} ».");
            }

            string Valeur() => ++i < arguments.Length
                ? arguments[i]
                : throw new UsageException($"Il manque une valeur après « {option} ».");

            switch (option)
            {
                case "-o":
                    sortie = Unique(sortie, Valeur(), "Un seul fichier de sortie (-o) est permis.");
                    break;
                case "--plan":
                    plan = Unique(plan, Valeur(), "Un seul plan (--plan) est permis.");
                    break;
                case "--mot":
                    mots.Add(Valeur());
                    break;
                case "--zone":
                    zones.Add(LireZone(Valeur()));
                    break;
                case "--auto":
                    auto = true;
                    break;
                case "--ia":
                    ia = true;
                    break;
                default:
                    source = Unique(source, option, $"Un seul document à la fois : « {option} » est en trop.");
                    break;
            }
        }

        if (string.IsNullOrEmpty(source))
        {
            throw new UsageException("Il manque le document PDF à lire.");
        }

        if (string.IsNullOrEmpty(sortie))
        {
            throw new UsageException("Il manque le fichier à écrire : ajoutez « -o <fichier> ».");
        }

        if (plan is "")
        {
            throw new UsageException("Il manque le nom du plan après « --plan ».");
        }

        return new(source, sortie, mots, auto, ia, zones, plan);
    }

    private static string Unique(string? ancienne, string valeur, string message) =>
        ancienne is null ? valeur : throw new UsageException(message);

    private static Zone LireZone(string texte)
    {
        var parties = texte.Split(',');
        var n = new double[4];
        // Culture invariante : la virgule sépare les valeurs, le point les décimales.
        if (parties.Length == 5
            && int.TryParse(parties[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var page)
            && parties.Skip(1).Select((p, i) => double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out n[i])).All(lu => lu))
        {
            return new Zone(page, new RectanglePdf(n[0], n[1], n[2], n[3]));
        }

        throw new UsageException(
            $"Zone illisible : « {texte} ». Écrivez page,x,y,largeur,hauteur (par exemple 1,50,60,120,14.5).");
    }
}

/// <summary>Une ligne de commande mal écrite (code de sortie 2).</summary>
file sealed class UsageException(string message) : Exception(message);

// Progress<T> publie sur le pool de threads : les lignes pourraient sortir dans le désordre.
file sealed class Suivi(Action<double> action) : IProgress<double>
{
    public void Report(double value) => action(value);
}
