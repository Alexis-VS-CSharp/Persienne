using System.Reflection;

namespace Persienne.Gui;

/// <summary>La version de l'application, celle que la publication passe par <c>-p:Version</c>.</summary>
internal static class VersionInstallee
{
    public static string Numero { get; } = SansCommit(typeof(VersionInstallee).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion);

    /// <summary>Le SDK ajoute « +&lt;commit&gt; » à la version : ce n'est pas un numéro à montrer ni à comparer.</summary>
    internal static string SansCommit(string version) => version.Split('+')[0];
}
