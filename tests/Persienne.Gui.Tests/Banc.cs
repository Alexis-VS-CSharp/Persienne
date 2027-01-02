using System.Net;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Persienne.Core.Censure;
using Persienne.Gui;
using iText.IO.Font.Constants;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Path = System.IO.Path;
using Point = Avalonia.Point;

[assembly: AvaloniaTestApplication(typeof(Persienne.Gui.Tests.Banc))]

namespace Persienne.Gui.Tests;

/// <summary>L'application sans écran, dessinée pour de bon par Skia : les captures montrent ce qu'on verrait.</summary>
public static class Banc
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UseSkia()
        .WithInterFont()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

/// <summary>
/// Aucun test n'atteint le réseau ni les préférences de mise à jour de la machine, même ceux qui ouvrent la fenêtre
/// du lancement.
/// </summary>
internal static class SansReseau
{
    [ModuleInitializer]
    internal static void Preparer()
    {
        MiseAJour.Reseau = new FauxGitHub(_ => throw new HttpRequestException("Pas de réseau dans les tests."));
        var dossier = Path.Combine(Path.GetTempPath(), $"persienne-sans-reseau-{Guid.NewGuid():N}");
        MiseAJour.Fichier = Path.Combine(dossier, "mise-a-jour");
        MiseAJour.Telechargements = Path.Combine(dossier, "telechargements");
    }
}

/// <summary>L'API de GitHub, jouée sur place : elle garde les requêtes reçues.</summary>
internal sealed class FauxGitHub(Func<HttpRequestMessage, Task<HttpResponseMessage>> repondre) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requetes { get; } = [];

    public static FauxGitHub Publie(string etiquette) => new(_ => Task.FromResult(Reponse(Publication(etiquette))));

    public static string Publication(string etiquette) => $$"""{"tag_name":"{{etiquette}}","assets":[]}""";

    public static HttpResponseMessage Reponse(string corps, HttpStatusCode code = HttpStatusCode.OK) =>
        new(code) { Content = new StringContent(corps) };

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (Requetes)
        {
            Requetes.Add(request);
        }

        return repondre(request);
    }
}

public abstract class BancDeFenetre : IDisposable
{
    protected string Dossier { get; } = Directory.CreateTempSubdirectory("persienne-gui-").FullName;

    public void Dispose()
    {
        Directory.Delete(Dossier, recursive: true);
        GC.SuppressFinalize(this);
    }

    protected string Creer(Action<PdfDocument> remplir, string nom = "source.pdf")
    {
        var chemin = Path.Combine(Dossier, nom);
        using var document = new PdfDocument(new PdfWriter(chemin));
        remplir(document);
        return chemin;
    }

    /// <summary>Une page de 300 × 400 points avec une ligne de texte par chaîne, en Helvetica 12.</summary>
    protected string Lignes(params string[] lignes) => Creer(document =>
    {
        var canvas = new PdfCanvas(document.AddNewPage(new PageSize(300, 400)));
        for (var i = 0; i < lignes.Length; i++)
        {
            Ecrire(canvas, 20, 350 - (20 * i), lignes[i]);
        }
    });

    protected static void Ecrire(PdfCanvas canvas, double x, double y, string texte) => canvas.BeginText()
        .SetFontAndSize(PdfFontFactory.CreateFont(StandardFonts.HELVETICA), 12)
        .MoveText(x, y).ShowText(texte).EndText();

    /// <summary>Une page faite d'une seule image grise, comme un scan sans reconnaissance de texte.</summary>
    protected string Scan() => Creer(document =>
    {
        var pixels = Enumerable.Repeat((byte)100, 100 * 100).ToArray();
        var canvas = new PdfCanvas(document.AddNewPage(new PageSize(300, 400)));
        canvas.AddImageFittedIntoRectangle(ImageDataFactory.Create(100, 100, 1, 8, pixels, null), new Rectangle(0, 0, 300, 400), false);
    }, "scan.pdf");

    protected static async Task<FenetrePrincipale> Ouvrir(string chemin)
    {
        var fenetre = new FenetrePrincipale();
        fenetre.Show();
        await fenetre.OuvrirAsync(chemin);
        Stabiliser();
        return fenetre;
    }

    protected static void Stabiliser()
    {
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Glisse à la souris entre deux points d'une page, donnés en points PDF.</summary>
    internal static void Glisser(FenetrePrincipale fenetre, double x1, double y1, double x2, double y2, int page = 1)
    {
        var vue = fenetre.VuesPages.ElementAt(page - 1);
        Point Dans(double x, double y) => vue.TranslatePoint(new Point(x * fenetre.Echelle, y * fenetre.Echelle), fenetre)!.Value;
        fenetre.MouseDown(Dans(x1, y1), MouseButton.Left);
        fenetre.MouseMove(Dans(x2, y2), RawInputModifiers.LeftMouseButton);
        fenetre.MouseUp(Dans(x2, y2), MouseButton.Left);
        Stabiliser();
    }

    protected static string Texte(string chemin, int page = 1) => DocumentPdf.Ouvrir(chemin).LireTexte(page).Texte;
}
