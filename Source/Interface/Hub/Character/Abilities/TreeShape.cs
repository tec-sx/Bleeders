using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A perk tree laid out: where each perk's node stands, and its links as three path shapes, the links between taken perks, those
/// open (from a taken perk to one within reach) and the rest.
/// </summary>
public sealed record TreeShape(IReadOnlyDictionary<Tag, TreePlace> Places, string Taken, string Open, string Locked);
