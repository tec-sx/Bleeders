using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// The abilities' Perks: a tree for each skill of the stand-in progression, its rows the tiers, and the card of the perk chosen
/// (what it gives and needs, what it costs of the points left) with Take, which asks first, as perks are kept for good. The perk in
/// focus is the one chosen; at first it is the first within reach.
/// </summary>
public sealed partial class PerksViewModel : HubContent
{
    private const string PathSeparator = "  /  ";

    private readonly Progression _progression;
    private readonly AttributeSystem _attributes;
    private bool _choosing;
    private SkillSample? _treeToChoose;

    public PerksViewModel(Game game, Progression progression)
        : base(game)
    {
        _progression = progression;
        _attributes = game.Services.GetService<AttributeSystem>()!;
        Abilities = new AbilityLabels(Localizer);
        List<PerkTreeViewModel> trees = [];
        foreach (SkillSample skill in progression.Skills)
        {
            PerkSample[] perks = [.. progression.GetPerks(skill)];
            TreeShape shape = TreeLayout.Lay(perks, _ => PerkState.Locked);
            PerkNodeViewModel[] nodes = [.. perks.OrderBy(perk => perk.Tier).Select(perk => new PerkNodeViewModel(perk, shape.Places[perk.Id], Choose, Take))];
            trees.Add(new PerkTreeViewModel(skill, nodes));
        }

        Trees = trees;
        game.Facts.FactsChanged += RefreshShown;
        game.Events.Handle((in AttributeChangedEvent e) => RefreshFor(e.Owner));
    }

    public AbilityLabels Abilities { get; }

    public IReadOnlyList<PerkTreeViewModel> Trees { get; }

    /// <summary>The tiers' rows beside the trees.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<TierLabelViewModel> Tiers { get; private set; } = [];

    /// <summary>The perk chosen, whose card shows.</summary>
    [ObservableProperty]
    public partial PerkNodeViewModel? Chosen { get; private set; }

    /// <summary>The perk in focus in the view, handed over by its focused item; it becomes the one chosen.</summary>
    public object? Focused
    {
        get => Chosen;
        set
        {
            if (value is PerkNodeViewModel node)
            {
                Choose(node);
            }
        }
    }

    [ObservableProperty]
    public partial string CardPicture { get; private set; } = string.Empty;

    /// <summary>The chosen perk's name in capitals.</summary>
    [ObservableProperty]
    public partial string CardName { get; private set; } = string.Empty;

