using System.Diagnostics;
using Xunit;

namespace Caviar.Tests;

public class StartupTests
{
    [Fact]
    public async Task Application_starts_and_exits_cleanly()
    {
        // Un vrai processus : c'est le démarrage qu'on vérifie, pas une méthode.
        // La référence de projet copie Caviar.dll à côté des tests.
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Caviar.dll"));

        using var app = Process.Start(start)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var output = app.StandardOutput.ReadToEndAsync(timeout.Token);
        var error = app.StandardError.ReadToEndAsync(timeout.Token);
        await app.WaitForExitAsync(timeout.Token);

        Assert.True(app.ExitCode == 0, $"Code de sortie {app.ExitCode} : {await error}");
        Assert.Equal("Caviar", (await output).Trim());
    }
}
