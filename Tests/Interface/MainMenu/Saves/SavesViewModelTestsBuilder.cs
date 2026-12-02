using System.Numerics;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Story.Quests;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Gameplay;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.MainMenu.Saves;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Saves;

/// <summary>
/// Builds the main menu's SAVES page over a game that travels between the title scene and the story's first scene, kept in a
/// temporary content folder, with Bleeders' gameplay, the cellar quest to start, saves in a temporary folder that the game's save
/// keeper describes and writes the automatic save to, and the menu's keys read from a keyboard the test presses (Escape, Enter, Q
/// and E, W A S D, 1 2 3 and Delete). Its view, when shown at 1920 by 1080, moves its focus by the menu's keys.
/// </summary>
internal sealed class SavesViewModelTestsBuilder : IDisposable
{
    private readonly string _content = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly string _saves = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly InputState _input = new();
    private DataAssets? _data;
    private XamlView? _view;

    public SavesViewModelTestsBuilder()
    {
        WithFile(GameFlow.TitleScene, """{ "entities": [] }""");
        WithFile(GameFlow.FirstScene, """
            { "entities": [ { "name": "Fox", "components": { "transform": { "position": [3, 0, 0] }, "protagonist": {}, "saveable": { "id": "Fox" } } } ] }
            """);
        WithFile("Quests/Cellar.fvdata", """
            { "type": "quest", "id": "Quest.Cellar", "display": { "name": { "key": "Test.TheCellarKey", "text": "The cellar key" } },
              "objectives": [ { "fact": "Quest.Cellar.FoundKey", "description": { "key": "Test.FindTheCellarKey", "text": "Find the cellar key" } } ] }
            """);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public InputActions Actions { get; private set; } = null!;

    public SceneTravel Travel { get; private set; } = null!;

    public SaveSystem Saves { get; private set; } = null!;

    public SaveKeeper Keeper { get; private set; } = null!;

    /// <summary>Starts the game on the title scene, then makes the menu, as the launcher does.</summary>
    public MainMenuViewModel BuildOnTheTitle()
    {
        Build();
        Travel.Travel(GameFlow.TitleScene);
        return CreateMenu();
    }

    /// <summary>Starts the game in the story's first scene, then makes the menu.</summary>
    public MainMenuViewModel BuildInTheGame()
    {
        Build();
        Travel.Travel(GameFlow.FirstScene);
        return CreateMenu();
    }

    /// <summary>Opens the SAVES page on a section (0 LOAD, 1 SAVE), pausing the game first in one, and gives what the section shows.</summary>
    public static SavesViewModel Open(MainMenuViewModel menu, int section)
    {
        menu.Pause();
        menu.Root.Select(menu.Pages[2]);
        menu.SelectSection(section);
        return Shown(menu);
    }

    /// <summary>The section of the saves the menu shows.</summary>
    public static SavesViewModel Shown(MainMenuViewModel menu) => (SavesViewModel)menu.Root.Leaf.Content!;

    public void StartQuest(string id)
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        quests.Start(new Tag(id));
        Game.Events.Dispatch();
    }

    /// <summary>Pauses the game with the menu, takes Main menu on GAME, answers yes and lets the game arrive on the title.</summary>
    public void LeaveForTheTitle(MainMenuViewModel menu)
    {
        menu.Pause();
        menu.Root.Select(menu.Pages[0]);
        menu.Flow.Actions[1].TakeCommand.Execute(null);
        menu.Question!.Accept();
        Tick(menu);
    }

    /// <summary>Plays for the seconds, then saves in the slot, so saves written one after another are ordered by their play time too.</summary>
    public void Write(string slot, SaveKind kind = SaveKind.Manual, float played = 1)
    {
        Wait(played);
        Saves.Save(slot, kind).Should().BeTrue();
    }

    /// <summary>Writes a picture for the slot's save, as the host does once the save's frame is drawn: the title's picture.</summary>
    public void WritePicture(string slot)
    {
        string path = Saves.GetPicturePath(slot)!;
        using Stream picture = typeof(InterfaceViews).Assembly.GetManifestResourceStream("Images/Splash.jpg")
            ?? typeof(InterfaceViews).Assembly.GetManifestResourceStream("Images\\Splash.jpg")!;
        using FileStream file = File.Create(path);
        picture.CopyTo(file);
    }

