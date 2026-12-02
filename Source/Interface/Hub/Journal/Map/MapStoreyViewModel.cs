using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>A storey of the map (one of its layers) in the column at the map's top left: its number from the lowest, its name, and whether it is shown.</summary>
public sealed partial class MapStoreyViewModel(MapViewModel map) : ObservableObject
{
    /// <summary>The layer of the map it stands for.</summary>
    public int Index { get; private set; }

    [ObservableProperty]
    public partial string Number { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    /// <summary>The layer's name as written, which picks the plan drawn under the markers.</summary>
    [ObservableProperty]
    public partial string Plan { get; private set; } = string.Empty;

    /// <summary>Whether the player stands on it.</summary>
    [ObservableProperty]
    public partial bool IsHere { get; private set; }

    /// <summary>Whether it is the storey shown; the view sets it when the storey is clicked.</summary>
    [ObservableProperty]
    public partial bool IsChosen { get; set; }

    internal void Fill(int index, string number, string name, string plan, bool here)
    {
        Index = index;
        Number = number;
        Name = name;
        Plan = plan;
        IsHere = here;
    }

    partial void OnIsChosenChanged(bool value)
    {
        if (value)
        {
            map.ShowStorey(this);
        }
    }
}
