using System.Numerics;

using FlickerVoid.Engine.Audio;
using FlickerVoid.Engine.Audio.Sounds;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Rendering.Pipeline;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Settings;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;
using Silk.NET.Maths;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

/// <summary>
/// Builds the pause menu on its SETTINGS page over a game with the renderer's, the window's, the sound's and the interface's settings
/// registered in its console, the player's settings kept in a temporary folder, the menu's keys read from a keyboard the test presses
/// (Escape, Enter, Q and E, W A S D, 1 2 3 and R) and a window that shows on a display of 2560 by 1440 and 1920 by 1080, opened at
/// 1280 by 720, recording the modes it is set to. Its view, when shown, moves its focus by the menu's keys.
/// </summary>
internal sealed class SettingsViewModelTestsBuilder : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly InputState _input = new();
    private readonly IGameWindow _window = Substitute.For<IGameWindow>();
    private bool _withoutAWindow;
    private XamlView? _view;

    public SettingsViewModelTestsBuilder()
    {
        Directory.CreateDirectory(Content);
        WithDisplaySizes(new(2560, 1440), new(1920, 1080));
        _window.When(window => window.SetMode(Arg.Any<WindowMode>(), Arg.Any<Vector2D<int>>()))
            .Do(call => Modes.Add(call.ArgAt<WindowMode>(0)));
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public InputActions Actions { get; private set; } = null!;

    public RenderingSettings Rendering { get; } = new();

    public WindowSettings Window { get; } = new(new WindowSize(1280, 720));

    public AudioSettings Audio { get; private set; } = null!;

    public UiSettings Interface { get; private set; } = null!;

    public UserSettings UserSettings { get; private set; } = null!;

    /// <summary>The modes the window was set to, in order.</summary>
    public List<WindowMode> Modes { get; } = [];

    private string Content => Path.Combine(_folder, "Content");

    private string UserSettingsPath => Path.Combine(_folder, "User", "Settings.fvsettings");

    /// <summary>Shows the window on a display of these sizes.</summary>
    public SettingsViewModelTestsBuilder WithDisplaySizes(params Vector2D<int>[] sizes)
    {
        _window.DisplaySizes.Returns(sizes);
        return this;
    }

    /// <summary>Builds the game with no window, as in the editor or a test with none.</summary>
    public SettingsViewModelTestsBuilder WithoutAWindow()
    {
        _withoutAWindow = true;
        return this;
    }

    /// <summary>Gives the game a string table translating into the culture.</summary>
    public SettingsViewModelTestsBuilder WithTranslation(string culture)
    {
        string folder = Path.Combine(Content, "Localization");
        Directory.CreateDirectory(folder);
        string json = $$"""{ "culture": "{{culture}}", "texts": { "Setting.Window.Name": { "text": "Okno" } } }""";
        File.WriteAllText(Path.Combine(folder, culture + ".fvstrings"), json);
        return this;
    }

    /// <summary>Opens the pause menu on SETTINGS, which shows SYSTEM's GRAPHICS.</summary>
    public MainMenuViewModel BuildOnTheSettings()
    {
        Build();
        MainMenuViewModel menu = new(Game);
        menu.Pause();
        menu.NextPage();
        return menu;
    }

    /// <summary>The part of the settings the menu shows.</summary>
    public static SettingsViewModel Shown(MainMenuViewModel menu) => (SettingsViewModel)menu.Root.Leaf.Content!;

    /// <summary>The row of the part with the name.</summary>
    public static T Row<T>(SettingsViewModel part, string name)
        where T : SettingViewModel
    {
        return part.Rows.OfType<T>().Single(row => row.Name == name);
    }

    /// <summary>Opens a part of a section of the settings, by their places.</summary>
    public static SettingsViewModel Open(MainMenuViewModel menu, int section, int part)
    {
        menu.SelectSection(section);
        menu.Root.Selected!.Selected!.Select(part);
        return Shown(menu);
    }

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

    /// <summary>Points at the element's centre and clicks it.</summary>
    public void Click(Noesis.FrameworkElement element, MenuViewModel menu)
    {
        Noesis.Point centre = Views.CentreOf(element);
        _input.MoveMouse(new Vector2(centre.X, centre.Y));
        Frame(menu);
        _input.PressButton(MouseButton.Left);
        Frame(menu);
        _input.ReleaseButton(MouseButton.Left);
        Frame(menu);
    }

    /// <summary>The view model of the control with the keyboard focus.</summary>
    public object? Focused() => (_view?.Content.Keyboard?.FocusedElement as Noesis.FrameworkElement)?.DataContext;

    /// <summary>The player's settings file as written, or null when there is none.</summary>
    public string? ReadUserSettings() => File.Exists(UserSettingsPath) ? File.ReadAllText(UserSettingsPath) : null;

    public void Dispose()
    {
        _view?.Dispose();
        Game.Dispose();
        Directory.Delete(_folder, recursive: true);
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
        InputContext menu = new()
        {
            Id = MenuInput.MenuContext,
            Actions =
            [
                MenuInput.Back, MenuInput.Accept, MenuInput.NextPage, MenuInput.PreviousPage, MenuInput.Navigate, MenuInput.First,
                MenuInput.Second, MenuInput.Third, MenuInput.Reset,
            ],
        };
        return new InputMap
        {
            Actions =
            [
                Action(MenuInput.Back, Key.Escape),
                Action(MenuInput.Accept, Key.Enter),
                Action(MenuInput.NextPage, Key.E),
                Action(MenuInput.PreviousPage, Key.Q),
                navigate,
                Action(MenuInput.First, Key.Number1),
                Action(MenuInput.Second, Key.Number2),
                Action(MenuInput.Third, Key.Number3),
                Action(MenuInput.Reset, Key.R),
            ],
            Contexts = [menu],
        };
    }

    /// <summary>Registers the settings as the host and the window do, then reads the player's over them, as the host does as it starts.</summary>
    private void Build()
    {
        ContentManager content = new(Content);
        Game.Localization.Load(content);
        Actions = Game.AddInputActions(_input);
        Actions.Map = BuildMap();
        Rendering.Register(Game.DebugConsole);
        Game.Services.AddService(Rendering);
        if (!_withoutAWindow)
        {
            Game.Services.AddService(_window);
            Window.Register(Game.DebugConsole);
            Game.Services.AddService(Window);
            Window.Changed += () => Window.Apply(_window);
        }

        AudioSystem audio = Game.AddAudio();
        Audio = audio.Settings;
        InterfaceModule ui = new();
        ui.Add(Game);
        Interface = Game.Services.GetService<UiSettings>()!;
        UserSettings = new UserSettings(Game.DebugConsole, UserSettingsPath);
        Game.Services.AddService(UserSettings);
        UserSettings.Load();
    }
}
