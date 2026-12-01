using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A skill's perk tree: the skill's picture, name, level and way to its next level, the points it has to spend, its perks' nodes
/// where the tree layout places them, and the links between them as three shapes (taken, open, locked).
/// </summary>
public sealed partial class PerkTreeViewModel(SkillSample skill, IReadOnlyList<PerkNodeViewModel> nodes) : ObservableObject
{
    public SkillSample Skill { get; } = skill;

    /// <summary>Its perks, tier by tier, each tier from the left.</summary>
    public IReadOnlyList<PerkNodeViewModel> Nodes { get; } = nodes;

    public float Width => TreeLayout.Width;

    public float Height => TreeLayout.Height;

    [ObservableProperty]
    public partial string Picture { get; internal set; } = string.Empty;

    /// <summary>The skill's name in capitals.</summary>
    [ObservableProperty]
    public partial string Name { get; internal set; } = string.Empty;

    /// <summary>LEVEL 4.</summary>
    [ObservableProperty]
    public partial string Level { get; internal set; } = string.Empty;

    /// <summary>How far the skill is to its next level, from 0 to 1.</summary>
    [ObservableProperty]
    public partial double Progress { get; internal set; }

    /// <summary>The points it has to spend: 2 POINTS; empty with none.</summary>
    [ObservableProperty]
    public partial string Points { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string TakenLinks { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string OpenLinks { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string LockedLinks { get; internal set; } = string.Empty;
}
