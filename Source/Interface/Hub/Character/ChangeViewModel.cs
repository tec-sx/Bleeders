namespace Bleeders.Interface.Hub.Character;

/// <summary>What an effect changes, as the player reads it (Stealth -2), and whether it is a gain.</summary>
public sealed record ChangeViewModel(string Text, bool IsGain);
