using System.IO.Compression;
using Persienne.Core.Modele;
using iText.Kernel.Pdf;

namespace Persienne.Core.Censure;

/// <summary>
/// pdfSweep retouche les images avec GDI+, absent de Linux, sauf les images grises simples. On lui
/// présente donc, à la place de chaque image, un leurre gris : il y noircit les pixels sous les zones,
/// et ce masque est ensuite appliqué par nos soins à la vraie image.
/// Le leurre porte le numéro de l'image dans ses valeurs (jamais 0), en damier sur deux chiffres,
/// car pdfSweep crée un nouvel objet, sans les clés ajoutées, pour chaque image retouchée.
/// </summary>
internal sealed class ImagesMasquees
{
    private const int CoteMinimal = 16;

    private readonly List<(PdfDictionary Entrees, byte[] Brut, int Largeur, int Hauteur)> _originales = [];

    public static ImagesMasquees Masquer(PdfDocument document)
    {
        var images = new ImagesMasquees();
        foreach (var flux in Images(document))
        {
            var numero = images._originales.Count;
            if (numero >= 255 * 255)
            {
                throw new PersienneException($"Le document contient trop d'images (plus de {255 * 255}).");
            }

            var (largeur, hauteur) = (flux.GetAsNumber(PdfName.Width).IntValue(), flux.GetAsNumber(PdfName.Height).IntValue());
            images._originales.Add((new PdfDictionary(flux), flux.GetBytes(false), largeur, hauteur));

            var (l, h) = Leurre(largeur, hauteur);
            var damier = new byte[l * h];
            for (var i = 0; i < damier.Length; i++)
            {
                damier[i] = (byte)(((i % l) + (i / l)) % 2 == 0 ? (numero / 255) + 1 : (numero % 255) + 1);
            }

            var leurre = new PdfDictionary();
            leurre.Put(PdfName.Type, PdfName.XObject);
            leurre.Put(PdfName.Subtype, PdfName.Image);
            leurre.Put(PdfName.Width, new PdfNumber(l));
            leurre.Put(PdfName.Height, new PdfNumber(h));
            leurre.Put(PdfName.ColorSpace, PdfName.DeviceGray);
            leurre.Put(PdfName.BitsPerComponent, new PdfNumber(8));
            leurre.Put(PdfName.Filter, PdfName.FlateDecode);
            Remplacer(flux, leurre, Compresser(damier));
        }

        return images;
    }

    public void Restaurer(PdfDocument document)
    {
        // Toutes restaurées avant le premier effacement : un masque de transparence est lui-même une image.
        var aEffacer = new List<(PdfStream Flux, Func<int, int, bool> Couvert)>();
        foreach (var flux in Images(document).ToList())
        {
            var l = flux.GetAsNumber(PdfName.Width).IntValue();
            var h = flux.GetAsNumber(PdfName.Height).IntValue();
            var pixels = flux.GetBytes(true);
            // Tout noir : plus rien à retrouver, le leurre noirci reste tel quel.
            if (pixels.All(p => p == 0))
            {
                continue;
            }

            var original = _originales[Numero(pixels, l)];
            Remplacer(flux, original.Entrees, original.Brut);
            if (pixels.Contains((byte)0))
            {
                aEffacer.Add((flux, Masque(pixels, l, h, original.Largeur, original.Hauteur)));
            }
        }

        foreach (var (flux, couvert) in aEffacer)
        {
            Effacer(document, flux, couvert);
        }
    }

    private static int Numero(byte[] pixels, int largeur)
    {
        for (var i = 0; i < pixels.Length; i++)
        {
            foreach (var voisin in (int[])[(i % largeur) + 1 < largeur ? i + 1 : i, i + largeur])
            {
                if (voisin != i && voisin < pixels.Length && pixels[i] != 0 && pixels[voisin] != 0)
                {
                    var pair = ((i % largeur) + (i / largeur)) % 2 == 0;
                    var (fort, faible) = pair ? (pixels[i], pixels[voisin]) : (pixels[voisin], pixels[i]);
                    return ((fort - 1) * 255) + faible - 1;
                }
            }
        }

        throw new PersienneException("Une image est presque entièrement couverte et ne peut pas être traitée : agrandissez la zone pour la couvrir en entier.");
    }

