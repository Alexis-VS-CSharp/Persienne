namespace Persienne.Core.Modele;

public enum Categorie
{
    Autre,
    Email,
    Telephone,
    Iban,
    CarteBancaire,
    SecuriteSociale,
    Siren,
    Siret,
    Nom,
    Adresse,
}

public enum Origine
{
    Manuelle,
    Recherche,
    Reperage,
    Ia,
}

/// <summary>Une censure proposée : plusieurs zones quand le texte passe à la ligne.</summary>
public sealed record Proposition(IReadOnlyList<Zone> Zones, string Texte, Categorie Categorie, Origine Origine)
{
    /// <summary>Mis à faux à la relecture pour refuser la proposition ; absent d'un plan, il vaut vrai.</summary>
    public bool Accepte { get; init; } = true;
}
