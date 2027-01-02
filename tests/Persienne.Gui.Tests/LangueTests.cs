using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Persienne.Core.Modele;
using Xunit;

namespace Persienne.Gui.Tests;

/// <summary>
/// La fenêtre dans chaque langue, aux tailles minimale et par défaut. PERSIENNE_CAPTURES=&lt;dossier&gt; garde une image de
/// chaque état, à relire.
/// </summary>
public sealed class LangueTests : BancDeFenetre
{
    private static readonly string? Captures = Environment.GetEnvironmentVariable("PERSIENNE_CAPTURES");

    private const string Courriel = "camille@exemple.fr";

    [AvaloniaTheory]
    [InlineData("en", "-redacted")]
    [InlineData("fr", "-censure")]
    [InlineData("de", "-geschwaerzt")]
    [InlineData("nl", "-gelakt")]
    [InlineData("es", "-censurado")]
    public async Task Window_speaks_the_language_and_nothing_is_cut(string langue, string suffixe)
    {
        var avant = CultureInfo.CurrentUICulture;
        var (reseau, accord) = (MiseAJour.Reseau, MiseAJour.Fichier);
        try
        {
            foreach (var (largeur, hauteur) in new[] { (700, 600), (1100, 750) })
            {
                var francais = await Parcourir("fr", largeur, hauteur);
                var textes = langue == "fr" ? francais : await Parcourir(langue, largeur, hauteur);
                if (langue != "fr")
                {
                    // Un texte identique en français n'est admis que si la traduction le dit aussi : sinon il est resté écrit en dur.
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(langue);
                    var traduits = new System.Resources.ResourceManager(typeof(Textes))
                        .GetResourceSet(CultureInfo.CurrentUICulture, true, true)!
                        .Cast<System.Collections.DictionaryEntry>().Select(e => (string)e.Value!).ToHashSet();
                    Assert.Equal([], textes.Intersect(francais).Where(t => !traduits.Contains(t)
                        && t.Any(char.IsLetter) && t is not ("Persienne" or "IBAN" or Courriel or "source.pdf" or "scan.pdf" or "Camille" or "Page 1")).ToArray());
                }
            }

            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(langue);
            var fenetre = await Ouvrir(Lignes(Courriel));
            Assert.Equal($"source{suffixe}.pdf", fenetre.NomPropose);
        }
        finally
        {
            CultureInfo.CurrentUICulture = avant; // le fil de l'interface sert à tous les tests
            (MiseAJour.Reseau, MiseAJour.Fichier) = (reseau, accord);
        }
    }

    /// <summary>Passe par l'accueil, un document, les Réglages et les dialogues ; rend tous les textes vus.</summary>
    private async Task<HashSet<string>> Parcourir(string langue, int largeur, int hauteur)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(langue);
        var vus = new HashSet<string>();
        var fenetre = new FenetrePrincipale { Width = largeur, Height = hauteur };
        fenetre.Show();
        Stabiliser();

        void Relever(Window w, string etat)
        {
            Stabiliser();
            if (Captures is not null)
            {
                w.CaptureRenderedFrame()!.Save(Path.Combine(Captures, $"{langue}-{largeur}-{etat}.png"));
            }

            foreach (var c in w.GetVisualDescendants().OfType<Control>()
                // Les barres de défilement d'Avalonia nomment leurs boutons en anglais, hors de nos ressources.
                .Where(c => c.IsEffectivelyVisible && c.FindAncestorOfType<ScrollBar>(includeSelf: true) is null))
            {
                foreach (var texte in new[] { (c as TextBlock)?.Text, ToolTip.GetTip(c) as string, AutomationProperties.GetName(c), (c as TextBox)?.Watermark })
                {
                    if (!string.IsNullOrEmpty(texte))
                    {
                        vus.Add(texte);
                    }
                }

                // Coupé : un texte sans points de suspension qui dépasse de sa case, ou d'un de ses parents.
                if (c is TextBlock { Text.Length: > 0 } t && t.TextTrimming == Avalonia.Media.TextTrimming.None)
                {
                    Assert.True(t.TextLayout.Width <= t.Bounds.Width + 1, $"{etat} {largeur} : « {t.Text} » est coupé.");
                    foreach (var parent in t.GetVisualAncestors().OfType<Control>())
                    {
                        var x = t.TranslatePoint(default, parent)!.Value.X;
                        Assert.True(x >= -1 && x + t.Bounds.Width <= parent.Bounds.Width + 1,
                            $"{etat} {largeur} : « {t.Text} » dépasse de {parent.GetType().Name} {parent.Name}.");
                    }
                }
            }
        }

