using System.Text;
using Persienne.Core.Censure;
using Persienne.Core.Modele;
using Persienne.Core.Texte;
using iText.IO.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Annot;
using iText.Kernel.XMP;

namespace Persienne.Core.Nettoyage;

/// <summary>
/// Retire de la copie les informations cachées (métadonnées, commentaires, pièces jointes, traces d'avant censure),
/// et ce qui cite ailleurs un texte censuré. Liens, signets, scripts, calques et annotations visibles restent.
/// </summary>
internal sealed class Nettoyeur
{
    private static readonly HashSet<PdfName> AnnotationsRetirees =
    [
        PdfName.Text, PdfName.Popup, PdfName.FileAttachment, PdfName.Sound, PdfName.Movie, PdfName.RichMedia, PdfName._3D,
    ];

    private static readonly string[] TextesDeCommentaire =
        ["Contents", "RC", "Subj", "CreationDate", "M", "NM", "Popup", "IRT", "RT", "State", "StateModel", "OverlayText"];

    private readonly TexteCensure _censure = new();
    private readonly HashSet<int> _pages = [];
    private List<string> _infos = [];

    /// <summary>À appeler sur le PDF d'avant censure : le texte sous les zones n'existe plus ensuite.</summary>
    public static Nettoyeur Relever(byte[] contenu, IReadOnlyCollection<Zone> zones)
    {
        var nettoyeur = new Nettoyeur();
        using var document = new PdfDocument(new PdfReader(new MemoryStream(contenu)));
        foreach (var page in zones.GroupBy(z => z.Page))
        {
            nettoyeur._pages.Add(page.Key);
            // En colonnes, une valeur coupée ne se suit que dans la lecture par colonnes.
            foreach (var lecture in ExtracteurTexte.Lectures(document.GetPage(page.Key), page.Key))
            {
                nettoyeur._censure.Relever(lecture, [.. page]);
            }
        }

        // En écriture, iText sort le dictionnaire Info du fichier : ses clés se lisent ici.
        document.GetDocumentInfo();
        nettoyeur._infos = document.GetTrailer().GetAsDictionary(PdfName.Info)?.KeySet().Select(k => k.GetValue()).ToList() ?? [];
        return nettoyeur;
    }

    public void Nettoyer(PdfDocument document)
    {
        var catalogue = document.GetCatalog().GetPdfObject();
        var pages = Enumerable.Range(1, document.GetNumberOfPages()).Select(document.GetPage).ToList();
        var zonees = _pages.Select(i => pages[i - 1].GetPdfObject()).ToHashSet<PdfObject>(ReferenceEqualityComparer.Instance);

        Destinations(document); // d'abord : un nom qui cite un texte censuré disparaît des liens et des signets
        foreach (var page in pages)
        {
            Annotations(page.GetPdfObject());
            Declencheurs(page.GetPdfObject());
            page.GetPdfObject().Remove(new PdfName("Thumb"));
        }

        foreach (var numero in _pages)
        {
            Remplacements(pages[numero - 1]);
        }

        Catalogue(catalogue);
        Signets(catalogue.GetAsDictionary(PdfName.Outlines));
        if (catalogue.GetAsDictionary(PdfName.StructTreeRoot) is { } structure)
        {
            Structure(structure.Get(PdfName.K), null, zonees, new(ReferenceEqualityComparer.Instance));
        }

        Partout(document, pages);
        Metadonnees(document);
    }

    private void Metadonnees(PdfDocument document)
    {
        var infos = document.GetDocumentInfo();
        foreach (var cle in _infos)
        {
            infos.SetMoreInfo(cle, null);
        }

        // iText a lu le XMP à l'ouverture et le réécrirait : on le remplace par un XMP vide,
        // qu'il complète avec la seule ligne « Producer », exigée par la licence AGPL.
        if (document.GetXmpMetadataBytes() is not null)
        {
            document.SetXmpMetadata(XMPMetaFactory.Create());
        }
    }

