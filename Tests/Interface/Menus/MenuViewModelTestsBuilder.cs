using System.Numerics;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Menus;

/// <summary>
/// Builds a menu of two pages (One and Two) of two sections each (A and B, C and D), each showing a stand-in content, over a game
/// reading the menu's actions from a keyboard the test presses: Escape, Q and E, 1 to 3, Enter and Space, R, and W A S D.
/// </summary>
internal sealed class MenuViewModelTestsBuilder : IDisposable
{
    private readonly InputState _input = new();
    private readonly List<List<StandInContent>> _contents = [];

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public InputActions Actions { get; private set; } = null!;

    public StandInContent Content(int page, int section) => _contents[page][section];

    public StandInMenu Build()
    {
        Actions = Game.AddInputActions(_input);
        Actions.Map = BuildMap();
        MenuNode one = Page("One", "A", "B");
        MenuNode two = Page("Two", "C", "D");
        StandInMenu menu = new(Game, one, two);
        return menu;
    }

    /// <summary>Presses the key for a frame, handing the menu its actions as the game's interface does, and lets it go.</summary>
    public void Press(Key key, MenuViewModel menu)
    {
        _input.PressKey(key);
        Frame(menu);
        _input.ReleaseKey(key);
        Frame(menu);
    }

    public void Dispose() => Game.Dispose();

    private static InputActionDefinition Action(Tag id, params Key[] keys)
    {
        InputActionDefinition action = new() { Id = id };
        foreach (Key key in keys)
        {
            action.Bindings.Add(new InputBinding { Key = key });
        }

        return action;
    }

    private static InputMap BuildMap()
    {
        InputActionDefinition navigate = new() { Id = MenuInput.Navigate };
        navigate.Bindings.Add(new InputBinding { Key = Key.W, Value = new Vector2(0, 1) });
        navigate.Bindings.Add(new InputBinding { Key = Key.A, Value = new Vector2(-1, 0) });
        navigate.Bindings.Add(new InputBinding { Key = Key.S, Value = new Vector2(0, -1) });
        navigate.Bindings.Add(new InputBinding { Key = Key.D, Value = new Vector2(1, 0) });
        return new InputMap
        {
            Actions =
            [
                Action(MenuInput.Back, Key.Escape),
                Action(MenuInput.NextPage, Key.E),
                Action(MenuInput.PreviousPage, Key.Q),
                Action(MenuInput.First, Key.Number1),
                Action(MenuInput.Second, Key.Number2),
                Action(MenuInput.Third, Key.Number3),
                Action(MenuInput.Accept, Key.Enter, Key.Space),
                Action(MenuInput.Reset, Key.R),
                navigate,
            ],
        };
    }

    private MenuNode Page(string title, params string[] sections)
    {
        List<StandInContent> contents = [];
        List<MenuNode> nodes = [];
        foreach (string section in sections)
        {
            StandInContent content = new();
            contents.Add(content);
            nodes.Add(new MenuNode(new LocalizedText("Test." + section, section), Game.Localization, content));
        }

        _contents.Add(contents);
        return new MenuNode(new LocalizedText("Test." + title, title), Game.Localization, null, nodes);
    }

    private void Frame(MenuViewModel menu)
    {
        Game.Tick(Game.Loop.FixedStep);
        if (menu.IsOpen)
        {
            menu.Read(Actions);
        }

        _input.EndFrame();
    }
}
