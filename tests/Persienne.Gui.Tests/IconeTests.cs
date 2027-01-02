using Avalonia.Headless.XUnit;
using Avalonia.Platform;
using SkiaSharp;
using Xunit;

namespace Persienne.Gui.Tests;

public sealed class IconeTests
{
    // Windows prend les petites tailles pour « Ouvrir avec », la barre de titre et la barre des tâches :
    // elles doivent montrer le même logo que les grandes, deux barres de chaque côté du point.
    [AvaloniaFact]
    public void Every_size_of_the_icon_shows_two_bars_above_and_below_the_dot()
    {
        using var flux = AssetLoader.Open(new Uri("avares://Persienne.Gui/Persienne.ico"));
        using var copie = new MemoryStream();
        flux.CopyTo(copie);
        var ico = copie.ToArray();

        var dessins = new Dictionary<int, string>();
        for (var i = 0; i < BitConverter.ToUInt16(ico, 4); i++)
        {
            var entree = 6 + 16 * i;
            var debut = BitConverter.ToInt32(ico, entree + 12);
            using var image = SKBitmap.Decode(ico.AsSpan(debut, BitConverter.ToInt32(ico, entree + 8)));
            dessins[image.Width] = ColonneDuMilieu(image);
        }

        Assert.Equal([16, 24, 32, 48, 64, 128, 256], dessins.Keys.Order());
        Assert.All(dessins, d => Assert.Equal((d.Key, "barre barre point barre barre"), (d.Key, d.Value)));
    }

    /// <summary>Ce que l'on croise de haut en bas au milieu de l'image, le fond bleu mis à part.</summary>
    private static string ColonneDuMilieu(SKBitmap image)
    {
        var formes = new List<string>();
        var precedente = "";
        for (var y = 0; y < image.Height; y++)
        {
            var pixel = image.GetPixel(image.Width / 2, y);
            // Barre blanche ou point jaune, à plus de la moitié du chemin depuis le bleu (43, 75, 160).
            var forme = pixel.Red < 150 ? "" : pixel.Blue > 150 ? "barre" : "point";
            if (forme != "" && forme != precedente)
            {
                formes.Add(forme);
            }

            precedente = forme;
        }

        return string.Join(' ', formes);
    }
}