    private void Annotations(PdfDictionary page)
    {
        if (page.GetAsArray(PdfName.Annots) is not { } annotations)
        {
            return;
        }

        for (var i = annotations.Size() - 1; i >= 0; i--)
        {
            if (annotations.GetAsDictionary(i) is not { } annotation)
            {
                continue;
            }

            var genre = annotation.GetAsName(PdfName.Subtype);
            var lien = PdfName.Link.Equals(genre);
            var invisible = ((annotation.GetAsInt(PdfName.F) ?? 0) & (PdfAnnotation.HIDDEN | PdfAnnotation.NO_VIEW)) != 0;
            if (AnnotationsRetirees.Contains(genre!) || (invisible && !lien) || (lien && LienCite(annotation)))
            {
                // Vidée aussi : l'arbre de structure peut la retenir dans le fichier.
                annotation.Clear();
                annotations.Remove(i);
                continue;
            }

            foreach (var cle in TextesDeCommentaire)
            {
                annotation.Remove(new PdfName(cle));
            }

            if (!PdfName.Widget.Equals(genre))
            {
                annotation.Remove(PdfName.T); // l'auteur ; sur un champ, c'est son nom
            }

            if (annotation.GetAsDictionary(PdfName.A) is { } action && Cite(action))
            {
                annotation.Remove(PdfName.A);
            }

            Declencheurs(annotation);
        }
    }

    private bool LienCite(PdfDictionary lien) =>
        new[] { PdfName.A, new PdfName("PA") }.Any(c => lien.GetAsDictionary(c) is { } a && Cite(a));

    /// <summary>Actions déclenchées (ouverture, clic…) d'une page, d'une annotation ou du document.</summary>
    private void Declencheurs(PdfDictionary porteur)
    {
        if (porteur.GetAsDictionary(PdfName.AA) is not { } actions)
        {
            return;
        }

        foreach (var cle in actions.KeySet().ToList())
        {
            if (actions.GetAsDictionary(cle) is { } action && Cite(action))
            {
                actions.Remove(cle);
            }
        }
    }

    /// <summary>Une adresse, un chemin ou un script de l'action, ou d'une suivante, cite-t-il un texte censuré ?</summary>
    private bool Cite(PdfDictionary action)
    {
        var vus = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var pile = new Stack<PdfObject>([action]);
        while (pile.TryPop(out var objet))
        {
            if (!vus.Add(objet))
            {
                continue;
            }

            if (objet is PdfString || objet is PdfStream)
            {
                if (Lectures(objet).Any(_censure.Cite))
                {
                    return true;
                }
            }
            else if (objet is PdfDictionary dictionnaire)
            {
                // Pas les autres clés : elles mènent aux pages et aux annotations.
                foreach (var cle in (string[])["URI", "JS", "F", "UF", "Win", "DOS", "Unix", "Mac", "P", "O", "D", "Next"])
                {
                    var valeur = dictionnaire.Get(new PdfName(cle));
                    if (valeur is PdfString or PdfDictionary || (valeur is PdfArray && cle == "Next"))
                    {
                        pile.Push(valeur);
                    }
                }
            }
            else if (objet is PdfArray suite)
            {
                for (var i = 0; i < suite.Size(); i++)
                {
                    pile.Push(suite.Get(i));
                }
            }
        }

        return false;
    }

    /// <summary>Les façons de lire une chaîne ou un script, adresses décodées comprises.</summary>
    private static IEnumerable<string> Lectures(PdfObject objet)
    {
        byte[] octets;
        List<string> textes = [];
        if (objet is PdfString chaine)
        {
            textes.Add(chaine.ToUnicodeString());
            octets = chaine.GetValueBytes();
        }
        else
        {
            octets = ((PdfStream)objet).GetBytes();
            textes.Add(Encoding.BigEndianUnicode.GetString(octets));
            textes.Add(Encoding.Latin1.GetString(octets));
        }

        textes.Add(Encoding.UTF8.GetString(octets));
        return textes.Concat(textes.SelectMany(t => new[]
        {
            Uri.UnescapeDataString(t),
            // « %E9 » seul n'est pas de l'UTF-8 : certains logiciels écrivent les adresses en Latin-1.
            System.Text.RegularExpressions.Regex.Replace(t, "%([0-9A-Fa-f]{2})", m => ((char)Convert.ToByte(m.Groups[1].Value, 16)).ToString()),
        }));
    }

