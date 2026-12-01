namespace Bleeders.Interface.Hub.Character;

/// <summary>An effect on the protagonist now, such as being drunk: its name, what it is, and what it changes.</summary>
public sealed record EffectViewModel(string Name, string Description, IReadOnlyList<ChangeViewModel> Changes);
