using Persienne.Core;

namespace Persienne.Gui;

/// <summary>La langue choisie dans les Réglages, prise en compte au lancement suivant.</summary>
internal static class LangueChoisie
{
    /// <summary>Où le choix est retenu ; remplaçable par les tests.</summary>
    internal static string Fichier { get; set; } = Preferences.Chemin("langue");

    internal static void Enregistrer(string code) => Preferences.Ecrire(Fichier, code);

    /// <summary>Le code retenu, ou nul s'il n'y en a pas de reconnu : la langue du système s'applique alors.</summary>
    internal static string? Lire() => Preferences.Lire(Fichier) is { } code && Langue.Prises.Contains(code) ? code : null;
}
