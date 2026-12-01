using System.Globalization;

using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// The abilities' Skills: a card for each skill of the stand-in progression, its level its attribute's, kept up while it shows as
/// the attributes and the facts change. Its perks shows the skill's tree on the Perks part.
/// </summary>
public sealed class SkillsViewModel : HubContent
{
    private readonly Progression _progression;
    private readonly AttributeSystem _attributes;

    public SkillsViewModel(Game game, Progression progression)
        : base(game)
    {
        _progression = progression;
        _attributes = game.Services.GetService<AttributeSystem>()!;
        Abilities = new AbilityLabels(Localizer);
        List<SkillCardViewModel> cards = [];
        foreach (SkillSample skill in progression.Skills)
        {
            int perks = progression.GetPerks(skill).Count();
            cards.Add(new SkillCardViewModel(skill, perks, Abilities, ShowPerksOf));
        }

        Cards = cards;
        game.Facts.FactsChanged += RefreshShown;
        game.Events.Handle((in AttributeChangedEvent e) => RefreshFor(e.Owner));
    }

    public AbilityLabels Abilities { get; }

    public IReadOnlyList<SkillCardViewModel> Cards { get; }

    /// <summary>Shows a skill's perk tree; set by the hub, which has the Perks part.</summary>
    public Action<SkillSample>? ShowPerks { get; set; }

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Horizontal(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(AbilityTexts.ItsPerks, MenuInput.Accept);
    }

    protected override void Refresh()
    {
        foreach (SkillCardViewModel card in Cards)
        {
            Fill(card);
        }
    }

    private void Fill(SkillCardViewModel card)
    {
        SkillSample skill = card.Skill;
        AttributeDefinition? definition = _attributes.FindDefinition(skill.Attribute);
        string name = DisplayNames.Leaf(skill.Attribute);
        if (definition is not null)
        {
            name = DisplayNames.Of(definition, Localizer);
            card.Picture = definition.Display.Icon;
            card.Description = Localizer.Get(definition.Display.ShortDescription);
        }

        int level = _progression.GetLevel(Owner, skill);
        int experience = _progression.GetExperience(skill);
        int needed = Progression.GetExperienceNeeded(level);
        float current = _attributes.GetValue(Owner, skill.Attribute);
        card.Name = name.ToUpperInvariant();
        card.Level = level.ToString(CultureInfo.InvariantCulture);
        card.ToLevel = MenuTimes.Format(Localizer, AbilityTexts.ToLevel, level + 1);
        card.Experience = string.Create(CultureInfo.InvariantCulture, $"{experience} / {needed}");
        card.Progress = Math.Clamp((double)experience / needed, 0, 1);
        card.Check = MenuTimes.Format(Localizer, AbilityTexts.Roll, (int)MathF.Floor(current));
        card.GrowsBy = Localizer.Get(skill.GrowsBy);
        card.NextTier = DescribeNextTier(level);
        card.Points = DescribePoints(_progression.GetPointsLeft(Owner, skill));
        int taken = _progression.CountTaken(skill);
        PipViewModel.Light(card.Pips, taken);
    }

    private string DescribeNextTier(int level)
    {
        int tier = Progression.GetNextTier(level);
        if (tier == 0)
        {
            return Localizer.Get(AbilityTexts.EveryTierOpen);
        }

        string numeral = RomanNumerals.Of(tier);
        return MenuTimes.Format(Localizer, AbilityTexts.TierOpens, numeral, Progression.TierLevels[tier - 1]);
    }

    private string DescribePoints(int points)
    {
        switch (points)
        {
            case <= 0:
                return string.Empty;
            case 1:
                return Localizer.Get(AbilityTexts.PointToSpend);
            default:
                return MenuTimes.Format(Localizer, AbilityTexts.PointsToSpend, points);
        }
    }

    private void ShowPerksOf(SkillSample skill) => ShowPerks?.Invoke(skill);
}
