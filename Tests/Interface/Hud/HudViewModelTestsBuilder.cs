using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Attributes.Modifiers;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Interaction.Interactors;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Inventory.Items;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Rendering;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Gameplay;
using Bleeders.Interface.Hud;

using Microsoft.Extensions.Logging.Abstractions;

using Silk.NET.Input;
using Silk.NET.Maths;

namespace Bleeders.Interface.Tests.Hud;

/// <summary>
/// Builds the HUD over a playing game with Bleeders' gameplay and no window: the cellar quest, an innkeeper with a Talk offer
/// and a short dialogue (a greeting that waits, a choice of two and a third locked until the key is found, an answer), and the
/// protagonist with its body (health 80 and intoxication 30 of 100) and a skill, four modifiers to put on it, a key and ale to take,
/// and the game's keys for the use, the hub, scan mode, the choices, moving on and leaving.
/// </summary>
internal sealed class HudViewModelTestsBuilder : IDisposable
{
    private readonly string _folder;
    private readonly string _saves;
    private readonly InputState _input = new();
    private DataAssets? _data;
    private int _extraQuests;
    private bool _window;
    private bool _withSaves;

    public HudViewModelTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        _saves = Path.Combine(Path.GetTempPath(), folderName + "-saves");
        Directory.CreateDirectory(_folder);
        WithFile("Quests/Cellar.fvdata", """
            { "type": "quest", "id": "Quest.Cellar", "display": { "name": { "key": "Test.TheCellarKey", "text": "The cellar key" } },
              "objectives": [
                { "fact": "Quest.Cellar.FoundKey", "description": { "key": "Test.FindTheCellarKey", "text": "Find the cellar key" }, "completeWhen": { "conditions": [ { "$type": "fact", "fact": "Has.Key" } ] } },
                { "fact": "Quest.Cellar.ReturnedKey", "description": { "key": "Test.TellTheInnkeeper", "text": "Tell the innkeeper" }, "visibleWhen": { "conditions": [ { "$type": "fact", "fact": "Quest.Cellar.FoundKey" } ] } } ] }
            """);
        WithFile("Interactables/Talk.fvdata", """
            { "type": "interactable", "id": "Interactable.Talk", "display": { "name": { "key": "Test.Person", "text": "Person" } },
              "offers": [ { "input": "Input.Use", "action": "Interaction.Action.Talk", "display": { "name": { "key": "Test.Talk", "text": "Talk" } },
                            "effects": { "effects": [ { "$type": "startConversation" } ] } } ] }
            """);
        WithFile("Dialogues/Innkeeper.fvflow", """
            { "nodes": [
                { "$type": "start", "id": "start" },
                { "$type": "line", "id": "greet", "text": { "key": "Test.EveningFox", "text": "Evening, fox." }, "waitForInput": true },
                { "$type": "choice", "id": "ask", "options": [
                  { "text": { "key": "Test.AnythingICanDoForYou", "text": "Anything I can do for you?" } },
                  { "text": { "key": "Test.Goodbye", "text": "Goodbye." } },
                  { "text": { "key": "Test.IFoundYourKey", "text": "I found your key." },
                    "conditions": { "conditions": [ { "$type": "fact", "fact": "Has.Key" } ], "failurePresentation": "ShowLockedWithReason",
                                    "failureReason": { "key": "Test.TheKey", "text": "THE KEY" } } } ] },
                { "$type": "line", "id": "job", "text": { "key": "Test.FindMyKey", "text": "Find my key." }, "waitForInput": true } ],
              "links": [
                { "from": "start", "to": "greet" }, { "from": "greet", "to": "ask" },
                { "from": "ask", "output": "First", "to": "job" } ] }
            """);
        WithFile("Attributes/Health.fvdata", """
            { "type": "attribute", "id": "Attribute.Physical.Health", "display": { "name": { "key": "Test.Health", "text": "Health" } }, "max": 100, "integer": true }
            """);
        WithFile("Attributes/Intoxication.fvdata", """
            { "type": "attribute", "id": "Attribute.Physical.Intoxication", "display": { "name": { "key": "Test.Intoxication", "text": "Intoxication" } }, "max": 100 }
            """);
        WithFile("Attributes/Stealth.fvdata", """
            { "type": "attribute", "id": "Attribute.Skill.Stealth", "display": { "name": { "key": "Test.Stealth", "text": "Stealth" } }, "max": 10, "integer": true }
            """);
        WithModifier("Drunk", "Drunk");
        WithModifier("Tired", "Tired");
        WithModifier("Wet", "Wet");
        WithModifier("Lucky", "Lucky");
        WithFile("Items/CellarKey.fvdata", """
            { "type": "item", "id": "Item.CellarKey", "display": { "name": { "key": "Test.CellarKey", "text": "Cellar key" }, "icon": "Key" }, "weight": 0.1 }
            """);
        WithFile("Items/Ale.fvdata", """
            { "type": "item", "id": "Item.Ale", "display": { "name": { "key": "Test.MugOfAle", "text": "Mug of ale" } }, "weight": 0.5 }
            """);
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public QuestSystem Quests => Game.Services.GetService<QuestSystem>()!;

