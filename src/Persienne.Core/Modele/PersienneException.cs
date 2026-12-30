namespace Persienne.Core.Modele;

/// <summary>Erreur dont le message, en français, peut être montré tel quel à la personne.</summary>
public sealed class PersienneException(string message, Exception? cause = null) : Exception(message, cause);
