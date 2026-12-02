namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>What a marker on the map stands for, which sets its look: by the category on its definition, or the player's waypoint.</summary>
public enum MarkerKind
{
    Other,
    Objective,
    Person,
    Place,
    Waypoint,
}