    public InputActions Actions { get; private set; } = null!;

    public Entity Protagonist { get; private set; }

    public Entity Innkeeper { get; private set; }

    /// <summary>Adds quests named "Extra 1" and on, with no objectives.</summary>
    public HudViewModelTestsBuilder WithQuests(int count)
    {
        _extraQuests = count;
        return this;
    }

    /// <summary>Plays the game in a window, which gives the protagonist's scanner a pointer, so the HUD has a scan card.</summary>
    public HudViewModelTestsBuilder WithWindow()
    {
        _window = true;
        return this;
    }

    /// <summary>Adds the save system, writing to a folder of its own.</summary>
    public HudViewModelTestsBuilder WithSaves()
    {
        _withSaves = true;
        return this;
    }

    public HudViewModel Build()
    {
        for (int index = 1; index <= _extraQuests; index++)
        {
            WithFile($"Quests/Extra{index}.fvdata", $$"""{ "type": "quest", "id": "Quest.Extra{{index}}", "display": { "name": { "key": "Test.Extra{{index}}", "text": "Extra {{index}}" } } }""");
        }

        if (_window)
        {
            IGameWindow window = Substitute.For<IGameWindow>();
            window.Size.Returns(new Vector2D<int>(100, 100));
            IInputState input = Substitute.For<IInputState>();
            input.MousePosition.Returns(new Vector2(50, 50));
            Game.Services.AddService(window);
            Game.Services.AddService(input);
            Game.AddRendering();
        }

        ContentManager content = new(_folder);
        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        Actions = Game.AddInputActions(_input);
        Actions.Map = BuildMap();
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        if (_withSaves)
        {
            Game.AddSaves(new SaveSettings { Folder = _saves });
        }

        string json = """
            { "entities": [
                { "name": "Fox", "components": { "transform": {}, "protagonist": {}, "interactor": { "reach": 2 }, "inventory": {},
                    "dialogueParticipant": { "speaker": "Character.Fox" },
                    "attributes": { "values": [ { "attribute": "Attribute.Physical.Health", "value": 80 }, { "attribute": "Attribute.Physical.Intoxication", "value": 30 },
                      { "attribute": "Attribute.Skill.Stealth", "value": 4 } ] } } },
                { "name": "Innkeeper", "components": { "transform": { "position": [1, 0, 0] }, "interactable": { "definition": "Interactables/Talk.fvdata" },
                    "dialogueParticipant": { "speaker": "Character.Innkeeper", "dialogue": "Dialogues/Innkeeper.fvflow" } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Protagonist = spawned[0];
        Innkeeper = spawned[1];
        HudViewModel hud = new(Game);
        Game.Lifecycle.Play(Game.World);
        Game.Tick(Game.Loop.FixedStep);
        Game.Events.Dispatch();
        return hud;
    }

    public void StartQuest(string id)
    {
        Quests.Start(new Tag(id));
        Game.Events.Dispatch();
    }

    /// <summary>Sets a fact and lets the quests see it, as a frame does.</summary>
    public void SetFact(string fact, int value)
    {
        Game.Facts.SetFact(new Tag(fact), value);
        Quests.Evaluate();
        Game.Events.Dispatch();
    }

    /// <summary>The protagonist starts talking to the innkeeper, as its Talk offer does.</summary>
    public void Talk()
    {
        DialogueSystem dialogue = Game.Services.GetService<DialogueSystem>()!;
        dialogue.Start(Protagonist, Innkeeper);
        Game.Events.Dispatch();
    }

    /// <summary>Puts one of the modifiers (Drunk, Tired, Wet, Lucky) on the protagonist.</summary>
    public void Apply(string modifier)
    {
        AttributeSystem attributes = Game.Services.GetService<AttributeSystem>()!;
        ModifierDefinition definition = _data!.Load<ModifierDefinition>($"Modifiers/{modifier}.fvdata");
        attributes.ApplyModifier(Protagonist, definition);
        Game.Events.Dispatch();
    }

    public void Give(string path, int quantity = 1)
    {
        InventorySystem inventories = Game.Services.GetService<InventorySystem>()!;
        ItemDefinition item = _data!.Load<ItemDefinition>(path);
        inventories.AddItem(Protagonist, item, quantity);
        Game.Events.Dispatch();
    }

    public void Save(string slot)
    {
        SaveSystem saves = Game.Services.GetService<SaveSystem>()!;
        saves.Save(slot).Should().BeTrue();
        Game.Events.Dispatch();
    }

    public void Load(string slot)
    {
        SaveSystem saves = Game.Services.GetService<SaveSystem>()!;
        saves.Load(slot).Should().BeTrue();
        Game.Events.Dispatch();
    }

    /// <summary>Puts the key or button on the action in place of its first, as the player's bindings do, and sets the map anew.</summary>
    public void Bind(Tag action, InputBinding binding)
    {
        InputActionDefinition definition = Actions.Map.FindAction(action)!;
        definition.Bindings[0].Key = binding.Key;
        definition.Bindings[0].Button = binding.Button;
        Actions.Map = Actions.Map;
    }

    /// <summary>Presses the key for a frame, read by the HUD as the game's interface reads it, and lets it go.</summary>
    public void Press(Key key, HudViewModel hud)
    {
        _input.PressKey(key);
        Game.Tick(Game.Loop.FixedStep);
        hud.Read(Actions);
        Game.Events.Dispatch();
        _input.EndFrame();
        _input.ReleaseKey(key);
        Game.Tick(Game.Loop.FixedStep);
        _input.EndFrame();
    }

    public HudViewModelTestsBuilder WithFile(string path, string json)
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
        if (Directory.Exists(_saves))
        {
            Directory.Delete(_saves, recursive: true);
        }
    }

    private static InputActionDefinition Action(string id, Key key)
    {
        InputActionDefinition action = new() { Id = new Tag(id) };
        action.Bindings.Add(new InputBinding { Key = key });
        return action;
    }

    private static InputMap BuildMap()
    {
        InputActionDefinition use = new() { Id = new Tag("Input.Use") };
        use.Bindings.Add(new InputBinding { Button = MouseButton.Left });
        InputActionDefinition scan = new() { Id = new Tag("Input.Scan") };
        scan.Bindings.Add(new InputBinding { Button = MouseButton.Right });
        InputContext conversation = new()
        {
            Id = new Tag("Input.Context.Conversation"),
            Actions = [new Tag("Input.Back"), new Tag("Input.Accept"), new Tag("Input.First"), new Tag("Input.Second"), new Tag("Input.Third")],
        };
        return new InputMap
        {
            Actions =
            [
                use,
                scan,
                Action("Input.Hub", Key.Tab),
                Action("Input.ScanMode", Key.F),
                Action("Input.Back", Key.Escape),
                Action("Input.Accept", Key.Enter),
                Action("Input.First", Key.Number1),
                Action("Input.Second", Key.Number2),
                Action("Input.Third", Key.Number3),
            ],
            Contexts = [conversation],
        };
    }

    private void WithModifier(string name, string text)
    {
        WithFile($"Modifiers/{name}.fvdata", $$"""
            { "type": "modifier", "id": "Modifier.{{name}}", "display": { "name": { "key": "Test.{{name}}", "text": "{{text}}" } },
              "changes": [ { "attribute": "Attribute.Skill.Stealth", "operation": "Add", "value": -1 } ] }
            """);
    }
}
