using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Ui.Stages;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface;

/// <summary>
/// What the interface needs in every game and in the editor: turntables, which the hub's stage spins, the interface's size setting
/// (<c>ui.Size</c>) and its texts declared to the localizer.
/// </summary>
public sealed class InterfaceModule : IGameModule
{
    public void Add(Game game)
    {
        game.AddTurntables();
        game.AddUiSettings();
        game.Localization.Declare(InterfaceTexts.All);
        game.Localization.Declare(MenuTexts.All);
        game.Localization.Declare(SettingTexts.All);
        game.Localization.Declare(BindingTexts.All);
        game.Localization.Declare(SaveTexts.All);
        game.Localization.Declare(MapTexts.All);
        game.Localization.Declare(AbilityTexts.All);
        game.Localization.Declare(Samples.All);
    }
}
