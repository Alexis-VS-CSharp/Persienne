using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Persienne.Gui;

/// <summary>Une page en miniature, avec en noir les zones qui seront censurées.</summary>
internal sealed class Vignette : Control
{
    private static readonly IPen Bord = new Pen(new SolidColorBrush(Color.Parse("#AEB9C1")), 1);

    private readonly FenetrePrincipale _fenetre;
    private readonly byte[] _contenu;
    private readonly int _numero;
    private readonly double _echelle;
    private Bitmap? _image;
    private bool _demandee;
    private bool _liberee;

    public Vignette(FenetrePrincipale fenetre, int numero, byte[] contenu, (double Largeur, double Hauteur) taille)
    {
        (_fenetre, _numero, _contenu) = (fenetre, numero, contenu);
        _echelle = Math.Min(54 / taille.Largeur, 76 / taille.Hauteur);
        (Width, Height) = (taille.Largeur * _echelle, taille.Hauteur * _echelle);
        EffectiveViewportChanged += async (_, e) =>
        {
            if (!_demandee && e.EffectiveViewport.Intersects(new Rect(Bounds.Size)))
            {
                _demandee = true;
                await RendreAsync();
            }
        };
    }

    public void Liberer()
    {
        _liberee = true;
        _image?.Dispose();
        _image = null;
    }

    private async Task RendreAsync()
    {
        try
        {
            var densite = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            var (largeur, hauteur) = (Math.Max(1, (int)(Width * densite)), Math.Max(1, (int)(Height * densite)));
            var image = await Task.Run(() => VuePage.Dessiner(_contenu, _numero, largeur, hauteur));
            if (_liberee)
            {
                image.Dispose(); // un autre document a été ouvert entre-temps
                return;
            }

            _image = image;
            InvalidateVisual();
        }
        catch (Exception)
        {
            // La vignette reste blanche ; la page elle-même dit pourquoi elle ne s'affiche pas.
        }
    }

    public override void Render(DrawingContext context)
    {
        var cadre = new Rect(Bounds.Size);
        context.FillRectangle(Brushes.White, cadre);
        if (_image is not null)
        {
            context.DrawImage(_image, cadre);
        }

        foreach (var zone in _fenetre.Propositions.Where(p => p.Accepte).SelectMany(p => p.Zones).Where(z => z.Page == _numero))
        {
            var r = zone.Rectangle;
            context.FillRectangle(VuePage.Encre, new Rect(
                r.X * _echelle, r.Y * _echelle, Math.Max(2, r.Largeur * _echelle), Math.Max(2, r.Hauteur * _echelle)));
        }

        context.DrawRectangle(null, Bord, cadre.Deflate(0.5), 2, 2);
    }
}
