using System.Globalization;
using Persienne;
using Persienne.Core;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using Persienne.Ia;

Langue.Appliquer();

try
{
    switch (args)
    {
        case [] or ["--help" or "-h" or "aide"] or ["censurer" or "detecter", "--help" or "-h"]:
            Console.WriteLine(Textes.Lire("Aide"));
            return 0;
        case ["modele", "installer"]:
            await Installer();
            return 0;
        case ["censurer", ..] when args.Contains("--ia"):
            Console.Error.WriteLine(Textes.Lire("IaRefusee"));
            return 2;
        case ["censurer", .. var suite]:
            return Censurer(Demande.Lire(suite, "--mot", "--auto", "--zone", "--plan"));
        case ["detecter", .. var suite]:
            return Detecter(Demande.Lire(suite, "--mot", "--auto", "--ia"));
        default:
            throw new UsageException(Textes.Formater("CommandeNonReconnue", string.Join(' ', args)));
    }
}
catch (UsageException e)
{
    Console.Error.WriteLine($"{e.Message}\n{Textes.Lire("VoirAide")}");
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
        Console.WriteLine(Textes.Formater("DejaInstalle", ModeleIa.Dossier));
        return;
    }

    Console.WriteLine(Textes.Formater("Telechargement", ModeleIa.Taille / 1_000_000));
    var dernier = 0;
    await ModeleIa.Installer(new Suivi(part =>
    {
        if ((int)(part * 10) > dernier)
        {
            dernier = (int)(part * 10);
            Console.WriteLine(Textes.Formater("Progression", dernier * 10));
        }
    }));
    Console.WriteLine(Textes.Formater("Installe", ModeleIa.Dossier));
}

static int Censurer(Demande demande)
{
    if (demande is { Mots.Count: 0, Auto: false, Zones.Count: 0, Plan: null })
    {
        throw new UsageException(Textes.Lire("QuoiCensurer"));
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
    Console.WriteLine(Textes.Formater("CopieEcrite", demande.Sortie, zones.Count));
    return 0;
}

static int Detecter(Demande demande)
{
    if (demande is { Mots.Count: 0, Auto: false, Ia: false })
    {
        throw new UsageException(Textes.Lire("QuoiDetecter"));
    }

    var document = DocumentPdf.Ouvrir(demande.Source);
    // Le plan ne doit jamais écraser le document.
    if (string.Equals(Path.GetExtension(demande.Sortie), ".pdf", StringComparison.OrdinalIgnoreCase)
        || document.EstLaSource(demande.Sortie))
    {
        throw new PersienneException(Textes.Formater("PlanJson", demande.Sortie));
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
    Console.WriteLine(Textes.Formater("PropositionsEcrites", propositions.Count, demande.Sortie));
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
            Console.Error.WriteLine(Textes.Formater("Introuvable", mot));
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
    Console.Error.WriteLine(Textes.Lire("RienACensurer"));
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
                throw new UsageException(Textes.Formater("OptionNonReconnue", option));
            }

            string Valeur() => ++i < arguments.Length
                ? arguments[i]
                : throw new UsageException(Textes.Formater("ValeurManquante", option));

            switch (option)
            {
                case "-o":
                    sortie = Unique(sortie, Valeur(), Textes.Lire("UneSortie"));
                    break;
                case "--plan":
                    plan = Unique(plan, Valeur(), Textes.Lire("UnPlan"));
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
                    source = Unique(source, option, Textes.Formater("UnDocument", option));
                    break;
            }
        }

        if (string.IsNullOrEmpty(source))
        {
            throw new UsageException(Textes.Lire("DocumentManquant"));
        }

        if (string.IsNullOrEmpty(sortie))
        {
            throw new UsageException(Textes.Lire("SortieManquante"));
        }

        if (plan is "")
        {
            throw new UsageException(Textes.Lire("NomPlanManquant"));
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

        throw new UsageException(Textes.Formater("ZoneIllisible", texte));
    }
}

/// <summary>Une ligne de commande mal écrite (code de sortie 2).</summary>
file sealed class UsageException(string message) : Exception(message);

// Progress<T> publie sur le pool de threads : les lignes pourraient sortir dans le désordre.
file sealed class Suivi(Action<double> action) : IProgress<double>
{
    public void Report(double value) => action(value);
}
