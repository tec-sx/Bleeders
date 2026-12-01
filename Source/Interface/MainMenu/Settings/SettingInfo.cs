using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// What the settings page tells of a row: its name and, on the card beside the rows, what it does, what it costs (up to three pips and
/// a line), what it needs and what the game is like without it.
/// </summary>
public sealed record SettingInfo(LocalizedText Name, LocalizedText Description)
{
    /// <summary>The card's pips lit for what it costs the computer, from 0 (nothing to tell) to 3.</summary>
    public int Cost { get; init; }

    public LocalizedText? CostLine { get; init; }

    public LocalizedText? Needs { get; init; }

    public LocalizedText? Without { get; init; }
}
