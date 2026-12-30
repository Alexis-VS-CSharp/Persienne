using Persienne.Core.Modele;
using Persienne.Core.Nettoyage;
using Persienne.Core.Texte;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.PdfCleanup;

namespace Persienne.Core.Censure;

internal static class Censeur
{
    public static void Ecrire(byte[] contenu, IReadOnlyCollection<Zone> zones, string chemin)
    {
        var sortie = new MemoryStream();

        var nettoyeur = Nettoyeur.Relever(contenu, zones);

        // Réécriture complète : en mode ajout, l'ancien contenu resterait dans le fichier.
        using (var document = new PdfDocument(new PdfReader(new MemoryStream(contenu)), new PdfWriter(sortie)))
        {
            Censurer(document, zones, nettoyeur);
        }

        File.WriteAllBytes(chemin, sortie.ToArray());
    }

    private static void Censurer(PdfDocument document, IReadOnlyCollection<Zone> zones, Nettoyeur nettoyeur)
    {
        var images = ImagesMasquees.Masquer(document);
        var carres = zones
            .Select(z => (z.Page, Cadre: new GeometriePage(document.GetPage(z.Page)).VersPdf(z.Rectangle)))
            .ToList();
        // Sans couleur : pdfSweep arrondit son carré au demi-point, plus petit que le trou qu'il découpe.
        var emplacements = carres.Select(c => new PdfCleanUpLocation(c.Page, c.Cadre, null)).ToList();
        try
        {
            PdfCleaner.CleanUp(document, emplacements, new CleanUpProperties());
        }
        catch (Exception e) when (ButeSurGdi(e))
        {
            // Seules les images « en ligne », sans objet propre, échappent au leurre.
            throw new PersienneException(
                "Une petite image intégrée directement dans la page n'est couverte qu'en partie : agrandissez la zone pour la couvrir en entier. Aucune copie n'a été écrite.", e);
        }

        var rx = document.GetPage(1).GetResources().GetPdfObject().GetAsDictionary(PdfName.XObject);
        Noircir(document, carres);
        // pdfSweep laisse parfois l'image retouchée hors de la table des objets : on l'y inscrit d'abord,
        // sans quoi elle n'est ni restaurée ni écrite.
        Atteindre(document);
        images.Restaurer(document);
        RetirerRessourcesInutilisees(document);
        nettoyeur.Nettoyer(document);
        LibererOrphelins(document);
    }

    private static void Noircir(PdfDocument document, List<(int Page, Rectangle Cadre)> carres)
    {
        // Le débord cache le filet clair que les visionneuses dessinent quand le carré et le trou ont le même bord.
        const float debord = 0.5f;
        foreach (var page in carres.GroupBy(c => c.Page))
        {
            var cible = document.GetPage(page.Key);
            // Le contenu d'origine est isolé : sa transformation ou sa transparence ne doit pas toucher les carrés.
            // « q » et « Q » écrits bruts : iText refuse de les répartir entre deux canevas.
            cible.NewContentStreamBefore().SetData("q\n"u8.ToArray());
            var apres = cible.NewContentStreamAfter();
            apres.GetOutputStream().WriteString("Q\n");
            var canvas = new PdfCanvas(apres, cible.GetResources(), document).SetFillColor(ColorConstants.BLACK);
            foreach (var (_, r) in page)
            {
                canvas.Rectangle(r.GetX() - debord, r.GetY() - debord, r.GetWidth() + (2 * debord), r.GetHeight() + (2 * debord));
            }

            canvas.Fill();
        }
    }

    private static bool ButeSurGdi(Exception? e) =>
        e is not null && (e is TypeInitializationException or DllNotFoundException or PlatformNotSupportedException
            || ButeSurGdi(e.InnerException));

    /// <summary>
    /// Une page peut lister des objets qu'elle ne dessine pas, surtout quand les ressources sont partagées :
    /// l'image ou le formulaire d'avant censure y survivrait.
    /// </summary>
    private static void RetirerRessourcesInutilisees(PdfDocument document)
    {
        var dessines = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var ressources = new Stack<PdfDictionary>();
        for (var i = 1; i <= document.GetNumberOfPages(); i++)
        {
            var page = document.GetPage(i);
            new Dessins(dessines).ProcessPageContent(page);
            ressources.Push(page.GetResources().GetPdfObject());
            for (var noeud = page.GetPdfObject(); noeud is not null; noeud = noeud.GetAsDictionary(PdfName.Parent))
            {
                if (noeud.GetAsDictionary(PdfName.Resources) is { } herite)
                {
                    ressources.Push(herite);
                }
            }
        }

        var faites = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        while (ressources.TryPop(out var dictionnaire))
        {
            if (!faites.Add(dictionnaire) || dictionnaire.GetAsDictionary(PdfName.XObject) is not { } objets)
            {
                continue;
            }

            foreach (var nom in objets.KeySet().ToList())
            {
                var flux = objets.GetAsStream(nom);
                if (flux is null || !dessines.Contains(flux))
                {
                    objets.Remove(nom);
                }
                else if (flux.GetAsDictionary(PdfName.Resources) is { } propres)
                {
                    ressources.Push(propres);
                }
            }
        }
    }

    /// <summary>
    /// iText recopie aussi les objets que plus rien ne désigne : images d'avant censure, annotations
    /// aplaties, anciennes versions. On ne garde que ce qui est atteignable depuis la racine.
    /// </summary>
    private static void LibererOrphelins(PdfDocument document)
    {
        var atteints = Atteindre(document);
        for (var i = 1; i < document.GetNumberOfPdfObjects(); i++)
        {
            if (document.GetPdfObject(i) is { } objet && !atteints.Contains(objet))
            {
                objet.GetIndirectReference().SetFree();
            }
        }
    }

    /// <summary>Les objets atteignables depuis la racine ; un flux encore sans référence en reçoit une.</summary>
    internal static HashSet<PdfObject> Atteindre(PdfDocument document)
    {
        var atteints = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var pile = new Stack<PdfObject>([document.GetTrailer()]);
        while (pile.TryPop(out var objet))
        {
            if (objet is PdfIndirectReference reference)
            {
                objet = reference.GetRefersTo(false);
            }

            if (objet is null || !atteints.Add(objet))
            {
                continue;
            }

            if (objet is PdfDictionary dictionnaire) // un flux est aussi un dictionnaire
            {
                foreach (var cle in dictionnaire.KeySet().ToList())
                {
                    var valeur = dictionnaire.Get(cle, false);
                    if (valeur is PdfStream flux && flux.GetIndirectReference() is null)
                    {
                        dictionnaire.Put(cle, flux.MakeIndirect(document));
                    }

                    pile.Push(valeur);
                }
            }
            else if (objet is PdfArray tableau)
            {
                for (var i = 0; i < tableau.Size(); i++)
                {
                    pile.Push(tableau.Get(i, false));
                }
            }
        }

        return atteints;
    }

    private sealed class Dessins(HashSet<PdfObject> dessines) : PdfCanvasProcessor(new Muet())
    {
        protected override void InvokeOperator(PdfLiteral @operator, IList<PdfObject> operands)
        {
            if (@operator.ToString() == "Do"
                && GetResources().GetResource(PdfName.XObject)?.GetAsStream((PdfName)operands[0]) is { } flux)
            {
                dessines.Add(flux);
            }

            base.InvokeOperator(@operator, operands);
        }
    }

    private sealed class Muet : IEventListener
    {
        public void EventOccurred(IEventData data, EventType type)
        {
        }

        public ICollection<EventType> GetSupportedEvents() => [];
    }
}
