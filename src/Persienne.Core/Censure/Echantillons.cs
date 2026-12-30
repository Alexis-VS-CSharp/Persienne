using BitMiracle.LibJpeg.Classic;
using Persienne.Core.Modele;
using iText.Kernel.Pdf;

namespace Persienne.Core.Censure;

/// <summary>Les échantillons décompressés d'une image, ligne par ligne.</summary>
internal static class Echantillons
{
    private static readonly HashSet<PdfName> Decodables =
    [
        PdfName.FlateDecode, PdfName.LZWDecode, PdfName.ASCII85Decode, PdfName.ASCIIHexDecode,
        PdfName.RunLengthDecode, PdfName.CCITTFaxDecode, PdfName.DCTDecode,
    ];

    public static (byte[] Donnees, int BitsParPixel) Lire(PdfStream image)
    {
        var filtre = image.Get(PdfName.Filter);
        var filtres = filtre switch
        {
            PdfName nom => [nom],
            PdfArray tableau => Enumerable.Range(0, tableau.Size()).Select(tableau.GetAsName).ToList(),
            _ => new List<PdfName>(),
        };
        if (filtres.Find(f => !Decodables.Contains(f)) is { } inconnu)
        {
            throw new PersienneException($"Une image au format {inconnu.GetValue()} se trouve sous une zone : Persienne ne sait pas en effacer les pixels.");
        }

        if (filtres.Contains(PdfName.DCTDecode))
        {
            return Jpeg(image);
        }

        var bits = image.GetAsBoolean(PdfName.ImageMask)?.GetValue() == true
            ? 1
            : Composantes(image.Get(PdfName.ColorSpace)) * image.GetAsNumber(PdfName.BitsPerComponent).IntValue();
        var donnees = image.GetBytes(true);
        var attendu = (((image.GetAsNumber(PdfName.Width).IntValue() * bits) + 7) / 8)
            * image.GetAsNumber(PdfName.Height).IntValue();
        if (donnees.Length < attendu)
        {
            throw new PersienneException($"Une image est abîmée ({donnees.Length} octets au lieu de {attendu}) : impossible de la censurer.");
        }

        return (donnees, bits);
    }

    private static int Composantes(PdfObject? espace)
    {
        var tableau = espace as PdfArray;
        var nom = tableau?.GetAsName(0) ?? espace as PdfName;
        if (PdfName.DeviceRGB.Equals(nom) || PdfName.CalRGB.Equals(nom) || PdfName.Lab.Equals(nom))
        {
            return 3;
        }

        if (PdfName.DeviceCMYK.Equals(nom))
        {
            return 4;
        }

        if (PdfName.DeviceGray.Equals(nom) || PdfName.CalGray.Equals(nom)
            || PdfName.Indexed.Equals(nom) || PdfName.Separation.Equals(nom))
        {
            return 1;
        }

        if (PdfName.ICCBased.Equals(nom))
        {
            return tableau!.GetAsStream(1).GetAsNumber(PdfName.N).IntValue();
        }

        return PdfName.DeviceN.Equals(nom)
            ? tableau!.GetAsArray(1).Size()
            : throw new PersienneException($"Une image utilise un espace de couleurs inconnu ({nom?.GetValue()}) : impossible de la censurer.");
    }

    private static (byte[], int) Jpeg(PdfStream image)
    {
        var jpeg = new jpeg_decompress_struct(new jpeg_error_mgr());
        jpeg.jpeg_stdio_src(new MemoryStream(image.GetBytes(true))); // iText laisse le JPEG tel quel
        jpeg.jpeg_read_header(true);
        var parametres = image.Get(PdfName.DecodeParms) is PdfArray t ? t.GetAsDictionary(t.Size() - 1) : image.GetAsDictionary(PdfName.DecodeParms);
        if (parametres?.GetAsNumber(PdfName.ColorTransform)?.IntValue() == 0 && jpeg.Num_components == 3)
        {
            jpeg.Jpeg_color_space = J_COLOR_SPACE.JCS_RGB;
        }

        jpeg.jpeg_start_decompress();
        if (jpeg.Output_width != image.GetAsNumber(PdfName.Width).IntValue()
            || jpeg.Output_height != image.GetAsNumber(PdfName.Height).IntValue())
        {
            throw new PersienneException("Une image JPEG n'a pas la taille annoncée : impossible de la censurer.");
        }

        var ligne = jpeg.Output_width * jpeg.Output_components;
        var donnees = new byte[ligne * jpeg.Output_height];
        byte[][] tampon = [new byte[ligne]];
        while (jpeg.Output_scanline < jpeg.Output_height)
        {
            var y = jpeg.Output_scanline;
            jpeg.jpeg_read_scanlines(tampon, 1);
            tampon[0].CopyTo(donnees, y * ligne);
        }

        jpeg.jpeg_finish_decompress();
        return (donnees, 8 * jpeg.Output_components);
    }
}
