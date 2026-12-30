using Persienne.Core.Texte;

namespace Persienne.Core.Modele;

/// <summary>Cherche dans le texte d'une page ; <see cref="TextePage.ZonesDe"/> donne les zones d'un passage.</summary>
public interface IDetecteur
{
    IEnumerable<Proposition> Detecter(TextePage page);
}
