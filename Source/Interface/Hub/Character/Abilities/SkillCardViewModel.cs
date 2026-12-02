using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A skill's card: its picture, name and level, the way to its next level, the dice its checks roll, what grows it, its perks taken
/// as marks, when its next tier opens, the points it has to spend, and Its perks, which shows its tree.
/// </summary>
public sealed partial class SkillCardViewModel(SkillSample skill, int perkCount, AbilityLabels labels, Action<SkillSample> showPerks)
    : ObservableObject
{
    public SkillSample Skill { get; } = skill;

    public AbilityLabels Labels { get; } = labels;

    /// <summary>Its perks, one mark each, lit for those taken.</summary>
    public IReadOnlyList<PipViewModel> Pips { get; } = PipViewModel.Row(perkCount);

    [ObservableProperty]
    public partial string Picture { get; internal set; } = string.Empty;

    /// <summary>Its name in capitals.</summary>
    [ObservableProperty]
    public partial string Name { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Level { get; internal set; } = string.Empty;

    /// <summary>The level its experience leads to: TO LEVEL 4.</summary>
    [ObservableProperty]
    public partial string ToLevel { get; internal set; } = string.Empty;

    /// <summary>Its experience of what the next level needs: 310 / 400.</summary>
    [ObservableProperty]
    public partial string Experience { get; internal set; } = string.Empty;

    /// <summary>How far it is to the next level, from 0 to 1.</summary>
    [ObservableProperty]
    public partial double Progress { get; internal set; }

    /// <summary>The dice its checks roll: 2d6 + 3.</summary>
    [ObservableProperty]
    public partial string Check { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string GrowsBy { get; internal set; } = string.Empty;

    /// <summary>When its next tier of perks opens, or that every tier is.</summary>
    [ObservableProperty]
    public partial string NextTier { get; internal set; } = string.Empty;

    /// <summary>The points it has to spend on perks; empty with none.</summary>
    [ObservableProperty]
    public partial string Points { get; internal set; } = string.Empty;

    [RelayCommand]
    private void ShowPerks() => showPerks(Skill);
}
