using Arch.Core;

using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Gameplay.Facts;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// The stand-in rules of the fox's growth, until the game has its own: a skill's level is its attribute's base, each level gives a
/// point for the skill's perks, its tiers open at levels 1, 4 and 7, and a perk can be taken with its tier open, every perk it hangs
/// from taken and the points it costs left. Taken perks and the experience toward a next level are facts, so saves keep them and
/// content can read and give them: <c>Perk.KeenEye</c> is 1 once taken, <c>Experience.Perception</c> counts toward Perception's next
/// level, of which every level needs a hundred more than the last.
/// </summary>
public sealed class Progression(IFactDatabase facts, AttributeSystem attributes, IReadOnlyList<SkillSample> skills, IReadOnlyList<PerkSample> perks)
{
    /// <summary>The experience the first level needs, and how much more each level after it needs.</summary>
    public const int ExperiencePerLevel = 100;

    /// <summary>The levels at which tiers I, II and III open.</summary>
    public static IReadOnlyList<int> TierLevels { get; } = [1, 4, 7];

    public IReadOnlyList<SkillSample> Skills { get; } = skills;

    public IReadOnlyList<PerkSample> Perks { get; } = perks;

    /// <summary>The experience a skill at a level needs for the next.</summary>
    public static int GetExperienceNeeded(int level) => (level + 1) * ExperiencePerLevel;

    /// <summary>The first tier not open at a level, from 1; 0 when every tier is.</summary>
    public static int GetNextTier(int level)
    {
        for (int tier = 1; tier <= TierLevels.Count; tier++)
        {
            if (level < TierLevels[tier - 1])
            {
                return tier;
            }
        }

        return 0;
    }

    public SkillSample? FindSkill(Tag attribute) => Skills.FirstOrDefault(skill => skill.Attribute == attribute);

    public PerkSample? FindPerk(Tag id) => Perks.FirstOrDefault(perk => perk.Id == id);

    /// <summary>A skill's perks, tier by tier.</summary>
    public IEnumerable<PerkSample> GetPerks(SkillSample skill) => Perks.Where(perk => perk.Skill == skill.Attribute).OrderBy(perk => perk.Tier);

    public int GetLevel(Entity owner, SkillSample skill)
    {
        float level = attributes.GetBaseValue(owner, skill.Attribute);
        return (int)MathF.Floor(level);
    }

    public int GetExperience(SkillSample skill) => facts.GetFact(skill.Experience);

    public bool IsTaken(PerkSample perk) => facts.GetFact(perk.Id) > 0;

    /// <summary>How many of a skill's perks are taken.</summary>
    public int CountTaken(SkillSample skill) => GetPerks(skill).Count(IsTaken);

    /// <summary>The points a skill's level gives that its taken perks have not spent.</summary>
    public int GetPointsLeft(Entity owner, SkillSample skill)
    {
        int spent = GetPerks(skill).Where(IsTaken).Sum(perk => perk.Cost);
        int level = GetLevel(owner, skill);
        return Math.Max(0, level - spent);
    }

    public PerkState GetState(Entity owner, PerkSample perk)
    {
        if (IsTaken(perk))
        {
            return PerkState.Taken;
        }

        SkillSample? skill = FindSkill(perk.Skill);
        if (skill is null || GetLevel(owner, skill) < TierLevels[perk.Tier - 1])
        {
            return PerkState.Locked;
        }

        foreach (Tag need in perk.Needs)
        {
            PerkSample? needed = FindPerk(need);
            if (needed is null || !IsTaken(needed))
            {
                return PerkState.Locked;
            }
        }

        return PerkState.Available;
    }

    /// <summary>Whether the perk is within reach and its skill has the points it costs left.</summary>
    public bool CanTake(Entity owner, PerkSample perk)
    {
        SkillSample? skill = FindSkill(perk.Skill);
        return skill is not null && GetState(owner, perk) == PerkState.Available && GetPointsLeft(owner, skill) >= perk.Cost;
    }

    /// <summary>Takes the perk if it can be, setting its fact; false when it can't.</summary>
    public bool Take(Entity owner, PerkSample perk)
    {
        if (!CanTake(owner, perk))
        {
            return false;
        }

        facts.SetFact(perk.Id, 1);
        return true;
    }
}
