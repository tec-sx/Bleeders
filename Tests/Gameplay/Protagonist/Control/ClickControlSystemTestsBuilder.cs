using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Rendering;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Gameplay.Tests.Content;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;
using Silk.NET.Maths;

namespace Bleeders.Gameplay.Tests.Protagonist.Control;

/// <summary>
/// Builds a playing game with Bleeders' gameplay in a 100 by 100 pixel window, data files in a temporary content folder, and a
/// camera looking straight down that clicks land under; the mouse stays in the window's centre, and Shift, bound to
/// <see cref="WalkControlSystem.Run"/>, is held down on request. With the fox, the game's fox character (its model, clips, setup
/// and motion map) is built into the folder from the game's content, so <see cref="Fox"/> plays as in the game.
/// </summary>
internal sealed class ClickControlSystemTestsBuilder : IDisposable
{
    public const string Camera = """
        { "name": "Camera", "components": { "transform": { "position": [0, 10, 0], "rotation": [-0.7071068, 0, 0, 0.7071068] },
          "camera": { "projection": "Orthographic", "orthographicHeight": 10 } } }
        """;

    public const string Floor = """
        { "name": "Floor", "components": { "transform": { "position": [0, -0.1, 0] }, "staticBody": { "collider": { "type": "box", "size": [20, 0.2, 20] } } } }
        """;

    /// <summary>The game's fox, 4 m east of the middle, as the street's fox moves and reaches.</summary>
    public const string Fox = """
        { "name": "Fox", "components": { "transform": { "position": [4, 0, 0], "scale": [0.012, 0.012, 0.012] }, "meshRenderer": { "mesh": "Fox.glb" },
          "animator": { "character": "Characters/Fox.fvcharacter" }, "protagonist": {}, "characterMover": { "speed": 1.26, "runSpeed": 2.52 },
          "interactor": { "reach": 1.6 }, "inventory": {} } }
        """;

    private static readonly string[] FoxFiles =
    [
        "Fox.glb", "Characters/Fox.fvcharacter", "Animations/Fox/Fox.fvanim", "Animations/Fox/Fox.fvmotions", "Animations/Fox/Move.fvblend",
        "Animations/Fox/Walk.fvclip", "Animations/Fox/Run.fvclip",
    ];

    private readonly string _folder;
    private readonly HashSet<Key> _down = [];
    private DataAssets? _data;
    private bool _withFox;

    public ClickControlSystemTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        string tempPath = Path.GetTempPath();
        _folder = Path.Combine(tempPath, folderName);
        Directory.CreateDirectory(_folder);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public ClickControlSystemTestsBuilder WithFile(string path, string json)
    {
        string fullPath = Path.Combine(_folder, path);
        string? folder = Path.GetDirectoryName(fullPath);
        Directory.CreateDirectory(folder!);
        File.WriteAllText(fullPath, json);
        return this;
    }

    /// <summary>Gives the content folder the game's fox character as built, and the game the content, so its setup animates it.</summary>
    public ClickControlSystemTestsBuilder WithFox()
    {
        BuiltContent.CopyTo(_folder, FoxFiles);
        _withFox = true;
        return this;
    }

    public Game Build()
    {
        IGameWindow window = Substitute.For<IGameWindow>();
        window.Size.Returns(new Vector2D<int>(100, 100));
        IInputState input = Substitute.For<IInputState>();
        input.MousePosition.Returns(new Vector2(50, 50));
        input.IsDown(Arg.Any<Key>()).Returns(call => _down.Contains(call.Arg<Key>()));
        Game.Services.AddService(window);
        Game.Services.AddService(input);
        InputActions actions = Game.AddInputActions(input);
        actions.Map = CreateMap();
        ContentManager content = new(_folder);
        if (_withFox)
        {
            Game.Services.AddService<IContentManager>(content);
        }

        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Game.AddRendering();
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        Game.Lifecycle.Play(Game.World);
        return Game;
    }

    /// <summary>Spawns the entities and runs a step, so physics has their bodies before the first click.</summary>
    public IReadOnlyList<Entity> Spawn(string entitiesJson)
    {
        string json = $$"""{ "entities": [ {{entitiesJson}} ] }""";
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Game.Tick(Game.Loop.FixedStep);
        return spawned;
    }

    /// <summary>Clicks under the camera after moving it over <paramref name="point"/>.</summary>
    public void ClickAt(Entity camera, Vector3 point)
    {
        ref Transform transform = ref Game.World.Get<Transform>(camera);
        transform.Position = new Vector3(point.X, 10, point.Z);
        Game.Events.Send(new InputActionEvent(ClickControlSystem.Use, InputPhase.Pressed));
        Game.Events.Dispatch();
    }

    public void Hold(Key key) => _down.Add(key);

    /// <summary>Runs one fixed step, a sixtieth of a second.</summary>
    public void Step() => Game.Tick(Game.Loop.FixedStep);

    public void Run(float seconds)
    {
        int steps = (int)MathF.Ceiling(seconds * 60);
        for (int step = 0; step < steps; step++)
        {
            Game.Tick(Game.Loop.FixedStep);
        }
    }

    public void Dispose()
    {
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    private static InputMap CreateMap()
    {
        InputActionDefinition run = new() { Id = WalkControlSystem.Run };
        run.Bindings.Add(new InputBinding { Key = Key.ShiftLeft });
        InputMap map = new();
        map.Actions.Add(run);
        return map;
    }
}
