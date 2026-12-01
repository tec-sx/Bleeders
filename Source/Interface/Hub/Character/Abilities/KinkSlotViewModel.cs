using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A place for a kink: the kink held there (its picture, name, stage, gain and price, and what deepens it and how far), or nothing.
/// The page keeps its places and fills them again as the facts change.
/// </summary>
public sealed partial class KinkSlotViewModel(AbilityLabels labels) : ObservableObject
{
    public AbilityLabels Labels { get; } = labels;

    /// <summary>Its stages, one mark each, lit up to the one reached.</summary>
    public IReadOnlyList<PipViewModel> Pips { get; } = PipViewModel.Row(KinkSample.Stages);

    [ObservableProperty]
    public partial bool IsEmpty { get; internal set; } = true;

    [ObservableProperty]
    public partial string Picture { get; internal set; } = string.Empty;

    /// <summary>Its name in capitals.</summary>
    [ObservableProperty]
    public partial string Name { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; internal set; } = string.Empty;

    /// <summary>STAGE II.</summary>
    [ObservableProperty]
    public partial string Stage { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Gain { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Price { get; internal set; } = string.Empty;

    /// <summary>What makes it deepen, or that it goes no deeper.</summary>
    [ObservableProperty]
    public partial string DeepensBy { get; internal set; } = string.Empty;

    /// <summary>Whether it is at its last stage, with nothing left to deepen.</summary>
    [ObservableProperty]
    public partial bool IsDeepest { get; internal set; }

    /// <summary>How far it is to the next stage, from 0 to 1.</summary>
    [ObservableProperty]
    public partial double Progress { get; internal set; }

    /// <summary>1 / 3.</summary>
    [ObservableProperty]
    public partial string ProgressText { get; internal set; } = string.Empty;
}
