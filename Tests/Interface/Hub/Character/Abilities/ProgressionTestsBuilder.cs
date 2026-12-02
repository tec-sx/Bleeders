using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Attributes;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using Bleeders.Interface.Hub.Character.Abilities;

using Microsoft.Extensions.Logging.Abstractions;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

/// <summary>
/// Builds the stand-in progression over a playing game with a fox of a given Perception, and a Perception tree of five perks: Eye
/// (tier I), Look and Room under it (tier II), Sense under Look and Sight under Look and Room (tier III), Sight costing four.
/// </summary>
internal sealed class ProgressionTestsBuilder : IDisposable
{
    public static readonly Tag Perception = new("Attribute.Skill.Perception");

    public static readonly Tag Experience = new("Experience.Perception");

    public static readonly Tag Eye = new("Perk.Test.Eye");

    public static readonly Tag Look = new("Perk.Test.Look");

    public static readonly Tag Room = new("Perk.Test.Room");

    public static readonly Tag Sense = new("Perk.Test.Sense");

    public static readonly Tag Sight = new("Perk.Test.Sight");

    private readonly string _folder;
    private DataAssets? _data;

    public ProgressionTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        Directory.CreateDirectory(_folder);
        string definition = """
            { "type": "attribute", "id": "Attribute.Skill.Perception", "display": { "name": { "key": "Test.Perception", "text": "Perception" } }, "max": 10, "integer": true }
            """;
        File.WriteAllText(Path.Combine(_folder, "Perception.fvdata"), definition);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public Entity Fox { get; private set; }

    public AttributeSystem Attributes { get; private set; } = null!;

    public Progression Build(int perception = 1)
    {
        ContentManager content = new(_folder);
        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Attributes = Game.AddAttributes();
        Game.Lifecycle.Play(Game.World);
        string json = $$"""
            { "entities": [ { "components": { "attributes": { "values": [ { "attribute": "Attribute.Skill.Perception", "value": {{perception}} } ] } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Fox = spawned[0];
        SkillSample skill = new(Perception, Text("GrowsBy"), Experience);
        PerkSample[] perks =
        [
            Perk(Eye, 1, []),
            Perk(Look, 2, [Eye]),
            Perk(Room, 2, [Eye]),
            Perk(Sense, 3, [Look]),
            Perk(Sight, 3, [Look, Room]) with { Cost = 4 },
        ];
        return new Progression(Game.Facts, Attributes, [skill], perks);
    }

    public void Dispose()
    {
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    private static PerkSample Perk(Tag id, int tier, IReadOnlyList<Tag> needs)
    {
        LocalizedText name = Text(id.Name);
        return new PerkSample(id, Perception, tier, "Awareness", name, Text("Description"), [], needs);
    }

    private static LocalizedText Text(string text) => new("Test." + text, text);
}
