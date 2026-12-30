using System.Text.Json.Serialization;

namespace Persienne.Core.Modele;

/// <summary>
/// Rectangle en points PDF (1/72 pouce), origine en haut à gauche de la page telle qu'affichée
/// (CropBox et rotation appliquées), y vers le bas.
/// </summary>
public readonly record struct RectanglePdf(double X, double Y, double Largeur, double Hauteur)
{
    [JsonIgnore]
    public double Droite => X + Largeur;

    [JsonIgnore]
    public double Bas => Y + Hauteur;

    public RectanglePdf Union(RectanglePdf autre)
    {
        var x = Math.Min(X, autre.X);
        var y = Math.Min(Y, autre.Y);
        return new(x, y, Math.Max(Droite, autre.Droite) - x, Math.Max(Bas, autre.Bas) - y);
    }
}

/// <summary>Un rectangle sur une page ; les pages sont numérotées à partir de 1.</summary>
public sealed record Zone(int Page, RectanglePdf Rectangle);
