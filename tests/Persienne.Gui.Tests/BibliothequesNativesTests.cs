using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>
/// Les bibliothèques natives livrées, lues sans être chargées : celles d'ARM64 ne s'exécutent pas sur une machine x64.
/// </summary>
public sealed class BibliothequesNativesTests
{
    // La libSkiaSharp.so ARM64 de SkiaSharp 3.119.2 appelait uuid_generate_random sans déclarer libuuid :
    // Persienne s'arrêtait au démarrage sur « symbol lookup error ».
    [Theory]
    [InlineData("linux-x64")]
    [InlineData("linux-arm64")]
    public void Skia_prend_fontconfig_du_systeme(string systeme)
    {
        var binaire = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "runtimes", systeme, "native", "libSkiaSharp.so"));

        Assert.True(binaire.AsSpan().IndexOf("libfontconfig.so.1\0"u8) >= 0, "libfontconfig.so.1 n'est pas déclarée.");
        Assert.True(binaire.AsSpan().IndexOf("uuid_generate_random\0"u8) < 0, "uuid_generate_random est attendue.");
    }
}
