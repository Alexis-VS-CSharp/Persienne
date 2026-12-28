using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Caviar.Core.Modele;

/// <summary>Les censures proposées pour un document, en JSON, à relire avant de les appliquer.</summary>
public sealed record PlanCensure(string Document, IReadOnlyList<Proposition> Propositions)
{
    public static JsonSerializerOptions Format { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        WriteIndented = true,
        // Le plan est relu par une personne : les accents restent lisibles.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public void Ecrire(string chemin)
    {
        try
        {
            File.WriteAllText(chemin, JsonSerializer.Serialize(this, Format));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new CaviarException($"Impossible d'écrire le plan « {chemin} » : {e.Message}", e);
        }
    }
}
