using System.Numerics;
using System.Text.Json.Nodes;

using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

/// <summary>
/// Builds the pause menu on the settings' KEY BINDINGS over a game with the game's controls and the player's bindings kept in a
/// temporary folder, read from a keyboard and mouse the test presses, as the game's interface hands the menu its actions. Its view,
/// when shown, moves its focus by the menu's keys.
/// </summary>
internal sealed class KeyBindingsViewModelTestsBuilder : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly InputState _input = new();
    private DataAssets? _data;
    private XamlView? _view;

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public InputActions Actions { get; private set; } = null!;

    public UserBindings Bindings { get; private set; } = null!;

    /// <summary>The player's bindings file.</summary>
    public string PlayerFile => Path.Combine(_folder, UserBindings.FileName);

    /// <summary>Opens the pause menu on the settings' CONTROL section, which shows KEY BINDINGS.</summary>
    public MainMenuViewModel BuildOnTheKeyBindings()
    {
        Directory.CreateDirectory(_folder);
        ContentManager content = new(FindContent());
        Game.Localization.Load(content);
        _data = new DataAssets(content, Game.Data);
        Game.AddInput();
        Actions = Game.AddInputActions(_input);
        Bindings = new UserBindings(Actions, Game.Data, PlayerFile);
        Game.Services.AddService(Bindings);
        InputMap controls = _data.Load<InputMap>("Input/Controls.fvdata");
        Bindings.Load(controls);
        InterfaceModule ui = new();
        ui.Add(Game);
        MainMenuViewModel menu = new(Game);
        menu.Pause();
        menu.NextPage();
        menu.SelectSection(2);
        return menu;
    }

    /// <summary>The bindings the menu shows.</summary>
    public static KeyBindingsViewModel Shown(MainMenuViewModel menu) => (KeyBindingsViewModel)menu.Root.Leaf.Content!;

    /// <summary>The row of the action with the name.</summary>
    public static BindingViewModel Row(KeyBindingsViewModel bindings, string name) => bindings.Rows.Single(row => row.Name == name);

    /// <summary>Shows the menu's view at 1920 by 1080, its focus moved by the menu's keys as the game's interface moves it, laid out and settled.</summary>
    public XamlView ShowView(MainMenuViewModel menu)
    {
        Views.Start();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", menu);
        XamlNavigation navigation = new(Actions, MenuInput.Navigate, MenuInput.Accept);
        navigation.Contexts.Add(MenuInput.MenuContext);
        _view = new XamlView(content, 1920, 1080) { Navigation = navigation };
        Frame(menu);
        Frame(menu);
        return _view;
    }

    /// <summary>Presses the key for a frame, handing the menu its actions while it is open, as the game's interface does, and lets it go.</summary>
    public void Press(Key key, MenuViewModel menu)
    {
        _input.PressKey(key);
        Frame(menu);
        _input.ReleaseKey(key);
        Frame(menu);
    }

    /// <summary>Presses the mouse button for a frame where the pointer is, and lets it go.</summary>
    public void Press(MouseButton button, MenuViewModel menu)
    {
        _input.PressButton(button);
        Frame(menu);
        _input.ReleaseButton(button);
        Frame(menu);
    }

    /// <summary>Points at the element's centre and clicks it.</summary>
    public void Click(Noesis.FrameworkElement element, MenuViewModel menu)
    {
        Noesis.Point centre = Views.CentreOf(element);
        _input.MoveMouse(new Vector2(centre.X, centre.Y));
        Frame(menu);
        Press(MouseButton.Left, menu);
    }

    /// <summary>The view model of the control with the keyboard focus.</summary>
    public object? Focused() => (_view?.Content.Keyboard?.FocusedElement as Noesis.FrameworkElement)?.DataContext;

    /// <summary>The input map the player's file holds, or null when there is none.</summary>
    public InputMap? ReadPlayerFile()
    {
        if (!File.Exists(PlayerFile))
        {
            return null;
        }

        string json = File.ReadAllText(PlayerFile);
        JsonNode node = JsonNode.Parse(json)!;
        JsonObject file = node.AsObject();
        return (InputMap)Game.Data.ReadAsset(PlayerFile, file);
    }

    public void Dispose()
    {
        _view?.Dispose();
        Game.Dispose();
        _data?.Dispose();
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    /// <summary>A frame of the game, which reads the menu's actions while it is open as the game's interface does, then of the view.</summary>
    private void Frame(MenuViewModel menu)
    {
        Game.Tick(Game.Loop.FixedStep);
        if (menu.IsOpen)
        {
            menu.Read(Actions);
        }

        float seconds = (float)Game.Loop.FixedStep.TotalSeconds;
        _view?.Update(_input, seconds);
        _input.EndFrame();
    }

    private static string FindContent()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);
        while (folder is not null)
        {
            string content = Path.Combine(folder.FullName, "Content");
            string project = Path.Combine(folder.FullName, "Bleeders.fvproject");
            if (File.Exists(project) && Directory.Exists(content))
            {
                return content;
            }

            folder = folder.Parent;
        }

        throw new DirectoryNotFoundException("No Bleeders.fvproject above " + AppContext.BaseDirectory);
    }
}
