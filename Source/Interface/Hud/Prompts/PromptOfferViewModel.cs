namespace Bleeders.Interface.Hud.Prompts;

/// <summary>An offer the prompt shows: its name in capitals, the keys of its input, and why it can't be done when its conditions show that.</summary>
public sealed record PromptOfferViewModel(string Name, IReadOnlyList<string> Keys, bool IsAvailable, string LockedReason)
{
    public bool IsLocked => LockedReason.Length > 0;
}
