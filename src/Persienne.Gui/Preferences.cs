namespace Persienne.Gui;

/// <summary>Les préférences, un petit fichier par réglage dans le dossier de données de l'utilisateur.</summary>
internal static class Preferences
{
    public static string Chemin(string nom) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
        "Persienne", nom);

    /// <summary>La valeur retenue, ou nul : une préférence absente ou illisible n'empêche pas de démarrer.</summary>
    public static string? Lire(string fichier)
    {
        try
        {
            return File.ReadAllText(fichier).Trim();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <exception cref="IOException">Ou <see cref="UnauthorizedAccessException"/> : à signaler à l'écran.</exception>
    public static void Ecrire(string fichier, string valeur)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(fichier)!);
        File.WriteAllText(fichier, valeur);
    }
}
