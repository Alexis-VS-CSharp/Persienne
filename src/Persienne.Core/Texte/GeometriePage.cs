using Persienne.Core.Modele;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;

namespace Persienne.Core.Texte;

/// <summary>Passage entre l'espace du PDF (origine en bas, non tourné) et la page telle qu'affichée.</summary>
internal sealed class GeometriePage
{
    private readonly double _x0, _y0, _l, _h, _unite;
    private readonly int _rotation;

    public GeometriePage(PdfPage page)
    {
        var media = page.GetMediaBox();
        var crop = page.GetCropBox();
        _x0 = Math.Max(crop.GetLeft(), media.GetLeft());
        _y0 = Math.Max(crop.GetBottom(), media.GetBottom());
        _l = Math.Min(crop.GetRight(), media.GetRight()) - _x0;
        _h = Math.Min(crop.GetTop(), media.GetTop()) - _y0;
        _rotation = ((page.GetRotation() % 360) + 360) % 360;
        _unite = page.GetPdfObject().GetAsNumber(PdfName.UserUnit)?.DoubleValue() ?? 1;
    }

    public double Largeur => (_rotation % 180 == 0 ? _l : _h) * _unite;

    public double Hauteur => (_rotation % 180 == 0 ? _h : _l) * _unite;

    public (double X, double Y) VersAffichage(double x, double y)
    {
        var (u, v) = _rotation switch
        {
            90 => (y - _y0, x - _x0),
            180 => (_x0 + _l - x, y - _y0),
            270 => (_y0 + _h - y, _x0 + _l - x),
            _ => (x - _x0, _y0 + _h - y),
        };
        return (u * _unite, v * _unite);
    }

    public Rectangle VersPdf(RectanglePdf r)
    {
        var (u, v, l, h) = (r.X / _unite, r.Y / _unite, r.Largeur / _unite, r.Hauteur / _unite);
        var (x, y, largeur, hauteur) = _rotation switch
        {
            90 => (_x0 + v, _y0 + u, h, l),
            180 => (_x0 + _l - u - l, _y0 + v, l, h),
            270 => (_x0 + _l - v - h, _y0 + _h - u - l, h, l),
            _ => (_x0 + u, _y0 + _h - v - h, l, h),
        };
        return new Rectangle((float)x, (float)y, (float)largeur, (float)hauteur);
    }
}