    /// <summary>A frame of the game, which reads the menu's actions while it is open and moves it on, as the game's interface does, then of the view.</summary>
    public void Tick(MenuViewModel? menu = null)
    {
        Game.Tick(Game.Loop.FixedStep);
        float seconds = (float)Game.Loop.FixedStep.TotalSeconds;
        if (menu is { IsOpen: true })
        {
            menu.Read(Actions);
            menu.Update(seconds);
        }

        Keeper.Update();
        _view?.Update(_input, seconds);
        _input.EndFrame();
    }

    /// <summary>Plays frames of a tenth of a second for the time given, moving the menu on.</summary>
    public void Wait(float seconds, MenuViewModel? menu = null)
    {
        TimeSpan frame = TimeSpan.FromSeconds(0.1);
        int frames = (int)MathF.Ceiling(seconds * 10);
        for (int index = 0; index < frames; index++)
        {
            Game.Tick(frame);
            menu?.Update((float)frame.TotalSeconds);
            Keeper.Update();
            _input.EndFrame();
        }
    }

    /// <summary>Presses the key for a frame and lets it go.</summary>
    public void Press(Key key, MenuViewModel menu)
    {
        _input.PressKey(key);
        Tick(menu);
        _input.ReleaseKey(key);
        Tick(menu);
    }

    /// <summary>Shows the menu's view at 1920 by 1080, its focus moved by the menu's keys as the game's interface moves it, laid out and settled.</summary>
    public XamlView ShowView(MenuViewModel menu)
    {
        Views.Start();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", menu);
        XamlNavigation navigation = new(Actions, MenuInput.Navigate, MenuInput.Accept);
        navigation.Contexts.Add(MenuInput.MenuContext);
        _view = new XamlView(content, 1920, 1080) { Navigation = navigation };
        Tick(menu);
        Tick(menu);
        return _view;
    }

    /// <summary>Points at the element's centre and clicks it.</summary>
    public void Click(Noesis.FrameworkElement element, MenuViewModel menu)
    {
        Noesis.Point centre = Views.CentreOf(element);
        _input.MoveMouse(new Vector2(centre.X, centre.Y));
        Tick(menu);
        _input.PressButton(MouseButton.Left);
        Tick(menu);
        _input.ReleaseButton(MouseButton.Left);
        Tick(menu);
    }

    /// <summary>The view model of the control with the keyboard focus.</summary>
    public object? Focused() => (_view?.Content.Keyboard?.FocusedElement as Noesis.FrameworkElement)?.DataContext;

    public void Dispose()
    {
        _view?.Dispose();
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_content, recursive: true);
        if (Directory.Exists(_saves))
        {
            Directory.Delete(_saves, recursive: true);
        }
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
                MenuInput.Second, MenuInput.Third, MenuInput.Delete,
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
                Action(MenuInput.Delete, Key.Delete),
            ],
            Contexts = [menu],
        };
    }

    private void Build()
    {
        ContentManager content = new(_content);
        Game.Localization.Load(content);
        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Actions = Game.AddInputActions(_input);
        Actions.Map = BuildMap();
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        InterfaceModule ui = new();
        ui.Add(Game);
        SceneLoader scenes = new(Game.Spawner, content, Game.World, NullLogger<SceneLoader>.Instance);
        Saves = Game.AddSaves(new SaveSettings { Folder = _saves });
        Travel = Game.AddSceneTravel(scenes);
    }

    private MainMenuViewModel CreateMenu()
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        QuestTrackerViewModel tracker = new(quests, Game.Events, Game.Localization);
        Keeper = new SaveKeeper(Game, tracker);
        MainMenuViewModel menu = new(Game, tracker);
        Game.Events.Dispatch();
        return menu;
    }

    private void WithFile(string path, string json)
    {
        string fullPath = Path.Combine(_content, path);
        string? folder = Path.GetDirectoryName(fullPath);
        Directory.CreateDirectory(folder!);
        File.WriteAllText(fullPath, json);
    }
}
