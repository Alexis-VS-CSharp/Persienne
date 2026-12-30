using Xunit;

namespace Persienne.Tests;

public class StartupTests
{
    [Fact]
    public async Task Application_without_argument_shows_the_help()
    {
        // Un vrai processus : c'est le démarrage qu'on vérifie, pas une méthode.
        var (code, sortie, erreur) = await IaTests.Lancer(null);

        Assert.True(code == 0, $"Code de sortie {code} : {erreur}");
        Assert.Contains("persienne censurer <entrée.pdf> -o <sortie.pdf>", sortie);
        Assert.Contains("persienne detecter <entrée.pdf>", sortie);
    }
}
