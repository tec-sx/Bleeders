using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A stand-in perk: the skill whose tree it is in, its tier (1 to 3), its picture and texts, the perks it hangs from and the points
/// it costs. Its id is the fact set once it is taken.
/// </summary>
public sealed record PerkSample(
    Tag Id,
    Tag Skill,
    int Tier,
    string Picture,
    LocalizedText Name,
    LocalizedText Description,
    IReadOnlyList<LocalizedText> Gives,
    IReadOnlyList<Tag> Needs,
    int Cost = 1);
