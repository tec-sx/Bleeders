using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Maps.Markers;

namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>
/// A marker on the map, kept and filled in place: where it is on the plan, in the plan's pixels, its kind and name, how far it is
/// and whether it is tracked or chosen. A click or Enter on it chooses it and tracks it.
/// </summary>
public sealed partial class MapMarkerViewModel(MapViewModel map) : ObservableObject
{
    /// <summary>The map it is on, whose marker scale it is drawn at.</summary>
    public MapViewModel Map => map;

    public MarkerHandle Handle { get; private set; } = MarkerHandle.None;

    [ObservableProperty]
    public partial MarkerKind Kind { get; private set; }

    [ObservableProperty]
    public partial double X { get; private set; }

    [ObservableProperty]
    public partial double Y { get; private set; }

    /// <summary>What it marks, in the chosen language: its own label, or its kind's name.</summary>
    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    /// <summary>Whether its name shows beside it on the plan, as a place's does.</summary>
    [ObservableProperty]
    public partial bool ShowsName { get; private set; }

    /// <summary>Metres from the player.</summary>
    public float Distance { get; private set; }

    [ObservableProperty]
    public partial bool IsTracked { get; private set; }

    /// <summary>Whether it is the marker the card tells of; the view sets it when the marker is clicked.</summary>
    [ObservableProperty]
    public partial bool IsChosen { get; set; }

    internal void Fill(MarkerHandle handle, MarkerKind kind, double x, double y, string name, float distance, bool tracked)
    {
        Handle = handle;
        Kind = kind;
        X = x;
        Y = y;
        Name = name;
        ShowsName = kind == MarkerKind.Place;
        Distance = distance;
        IsTracked = tracked;
    }

    [RelayCommand]
    private void Track() => map.Track(this);

    partial void OnIsChosenChanged(bool value)
    {
        if (value)
        {
            map.Choose(this);
        }
    }
}
