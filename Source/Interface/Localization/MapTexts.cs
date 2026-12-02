using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The journal's MAP: the kinds of marker it shows, the chosen marker's card and its buttons, the scale and the key hints. Texts with {0} are formats, filled in order.</summary>
public static class MapTexts
{
    public static LocalizedText Objectives { get; } = new("Hub.Map.Kind.Objectives", "OBJECTIVES", "In the map's legend: the markers of what a quest asks for; in capitals.");

    public static LocalizedText People { get; } = new("Hub.Map.Kind.People", "PEOPLE", "In the map's legend: the markers of people; in capitals.");

    public static LocalizedText Places { get; } = new("Hub.Map.Kind.Places", "PLACES", "In the map's legend: the markers of places, such as an inn; in capitals.");

    public static LocalizedText Objective { get; } = new("Hub.Map.Card.Objective", "OBJECTIVE", "Over the chosen marker's card: it marks what a quest asks for; in capitals.");

    public static LocalizedText Person { get; } = new("Hub.Map.Card.Person", "PERSON", "Over the chosen marker's card: it marks someone; in capitals.");

    public static LocalizedText Place { get; } = new("Hub.Map.Card.Place", "PLACE", "Over the chosen marker's card: it marks a place; in capitals.");

    public static LocalizedText Waypoint { get; } = new("Hub.Map.Card.Waypoint", "WAYPOINT", "Over the chosen marker's card: the point the player set to go to; in capitals.");

    public static LocalizedText Marker { get; } = new("Hub.Map.Card.Marker", "MARKER", "Over the chosen marker's card, for a marker of no kind the legend lists; in capitals.");

    public static LocalizedText Tracked { get; } = new("Hub.Map.Card.Tracked", "TRACKED", "A tag on the card of the marker the player follows; in capitals.");

    public static LocalizedText Where { get; } = new("Hub.Map.Card.Where", "{0}, {1}", "Under the chosen marker's name: {0} is the map, {1} the storey, such as The street, ground floor.");

    public static LocalizedText Quest { get; } = new("Hub.Map.Card.Quest", "QUEST", "On an objective's card, before the quest it belongs to; in capitals.");

    public static LocalizedText Next { get; } = new("Hub.Map.Card.Next", "NEXT", "On an objective's card, before what the quest asks for next; in capitals.");

    public static LocalizedText Away { get; } = new("Hub.Map.Card.Away", "AWAY", "On a marker's card, before how far it is from the player; in capitals.");

    public static LocalizedText Metres { get; } = new("Hub.Map.Metres", "{0} m", "How far a marker is: {0} is a whole number of metres.");

    public static LocalizedText Scale { get; } = new("Hub.Map.Scale", "{0} M", "Over the map's scale bar: {0} is the metres the bar stands for; in capitals.");

    public static LocalizedText Track { get; } = new("Hub.Map.Action.Track", "TRACK", "A button and a key hint: follow the chosen marker on the minimap and the compass; in capitals.");

    public static LocalizedText Untrack { get; } = new("Hub.Map.Action.Untrack", "UNTRACK", "A button: stop following the chosen marker; in capitals.");

    public static LocalizedText SetWaypoint { get; } = new("Hub.Map.Action.SetWaypoint", "SET WAYPOINT", "A button: put the waypoint at the chosen marker and follow it; in capitals.");

    public static LocalizedText RemoveWaypoint { get; } = new("Hub.Map.Action.RemoveWaypoint", "REMOVE WAYPOINT", "A button on the waypoint's card: take it away; in capitals.");

    public static LocalizedText North { get; } = new("Hub.Map.North", "N", "Under the arrow pointing north on the map; one letter.");

    public static LocalizedText Move { get; } = new("Hub.Map.Hint.Move", "MOVE", "A key hint: dragging moves the map; in capitals.");

    public static LocalizedText Zoom { get; } = new("Hub.Map.Hint.Zoom", "ZOOM", "A key hint: the mouse wheel zooms the map; in capitals.");

    public static LocalizedText Drag { get; } = new("Hub.Map.Gesture.Drag", "DRAG", "On a key cap in the hints: dragging with the mouse; in capitals.");

    public static LocalizedText Wheel { get; } = new("Hub.Map.Gesture.Wheel", "WHEEL", "On a key cap in the hints: the mouse wheel; in capitals.");

    public static LocalizedText NoMap { get; } = new("Hub.Map.None", "There is no map of this place.", "On the map page where the player stands on no map.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        Objectives, People, Places, Objective, Person, Place, Waypoint, Marker, Tracked, Where, Quest, Next, Away, Metres, Scale, Track,
        Untrack, SetWaypoint, RemoveWaypoint, North, Move, Zoom, Drag, Wheel, NoMap,
    ];
}
