using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>A habit taking hold, close to becoming a kink: the kink's picture and name, the habit, and how far it has gone.</summary>
public sealed partial class KinkFormingViewModel(KinkSample kink) : ObservableObject
{
    public KinkSample Kink { get; } = kink;

    public string Picture => Kink.Picture;

    /// <summary>The kink's name in capitals.</summary>
    [ObservableProperty]
    public partial string Name { get; internal set; } = string.Empty;

    [ObservableProperty]
    public partial string Habit { get; internal set; } = string.Empty;

    /// <summary>How far it is to taking hold, from 0 to 1.</summary>
    [ObservableProperty]
    public partial double Progress { get; internal set; }

    /// <summary>2 / 5.</summary>
    [ObservableProperty]
    public partial string ProgressText { get; internal set; } = string.Empty;
}
