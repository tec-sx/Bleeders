using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// A perk's node in its tree: its picture, where it stands in the tree, where it stands with the fox (taken, within reach or not)
/// and whether it is the one chosen, whose card shows. Choosing it, as its radio button does, chooses it on the page; Take takes it.
/// </summary>
public sealed partial class PerkNodeViewModel(PerkSample perk, TreePlace place, Action<PerkNodeViewModel> choose, Action<PerkNodeViewModel> take)
    : ObservableObject
{
    public PerkSample Perk { get; } = perk;

    public string Picture => Perk.Picture;

    public float Left { get; } = place.Left;

    public float Top { get; } = place.Top;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Look))]
    public partial PerkState State { get; internal set; }

    /// <summary>Its state's name, which the Node style draws by: Taken, Available or Locked.</summary>
    public string Look => State.ToString();

    /// <summary>Whether it is the perk chosen; checking it, as its radio button does, chooses it.</summary>
    [ObservableProperty]
    public partial bool IsChosen { get; set; }

    partial void OnIsChosenChanged(bool value)
    {
        if (value)
        {
            choose(this);
        }
    }

    [RelayCommand]
    private void Take() => take(this);
}
