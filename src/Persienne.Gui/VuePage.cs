using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Persienne.Core.Modele;
using Persienne.Core.Texte;
using SkiaSharp;

namespace Persienne.Gui;

/// <summary>Une page affichée, ses zones, et le tracé à la souris.</summary>
internal sealed class VuePage : Control
{
    /// <summary>Plafond d'un côté de l'image : au-delà, elle est étirée plutôt que de remplir la mémoire.</summary>
    private const int CoteMaximal = 4000;

    /// <summary>En deçà, en pixels, le geste est un clic et non un tracé.</summary>
    private const double GesteMinimal = 3;

    // Une page est blanche dans les deux thèmes : ces couleurs ne changent pas avec eux.
    internal static readonly IBrush Encre = new SolidColorBrush(Color.Parse("#101524"));
    private static readonly IBrush Fond = new SolidColorBrush(Color.Parse("#101524"), 0.24);
    private const double Lame = 2.5; // le bord haut et bas d'une zone à censurer
    private static readonly IPen BordRefuse = new Pen(new SolidColorBrush(Color.Parse("#6A7780")), 1.5, new DashStyle([3, 2], 0));
    private static readonly IPen BordChoisi = new Pen(new SolidColorBrush(Color.Parse("#C85A00")), 3);
    private static readonly BoxShadows Ombre = BoxShadows.Parse("0 1 3 0 #470A141C");

    private readonly FenetrePrincipale _fenetre;
    private readonly byte[] _contenu;
    private readonly (double Largeur, double Hauteur) _taille;
    private readonly Lazy<IReadOnlyList<TextePage>> _texte;
    private Bitmap? _image;
    private int _largeurRendue;
    private bool _visible;
    private Point? _depart;
    private Point _arrivee;
    private string? _erreurTexte;

    public VuePage(FenetrePrincipale fenetre, int numero, byte[] contenu, (double, double) taille, Func<IReadOnlyList<TextePage>> lire)
    {
        _fenetre = fenetre;
        Numero = numero;
        _contenu = contenu;
        _taille = taille;
        // Une page dont le texte ne se lit pas reste censurable au rectangle.
        _texte = new(() =>
        {
            try
            {
                return lire();
            }
            catch (Exception e)
            {
                _erreurTexte = e.Message;
                return [new TextePage(numero, "", [])];
            }
        });
        Cursor = new Cursor(StandardCursorType.Cross);
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        EffectiveViewportChanged += (_, e) =>
        {
            // Une hauteur d'écran d'avance de chaque côté : le défilement ne montre pas de page blanche.
            var vue = e.EffectiveViewport;
            _visible = vue.Inflate(new Thickness(0, vue.Height)).Intersects(new Rect(Bounds.Size));
            Rendre();
        };
    }

    public int Numero { get; }

    /// <summary>Le rendu de l'image, qui se fait hors du fil de l'interface.</summary>
    public Task RenduEnCours { get; private set; } = Task.CompletedTask;

    public bool ImagePrete => _image is not null;

    /// <summary>Vrai pour une image ou un scan, une fois la page lue ; faux tant qu'on ne sait pas.</summary>
    public bool SansTexte => _texte.IsValueCreated && _erreurTexte is null && _texte.Value[0].Rectangles.All(r => r is null);

    protected override Size MeasureOverride(Size availableSize) =>
        new(_taille.Largeur * _fenetre.Echelle, _taille.Hauteur * _fenetre.Echelle);

    public void Liberer()
    {
        _visible = false;
        _image?.Dispose();
        _image = null;
        _largeurRendue = 0;
    }

    /// <summary>Libère l'image, ou la refait à la nouvelle taille si la page est à l'écran.</summary>
    public void Rendre()
    {
        if (!_visible)
        {
            Liberer();
            return;
        }

        var densite = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
        var echelle = Math.Min(_fenetre.Echelle * densite, CoteMaximal / Math.Max(_taille.Largeur, _taille.Hauteur));
        var largeur = Math.Max(1, (int)(_taille.Largeur * echelle));
        if (largeur == _largeurRendue)
        {
            return;
        }

        _largeurRendue = largeur;
        RenduEnCours = RendreAsync(largeur, Math.Max(1, (int)(_taille.Hauteur * echelle)));
    }

    private async Task RendreAsync(int largeur, int hauteur)
    {
        try
        {
            // Pendant un zoom continu, l'image étirée suffit : on attend la dernière taille pour la refaire.
            if (_image is not null)
            {
                await Task.Delay(150);
                if (largeur != _largeurRendue)
                {
                    return;
                }
            }

            var image = await Task.Run(() =>
            {
                _ = _texte.Value; // lu d'avance, pour que la première sélection ne fasse pas attendre
                return Dessiner(_contenu, Numero, largeur, hauteur);
            });
            if (largeur != _largeurRendue)
            {
                image.Dispose(); // le zoom a changé entre-temps
                return;
            }

            _image?.Dispose();
            _image = image;
            InvalidateVisual();
            _fenetre.ActualiserPage(); // on sait maintenant si la page a du texte
        }
        catch (Exception e)
        {
            _fenetre.Signaler($"Impossible d'afficher la page {Numero} : {e.Message}");
        }
    }

