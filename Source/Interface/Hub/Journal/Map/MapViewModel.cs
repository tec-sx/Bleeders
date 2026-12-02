using System.Collections.ObjectModel;
using System.Globalization;
using System.Numerics;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Maps.Definitions;
using FlickerVoid.Engine.Maps.Markers;
using FlickerVoid.Engine.Maps.Navigation;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

using World = Arch.Core.World;

namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>
/// The journal's MAP: the plan of the map the player stands on (the first map where they stand on none), <see cref="PixelsPerMetre"/>
/// to the metre, moved by dragging and zoomed with the wheel; its storeys, the map's layers, opening on the one the player stands on;
/// the player and the markers of the storey shown, from the map system's world map view; the legend of three kinds of marker, each
/// shown or hidden on every map; and the card of the marker chosen, which can be tracked or have the waypoint set at it.
/// </summary>
public sealed partial class MapViewModel : HubContent
{
    /// <summary>How many of the plan's pixels a metre of the world takes, before zooming.</summary>
    public const float PixelsPerMetre = 22;

    public const float MinZoom = 0.5f;

    public const float MaxZoom = 3;

    /// <summary>The category tags of the three kinds of marker the legend lists.</summary>
    public static readonly Tag Objectives = new("Marker.Category.Quest");

    public static readonly Tag People = new("Marker.Category.People");

    public static readonly Tag Places = new("Marker.Category.Places");

    private const float ZoomStep = 1.25f;

    /// <summary>The longest the scale bar grows before it stands for the next round length, in pixels on screen.</summary>
    private const float LongestScaleBar = 140;

    private static readonly int[] ScaleSteps = [1, 2, 5, 10, 20, 50, 100, 200, 500];

    private readonly MapSystem? _maps;
    private readonly World _world;
    private readonly QuestTrackerViewModel? _tracker;
    private MapDefinition? _map;
    private MarkerHandle _chosen = MarkerHandle.None;
    private bool _opening;
    private bool _filling;

    public MapViewModel(Game game, QuestTrackerViewModel? tracker = null)
        : base(game)
    {
        _maps = game.Services.GetService<MapSystem>();
        _world = game.World;
        _tracker = tracker;
        Texts = new MapLabels(Localizer);
        Kinds =
        [
            new MarkerKindViewModel(this, MarkerKind.Objective, Objectives, MapTexts.Objectives),
            new MarkerKindViewModel(this, MarkerKind.Person, People, MapTexts.People),
            new MarkerKindViewModel(this, MarkerKind.Place, Places, MapTexts.Places),
        ];
        game.Events.Handle((in MarkerAddedEvent _) => RefreshShown());
        game.Events.Handle((in MarkerRemovedEvent _) => RefreshShown());
        game.Events.Handle((in MarkerVisibilityChangedEvent _) => RefreshShown());
        game.Events.Handle((in TrackedMarkerChangedEvent _) => RefreshShown());
        game.Events.Handle((in WaypointChangedEvent _) => RefreshShown());
        game.Events.Handle((in ActiveMapChangedEvent _) => RefreshShown());
        game.Events.Handle((in QuestChangedEvent _) => RefreshShown());
        OnZoomChanged(Zoom);
    }

    public MapLabels Texts { get; }

    /// <summary>The map's storeys, top first, kept and filled in place.</summary>
    public ObservableCollection<MapStoreyViewModel> Storeys { get; } = [];

    /// <summary>The legend: objectives, people and places.</summary>
    public IReadOnlyList<MarkerKindViewModel> Kinds { get; }

    /// <summary>The markers of the storey shown, kept and filled in place.</summary>
    public ObservableCollection<MapMarkerViewModel> Markers { get; } = [];

    [ObservableProperty]
    public partial bool HasMap { get; private set; }

    /// <summary>That there is no map of the place; empty when there is one.</summary>
    [ObservableProperty]
    public partial string Note { get; private set; } = string.Empty;

    /// <summary>The storey shown.</summary>
    [ObservableProperty]
    public partial MapStoreyViewModel? Storey { get; private set; }

