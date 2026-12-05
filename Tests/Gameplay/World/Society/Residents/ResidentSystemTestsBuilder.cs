using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Animation.Animators;
using FlickerVoid.Engine.Animation.Frames;
using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Rendering;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;

using Bleeders.Gameplay.Tests.Content;

using Microsoft.Extensions.Logging.Abstractions;

namespace Bleeders.Gameplay.Tests.World.Society.Residents;

/// <summary>
/// Builds a playing game with Bleeders' gameplay and no window, a floor 20 metres wide whose top is at 0 and a resident at the
/// origin facing +Z that sees all around it, and records where the resident has been. With the innkeeper, the resident is the
/// game's innkeeper character (its model, clips, setup and motion map built from the game's content), so its look node turns its head.
/// </summary>
internal sealed class ResidentSystemTestsBuilder : IDisposable
{
    private const string Floor = """
        { "name": "Floor", "components": { "transform": { "position": [0, -0.1, 0] }, "staticBody": { "collider": { "type": "box", "size": [20, 0.2, 20] } } } }
        """;

    /// <summary>A flow with a single line that waits for the player.</summary>
    private const string Greeting = """
        { "nodes": [ { "$type": "start", "id": "start" }, { "$type": "line", "id": "hello", "text": { "key": "Test.Welcome", "text": "Welcome." }, "waitForInput": true } ],
          "links": [ { "from": "start", "to": "hello" } ] }
        """;

    private static readonly string[] InnkeeperFiles =
    [
        "Characters/Innkeeper.fvcharacter", "Characters/Innkeeper.glb", "Characters/Innkeeper.glb.fvimport", "Animations/Innkeeper/Innkeeper.fvanim",
        "Animations/Innkeeper/Innkeeper.fvmotions", "Animations/Innkeeper/Move.fvblend", "Animations/Innkeeper/Idle.fvclip",
        "Animations/Innkeeper/Walk.fvclip", "Animations/Innkeeper/Run.fvclip",
    ];

    private readonly string _folder;
    private DataAssets? _data;
    private bool _withInnkeeper;

    public ResidentSystemTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        string tempPath = Path.GetTempPath();
        _folder = Path.Combine(tempPath, folderName);
        Directory.CreateDirectory(_folder);
        string greeting = Path.Combine(_folder, "Greeting.fvflow");
        File.WriteAllText(greeting, Greeting);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public Entity Resident { get; private set; }

    public List<Vector3> Positions { get; } = [];

    public ResidentSystemTestsBuilder WithInnkeeper()
    {
        BuiltContent.CopyTo(_folder, InnkeeperFiles);
        _withInnkeeper = true;
        return this;
    }

    /// <summary>Starts play with a resident that wanders the given radius around its home and rests the given seconds between walks.</summary>
    public ResidentSystemTestsBuilder Build(float wanderRadius, float rest = 1)
    {
        ContentManager content = new(_folder);
        if (_withInnkeeper)
        {
            Game.Services.AddService<IContentManager>(content);
            Game.AddRendering();
        }

        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        Game.Lifecycle.Play(Game.World);
        Spawn(Floor);
        string resident = $$"""
            { "name": "Innkeeper", "components": { "transform": {}, {{Looks()}}"characterMover": {}, "perception": { "sightAngle": 180 },
              "resident": { "wanderRadius": {{wanderRadius}}, "restSeconds": {{rest}} },
              "dialogueParticipant": { "speaker": "Character.Innkeeper", "dialogue": "Greeting.fvflow" } } }
            """;
        Resident = Spawn(resident);
        return this;
    }

    /// <summary>Where the resident's head faces, from its posed character's head joint.</summary>
    public Vector3 HeadForward()
    {
        AnimationSystem animation = Game.Services.GetService<AnimationSystem>()!;
        animation.TryFindPlace(Resident, "head", out AnimationTarget head).Should().BeTrue("the innkeeper's character is posed");
        return Vector3.Transform(Vector3.UnitZ, head.Rotation);
    }

    public Entity AddFox(Vector3 position)
    {
        string json = $$"""{ "name": "Fox", "components": { "transform": { "position": [{{position.X}}, {{position.Y}}, {{position.Z}}] }, "perceivable": { "height": 0.45 } } }""";
        return Spawn(json);
    }

    /// <summary>Where the resident's look node is told to look, or null while it is told nothing.</summary>
    public Vector3? LookTarget()
    {
        if (!Game.World.TryGet(Resident, out AnimationTargets targets) || !targets.Targets.TryGetValue(AnimationTargets.Look, out AnimationTarget look))
        {
            return null;
        }

        return look.Position;
    }

    public Vector3 Forward()
    {
        Quaternion rotation = Game.World.Get<Transform>(Resident).Rotation;
        return Vector3.Transform(Vector3.UnitZ, rotation);
    }

    public void Run(float seconds)
    {
        int steps = (int)MathF.Ceiling(seconds * 60);
        for (int step = 0; step < steps; step++)
        {
            Game.Tick(Game.Loop.FixedStep);
            Vector3 position = Game.World.Get<Transform>(Resident).Position;
            Positions.Add(position);
        }
    }

    private string Looks()
    {
        if (!_withInnkeeper)
        {
            return "";
        }

        return """
            "meshRenderer": { "mesh": "Characters/Innkeeper.glb" }, "animator": { "character": "Characters/Innkeeper.fvcharacter" },
            """;
    }

    public void Dispose()
    {
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    private Entity Spawn(string entityJson)
    {
        string json = $$"""{ "entities": [ {{entityJson}} ] }""";
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        return spawned[0];
    }
}