    private void Catalogue(PdfDictionary catalogue)
    {
        // Perms et DSS décrivent des signatures (nom, lieu, certificats), que la censure invalide de toute façon.
        foreach (var cle in (string[])["Collection", "SpiderInfo", "Perms", "DSS"])
        {
            catalogue.Remove(new PdfName(cle));
        }

        catalogue.GetAsDictionary(PdfName.AcroForm)?.Remove(new PdfName("XFA"));
        if (catalogue.GetAsDictionary(PdfName.Names) is { } noms)
        {
            foreach (var cle in (string[])["EmbeddedFiles", "URLS", "IDS"])
            {
                noms.Remove(new PdfName(cle));
            }

            if (noms.GetAsDictionary(PdfName.JavaScript) is { } scripts)
            {
                Reecrire(scripts, PdfName.Names, (nom, script) =>
                    !Lectures(nom).Any(_censure.Cite) && !(script is PdfDictionary action && Cite(action)));
            }
        }

        if (catalogue.GetAsDictionary(PdfName.OpenAction) is { } ouverture && Cite(ouverture))
        {
            catalogue.Remove(PdfName.OpenAction);
        }

        Declencheurs(catalogue);
        if (catalogue.GetAsDictionary(PdfName.URI) is { } adresses && adresses.Get(new PdfName("Base")) is PdfString racine
            && Lectures(racine).Any(_censure.Cite))
        {
            catalogue.Remove(PdfName.URI);
        }

        if (catalogue.GetAsArray(new PdfName("Threads")) is { } fils)
        {
            for (var i = 0; i < fils.Size(); i++)
            {
                fils.GetAsDictionary(i)?.Remove(PdfName.I);
            }
        }

        MasquerChaines(catalogue.GetAsDictionary(PdfName.OCProperties)); // noms des calques
        MasquerChaines(catalogue.GetAsDictionary(PdfName.PageLabels));
    }

    private void MasquerChaines(PdfObject? racine)
    {
        var vus = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var pile = new Stack<PdfObject?>([racine]);
        while (pile.TryPop(out var objet))
        {
            if (objet is null || !vus.Add(objet))
            {
                continue;
            }

            if (objet is PdfDictionary dictionnaire)
            {
                foreach (var cle in dictionnaire.KeySet().ToList())
                {
                    if (Masquee(dictionnaire.Get(cle)) is { } masquee)
                    {
                        dictionnaire.Put(cle, masquee);
                    }
                    else
                    {
                        pile.Push(dictionnaire.Get(cle));
                    }
                }
            }
            else if (objet is PdfArray tableau)
            {
                for (var i = 0; i < tableau.Size(); i++)
                {
                    if (Masquee(tableau.Get(i)) is { } masquee)
                    {
                        tableau.Set(i, masquee);
                    }
                    else
                    {
                        pile.Push(tableau.Get(i));
                    }
                }
            }
        }
    }

    /// <summary>La chaîne masquée, ou null s'il n'y a rien à y masquer.</summary>
    private PdfString? Masquee(PdfObject? objet) =>
        objet is PdfString chaine && _censure.Cite(chaine.ToUnicodeString())
            ? new PdfString(_censure.Masquer(chaine.ToUnicodeString()), PdfEncodings.UNICODE_BIG)
            : null;

    private void Signets(PdfDictionary? racine)
    {
        var vus = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var pile = new Stack<PdfDictionary?>([racine]);
        while (pile.TryPop(out var signet))
        {
            if (signet is null || !vus.Add(signet))
            {
                continue;
            }

            if (Masquee(signet.Get(PdfName.Title)) is { } titre)
            {
                signet.Put(PdfName.Title, titre);
            }

            if (signet.GetAsDictionary(PdfName.A) is { } action && Cite(action))
            {
                signet.Remove(PdfName.A);
            }

            pile.Push(signet.GetAsDictionary(PdfName.First));
            pile.Push(signet.GetAsDictionary(PdfName.Next));
        }
    }