    /// <summary>Its skill and tier: PERCEPTION  /  TIER II.</summary>
    [ObservableProperty]
    public partial string CardPath { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string CardDescription { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<string> CardGives { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<PerkNeedViewModel> CardNeeds { get; private set; } = [];

    /// <summary>What it costs: 1 POINT.</summary>
    [ObservableProperty]
    public partial string CardCost { get; private set; } = string.Empty;

    /// <summary>The points its skill has left: of 2.</summary>
    [ObservableProperty]
    public partial string CardPoints { get; private set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TakeChosenCommand))]
    public partial bool CanTake { get; private set; }

    /// <summary>The card's button: TAKE, or TAKEN once it is.</summary>
    [ObservableProperty]
    public partial string TakeLabel { get; private set; } = string.Empty;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Of(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(AbilityTexts.Take, MenuInput.Accept);
    }

    /// <summary>Chooses a perk, showing its card.</summary>
    public void Choose(PerkNodeViewModel node)
    {
        if (_choosing)
        {
            return;
        }

        _choosing = true;
        foreach (PerkTreeViewModel tree in Trees)
        {
            foreach (PerkNodeViewModel each in tree.Nodes)
            {
                each.IsChosen = each == node;
            }
        }

        Chosen = node;
        _choosing = false;
        FillCard();
    }

    /// <summary>
    /// Chooses a skill's first perk within reach, else its first perk, as Its perks on the skill's card does: at once while it shows,
    /// else as it shows.
    /// </summary>
    public void ChooseTree(SkillSample skill)
    {
        _treeToChoose = skill;
        RefreshShown();
    }

    protected override void Refresh()
    {
        List<TierLabelViewModel> tiers = [];
        for (int tier = 1; tier <= Progression.TierLevels.Count; tier++)
        {
            string numeral = RomanNumerals.Of(tier);
            string name = MenuTimes.Format(Localizer, AbilityTexts.Tier, numeral);
            string level = MenuTimes.Format(Localizer, AbilityTexts.LevelOf, Progression.TierLevels[tier - 1]);
            tiers.Add(new TierLabelViewModel(name, level, (tier - 1) * TreeLayout.RowSpacing));
        }

        Tiers = tiers;
        foreach (PerkTreeViewModel tree in Trees)
        {
            FillTree(tree);
        }

        SkillSample? skill = _treeToChoose;
        _treeToChoose = null;
        if (skill is not null)
        {
            ChooseIn(skill);
        }
        else if (Chosen is null)
        {
            ChooseFirst();
        }

        FillCard();
    }

    /// <summary>Chooses a skill's first perk within reach, else its first perk.</summary>
    private void ChooseIn(SkillSample skill)
    {
        PerkTreeViewModel? tree = Trees.FirstOrDefault(each => each.Skill == skill);
        if (tree is null || tree.Nodes.Count == 0)
        {
            return;
        }

        PerkNodeViewModel node = tree.Nodes.FirstOrDefault(each => each.State == PerkState.Available) ?? tree.Nodes[0];
        Choose(node);
    }

    /// <summary>Chooses the first perk within reach, else the first perk.</summary>
    private void ChooseFirst()
    {
        IEnumerable<PerkNodeViewModel> nodes = Trees.SelectMany(tree => tree.Nodes);
        PerkNodeViewModel? first = nodes.FirstOrDefault(node => node.State == PerkState.Available) ?? nodes.FirstOrDefault();
        if (first is not null)
        {
            Choose(first);
        }
    }

    private void FillTree(PerkTreeViewModel tree)
    {
        SkillSample skill = tree.Skill;
        int level = _progression.GetLevel(Owner, skill);
        int experience = _progression.GetExperience(skill);
        int needed = Progression.GetExperienceNeeded(level);
        string name = DisplayNames.Leaf(skill.Attribute);
        AttributeDefinition? definition = _attributes.FindDefinition(skill.Attribute);
        if (definition is not null)
        {
            name = DisplayNames.Of(definition, Localizer);
            tree.Picture = definition.Display.Icon;
        }

        tree.Name = name.ToUpperInvariant();
        tree.Level = MenuTimes.Format(Localizer, AbilityTexts.LevelOf, level);
        tree.Progress = Math.Clamp((double)experience / needed, 0, 1);
        tree.Points = DescribePoints(_progression.GetPointsLeft(Owner, skill));
        foreach (PerkNodeViewModel node in tree.Nodes)
        {
            node.State = _progression.GetState(Owner, node.Perk);
        }

        PerkSample[] perks = [.. tree.Nodes.Select(node => node.Perk)];
        TreeShape shape = TreeLayout.Lay(perks, perk => _progression.GetState(Owner, perk));
        tree.TakenLinks = shape.Taken;
        tree.OpenLinks = shape.Open;
        tree.LockedLinks = shape.Locked;
    }

    private void FillCard()
    {
        PerkSample? perk = Chosen?.Perk;
        SkillSample? skill = perk is null ? null : _progression.FindSkill(perk.Skill);
        if (perk is null || skill is null)
        {
            CardPicture = string.Empty;
            CardName = string.Empty;
            CardPath = string.Empty;
            CardDescription = string.Empty;
            CardGives = [];
            CardNeeds = [];
            CardCost = string.Empty;
            CardPoints = string.Empty;
            CanTake = false;
            TakeLabel = string.Empty;
            return;
        }

        PerkTreeViewModel tree = Trees.First(each => each.Skill == skill);
        string skillName = DisplayNames.Leaf(skill.Attribute);
        AttributeDefinition? definition = _attributes.FindDefinition(skill.Attribute);
        if (definition is not null)
        {
            skillName = DisplayNames.Of(definition, Localizer);
        }

        string tier = MenuTimes.Format(Localizer, AbilityTexts.Tier, RomanNumerals.Of(perk.Tier));
        string perkName = Localizer.Get(perk.Name);
        CardPicture = perk.Picture;
        CardName = perkName.ToUpperInvariant();
        CardPath = tree.Name + PathSeparator + tier;
        CardDescription = Localizer.Get(perk.Description);
        CardGives = [.. perk.Gives.Select(line => Localizer.Get(line))];
        CardNeeds = DescribeNeeds(perk, skill, skillName);
        CardCost = DescribePoints(perk.Cost);
        int left = _progression.GetPointsLeft(Owner, skill);
        CardPoints = MenuTimes.Format(Localizer, AbilityTexts.OfPoints, left);
        CanTake = _progression.CanTake(Owner, perk);
        LocalizedText take = AbilityTexts.Take;
        if (_progression.IsTaken(perk))
        {
            take = AbilityTexts.Taken;
        }

        TakeLabel = Localizer.Get(take);
    }

    private List<PerkNeedViewModel> DescribeNeeds(PerkSample perk, SkillSample skill, string skillName)
    {
        int needed = Progression.TierLevels[perk.Tier - 1];
        int level = _progression.GetLevel(Owner, skill);
        string levelText = MenuTimes.Format(Localizer, AbilityTexts.NeedsLevel, skillName, needed);
        List<PerkNeedViewModel> needs = [new PerkNeedViewModel(levelText, level >= needed)];
        foreach (Tag id in perk.Needs)
        {
            PerkSample? parent = _progression.FindPerk(id);
            if (parent is not null)
            {
                string name = Localizer.Get(parent.Name);
                needs.Add(new PerkNeedViewModel(name, _progression.IsTaken(parent)));
            }
        }

        return needs;
    }

    private string DescribePoints(int points)
    {
        switch (points)
        {
            case <= 0:
                return string.Empty;
            case 1:
                return Localizer.Get(AbilityTexts.Point);
            default:
                return MenuTimes.Format(Localizer, AbilityTexts.Points, points);
        }
    }

    /// <summary>Takes the chosen perk, as the card's button does.</summary>
    [RelayCommand(CanExecute = nameof(CanTake))]
    private void TakeChosen()
    {
        if (Chosen is not null)
        {
            Take(Chosen);
        }
    }

    /// <summary>Chooses the perk and, when it can be taken, asks before taking it.</summary>
    private void Take(PerkNodeViewModel node)
    {
        Choose(node);
        PerkSample perk = node.Perk;
        if (!_progression.CanTake(Owner, perk))
        {
            return;
        }

        string name = Localizer.Get(perk.Name).ToUpperInvariant();
        string question = MenuTimes.Format(Localizer, AbilityTexts.TakeQuestion, name);
        string line = Localizer.Get(AbilityTexts.TakeLine);
        string yes = Localizer.Get(AbilityTexts.Take);
        string no = Localizer.Get(AbilityTexts.NotNow);
        Ask?.Invoke(new QuestionViewModel(question, line, yes, no, () => _progression.Take(Owner, perk)));
    }
}