    /// <summary>The plan's size in its pixels, before zooming.</summary>
    [ObservableProperty]
    public partial double Width { get; private set; }

    [ObservableProperty]
    public partial double Height { get; private set; }

    /// <summary>The point of the plan at the middle of the page, which dragging moves; bound both ways.</summary>
    [ObservableProperty]
    public partial Noesis.Point Center { get; set; }

    /// <summary>How much the plan is scaled, which the wheel changes; bound both ways.</summary>
    [ObservableProperty]
    public partial float Zoom { get; set; } = 1;

    /// <summary>The markers' and the player's scale on the plan, so they keep their size on screen at any zoom.</summary>
    [ObservableProperty]
    public partial double MarkerScale { get; private set; } = 1;

    [ObservableProperty]
    public partial bool IsPlayerShown { get; private set; }

    [ObservableProperty]
    public partial double PlayerX { get; private set; }

    [ObservableProperty]
    public partial double PlayerY { get; private set; }

    /// <summary>The way the player faces, in degrees clockwise from north, up the plan.</summary>
    [ObservableProperty]
    public partial double PlayerAngle { get; private set; }

    /// <summary>The scale bar's length on screen, standing for <see cref="ScaleText"/>.</summary>
    [ObservableProperty]
    public partial double ScaleWidth { get; private set; }

    [ObservableProperty]
    public partial string ScaleText { get; private set; } = string.Empty;

    /// <summary>The marker the card tells of: the one last clicked or taken with Enter.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TrackChosenCommand), nameof(WaypointCommand))]
    public partial MapMarkerViewModel? Chosen { get; private set; }

