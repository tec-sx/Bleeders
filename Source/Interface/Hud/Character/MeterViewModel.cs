namespace Bleeders.Interface.Hud.Character;

/// <summary>A meter of the character panel: the attribute's name in capitals, its value, how full it is (0 to 1), and whether it is the main one.</summary>
public sealed record MeterViewModel(string Name, string Value, double Fill, bool IsMain);