    /// <summary>Dit si un pixel d'une image de taille donnée est à effacer.</summary>
    private static Func<int, int, bool> Masque(byte[] leurre, int l, int h, int largeurImage, int hauteurImage)
    {
        var (largeurLeurre, hauteurLeurre) = Leurre(largeurImage, hauteurImage);
        if ((l, h) != (largeurLeurre, hauteurLeurre))
        {
            throw new PersienneException("pdfSweep a changé la taille d'une image : la censure est abandonnée.");
        }

        return (x, y) =>
        {
            // Un pixel de marge : pdfSweep arrondit vers l'intérieur de la zone.
            var x1 = Math.Min(l - 1, (int)((((x + 1L) * l) + largeurImage - 1) / largeurImage));
            var y1 = Math.Min(h - 1, (int)((((y + 1L) * h) + hauteurImage - 1) / hauteurImage));
            for (var j = Math.Max(0, (int)((long)y * h / hauteurImage) - 1); j <= y1; j++)
            {
                for (var i = Math.Max(0, (int)((long)x * l / largeurImage) - 1); i <= x1; i++)
                {
                    if (leurre[(j * l) + i] == 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        };
    }

    /// <summary>Met à zéro les échantillons couverts, et ceux du masque de transparence, qui peut porter du contenu.</summary>
    private static void Effacer(PdfDocument document, PdfStream image, Func<int, int, bool> couvert)
    {
        var l = image.GetAsNumber(PdfName.Width).IntValue();
        var h = image.GetAsNumber(PdfName.Height).IntValue();
        Mettre(image, l, h, couvert);

        foreach (var cle in (PdfName[])[PdfName.SMask, PdfName.Mask])
        {
            if (image.Get(cle) is PdfStream masque)
            {
                // Une copie : le masque peut servir à une autre image, non censurée.
                var copie = new PdfStream();
                Remplacer(copie, masque, masque.GetBytes(false));
                var lm = copie.GetAsNumber(PdfName.Width).IntValue();
                var hm = copie.GetAsNumber(PdfName.Height).IntValue();
                Mettre(copie, lm, hm, (x, y) => couvert(
                    (int)((x + 0.5) * l / lm), (int)((y + 0.5) * h / hm)));
                image.Put(cle, copie.MakeIndirect(document));
            }
        }

        static void Mettre(PdfStream flux, int l, int h, Func<int, int, bool> couvert)
        {
            var (donnees, bits) = Echantillons.Lire(flux);
            var ligne = ((l * bits) + 7) / 8;
            for (var y = 0; y < h; y++)
            {
                for (var x = 0; x < l; x++)
                {
                    if (!couvert(x, y))
                    {
                        continue;
                    }

                    for (var b = x * bits; b < (x + 1) * bits; b++)
                    {
                        donnees[(y * ligne) + (b / 8)] &= (byte)~(0x80 >> (b % 8));
                    }
                }
            }

            foreach (var cle in (PdfName[])[PdfName.Filter, PdfName.DecodeParms, PdfName.Alternates, PdfName.OPI, PdfName.Metadata])
            {
                flux.Remove(cle);
            }

            flux.SetData(Compresser(donnees));
            flux.Put(PdfName.Filter, PdfName.FlateDecode);
        }
    }

    /// <summary>Sans attendre l'écriture : les pixels de tous les scans d'un document ne tiendraient pas en mémoire.</summary>
    private static byte[] Compresser(byte[] donnees)
    {
        var sortie = new MemoryStream();
        using (var flux = new ZLibStream(sortie, CompressionLevel.Fastest, leaveOpen: true))
        {
            flux.Write(donnees);
        }

        return sortie.ToArray();
    }

    private static (int, int) Leurre(int largeur, int hauteur) =>
        (Math.Max(largeur, CoteMinimal), Math.Max(hauteur, CoteMinimal));

    private static void Remplacer(PdfStream flux, PdfDictionary entrees, byte[] donnees)
    {
        var cles = new PdfDictionary(entrees);
        flux.Clear();
        // Avant les clés : SetData retire /Filter d'un flux lu dans un fichier.
        flux.SetData(donnees);
        foreach (var cle in cles.KeySet())
        {
            if (!PdfName.Length.Equals(cle))
            {
                flux.Put(cle, cles.Get(cle, false));
            }
        }
    }

    private static IEnumerable<PdfStream> Images(PdfDocument document)
    {
        for (var i = 1; i < document.GetNumberOfPdfObjects(); i++)
        {
            if (document.GetPdfObject(i) is PdfStream flux && PdfName.Image.Equals(flux.GetAsName(PdfName.Subtype)))
            {
                yield return flux;
            }
        }
    }
}