    /// <summary>
    /// Les destinations nommées dont le nom cite un texte censuré : liens et signets reçoivent à la place
    /// la destination elle-même.
    /// </summary>
    private void Destinations(PdfDocument document)
    {
        var retirees = new Dictionary<string, PdfObject>();
        bool Garder(PdfString? chaine, string nom, PdfObject valeur)
        {
            if (!(_censure.Cite(nom) || (chaine is not null && Lectures(chaine).Any(_censure.Cite))))
            {
                return true;
            }

            retirees[nom] = (valeur is PdfDictionary d ? d.Get(PdfName.D) : valeur) ?? new PdfArray();
            return false;
        }

        var catalogue = document.GetCatalog().GetPdfObject();
        if (catalogue.GetAsDictionary(PdfName.Names)?.GetAsDictionary(PdfName.Dests) is { } arbre)
        {
            Reecrire(arbre, PdfName.Names, (nom, valeur) => Garder((PdfString)nom, ((PdfString)nom).ToUnicodeString(), valeur));
        }

        if (catalogue.GetAsDictionary(PdfName.Dests) is { } anciennes)
        {
            foreach (var nom in anciennes.KeySet().ToList())
            {
                if (!Garder(null, nom.GetValue(), anciennes.Get(nom)))
                {
                    anciennes.Remove(nom);
                }
            }
        }

        if (retirees.Count == 0)
        {
            return;
        }

        foreach (var dictionnaire in Censeur.Atteindre(document).OfType<PdfDictionary>().Append(catalogue))
        {
            foreach (var cle in (PdfName[])[PdfName.Dest, PdfName.D, PdfName.OpenAction])
            {
                // « D » d'un lien vers un autre fichier désigne un nom de ce fichier-là.
                if (PdfName.D.Equals(cle) && !PdfName.GoTo.Equals(dictionnaire.GetAsName(PdfName.S)))
                {
                    continue;
                }

                var nom = dictionnaire.Get(cle) switch
                {
                    PdfString s => s.ToUnicodeString(),
                    PdfName n => n.GetValue(),
                    _ => null,
                };
                if (nom is not null && retirees.TryGetValue(nom, out var destination))
                {
                    dictionnaire.Put(cle, destination);
                }
            }
        }
    }

    /// <summary>Refait un arbre de noms en une seule feuille : ses bornes « Limits » citeraient les noms retirés.</summary>
    private static void Reecrire(PdfDictionary racine, PdfName cleDesPaires, Func<PdfObject, PdfObject, bool> garder)
    {
        var gardees = new PdfArray();
        var retrait = false;
        var vus = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        Parcourir(racine);
        if (retrait)
        {
            racine.Remove(PdfName.Kids);
            racine.Remove(PdfName.Limits);
            racine.Put(cleDesPaires, gardees);
        }

        void Parcourir(PdfDictionary noeud)
        {
            if (!vus.Add(noeud))
            {
                return;
            }

            var paires = noeud.GetAsArray(cleDesPaires);
            for (var i = 0; i + 1 < (paires?.Size() ?? 0); i += 2)
            {
                if (garder(paires!.Get(i), paires.Get(i + 1)))
                {
                    gardees.Add(paires.Get(i, false));
                    gardees.Add(paires.Get(i + 1, false));
                }
                else
                {
                    retrait = true;
                }
            }

            var fils = noeud.GetAsArray(PdfName.Kids);
            for (var i = 0; i < (fils?.Size() ?? 0); i++)
            {
                Parcourir(fils!.GetAsDictionary(i));
            }
        }
    }

