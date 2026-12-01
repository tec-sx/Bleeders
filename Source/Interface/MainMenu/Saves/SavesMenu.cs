using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.Localization;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Saves;

/// <summary>Builds the main menu's SAVES page: LOAD and SAVE, the page off in a game without saves.</summary>
public static class SavesMenu
{
    public static MenuNode Build(Game game, GameFlow flow)
    {
        TextLocalizer localizer = game.Localization;
        SavesViewModel load = new(game, flow, saving: false);
        SavesViewModel save = new(game, flow, saving: true);
        MenuNode loadSection = new(SaveTexts.LoadSection, localizer, load);
        MenuNode saveSection = new(SaveTexts.SaveSection, localizer, save);
        bool hasSaves = game.Services.GetService<SaveSystem>() is not null;
        return new MenuNode(MenuTexts.SavesPage, localizer, null, loadSection, saveSection) { IsEnabled = hasSaves };
    }
}
