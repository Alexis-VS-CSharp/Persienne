using System.Text.RegularExpressions;
using Persienne.Core.Censure;
using Persienne.Core.Detection;
using Persienne.Core.Modele;
using Persienne.Core.Texte;
using iText.IO.Image;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using Xunit;

namespace Persienne.Tests;

public sealed class DetectionTests : IDisposable
{
    private readonly string _dossier = Directory.CreateTempSubdirectory("persienne-").FullName;

    public void Dispose() => Directory.Delete(_dossier, recursive: true);

    [Fact]
    public void Finds_every_occurrence_ignoring_case_and_accents_on_all_pages()
    {
        var document = Creer(["Hélène arrive.", "HELENE signe"], ["la lettre d'Hélène, helene@exemple.fr"], ["rien"]);

        var trouves = document.Detecter(new RechercheMot("helene"));

        Assert.Equal(["Hélène", "HELENE", "Hélène", "helene"], trouves.Select(p => p.Texte));
        Assert.Equal([1, 1, 2, 2], trouves.Select(p => Assert.Single(p.Zones).Page));
        Assert.All(trouves, p => Assert.Equal((Categorie.Autre, Origine.Recherche), (p.Categorie, p.Origine)));
    }

    [Theory]
    [InlineData("Marc", "Marc, marché, Marcel, Jean-Marc, d'Marc, Marc2, MARC.", "Marc|Marc|Marc|MARC")]
    [InlineData("jean dupont", "Jean   Dupont et Jean\nDUPONT, pas Jeandupont", "Jean   Dupont|Jean\nDUPONT")]
    [InlineData("  Jean-Pierre ", "Jean-\nPierre et jean‑pierre", "Jean-\nPierre|jean‑pierre")]
    [InlineData("d'Hélène", "D’HELENE", "D’HELENE")]
    [InlineData("Hélène", "He\u0301le\u0300ne.", "He\u0301le\u0300ne")] // accents écrits à part
    [InlineData("@exemple.fr", "jean@exemple.fr", "@exemple.fr")]
    [InlineData("fin", "La ﬁn", "ﬁn")]
    [InlineData("a.b", "axb a.b", "a.b")]
    public void Matches_whole_words_only(string cherche, string texte, string attendu)
    {
        var trouves = new RechercheMot(cherche).Detecter(Page(texte));

        Assert.Equal(attendu.Split('|'), trouves.Select(p => p.Texte));
    }

    [Fact]
    public void Gives_one_rectangle_per_line_to_a_wrapped_expression()
    {
        var document = Creer(["Nous avons vu Jean", "Dupont hier."]);

        var trouve = Assert.Single(document.Detecter(new RechercheMot("Jean Dupont")));

        Assert.Equal(2, trouve.Zones.Count);
    }

    [Theory]
    [InlineData(0)] // lignes des deux colonnes à la même hauteur
    [InlineData(3)] // légèrement décalées
    [InlineData(7)] // alternées
    public void Follows_each_column_of_a_multi_column_page(int decalage)
    {
        var colonnes = DeuxColonnes(
            decalage,
            ["Nous avons rencontre Jean", "Dupont, joignable au 06 12", "34 56 78 apres midi. Voici", "enfin son amie Marie"],
            ["Curie qui habite loin de", "la ville et ne repond que", "rarement aux lettres qu on", "lui envoie chaque mois."]);
        var document = Creer(colonnes);

        var trouves = document.Detecter(new RechercheMot("Jean Dupont"))
            .Concat(document.Detecter(new ReperageDonnees()))
            .Concat(document.Detecter(new RechercheMot("Marie Curie"))) // du bas d'une colonne au haut de la suivante
            .ToList();

        Assert.Equal(["Jean\nDupont", "06 12\n34 56 78", "Marie\nCurie"], trouves.Select(p => p.Texte));
        Assert.All(trouves, p => Assert.Equal(2, p.Zones.Count));

        var copie = Path.Combine(_dossier, "copie.pdf");
        document.Censurer(trouves.SelectMany(p => p.Zones).ToList(), copie);
        var reste = DocumentPdf.Ouvrir(copie).LireTexte(1).Texte;
        Assert.All(["Jean", "Dupont", "06 12", "34 56 78", "Marie", "Curie"], v => Assert.DoesNotContain(v, reste));
        Assert.Contains("joignable", reste);
    }