    /// <summary>
    /// Textes de remplacement de l'arbre de structure : ceux des éléments qui touchent une page censurée, et ceux
    /// qui citent un texte censuré. Rend vrai si le nœud a du contenu sur une page censurée.
    /// </summary>
    private bool Structure(PdfObject? noeud, PdfDictionary? page, HashSet<PdfObject> zonees, HashSet<PdfObject> vus)
    {
        switch (noeud)
        {
            case PdfNumber:
                return page is not null && zonees.Contains(page);
            case PdfArray tableau:
                var trouve = false;
                for (var i = 0; i < tableau.Size(); i++)
                {
                    trouve |= Structure(tableau.Get(i), page, zonees, vus);
                }

                return trouve;
            case PdfDictionary element when vus.Add(element):
                page = element.GetAsDictionary(PdfName.Pg) ?? page;
                var type = element.GetAsName(PdfName.Type);
                if (PdfName.MCR.Equals(type) || PdfName.OBJR.Equals(type))
                {
                    return page is not null && zonees.Contains(page);
                }

                var touche = Structure(element.Get(PdfName.K), page, zonees, vus);
                foreach (var cle in (PdfName[])[PdfName.Alt, PdfName.ActualText, PdfName.E])
                {
                    if (element.Get(cle) is PdfString texte && (touche || _censure.Cite(texte.ToUnicodeString())))
                    {
                        element.Remove(cle);
                    }
                }

                if (Masquee(element.Get(PdfName.T)) is { } titre)
                {
                    element.Put(PdfName.T, titre);
                }

                return touche;
            default:
                return false;
        }
    }

    /// <summary>Les textes de remplacement écrits dans le contenu d'une page censurée et de ses formulaires.</summary>
    private static void Remplacements(PdfPage page)
    {
        var vus = new HashSet<PdfObject>(ReferenceEqualityComparer.Instance);
        var ressources = page.GetResources().GetPdfObject();
        if (SansRemplacement(page.GetContentBytes(), page.GetResources()) is { } contenu)
        {
            page.GetPdfObject().Put(PdfName.Contents, new PdfStream(contenu).MakeIndirect(page.GetDocument()));
        }

        var pile = new Stack<PdfDictionary>([ressources]);
        while (pile.TryPop(out var dictionnaire))
        {
            if (!vus.Add(dictionnaire))
            {
                continue;
            }

            if (dictionnaire.GetAsDictionary(PdfName.Properties) is { } proprietes)
            {
                foreach (var nom in proprietes.KeySet())
                {
                    Depouiller(proprietes.GetAsDictionary(nom));
                }
            }

            var objets = dictionnaire.GetAsDictionary(PdfName.XObject);
            foreach (var nom in objets?.KeySet().ToList() ?? [])
            {
                if (objets!.GetAsStream(nom) is not { } flux)
                {
                    continue;
                }

                Depouiller(flux);
                if (PdfName.Form.Equals(flux.GetAsName(PdfName.Subtype)) && vus.Add(flux))
                {
                    var propres = flux.GetAsDictionary(PdfName.Resources) ?? ressources;
                    if (SansRemplacement(flux.GetBytes(), new PdfResources(propres)) is { } octets)
                    {
                        flux.SetData(octets);
                    }

                    pile.Push(propres);
                }
            }
        }
    }

    private static bool Depouiller(PdfDictionary? proprietes)
    {
        var avant = proprietes?.Size();
        proprietes?.Remove(PdfName.Alt);
        proprietes?.Remove(PdfName.ActualText);
        proprietes?.Remove(PdfName.E);
        return proprietes?.Size() != avant;
    }

    /// <summary>
    /// Le contenu sans les textes de remplacement des séquences marquées, ou null s'il n'en a pas. Les autres
    /// instructions sont recopiées octet pour octet.
    /// </summary>
    private static byte[]? SansRemplacement(byte[] contenu, PdfResources ressources)
    {
        var source = new iText.IO.Source.RandomAccessSourceFactory().CreateSource(contenu);
        var lecteur = new iText.IO.Source.PdfTokenizer(new iText.IO.Source.RandomAccessFileOrArray(source));
        var analyse = new iText.Kernel.Pdf.Canvas.Parser.Util.PdfCanvasParser(lecteur, ressources);
        var sortie = new MemoryStream();
        var instruction = new List<PdfObject>();
        var modifie = false;
        for (var debut = 0L; analyse.Parse(instruction).Count > 0; debut = lecteur.GetPosition())
        {
            if (instruction[^1].ToString() is "BDC" or "DP" && instruction.Count == 3
                && instruction[1] is PdfDictionary proprietes && Depouiller(proprietes))
            {
                sortie.WriteByte((byte)'\n');
                var ecriture = new PdfOutputStream(sortie);
                ecriture.Write(instruction[0]).WriteSpace().Write(proprietes).WriteSpace().Write(instruction[^1]);
                ecriture.Flush();
                sortie.WriteByte((byte)'\n');
                modifie = true;
            }
            else
            {
                sortie.Write(contenu, (int)debut, (int)(lecteur.GetPosition() - debut));
            }
        }

        return modifie ? sortie.ToArray() : null;
    }

