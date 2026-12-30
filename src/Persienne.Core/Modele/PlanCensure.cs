using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Persienne.Core.Modele;

/// <summary>Les censures proposées pour un document, en JSON, à relire avant de les appliquer.</summary>
public sealed record PlanCensure(string Document, IReadOnlyList<Proposition> Propositions)
{
    public static JsonSerializerOptions Format { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() },
        WriteIndented = true,
        // Un champ mal orthographié à la main (« acepte ») doit être signalé, pas ignoré.
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        // Le plan est relu par une personne : les accents restent lisibles.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static PlanCensure Lire(string chemin)
    {
        PlanCensure? plan;
        try
        {
            plan = JsonSerializer.Deserialize<PlanCensure>(File.ReadAllText(chemin), Format);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new PersienneException($"Impossible de lire le plan « {chemin} » : vérifiez que le fichier existe et que vous y avez accès.", e);
        }
        catch (JsonException e)
        {
            throw new PersienneException($"Le plan « {chemin} » est mal écrit, ligne {e.LineNumber + 1} ({e.Path}) : {e.Message}", e);
        }

        // Ce qu'une retouche à la main peut omettre, et que le format n'impose pas.
        if (plan?.Propositions is null
            || plan.Propositions.Any(p => p?.Zones is null || p.Zones.Count == 0 || p.Zones.Any(z => z is null)))
        {
            throw new PersienneException($"Le plan « {chemin} » est incomplet : il faut une liste « propositions », chacune avec au moins une zone dans « zones ».");
        }

        return plan;
    }

    public void Ecrire(string chemin)
    {
        try
        {
            File.WriteAllText(chemin, JsonSerializer.Serialize(this, Format));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new PersienneException($"Impossible d'écrire le plan « {chemin} » : {e.Message}", e);
        }
    }
}