    [Fact]
    public void Still_reads_table_rows_across_and_reports_each_value_once()
    {
        var document = Creer(DeuxColonnes(0, ["Jean", "Paul", "06 12 34 56 78"], ["Dupont", "Martin", "fin"]));

        Assert.Equal("Jean Dupont", Assert.Single(document.Detecter(new RechercheMot("Jean Dupont"))).Texte);
        Assert.Single(document.Detecter(new RechercheMot("Martin")));
        Assert.Single(document.Detecter(new ReperageDonnees()));
    }

    [Fact]
    public void Does_not_take_wide_word_spaces_for_a_column_gutter()
    {
        var document = Creer(["Nous     avons     vu     Jean", "Dupont hier soir, puis."]);

        Assert.Single(document.Detecter(new RechercheMot("vu Jean Dupont")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  \n ")]
    public void Refuses_an_empty_search(string cherche) =>
        Assert.Contains("vide", Assert.Throws<PersienneException>(() => new RechercheMot(cherche)).Message);

    [Theory]
    [InlineData(Categorie.Email, "Écrire à jean.o'neil+pro@mail.exemple-1.fr.", "jean.o'neil+pro@mail.exemple-1.fr")]
    [InlineData(Categorie.Telephone, "Tél : 06 12 34 56 78 (bureau)", "06 12 34 56 78")]
    [InlineData(Categorie.Telephone, "0612345678", "0612345678")]
    [InlineData(Categorie.Telephone, "01.23.45.67.89", "01.23.45.67.89")]
    [InlineData(Categorie.Telephone, "04-12-34-56-78 2024", "04-12-34-56-78")]
    [InlineData(Categorie.Telephone, "+33 (0)6 12 34 56 78", "+33 (0)6 12 34 56 78")]
    [InlineData(Categorie.Telephone, "0033 6 12 34 56 78", "0033 6 12 34 56 78")]
    [InlineData(Categorie.Telephone, "+44 20 7946 0958", "+44 20 7946 0958")]
    [InlineData(Categorie.Telephone, "+1 (555) 123-4567", "+1 (555) 123-4567")]
    [InlineData(Categorie.Iban, "IBAN FR76 3000 6000 0112 3456 7890 189 BIC AGRIFRPP", "FR76 3000 6000 0112 3456 7890 189")]
    [InlineData(Categorie.Iban, "DE89370400440532013000.", "DE89370400440532013000")]
    [InlineData(Categorie.Iban, "FR14 2004 1010 0505 0001 3M02 606", "FR14 2004 1010 0505 0001 3M02 606")]
    [InlineData(Categorie.Iban, "GB82 WEST 1234 5698\n7654 32", "GB82 WEST 1234 5698\n7654 32")]
    [InlineData(Categorie.CarteBancaire, "Carte 4111 1111 1111 1111 123", "4111 1111 1111 1111")]
    [InlineData(Categorie.CarteBancaire, "4222222222222", "4222222222222")]
    [InlineData(Categorie.CarteBancaire, "3782-822463-10005", "3782-822463-10005")]
    [InlineData(Categorie.SecuriteSociale, "N° 1 85 05 78 006 084 91", "1 85 05 78 006 084 91")]
    [InlineData(Categorie.SecuriteSociale, "185052A00608435", "185052A00608435")]
    [InlineData(Categorie.Siren, "RCS Paris 732 829 320", "732 829 320")]
    [InlineData(Categorie.Siren, "732829320 75008 Paris", "732829320")]
    [InlineData(Categorie.Siren, "552 100 554 75008 Paris", "552 100 554")]
    [InlineData(Categorie.Siret, "SIRET : 732 829 320 00074", "732 829 320 00074")]
    [InlineData(Categorie.Siret, "73282932000074", "73282932000074")]
    public void Spots_each_kind_of_sensitive_data(Categorie categorie, string texte, string valeur)
    {
        var trouve = Assert.Single(new ReperageDonnees().Detecter(Page(texte)));

        Assert.Equal((valeur, categorie, Origine.Reperage), (trouve.Texte, trouve.Categorie, trouve.Origine));
    }

    [Theory]
    [InlineData("FR76 3000 6000 0112 3456 7890 188")] // IBAN
    [InlineData("4111 1111 1111 1112")] // carte
    [InlineData("4111111111111112")]
    [InlineData("1 85 05 78 006 084 92")] // sécurité sociale
    [InlineData("732 829 320 00075")] // SIRET
    [InlineData("73282932000075")]
    [InlineData("732 829 321")] // SIREN
    [InlineData("000 000 000")]
    [InlineData("jean@localhost, @exemple.fr")]
    [InlineData("Réf. AB0612345678, facture 2024-12-28, total 1 250,00 €")]
    public void Ignores_wrong_check_keys_and_look_alikes(string texte) =>
        Assert.Empty(new ReperageDonnees().Detecter(Page(texte)));

    [Fact]
    public void Finds_nothing_on_an_image_only_page()
    {
        var document = Creer(c => c.AddImageFittedIntoRectangle(
            ImageDataFactory.Create(10, 10, 1, 8, new byte[100], null), new iText.Kernel.Geom.Rectangle(0, 0, 200, 200), false));

        Assert.Empty(document.Detecter(new ReperageDonnees()));
        Assert.Empty(document.Detecter(new RechercheMot("helene")));
    }

    [Fact]
    public void Proposed_zones_remove_exactly_the_found_values()
    {
        string[] premiere =
        [
            "Contact : jean.dupont@exemple.fr, merci.",
            "Tél. (06 12 34 56 78) ou +44 20 7946 0958.",
            "IBAN FR76 3000 6000 0112 3456 7890 189 ok",
            "Carte 4111 1111 1111 1111 exp 12/27",
            "NIR 1 85 05 78 006 084 91 fin",
        ];
        string[] seconde = ["SIREN 552 100 554 et SIRET 732 829 320 00074.", "La lettre d'Hélène, signée Jean", "Dupont, à Lyon."];
        var document = Creer(premiere, seconde);
        var propositions = document.Detecter(new ReperageDonnees())
            .Concat(document.Detecter(new RechercheMot("helene")))
            .Concat(document.Detecter(new RechercheMot("Jean Dupont")))
            .ToList();
        var copie = Path.Combine(_dossier, "copie.pdf");

        document.Censurer(propositions.SelectMany(p => p.Zones).ToList(), copie);

        // « jean.dupont » n'est pas « Jean Dupont » : il part avec l'adresse e-mail.
        Assert.Equal(10, propositions.Count);
        var apres = DocumentPdf.Ouvrir(copie);
        for (var page = 1; page <= 2; page++)
        {
            var attendu = propositions.Where(p => p.Zones[0].Page == page)
                .Aggregate(document.LireTexte(page).Texte, (texte, p) => texte.Replace(p.Texte, ""));
            Assert.Equal(SansEspaces(attendu), SansEspaces(apres.LireTexte(page).Texte));
        }

        static string SansEspaces(string texte) => Regex.Replace(texte, @"\s", "");
    }

    private static TextePage Page(string texte) => new(
        1, texte, texte.Select((c, i) => c == '\n' ? (RectanglePdf?)null : new RectanglePdf(i, 0, 1, 1)).ToList());

    private DocumentPdf Creer(params string[][] pages) => Creer(pages.Select(lignes => (Action<PdfCanvas>)(canvas =>
    {
        var police = PdfFontFactory.CreateFont();
        for (var i = 0; i < lignes.Length; i++)
        {
            canvas.BeginText().SetFontAndSize(police, 12).MoveText(20, 700 - (i * 15)).ShowText(lignes[i]).EndText();
        }
    })).ToArray());

    /// <summary>Un titre sur toute la largeur, puis deux colonnes ; la droite est plus basse de <c>decalage</c> points.</summary>
    internal static Action<PdfCanvas> DeuxColonnes(int decalage, string[] gauche, string[] droite) => canvas =>
    {
        var police = PdfFontFactory.CreateFont();
        Ecrire(20, 730, "Compte rendu de la visite faite au printemps dernier par le service");
        for (var i = 0; i < Math.Max(gauche.Length, droite.Length); i++)
        {
            if (i < gauche.Length)
            {
                Ecrire(20, 700 - (i * 15), gauche[i]);
            }

            if (i < droite.Length)
            {
                Ecrire(300, 700 - (i * 15) - decalage, droite[i]);
            }
        }

        void Ecrire(int x, int y, string texte) =>
            canvas.BeginText().SetFontAndSize(police, 12).MoveText(x, y).ShowText(texte).EndText();
    };

    private DocumentPdf Creer(params Action<PdfCanvas>[] pages)
    {
        var chemin = Path.Combine(_dossier, "source.pdf");
        using (var document = new PdfDocument(new PdfWriter(chemin)))
        {
            foreach (var remplir in pages)
            {
                remplir(new PdfCanvas(document.AddNewPage()));
            }
        }

        return DocumentPdf.Ouvrir(chemin);
    }
}