    /// <summary>Ce qui peut se trouver sur n'importe quel objet du fichier.</summary>
    private static void Partout(PdfDocument document, List<PdfPage> pages)
    {
        var affichees = pages
            .Select(p => p.GetPdfObject().GetAsArray(PdfName.Annots))
            .SelectMany(a => Enumerable.Range(0, a?.Size() ?? 0).Select(i => a!.Get(i)))
            .ToHashSet(ReferenceEqualityComparer.Instance);

        foreach (var objet in Censeur.Atteindre(document).OfType<PdfDictionary>())
        {
            // La valeur est examinée : « Metadata » ou « EF » peuvent aussi être le nom d'une police.
            if (objet.GetAsStream(PdfName.Metadata) is not null)
            {
                objet.Remove(PdfName.Metadata);
            }

            objet.Remove(new PdfName("PieceInfo"));
            if (objet.Get(new PdfName("LastModified")) is PdfString)
            {
                objet.Remove(new PdfName("LastModified"));
            }

            if (objet.GetAsArray(new PdfName("AF")) is not null)
            {
                objet.Remove(new PdfName("AF"));
            }

            // Une pièce jointe encore désignée (lien, multimédia) : son nom et sa description partent avec elle.
            if (objet.GetAsDictionary(new PdfName("EF")) is not null
                && (PdfName.Filespec.Equals(objet.GetAsName(PdfName.Type)) || objet.ContainsKey(PdfName.F) || objet.ContainsKey(PdfName.UF)))
            {
                objet.Clear();
            }

            // Une annotation aplatie ou retirée que l'arbre de structure désigne encore.
            if (PdfName.OBJR.Equals(objet.GetAsName(PdfName.Type)) && objet.GetAsDictionary(PdfName.Obj) is { } annotation
                && annotation.ContainsKey(PdfName.Rect) && !affichees.Contains(annotation))
            {
                annotation.Clear();
            }

            if (objet is PdfStream image && PdfName.Image.Equals(image.GetAsName(PdfName.Subtype)))
            {
                image.Remove(new PdfName("Alternates")); // d'autres versions de l'image, d'avant censure
                image.Remove(new PdfName("OPI"));
                NettoyerJpeg(image);
            }
        }
    }

    /// <summary>Un JPEG garde ses propres métadonnées (EXIF et sa vignette, XMP, IPTC, commentaire).</summary>
    private static void NettoyerJpeg(PdfStream image)
    {
        var filtre = image.Get(PdfName.Filter);
        if (!PdfName.DCTDecode.Equals(filtre is PdfArray { } t && t.Size() == 1 ? t.Get(0) : filtre))
        {
            return;
        }

        var jpeg = image.GetBytes(false);
        var sortie = new MemoryStream();
        var i = 2;
        sortie.Write(jpeg, 0, Math.Min(2, jpeg.Length));
        // Les segments d'en-tête, jusqu'au début des données (SOS).
        while (i + 4 <= jpeg.Length && jpeg[i] == 0xFF && jpeg[i + 1] != 0xDA)
        {
            if (jpeg[i + 1] == 0xFF) // octet de remplissage
            {
                i++;
                continue;
            }

            var fin = i + 2 + ((jpeg[i + 2] << 8) | jpeg[i + 3]);
            if (fin > jpeg.Length)
            {
                break;
            }

            if (jpeg[i + 1] is not (0xE1 or 0xED or 0xFE))
            {
                sortie.Write(jpeg, i, fin - i);
            }

            i = fin;
        }

        if (i < jpeg.Length)
        {
            sortie.Write(jpeg, i, jpeg.Length - i);
        }

        if (sortie.Length < jpeg.Length)
        {
            image.SetData(sortie.ToArray());
            image.Put(PdfName.Filter, PdfName.DCTDecode); // après SetData, qui le retire
        }
    }
}
