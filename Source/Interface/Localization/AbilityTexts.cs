using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The character's abilities: the skills' cards, the perk trees and their card, and the kinks. Texts with {0} are formats, filled in order.</summary>
public static class AbilityTexts
{
    public static LocalizedText Level { get; } = new("Hub.Abilities.Level", "LEVEL", "Over a skill's level on its card, a large number; in capitals.");

    public static LocalizedText LevelOf { get; } = new("Hub.Abilities.LevelOf", "LEVEL {0}", "A skill's level under its name over its perk tree: {0} is the level; in capitals.");

    public static LocalizedText ToLevel { get; } = new("Hub.Abilities.ToLevel", "TO LEVEL {0}", "Under a skill's bar of experience: the level the bar leads to, {0}; in capitals.");

    public static LocalizedText Checks { get; } = new("Hub.Abilities.Checks", "CHECKS", "On a skill's card, before the dice its checks roll; in capitals.");

    public static LocalizedText Roll { get; } = new("Hub.Abilities.Roll", "2d6 + {0}", "The dice a skill's check rolls: two six-sided dice, plus the skill's value {0}.");

    public static LocalizedText GrowsBy { get; } = new("Hub.Abilities.GrowsBy", "GROWS BY", "On a skill's card, before what makes the skill grow; in capitals.");

    public static LocalizedText Perks { get; } = new("Hub.Abilities.Perks", "PERKS", "On a skill's card, before the marks of its perks taken; in capitals.");

    public static LocalizedText TierOpens { get; } = new("Hub.Abilities.TierOpens", "Tier {0} opens at level {1}", "On a skill's card: the next tier of its perks, {0} in Roman numerals, opens at the skill's level {1}.");

    public static LocalizedText EveryTierOpen { get; } = new("Hub.Abilities.EveryTierOpen", "Every tier is open", "On a skill's card, once all three tiers of its perks are open.");

    public static LocalizedText PointToSpend { get; } = new("Hub.Abilities.PointToSpend", "1 POINT TO SPEND", "On a skill's card: one point is left to buy its perks with; in capitals.");

    public static LocalizedText PointsToSpend { get; } = new("Hub.Abilities.PointsToSpend", "{0} POINTS TO SPEND", "On a skill's card: {0} points, more than one, are left to buy its perks with; in capitals.");

    public static LocalizedText ItsPerks { get; } = new("Hub.Abilities.ItsPerks", "ITS PERKS", "A button and a key hint on a skill's card: show the skill's perk tree; in capitals.");

    public static LocalizedText Point { get; } = new("Hub.Abilities.Point", "1 POINT", "One point, over a perk tree or as a perk's cost; in capitals.");

    public static LocalizedText Points { get; } = new("Hub.Abilities.Points", "{0} POINTS", "{0} points, more than one, over a perk tree or as a perk's cost; in capitals.");

    public static LocalizedText Tier { get; } = new("Hub.Abilities.Tier", "TIER {0}", "A row of perks, {0} in Roman numerals: TIER II; in capitals.");

    public static LocalizedText Perk { get; } = new("Hub.Abilities.Perk", "PERK", "Over the card of the perk chosen; in capitals.");

    public static LocalizedText Gives { get; } = new("Hub.Abilities.Gives", "GIVES", "On a perk's card, before what it gives; in capitals.");

    public static LocalizedText Needs { get; } = new("Hub.Abilities.Needs", "NEEDS", "On a perk's card, before what it needs to be taken; in capitals.");

    public static LocalizedText NeedsLevel { get; } = new("Hub.Abilities.NeedsLevel", "{0} {1}", "What a perk needs: its skill {0} at the level {1}, such as Perception 4.");

    public static LocalizedText Cost { get; } = new("Hub.Abilities.Cost", "COST", "On a perk's card, before the points it costs; in capitals.");

    public static LocalizedText OfPoints { get; } = new("Hub.Abilities.OfPoints", "of {0}", "After a perk's cost: the points its skill has left, {0}.");

    public static LocalizedText Take { get; } = new("Hub.Abilities.Take", "TAKE", "A button and a key hint: buy the perk chosen with its skill's points; in capitals.");

    public static LocalizedText Taken { get; } = new("Hub.Abilities.Taken", "TAKEN", "In the perk trees' legend: perks bought; in capitals.");

    public static LocalizedText CanBeTaken { get; } = new("Hub.Abilities.CanBeTaken", "CAN BE TAKEN", "In the perk trees' legend: perks within reach; in capitals.");

    public static LocalizedText Locked { get; } = new("Hub.Abilities.Locked", "LOCKED", "In the perk trees' legend: perks not yet within reach; in capitals.");

    public static LocalizedText TakeQuestion { get; } = new("Hub.Abilities.TakeQuestion", "TAKE {0}?", "Asked before buying a perk: {0} is its name in capitals.");

    public static LocalizedText TakeLine { get; } = new("Hub.Abilities.TakeLine", "A perk is kept for good, and its points with it.", "Under the question before buying a perk.");

    public static LocalizedText NotNow { get; } = new("Hub.Abilities.NotNow", "NOT NOW", "The answer that leaves a perk untaken; in capitals.");

    public static LocalizedText Yours { get; } = new("Hub.Abilities.Yours", "YOURS", "Over the kinks the fox has; in capitals.");

    public static LocalizedText HeldOf { get; } = new("Hub.Abilities.HeldOf", "{0} OF {1}", "How many kinks the fox has, {0}, of the places for them, {1}; in capitals.");

    public static LocalizedText Stage { get; } = new("Hub.Abilities.Stage", "STAGE {0}", "How deep a kink goes, {0} in Roman numerals; in capitals.");

    public static LocalizedText DeepensBy { get; } = new("Hub.Abilities.DeepensBy", "DEEPENS BY", "On a kink's card, before what makes it go deeper; in capitals.");

    public static LocalizedText Deepest { get; } = new("Hub.Abilities.Deepest", "AS DEEP AS IT GOES", "On a kink's card at its last stage; in capitals.");

    public static LocalizedText NoKink { get; } = new("Hub.Abilities.NoKink", "NO KINK", "An empty place for a kink; in capitals.");

    public static LocalizedText NoKinkLine { get; } = new("Hub.Abilities.NoKinkLine", "What you keep doing ends up here.", "Under an empty place for a kink.");

    public static LocalizedText TakingHold { get; } = new("Hub.Abilities.TakingHold", "TAKING HOLD", "Over the habits close to becoming kinks; in capitals.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        Level, LevelOf, ToLevel, Checks, Roll, GrowsBy, Perks, TierOpens, EveryTierOpen, PointToSpend, PointsToSpend, ItsPerks, Point, Points,
        Tier, Perk, Gives, Needs, NeedsLevel, Cost, OfPoints, Take, Taken, CanBeTaken, Locked, TakeQuestion, TakeLine, NotNow, Yours, HeldOf,
        Stage, DeepensBy, Deepest, NoKink, NoKinkLine, TakingHold,
    ];
}