    internal static Bitmap Dessiner(byte[] contenu, int numero, int largeur, int hauteur)
    {
#pragma warning disable CA1416 // PDFium est fourni pour Linux et Windows, les deux systèmes visés.
        using var page = PDFtoImage.Conversion.ToImage(
            contenu, numero - 1, options: new PDFtoImage.RenderOptions(Width: largeur, Height: hauteur));
#pragma warning restore CA1416
        return new Bitmap(
            page.ColorType == SKColorType.Rgba8888 ? PixelFormat.Rgba8888 : PixelFormat.Bgra8888,
            AlphaFormat.Premul, page.GetPixels(), new PixelSize(page.Width, page.Height), new Vector(96, 96), page.RowBytes);
    }

    public override void Render(DrawingContext context)
    {
        var cadre = new Rect(Bounds.Size);
        context.DrawRectangle(Brushes.White, null, cadre, 0, 0, Ombre); // rend aussi la page cliquable avant que l'image soit prête
        if (_image is not null)
        {
            context.DrawImage(_image, cadre);
        }

        var propositions = _fenetre.Propositions;
        for (var i = 0; i < propositions.Count; i++)
        {
            foreach (var zone in propositions[i].Zones.Where(z => z.Page == Numero))
            {
                // Refusée : le texte reste lisible, seul un pointillé dit où elle était.
                var cadreZone = Affiche(zone.Rectangle);
                if (propositions[i].Accepte)
                {
                    Noircir(context, cadreZone);
                }
                else
                {
                    context.DrawRectangle(null, BordRefuse, cadreZone.Deflate(0.75), 1, 1);
                }
                if (i == _fenetre.Choisie)
                {
                    context.DrawRectangle(BordChoisi, cadreZone.Inflate(2.5)); // autour, sans cacher le bord
                }
            }
        }

        if (Trace() is { } trace)
        {
            foreach (var zone in trace.Zones)
            {
                Noircir(context, Affiche(zone.Rectangle));
            }
        }
    }

    /// <summary>Une zone qui sera censurée : un voile, et deux lames noires qui laissent lire entre elles.</summary>
    private static void Noircir(DrawingContext context, Rect zone)
    {
        context.FillRectangle(Fond, zone);
        context.FillRectangle(Encre, new Rect(zone.X, zone.Y, zone.Width, Lame));
        context.FillRectangle(Encre, new Rect(zone.X, zone.Bottom - Lame, zone.Width, Lame));
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _depart = _arrivee = DansLaPage(e.GetPosition(this));
            e.Pointer.Capture(this);
            e.Handled = true;
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (_depart is not null)
        {
            _arrivee = DansLaPage(e.GetPosition(this));
            InvalidateVisual();
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (_depart is not { } depart || e.InitialPressMouseButton != MouseButton.Left)
        {
            return;
        }

        _arrivee = DansLaPage(e.GetPosition(this));
        var trace = Trace();
        var clic = EstUnClic(depart, _arrivee);
        _depart = null;
        e.Pointer.Capture(null);
        InvalidateVisual();

        if (clic)
        {
            _fenetre.Choisir(Numero, _arrivee / _fenetre.Echelle);
        }
        else if (trace is not null)
        {
            _fenetre.Ajouter([trace]);
        }
        else if (_fenetre.Outil == Outil.Texte && _texte.Value[0].Rectangles.All(r => r is null))
        {
            _fenetre.Informer(_erreurTexte is null
                ? $"La page {Numero} n'a pas de texte sélectionnable (image ou scan) : utilisez l'outil Rectangle."
                : $"Le texte de la page {Numero} n'a pas pu être lu ({_erreurTexte}) : utilisez l'outil Rectangle.");
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _depart = null;
        InvalidateVisual();
    }

    /// <summary>Ce que donnerait le geste en cours s'il s'arrêtait là.</summary>
    private Proposition? Trace()
    {
        if (_depart is not { } depart || EstUnClic(depart, _arrivee))
        {
            return null;
        }

        var (a, b) = (depart / _fenetre.Echelle, _arrivee / _fenetre.Echelle);
        if (_fenetre.Outil == Outil.Texte)
        {
            return SelectionTexte.Entre(_texte.Value, a, b);
        }

        var rectangle = new RectanglePdf(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));
        return rectangle.Largeur > 0 && rectangle.Hauteur > 0
            ? new Proposition([new Zone(Numero, rectangle)], "", Categorie.Autre, Origine.Manuelle)
            : null;
    }

    private static bool EstUnClic(Point a, Point b) =>
        Math.Abs(a.X - b.X) < GesteMinimal && Math.Abs(a.Y - b.Y) < GesteMinimal;

    private Point DansLaPage(Point p) =>
        new(Math.Clamp(p.X, 0, Bounds.Width), Math.Clamp(p.Y, 0, Bounds.Height));

    private Rect Affiche(RectanglePdf r) =>
        new(r.X * _fenetre.Echelle, r.Y * _fenetre.Echelle, r.Largeur * _fenetre.Echelle, r.Hauteur * _fenetre.Echelle);
}
