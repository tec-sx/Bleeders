namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>What a perk needs, on its card, such as its skill's level or a perk it hangs from, and whether the fox has it.</summary>
public sealed record PerkNeedViewModel(string Text, bool IsMet);
