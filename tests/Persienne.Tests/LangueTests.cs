using System.Globalization;
using System.Runtime.InteropServices;
using Persienne.Core;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using Persienne.Ia;
using Xunit;

namespace Persienne.Tests;

public class LangueTests
{
    [Theory]
    [InlineData(null, "fr-BE", "fr")]
    [InlineData("", "de-AT", "de")]
    [InlineData(null, "nl-NL", "nl")]
    [InlineData(null, "es-MX", "es")]
    [InlineData(null, "it-IT", "en")]
    [InlineData(null, "", "en")] // la culture invariante, sous LANG=C
    [InlineData("NL", "fr-FR", "nl")]
    [InlineData("it", "fr-FR", "en")] // la variable l'emporte, même sur une langue non traduite
    public void The_variable_wins_over_the_system_and_english_is_the_default(string? variable, string systeme, string attendue) =>
        Assert.Equal(attendue, Langue.Choisir(variable, CultureInfo.GetCultureInfo(systeme)).Name);

    [Theory]
    [InlineData(null, "fr-FR", "de", "de")] // le choix de l'application l'emporte sur le système
    [InlineData("es", "fr-FR", "de", "es")] // et la variable sur le choix
    [InlineData(null, "fr-FR", null, "fr")]
    [InlineData(null, "fr-FR", "", "fr")]
    [InlineData(null, "nl-NL", "it", "nl")] // un choix inconnu revient au système
    public void A_saved_choice_comes_between_the_variable_and_the_system(string? variable, string systeme, string? choisie, string attendue) =>
        Assert.Equal(attendue, Langue.Choisir(variable, CultureInfo.GetCultureInfo(systeme), choisie).Name);

    [Theory]
    [InlineData("en", "The search is empty", "cannot be loaded on this system")]
    [InlineData("fr", "La recherche est vide", "ne se charge pas sur ce système")]
    [InlineData("de", "Die Suche ist leer", "lässt sich auf diesem System nicht laden")]
    [InlineData("nl", "De zoekopdracht is leeg", "kan op dit systeem niet worden geladen")]
    [InlineData("es", "La búsqueda está vacía", "no se puede cargar en este sistema")]
    [InlineData("it", "The search is empty", "cannot be loaded on this system")]
    public async Task Engine_and_ai_messages_follow_the_language(string code, string moteur, string ia)
    {
        // Propre à ce test : une méthode asynchrone rend la culture en sortant.
        CultureInfo.CurrentUICulture = Langue.Choisir(code, CultureInfo.InvariantCulture);

        // Sur un fil de travail, comme dans l'application.
        await Task.Run(() =>
        {
            Assert.Contains(moteur, Assert.Throws<PersienneException>(() => new RechercheMot(" ")).Message);
            Assert.Contains(ia, DetecteurIa.MoteurAbsent(windows: false, Architecture.X64));
        });
    }

    [Theory]
    [InlineData("de", "kann nicht gelesen werden")]
    [InlineData("nl", "kan niet worden gelezen")]
    [InlineData("es", "No se puede leer")]
    [InlineData("it", "Cannot read")]
    public async Task The_command_line_applies_the_language_at_startup(string code, string attendu)
    {
        var absent = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.pdf");

        var (sortie, _, erreur) = await IaTests.LancerEn(code, null, "censurer", absent, "--mot", "x", "-o", absent + ".copie");

        Assert.NotEqual(0, sortie);
        Assert.Contains(attendu, erreur);
    }
}

// Ce test change la langue de tout le processus : aucun autre ne doit tourner en même temps.
[CollectionDefinition(nameof(LangueDuProcessus), DisableParallelization = true)]
public sealed class LangueDuProcessus;

[Collection(nameof(LangueDuProcessus))]
public sealed class LangueDuProcessusTests
{
    [Fact]
    public void The_chosen_language_reaches_threads_that_inherit_nothing()
    {
        var avant = (Variable: Environment.GetEnvironmentVariable("PERSIENNE_LANGUE"),
            Courante: CultureInfo.CurrentUICulture, Defaut: CultureInfo.DefaultThreadCurrentUICulture);
        try
        {
            Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", "de");
            Langue.Appliquer();

            string? vue = null;
            var fil = new Thread(() => vue = CultureInfo.CurrentUICulture.Name);
            fil.UnsafeStart(); // sans le contexte du fil appelant
            fil.Join();

            Assert.Equal("de", vue);
            Assert.Equal("de", CultureInfo.CurrentUICulture.Name);
        }
        finally
        {
            Environment.SetEnvironmentVariable("PERSIENNE_LANGUE", avant.Variable);
            CultureInfo.CurrentUICulture = avant.Courante;
            CultureInfo.DefaultThreadCurrentUICulture = avant.Defaut;
        }
    }
}
