using System.Runtime.CompilerServices;
using Persienne.Core;

// Compilé dans les deux projets de tests.
internal static class Francais
{
    /// <summary>
    /// Les tests attendent les phrases françaises, quelle que soit la machine. La variable passe aussi aux processus
    /// lancés d'ici.
    /// </summary>
#pragma warning disable CA2255 // Un initialiseur de module dans une bibliothèque : ici, un assemblage de tests.
    [ModuleInitializer]
#pragma warning restore CA2255
    internal static void Fixer()
    {
        Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", "fr");
        Langue.Appliquer();
    }
}
