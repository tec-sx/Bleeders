using System.Numerics;

using Arch.Core;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Gameplay;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu;

/// <summary>
/// Builds the main menu over a game that travels between the title scene and the story's first scene, kept in a temporary content
/// folder, with saves in a temporary folder, Bleeders' gameplay, the menu's keys and context read from a keyboard the test presses
/// (Escape, Enter, Q and E, W A S D) and a window that only records being closed. The first scene holds the fox; the cellar quest can be started.
/// </summary>
internal sealed class MainMenuViewModelTestsBuilder : IDisposable
{
    private readonly string _content = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly string _saves = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
    private readonly InputState _input = new();
    private readonly IGameWindow _window = Substitute.For<IGameWindow>();
    private DataAssets? _data;

    public MainMenuViewModelTestsBuilder()
    {
        WithFile(GameFlow.TitleScene, """{ "entities": [] }""");
        WithFile(GameFlow.FirstScene, """
            { "entities": [ { "name": "Fox", "components": { "transform": { "position": [3, 0, 0] }, "protagonist": {}, "saveable": { "id": "Fox" } } } ] }
            """);
        WithFile("Quests/Cellar.fvdata", """
            { "type": "quest", "id": "Quest.Cellar", "display": { "name": { "key": "Test.TheCellarKey", "text": "The cellar key" } },
              "objectives": [ { "fact": "Quest.Cellar.FoundKey", "description": { "key": "Test.FindTheCellarKey", "text": "Find the cellar key" }, "completeWhen": { "conditions": [ { "$type": "fact", "fact": "Has.Key" } ] } } ] }
            """);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public InputActions Actions { get; private set; } = null!;

    public SceneTravel Travel { get; private set; } = null!;

    public SaveSystem Saves { get; private set; } = null!;

    public bool WindowClosed { get; private set; }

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

    public void StartQuest(string id)
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        quests.Start(new Tag(id));
        Game.Events.Dispatch();
    }

    /// <summary>Pauses the game with the menu, takes Main menu, answers yes and lets the game arrive on the title.</summary>
    public void LeaveForTheTitle(MainMenuViewModel menu)
    {
        menu.Pause();
        menu.Flow.Actions[1].TakeCommand.Execute(null);
        menu.Question!.Accept();
        Tick();
    }

    /// <summary>The living entity with the name, or <see cref="Entity.Null"/>.</summary>
    public Entity Find(string name)
    {
        Entity found = Entity.Null;
        QueryDescription named = new QueryDescription().WithAll<EntityName>();
        Game.World.Query(in named, (Entity entity, ref EntityName entityName) =>
        {
            if (entityName.Value == name)
            {
                found = entity;
            }
        });
        return found;
    }

    public void Tick()
    {
        Game.Tick(Game.Loop.FixedStep);
        _input.EndFrame();
    }

    /// <summary>Plays frames of a tenth of a second for the time given.</summary>
    public void Wait(float seconds)
    {
        TimeSpan frame = TimeSpan.FromSeconds(0.1);
        int frames = (int)MathF.Ceiling(seconds * 10);
        for (int index = 0; index < frames; index++)
        {
            Game.Tick(frame);
            _input.EndFrame();
        }
    }

    /// <summary>Presses the key for a frame, handing the menu its actions while it is open, as the game's interface does, and lets it go.</summary>
    public void Press(Key key, MenuViewModel menu)
    {
        _input.PressKey(key);
        Game.Tick(Game.Loop.FixedStep);
        if (menu.IsOpen)
        {
            menu.Read(Actions);
        }

        _input.EndFrame();
        _input.ReleaseKey(key);
        Tick();
    }

    public void Dispose()
    {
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
            Actions = [MenuInput.Back, MenuInput.Accept, MenuInput.NextPage, MenuInput.PreviousPage, MenuInput.Navigate],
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
            ],
            Contexts = [menu],
        };
    }

    private void Build()
    {
        _window.When(window => window.Close()).Do(_ => WindowClosed = true);
        Game.Services.AddService(_window);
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
        SceneLoader scenes = new(Game.Spawner, content, Game.World, NullLogger<SceneLoader>.Instance);
        Saves = Game.AddSaves(new SaveSettings { Folder = _saves });
        Travel = Game.AddSceneTravel(scenes);
    }

    private MainMenuViewModel CreateMenu()
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        QuestTrackerViewModel tracker = new(quests, Game.Events, Game.Localization);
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
