using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Menus;

/// <summary>A menu for tests: holds the game's menu context while open and counts its openings and closings.</summary>
internal sealed class StandInMenu(Game game, params IReadOnlyList<MenuNode> pages) : MenuViewModel(game, new LocalizedText("Test.Title", "Title"), pages)
{
    public override Tag InputContext => MenuInput.MenuContext;

    public int Openings { get; private set; }

    public int Closings { get; private set; }

    protected override void Opened() => Openings++;

    protected override void Closed() => Closings++;
}