        async Task Dialogue(Func<Task<bool>> demander, string etat)
        {
            var reponse = demander();
            var dialogue = Assert.Single(fenetre.OwnedWindows);
            Relever(dialogue, etat);
            dialogue.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            Assert.False(await reponse);
        }

        void Cliquer(Button bouton) => bouton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        Relever(fenetre, "accueil");

        fenetre.ModeleInstalle = () => true; // le bouton de désinstallation actif, et sa question
        Cliquer(fenetre.BoutonReglages);
        Relever(fenetre, "reglages");
        fenetre.DefilementReglages.ScrollToEnd();
        Relever(fenetre, "reglages-bas");
        Cliquer(fenetre.BoutonFermerReglages);

        await fenetre.OuvrirAsync(Lignes(Courriel));
        Relever(fenetre, "document");
        Cliquer(fenetre.BoutonReperer);
        await fenetre.AnalyseEnCours;
        Relever(fenetre, "resultats");

        // La détection par IA, sans le modèle : d'abord le téléchargement en cours, puis la relecture demandée.
        var telechargement = new TaskCompletionSource();
        var installe = false;
        fenetre.ModeleInstalle = () => installe;
        fenetre.ConfirmerTelechargement = () => Task.FromResult(true);
        fenetre.InstallerModele = (_, _) => telechargement.Task;
        fenetre.DetecterIa = (_, _, _) => [new Proposition([new Zone(1, new RectanglePdf(20, 80, 60, 12))], "Camille", Categorie.Nom, Origine.Ia)];
        Cliquer(fenetre.BoutonDetecter);
        Relever(fenetre, "telechargement");
        telechargement.SetResult();
        await fenetre.AnalyseEnCours;
        fenetre.Liste.SelectedIndex = 0;
        Relever(fenetre, "relecture");

        await Dialogue(fenetre.ConfirmerPerte, "abandon");
        fenetre.ConfirmerPerte = () => Task.FromResult(true);
        fenetre.Close();

        // Une fenêtre neuve : la première a remplacé la question du téléchargement par une réponse toute faite.
        fenetre = new FenetrePrincipale { Width = largeur, Height = hauteur };
        fenetre.Show();
        await Dialogue(fenetre.ConfirmerTelechargement, "modele");
        await Dialogue(fenetre.ConfirmerDesinstallation, "desinstallation");

        await fenetre.OuvrirAsync(Scan());
        Relever(fenetre, "scan");
        fenetre.Close();

        // Les mises à jour, depuis la fenêtre du lancement : l'invitation, l'annonce, les trois réponses et le Store.
        MiseAJour.Fichier = Path.Combine(Dossier, $"{Guid.NewGuid():N}");
        MiseAJour.Reseau = FauxGitHub.Publie("v999.0.0");
        fenetre = new FenetrePrincipale(Array.Empty<string>()) { Width = largeur, Height = hauteur };
        fenetre.Show();
        Relever(fenetre, "invitation");
        Cliquer(fenetre.BoutonAccepterVerification);
        await fenetre.RechercheDeVersion;
        Relever(fenetre, "annonce");
        Cliquer(fenetre.BoutonVoirMiseAJour);
        Relever(fenetre, "version-disponible");
        // Le bouton de téléchargement et la précision du zip, la plus longue.
        fenetre.Processeur = System.Runtime.InteropServices.Architecture.X64;
        fenetre.DetecterInstallation = () => Task.FromResult(new Installation(ModeInstallation.WindowsZip));
        MiseAJour.Reseau = new FauxGitHub(_ => Task.FromResult(FauxGitHub.Reponse(
            """{"tag_name":"v999.0.0","assets":[{"name":"Persienne-windows-x64-setup.exe","browser_download_url":"https://exemple.fr/s.exe","size":90000000}]}""")));
        Cliquer(fenetre.BoutonRechercher);
        await fenetre.RechercheDeVersion;
        fenetre.DefilementReglages.ScrollToEnd();
        Relever(fenetre, "telechargement-zip");
        foreach (var (etat, github) in new[]
        {
            ("a-jour", FauxGitHub.Publie("v0.0.1")),
            ("impossible", new FauxGitHub(_ => throw new HttpRequestException())),
        })
        {
            MiseAJour.Reseau = github;
            Cliquer(fenetre.BoutonRechercher);
            await fenetre.RechercheDeVersion;
            Relever(fenetre, etat);
        }

        Cliquer(fenetre.BoutonFermerReglages);
        fenetre.Executable = @"C:\Program Files\WindowsApps\Persienne\Persienne.exe";
        Cliquer(fenetre.BoutonReglages);
        fenetre.DefilementReglages.ScrollToEnd();
        Relever(fenetre, "store");
        fenetre.Close();
        return vus;

    }
}
