using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The texts of the menus' shell: the path's first words and the key hints at the right of the bottom bar, all in capitals.</summary>
public static class MenuTexts
{
    public static LocalizedText Bleeders { get; } = new("Menu.Bleeders", "BLEEDERS", "The game's name, first on the path at the left of a menu's bottom bar; shown in capitals.");

    public static LocalizedText Paused { get; } = new("Menu.Paused", "PAUSED", "At the left of the pause menu's bar and on its path; shown in capitals.");

    public static LocalizedText Choose { get; } = new("Menu.Hint.Choose", "CHOOSE", "A key hint: these keys move between the choices; shown in capitals.");

    public static LocalizedText Select { get; } = new("Menu.Hint.Select", "SELECT", "A key hint: this key takes the choice in focus; shown in capitals.");

    public static LocalizedText Section { get; } = new("Menu.Hint.Section", "SECTION", "A key hint: the number keys open a page's sections; shown in capitals.");

    public static LocalizedText Page { get; } = new("Menu.Hint.Page", "PAGE", "A key hint: these keys change the menu's page; shown in capitals.");

    public static LocalizedText Back { get; } = new("Menu.Hint.Back", "BACK", "A key hint: this key goes back to the menu's first page; shown in capitals.");

    public static LocalizedText Close { get; } = new("Menu.Hint.Close", "CLOSE", "A key hint: this key closes the menu; shown in capitals.");

    public static LocalizedText Resume { get; } = new("Menu.Hint.Resume", "RESUME", "A key hint: this key closes the pause menu and plays on; shown in capitals.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } = [Bleeders, Paused, Choose, Select, Section, Page, Back, Close, Resume];
}
