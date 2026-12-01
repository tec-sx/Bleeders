using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface;

/// <summary>Stand-ins the screens show where the game has no rule yet, so a screen can be judged before it; each goes when its rule comes.</summary>
public static class Samples
{
    public static LocalizedText PlaceName { get; } = new("Sample.Place.Name", "THE GILDED FOX", "A stand-in for the place the player is in, on the pause menu's card, until places are named; in capitals.");

    public static LocalizedText PlaceLine { get; } = new("Sample.Place.Line", "Hall, ground floor", "A stand-in for where in the place the player is, under its name on the pause menu's card.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } = [PlaceName, PlaceLine];
}
