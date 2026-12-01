using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>A row of the map's legend: a kind of marker by its category, how many of them the storey shown has, and whether they show.</summary>
public sealed partial class MarkerKindViewModel(MapViewModel map, MarkerKind kind, Tag category, LocalizedText name) : ObservableObject
{
    private bool _filling;

    public MarkerKind Kind => kind;

    /// <summary>The tag on the definitions of the markers of this kind.</summary>
    public Tag Category => category;

    public LocalizedText Text => name;

    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial int Count { get; private set; }

    /// <summary>Whether the map shows the markers of this kind; the view sets it when the row is clicked.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; set; } = true;

    internal void Fill(string shownName, int count, bool shown)
    {
        _filling = true;
        Name = shownName;
        Count = count;
        IsShown = shown;
        _filling = false;
    }

    partial void OnIsShownChanged(bool value)
    {
        if (!_filling)
        {
            map.ShowKind(this, value);
        }
    }
}
