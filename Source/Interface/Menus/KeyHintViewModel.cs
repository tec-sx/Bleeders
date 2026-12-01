namespace Bleeders.Interface.Menus;

/// <summary>A hint at the right of a menu's bottom bar: the names of the keys bound to an action and what it does here.</summary>
public sealed record KeyHintViewModel(IReadOnlyList<string> Keys, string Label);
