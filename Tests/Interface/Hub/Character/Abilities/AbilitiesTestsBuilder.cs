using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Gameplay;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using MouseButton = Silk.NET.Input.MouseButton;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

/// <summary>
/// Builds the hub over a playing game with Bleeders' gameplay and a fox of Perception 3, Stealth 4 and Charisma 2 (each skill an
/// attribute with a picture), Health and Intoxication, for the character's abilities: the stand-in skills, perks and kinks, kept in
/// facts. Its view is the hub's, shown at 1920 by 1080.
/// </summary>
internal sealed class AbilitiesTestsBuilder : IDisposable
{
    private readonly string _folder;
    private readonly InputState _input = new();
    private DataAssets? _data;
    private XamlView? _view;

    public AbilitiesTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        Directory.CreateDirectory(_folder);
        WithSkill("Perception", "Awareness", "Noticing details.");
        WithSkill("Stealth", "Hood", "Moving unseen.");
        WithSkill("Charisma", "Lips", "Being believed.");
        WithFile("Music/Hub.fvmusic", """{ "type": "music", "tempo": 96, "layers": [] }""");
    }

    public static readonly Tag Perception = new("Attribute.Skill.Perception");

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public Entity Fox { get; private set; }

    public AttributeSystem Attributes => Game.Services.GetService<AttributeSystem>()!;

    public InputActions Actions { get; private set; } = null!;

    public HubViewModel Build()
    {
        ContentManager content = new(_folder);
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
        string json = """
            { "entities": [
                { "name": "Fox", "components": { "transform": {}, "protagonist": {},
                    "attributes": { "values": [
                        { "attribute": "Attribute.Skill.Perception", "value": 3 },
                        { "attribute": "Attribute.Skill.Stealth", "value": 4 },
                        { "attribute": "Attribute.Skill.Charisma", "value": 2 } ] } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Fox = spawned[0];
        HubViewModel hub = new(Game);
        Game.Lifecycle.Play(Game.World);
        Game.Events.Dispatch();
        return hub;
    }

    /// <summary>Opens the hub on a part of the character's abilities: 0 skills, 1 perks, 2 kinks.</summary>
    public static void Open(HubViewModel hub, int part)
    {
        hub.Open();
        hub.Root.Select(hub.Pages[1]);
        hub.SelectSection(1);
        MenuNode abilities = hub.Pages[1].Children[1];
        abilities.Select(part);
    }

    public void SetFact(string name, int value)
    {
        Game.Facts.SetFact(new Tag(name), value);
        Game.Events.Dispatch();
    }

    /// <summary>Shows the hub's view at 1920 by 1080, its focus moved by the menu's keys, laid out and settled.</summary>
    public XamlView ShowView(HubViewModel hub)
    {
        Views.Start();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", hub);
        XamlNavigation navigation = new(Actions, MenuInput.Navigate, MenuInput.Accept);
        navigation.Contexts.Add(MenuInput.HubContext);
        _view = new XamlView(content, 1920, 1080) { Navigation = navigation };
        Frame(hub);
        Frame(hub, 1);
        Frame(hub);
        return _view;
    }

    /// <summary>A frame of the game, which hands the hub its actions while it is open as the game's interface does, then of the view.</summary>
    public void Frame(HubViewModel hub, float seconds = 0)
    {
        Game.Tick(Game.Loop.FixedStep);
        if (hub.IsOpen)
        {
            hub.Read(Actions);
            hub.Update(seconds);
        }

        Game.Events.Dispatch();
        _view?.Update(_input, seconds);
        _input.EndFrame();
    }

    /// <summary>Presses the key for a frame and lets it go.</summary>
    public void Press(Silk.NET.Input.Key key, HubViewModel hub)
    {
        _input.PressKey(key);
        Frame(hub);
        _input.ReleaseKey(key);
        Frame(hub);
    }

    /// <summary>Points at the element's centre and clicks it.</summary>
    public void Click(Noesis.FrameworkElement element, HubViewModel hub)
    {
        Noesis.Point centre = Views.CentreOf(element);
        _input.MoveMouse(new Vector2(centre.X, centre.Y));
        Frame(hub);
        _input.PressButton(MouseButton.Left);
        Frame(hub);
        _input.ReleaseButton(MouseButton.Left);
        Frame(hub);
    }

    public AbilitiesTestsBuilder WithFile(string path, string json)
    {
        string fullPath = Path.Combine(_folder, path);
        string? folder = Path.GetDirectoryName(fullPath);
        Directory.CreateDirectory(folder!);
        File.WriteAllText(fullPath, json);
        return this;
    }

    public void Dispose()
    {
        _view?.Dispose();
        Game.Dispose();
        _data?.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    private static InputMap BuildMap()
    {
        InputActionDefinition navigate = new() { Id = MenuInput.Navigate };
        navigate.Bindings.Add(new InputBinding { Key = Silk.NET.Input.Key.W, Value = new Vector2(0, 1) });
        navigate.Bindings.Add(new InputBinding { Key = Silk.NET.Input.Key.A, Value = new Vector2(-1, 0) });
        navigate.Bindings.Add(new InputBinding { Key = Silk.NET.Input.Key.S, Value = new Vector2(0, -1) });
        navigate.Bindings.Add(new InputBinding { Key = Silk.NET.Input.Key.D, Value = new Vector2(1, 0) });
        InputActionDefinition accept = new() { Id = MenuInput.Accept };
        accept.Bindings.Add(new InputBinding { Key = Silk.NET.Input.Key.Enter });
        InputContext hub = new() { Id = MenuInput.HubContext, Actions = [MenuInput.Navigate, MenuInput.Accept] };
        return new InputMap { Actions = [navigate, accept], Contexts = [hub] };
    }

    private void WithSkill(string name, string picture, string description)
    {
        WithFile($"Attributes/{name}.fvdata", $$"""
            { "type": "attribute", "id": "Attribute.Skill.{{name}}", "category": "Attribute.Skill", "max": 10, "integer": true,
              "display": { "name": { "key": "Test.{{name}}", "text": "{{name}}" }, "shortDescription": { "key": "Test.{{name}}.Short", "text": "{{description}}" }, "icon": "{{picture}}" } }
            """);
    }
}
