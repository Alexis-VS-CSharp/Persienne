using Caviar.Core.Censure;
using Caviar.Core.Modele;
using Caviar.Ia;

const string aide = """
    Utilisation :
      caviar modele installer
          Télécharge le modèle d'IA (une seule fois). Ensuite tout fonctionne hors ligne.
      caviar detecter <document.pdf> --ia --plan <plan.json>
          Propose les noms et les adresses, dans un plan à relire. Aucun PDF n'est produit.

    « censurer » n'a pas d'option --ia : les propositions de l'IA passent toujours par le plan,
    que vous relisez avant « censurer --plan ».
    """;

try
{
    switch (args)
    {
        case []:
            Console.WriteLine("Caviar");
            return 0;
        case ["--help" or "-h" or "aide"]:
            Console.WriteLine(aide);
            return 0;
        case ["modele", "installer"]:
            await Installer();
            return 0;
        case ["detecter", var document, "--ia", "--plan", var plan]:
            Detecter(document, plan);
            return 0;
        case ["censurer", ..] when args.Contains("--ia"):
            Console.Error.WriteLine(
                "« censurer » n'accepte pas --ia : les propositions de l'IA sont à relire. Lancez « caviar detecter <document.pdf> --ia --plan <plan.json> », relisez le plan, puis « censurer --plan ».");
            return 2;
        default:
            Console.Error.WriteLine($"Commande non reconnue : « {string.Join(' ', args)} ».\n\n{aide}");
            return 2;
    }
}
catch (CaviarException e)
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

static void Detecter(string source, string plan)
{
    var document = DocumentPdf.Ouvrir(source);
    // Le plan ne doit jamais écraser le document.
    if (string.Equals(Path.GetExtension(plan), ".pdf", StringComparison.OrdinalIgnoreCase)
        || Path.GetFullPath(plan) == Path.GetFullPath(source))
    {
        throw new CaviarException($"« {plan} » : le plan est un fichier JSON, donnez-lui un nom en .json.");
    }

    using var detecteur = DetecteurIa.Ouvrir();
    var propositions = detecteur.Detecter(document);
    new PlanCensure(Path.GetFileName(source), propositions).Ecrire(plan);
    Console.WriteLine($"{propositions.Count} proposition(s) écrite(s) dans « {plan} ». Relisez ce plan : l'IA peut oublier ou se tromper.");
}

// Progress<T> publie sur le pool de threads : les lignes pourraient sortir dans le désordre.
file sealed class Suivi(Action<double> action) : IProgress<double>
{
    public void Report(double value) => action(value);
}
