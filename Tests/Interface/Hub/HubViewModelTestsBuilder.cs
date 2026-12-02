using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Inventory.Items;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using FlickerVoid.Engine.Story.Knowledge;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Gameplay;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hud.Quests;

using Microsoft.Extensions.Logging.Abstractions;

namespace Bleeders.Interface.Tests.Hub;

/// <summary>
/// Builds the hub over a playing game with Bleeders' gameplay and no window: a protagonist carrying two mugs of ale and a cap,
/// with 12 coins, a skill and its body's two attributes, the ability to pick a lock without a lockpick to do it with, and the cellar
/// quest and a topic to know about.
/// </summary>
internal sealed class HubViewModelTestsBuilder : IDisposable
{
    private readonly string _folder;
    private DataAssets? _data;

    public HubViewModelTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        Directory.CreateDirectory(_folder);
        WithFile("Items/Ale.fvdata", """
            { "type": "item", "id": "Item.Ale", "display": { "name": { "key": "Test.MugOfAle", "text": "Mug of ale" }, "shortDescription": { "key": "Test.DarkAndStrong", "text": "Dark and strong." }, "icon": "Stein" },
              "category": "Item.Drink", "weight": 0.5,
              "fragments": [
                { "$type": "usable", "label": { "key": "Test.Drink", "text": "Drink" }, "consumeOnUse": true, "effects": { "effects": [
                  { "$type": "modifyAttribute", "attribute": "Attribute.Physical.Intoxication", "delta": 30 },
                  { "$type": "applyModifier", "modifier": "Modifiers/Drunk.fvdata" } ] } },
                { "$type": "value", "basePrice": 2 } ] }
            """);
        WithFile("Items/Cap.fvdata", """
            { "type": "item", "id": "Item.Cap", "display": { "name": { "key": "Test.FlatCap", "text": "Flat cap" }, "icon": "Cap" }, "weight": 0.3, "maxQuantity": 1,
              "fragments": [ { "$type": "equippable", "slots": [ "Equipment.Slot.Head" ] } ] }
            """);
        WithFile("Attributes/Health.fvdata", """
            { "type": "attribute", "id": "Attribute.Physical.Health", "display": { "name": { "key": "Test.Health", "text": "Health" } }, "max": 100, "integer": true }
            """);
        WithFile("Attributes/Intoxication.fvdata", """
            { "type": "attribute", "id": "Attribute.Physical.Intoxication", "display": { "name": { "key": "Test.Intoxication", "text": "Intoxication" } }, "max": 100 }
            """);
        WithFile("Modifiers/Drunk.fvdata", """
            { "type": "modifier", "id": "Modifier.Drunk", "display": { "name": { "key": "Test.Drunk", "text": "Drunk" }, "shortDescription": { "key": "Test.BoldAndLoud", "text": "Bold and loud." } },
              "changes": [ { "attribute": "Attribute.Skill.Stealth", "operation": "Add", "value": -2 }, { "attribute": "Attribute.Skill.Charisma", "operation": "Add", "value": 1 } ] }
            """);
        WithFile("Abilities/Lockpick.fvdata", """
            { "type": "ability", "id": "Ability.Lockpick", "display": { "name": { "key": "Test.PickLock", "text": "Pick lock" }, "shortDescription": { "key": "Test.OpensALock", "text": "Opens a lock without its key." } },
              "conditions": { "conditions": [ { "$type": "hasItemWithTag", "tag": "Item.Lockpick" } ] },
              "failureMessages": [ { "reason": "Ability.Failure.Conditions", "text": { "key": "Test.NeedsPick", "text": "I need a lockpick." } } ] }
            """);
        WithFile("Abilities/Protagonist.fvdata", """
            { "type": "abilitySet", "abilities": [ { "ability": "Abilities/Lockpick.fvdata" } ] }
            """);
        WithFile("Items/Lockpick.fvdata", """
            { "type": "item", "id": "Item.Lockpick", "display": { "name": { "key": "Test.Lockpick", "text": "Lockpick" } }, "tags": [ "Item.Lockpick" ], "weight": 0.02 }
            """);
        WithFile("Attributes/Stealth.fvdata", """
            { "type": "attribute", "id": "Attribute.Skill.Stealth", "display": { "name": { "key": "Test.Stealth", "text": "Stealth" } }, "max": 10, "integer": true }
            """);
        WithFile("Quests/Cellar.fvdata", """
            { "type": "quest", "id": "Quest.Cellar", "display": { "name": { "key": "Test.TheCellarKey", "text": "The cellar key" } },
              "objectives": [ { "fact": "Quest.Cellar.FoundKey", "description": { "key": "Test.FindTheCellarKey", "text": "Find the cellar key" }, "completeWhen": { "conditions": [ { "$type": "fact", "fact": "Has.Key" } ] } } ] }
            """);
        WithFile("Music/Hub.fvmusic", """{ "type": "music", "tempo": 96, "layers": [] }""");
        WithFile("Knowledge/Cellar.fvdata", """
            { "type": "knowledge", "id": "Knowledge.Cellar", "display": { "name": { "key": "Test.TheCellar", "text": "The cellar" }, "shortDescription": { "key": "Test.LockedSinceSpring", "text": "Locked since spring." } } }
            """);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public Entity Protagonist { get; private set; }

    /// <summary>The HUD's quest tracker, which tells the journal which quest is tracked.</summary>
    public QuestTrackerViewModel? Tracker { get; private set; }

    public HubViewModel Build()
    {
        ContentManager content = new(_folder);
        Game.Localization.Load(content);
        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        string json = """
            { "entities": [
                { "name": "Fox", "components": { "transform": {}, "protagonist": {},
                    "inventory": { "items": [ { "item": "Items/Ale.fvdata", "quantity": 2 }, { "item": "Items/Cap.fvdata" } ], "money": 12 },
                    "equipment": {}, "dialogueParticipant": { "speaker": "Character.Fox" }, "abilities": { "sets": [ "Abilities/Protagonist.fvdata" ] },
                    "attributes": { "values": [ { "attribute": "Attribute.Skill.Stealth", "value": 4 }, { "attribute": "Attribute.Physical.Health", "value": 100 },
                      { "attribute": "Attribute.Physical.Intoxication", "value": 0 } ] } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Protagonist = spawned[0];
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        Tracker = new QuestTrackerViewModel(quests, Game.Events, Game.Localization);
        HubViewModel hub = new(Game, Tracker);
        Game.Lifecycle.Play(Game.World);
        Game.Events.Dispatch();
        return hub;
    }

    public void StartQuest(string id)
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        quests.Start(new Tag(id));
        Game.Events.Dispatch();
    }

    public void Learn(string id)
    {
        KnowledgeSystem knowledge = Game.Services.GetService<KnowledgeSystem>()!;
        knowledge.Learn(new Tag(id));
        Game.Events.Dispatch();
    }

    public void Give(string path)
    {
        InventorySystem inventories = Game.Services.GetService<InventorySystem>()!;
        ItemDefinition item = _data!.Load<ItemDefinition>(path);
        inventories.AddItem(Protagonist, item);
        Game.Events.Dispatch();
    }

    public HubViewModelTestsBuilder WithFile(string path, string json)
    {
        string fullPath = Path.Combine(_folder, path);
        string? folder = Path.GetDirectoryName(fullPath);
        Directory.CreateDirectory(folder!);
        File.WriteAllText(fullPath, json);
        return this;
    }

    public void Dispose()
    {
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_folder, recursive: true);
    }
}