    /// <summary>What the chosen marker stands for: OBJECTIVE, PERSON, PLACE, WAYPOINT.</summary>
    [ObservableProperty]
    public partial string CardKind { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string CardTitle { get; private set; } = string.Empty;

    /// <summary>The map and the storey it is on.</summary>
    [ObservableProperty]
    public partial string CardLine { get; private set; } = string.Empty;

    /// <summary>An objective's quest, the one followed; empty for other markers.</summary>
    [ObservableProperty]
    public partial string CardQuest { get; private set; } = string.Empty;

    /// <summary>What that quest asks for next.</summary>
    [ObservableProperty]
    public partial string CardNext { get; private set; } = string.Empty;

    /// <summary>How far it is from the player.</summary>
    [ObservableProperty]
    public partial string CardAway { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsChosenTracked { get; private set; }

    /// <summary>TRACK, or UNTRACK for the marker followed.</summary>
    [ObservableProperty]
    public partial string TrackLabel { get; private set; } = string.Empty;

    /// <summary>SET WAYPOINT, or REMOVE WAYPOINT on the waypoint's card.</summary>
    [ObservableProperty]
    public partial string WaypointLabel { get; private set; } = string.Empty;

    private bool HasChosen => Chosen is not null;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Gesture(MapTexts.Move, MapTexts.Drag);
        yield return keys.Gesture(MapTexts.Zoom, MapTexts.Wheel);
        yield return keys.Of(MapTexts.Track, MenuInput.Accept);
    }

    /// <summary>Shows a storey, keeping the plan where it is.</summary>
    public void ShowStorey(MapStoreyViewModel storey)
    {
        if (Storey == storey)
        {
            return;
        }

        SelectStorey(storey);
        RefreshShown();
    }

    /// <summary>Shows or hides a kind of marker, on every map and on the minimap and compass too; a tracked marker still shows.</summary>
    public void ShowKind(MarkerKindViewModel kind, bool shown)
    {
        _maps?.SetCategoryHidden(kind.Category, !shown);
        RefreshShown();
    }

    /// <summary>Chooses a marker, for the card to tell of.</summary>
    public void Choose(MapMarkerViewModel marker)
    {
        if (_filling)
        {
            return;
        }

        _chosen = marker.Handle;
        Chosen = marker;
        foreach (MapMarkerViewModel other in Markers)
        {
            other.IsChosen = other == marker;
        }

        FillCard();
    }

    /// <summary>Chooses a marker and follows it on the minimap and the compass.</summary>
    public void Track(MapMarkerViewModel marker)
    {
        Choose(marker);
        _maps?.SetTracked(marker.Handle);
        RefreshShown();
    }

    protected override void Shown()
    {
        base.Shown();
        _opening = true;
    }

    protected override void Refresh()
    {
        MapDefinition? map = FindMap();
        HasMap = map is not null;
        if (map is null || _maps is null)
        {
            Note = Localizer.Get(MapTexts.NoMap);
            Clear();
            return;
        }

        Note = string.Empty;
        bool opening = _opening || map != _map;
        _opening = false;
        _map = map;
        FillStoreys(map, _maps);
        if (opening || Storey is null)
        {
            MapStoreyViewModel here = FindPlayerStorey(map, _maps);
            SelectStorey(here);
        }

        MapStoreyViewModel shown = Storey!;
        MapLayer layer = map.Layers[shown.Index];
        Vector2 size = layer.Size;
        Width = size.X * PixelsPerMetre;
        Height = size.Y * PixelsPerMetre;
        WorldMapView view = _maps.BuildWorldMapView(map, shown.Index, Zoom);
        FillPlayer(view, map, _maps);
        FillMarkers(view, _maps);
        FillKinds(layer, _maps);
        if (opening)
        {
            CentreOnPlayer();
        }

        FillCard();
    }

    [RelayCommand(CanExecute = nameof(HasChosen))]
    private void TrackChosen()
    {
        if (Chosen is not { } marker || _maps is null)
        {
            return;
        }

        MarkerHandle tracked = marker.Handle;
        if (marker.IsTracked)
        {
            tracked = MarkerHandle.None;
        }

        _maps.SetTracked(tracked);
        RefreshShown();
    }

    /// <summary>Puts the waypoint at the chosen marker and follows it, or takes the waypoint away when it is the one chosen.</summary>
    [RelayCommand(CanExecute = nameof(HasChosen))]
    private void Waypoint()
    {
        if (Chosen is not { } marker || _maps is null)
        {
            return;
        }

        if (marker.Kind == MarkerKind.Waypoint)
        {
            _maps.ClearWaypoint();
        }
        else
        {
            Vector3 location = _maps.GetLocation(marker.Handle);
            _maps.SetWaypoint(location);
        }

        RefreshShown();
    }

    [RelayCommand]
    private void ZoomIn() => Zoom = Math.Min(MaxZoom, Zoom * ZoomStep);

    [RelayCommand]
    private void ZoomOut() => Zoom = Math.Max(MinZoom, Zoom / ZoomStep);

    /// <summary>Shows the storey the player stands on, with the player in the middle.</summary>
    [RelayCommand]
    private void Locate()
    {
        if (_map is null || _maps is null)
        {
            return;
        }

        MapStoreyViewModel here = FindPlayerStorey(_map, _maps);
        SelectStorey(here);
        RefreshShown();
        CentreOnPlayer();
    }

    partial void OnZoomChanged(float value)
    {
        MarkerScale = 1 / Math.Max(value, MinZoom);
        float onScreen = PixelsPerMetre * value;
        int metres = ScaleSteps[0];
        foreach (int step in ScaleSteps)
        {
            if (step * onScreen <= LongestScaleBar)
            {
                metres = step;
            }
        }

        ScaleWidth = metres * onScreen;
        ScaleText = MenuTimes.Format(Localizer, MapTexts.Scale, metres);
    }

    private static string KindText(MarkerKind kind, TextLocalizer localizer)
    {
        LocalizedText text = kind switch
        {
            MarkerKind.Objective => MapTexts.Objective,
            MarkerKind.Person => MapTexts.Person,
            MarkerKind.Place => MapTexts.Place,
            MarkerKind.Waypoint => MapTexts.Waypoint,
            _ => MapTexts.Marker,
        };
        return localizer.Get(text);
    }

    /// <summary>The storey's name as shown: its display name, or its name as written.</summary>
    private static string StoreyName(MapLayer layer, TextLocalizer localizer)
    {
        if (layer.DisplayName.IsEmpty)
        {
            return layer.Name;
        }

        return localizer.Get(layer.DisplayName);
    }

    private static MarkerKind KindOf(MarkerView marker, MapSystem maps)
    {
        if (marker.Handle == maps.Waypoint)
        {
            return MarkerKind.Waypoint;
        }

        List<Tag> tags = marker.Definition?.Tags ?? [];
        if (tags.Contains(Objectives))
        {
            return MarkerKind.Objective;
        }

        if (tags.Contains(People))
        {
            return MarkerKind.Person;
        }

        if (tags.Contains(Places))
        {
            return MarkerKind.Place;
        }

        return MarkerKind.Other;
    }

    /// <summary>The map underfoot, or the first map where the player stands on none; null when there are no maps.</summary>
    private MapDefinition? FindMap()
    {
        if (_maps is null)
        {
            return null;
        }

        if (_maps.ActiveMap is { } active)
        {
            return active;
        }

        IReadOnlyList<MapDefinition> maps = _maps.Maps;
        if (maps.Count == 0 || maps[0].Layers.Count == 0)
        {
            return null;
        }

        return maps[0];
    }

    /// <summary>The storey the player stands on, or the first that covers the ground where they stand on none of the map's.</summary>
    private MapStoreyViewModel FindPlayerStorey(MapDefinition map, MapSystem maps)
    {
        int index = 0;
        if (map == maps.ActiveMap && maps.ActiveLayer >= 0 && maps.ActiveLayer < Storeys.Count)
        {
            index = maps.ActiveLayer;
        }
        else
        {
            int ground = map.Layers.FindIndex(layer => !layer.LimitHeight);
            index = Math.Max(ground, 0);
        }

        return Storeys[index];
    }

    private void SelectStorey(MapStoreyViewModel storey)
    {
        Storey = storey;
        foreach (MapStoreyViewModel other in Storeys)
        {
            other.IsChosen = other == storey;
        }
    }

    private void FillStoreys(MapDefinition map, MapSystem maps)
    {
        int count = map.Layers.Count;
        while (Storeys.Count > count)
        {
            Storeys.RemoveAt(Storeys.Count - 1);
        }

        while (Storeys.Count < count)
        {
            Storeys.Add(new MapStoreyViewModel(this));
        }

        bool onThisMap = map == maps.ActiveMap;
        for (int index = 0; index < count; index++)
        {
            MapLayer layer = map.Layers[index];
            int fromBottom = count - 1 - index;
            string number = fromBottom.ToString(CultureInfo.InvariantCulture);
            string name = StoreyName(layer, Localizer);
            bool here = onThisMap && index == maps.ActiveLayer;
            Storeys[index].Fill(index, number, name.ToUpperInvariant(), layer.Name, here);
        }
    }

    /// <summary>Shows the player on the storey it stands on, or on the storey shown when it stands on none of the map's.</summary>
    private void FillPlayer(WorldMapView view, MapDefinition map, MapSystem maps)
    {
        bool onStorey = map != maps.ActiveMap || Storey!.Index == maps.ActiveLayer;
        IsPlayerShown = view.PlayerOnLayer && onStorey;
        PlayerX = view.PlayerUv.X * Width;
        PlayerY = view.PlayerUv.Y * Height;
        PlayerAngle = view.PlayerRotation;
    }

    private void FillMarkers(WorldMapView view, MapSystem maps)
    {
        int count = view.Markers.Count;
        while (Markers.Count > count)
        {
            Markers.RemoveAt(Markers.Count - 1);
        }

        while (Markers.Count < count)
        {
            Markers.Add(new MapMarkerViewModel(this));
        }

        MapMarkerViewModel? chosen = null;
        _filling = true;
        for (int index = 0; index < count; index++)
        {
            MarkerView marker = view.Markers[index];
            MapMarkerViewModel item = Markers[index];
            MarkerKind kind = KindOf(marker, maps);
            string name = Localizer.Get(marker.Label);
            double x = marker.Position.X * Width;
            double y = marker.Position.Y * Height;
            item.Fill(marker.Handle, kind, x, y, name, marker.Distance, marker.Tracked);
            bool isChosen = marker.Handle == _chosen;
            item.IsChosen = isChosen;
            if (isChosen)
            {
                chosen = item;
            }
        }

        _filling = false;
        Chosen = chosen;
    }

    /// <summary>Counts the markers of each kind on the storey, those hidden too, and reads which kinds the player hid.</summary>
    private void FillKinds(MapLayer layer, MapSystem maps)
    {
        List<Tag> hidden = [];
        if (maps.Navigator != Entity.Null && _world.IsAlive(maps.Navigator) && _world.TryGet(maps.Navigator, out Navigator navigator))
        {
            hidden = navigator.HiddenCategories;
        }

        int[] counts = new int[Kinds.Count];
        foreach (MarkerHandle handle in maps.Markers)
        {
            MarkerDefinition? definition = maps.GetDefinition(handle);
            if (definition?.FindFragment<WorldMapFragment>() is null || !maps.IsVisible(handle))
            {
                continue;
            }

            Vector3 location = maps.GetLocation(handle);
            if (!layer.Contains(location))
            {
                continue;
            }

            for (int index = 0; index < Kinds.Count; index++)
            {
                if (definition.Tags.Contains(Kinds[index].Category))
                {
                    counts[index]++;
                }
            }
        }

        for (int index = 0; index < Kinds.Count; index++)
        {
            MarkerKindViewModel kind = Kinds[index];
            string name = Localizer.Get(kind.Text);
            bool shown = !hidden.Contains(kind.Category);
            kind.Fill(name, counts[index], shown);
        }
    }

    private void CentreOnPlayer()
    {
        if (IsPlayerShown)
        {
            Center = new Noesis.Point((float)PlayerX, (float)PlayerY);
        }
        else
        {
            Center = new Noesis.Point((float)(Width / 2), (float)(Height / 2));
        }
    }

    private void FillCard()
    {
        IsChosenTracked = Chosen?.IsTracked ?? false;
        CardQuest = string.Empty;
        CardNext = string.Empty;
        if (Chosen is not { } marker || _map is null || Storey is null)
        {
            CardKind = string.Empty;
            CardTitle = string.Empty;
            CardLine = string.Empty;
            CardAway = string.Empty;
            TrackLabel = Localizer.Get(MapTexts.Track);
            WaypointLabel = Localizer.Get(MapTexts.SetWaypoint);
            return;
        }

        CardKind = KindText(marker.Kind, Localizer);
        CardTitle = marker.Name.ToUpperInvariant();
        string mapName = DisplayNames.Of(_map, Localizer);
        MapLayer layer = _map.Layers[Storey.Index];
        string storeyName = StoreyName(layer, Localizer);
        CardLine = MenuTimes.Format(Localizer, MapTexts.Where, mapName, storeyName);
        int metres = (int)MathF.Round(marker.Distance);
        CardAway = MenuTimes.Format(Localizer, MapTexts.Metres, metres);
        if (marker.Kind == MarkerKind.Objective && _tracker?.First is { } quest)
        {
            CardQuest = DisplayNames.Of(quest, Localizer);
            CardNext = _tracker.GetCurrentObjective(quest);
        }

        LocalizedText track = MapTexts.Track;
        if (marker.IsTracked)
        {
            track = MapTexts.Untrack;
        }

        LocalizedText waypoint = MapTexts.SetWaypoint;
        if (marker.Kind == MarkerKind.Waypoint)
        {
            waypoint = MapTexts.RemoveWaypoint;
        }

        TrackLabel = Localizer.Get(track);
        WaypointLabel = Localizer.Get(waypoint);
    }

    private void Clear()
    {
        _map = null;
        Storeys.Clear();
        Markers.Clear();
        Storey = null;
        Chosen = null;
        IsPlayerShown = false;
        FillCard();
    }
}
