namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>A row of the perk trees, beside them: TIER II and the level it opens at, LEVEL 4.</summary>
public sealed record TierLabelViewModel(string Name, string Level, float Top);
