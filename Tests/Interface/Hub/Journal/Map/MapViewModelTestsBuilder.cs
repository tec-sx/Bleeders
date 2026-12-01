using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Maps.Navigation;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Content;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Runtime.Serialization;
using FlickerVoid.Engine.Story.Quests;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Gameplay;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Journal.Map;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging.Abstractions;

using MouseButton = Silk.NET.Input.MouseButton;

namespace Bleeders.Interface.Tests.Hub.Journal.Map;

/// <summary>
/// Builds the journal's map over a playing game with Bleeders' gameplay: the street's map, 64 by 40 metres from (-32, -20), with three
/// storeys (Upper above 2.5 metres, Ground and Cellar below -1), the protagonist as its navigator, a place (the shack), a person (the
/// innkeeper), an objective shown while the cellar quest is active (the cellar door) and a place in the cellar, the game's waypoint
/// marker, and a quest tracker. Its view is the hub's, shown at 1920 by 1080.
/// </summary>
internal sealed class MapViewModelTestsBuilder : IDisposable
{
    private readonly string _folder;
    private readonly InputState _input = new();
    private DataAssets? _data;
    private XamlView? _view;
    private Vector3 _player = new(3, 0, 0);
    private bool _withMap = true;

    public MapViewModelTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        Directory.CreateDirectory(_folder);
        WithFile("Markers/Place.fvdata", """
            { "type": "marker", "id": "Marker.Place", "display": { "name": { "key": "Test.APlace", "text": "A place" } },
              "tags": [ "Marker.Category.Places" ], "fragments": [ { "$type": "worldMap" } ] }
            """);
        WithFile("Markers/Person.fvdata", """
            { "type": "marker", "id": "Marker.Person", "tags": [ "Marker.Category.People" ], "fragments": [ { "$type": "worldMap" } ] }
            """);
        WithFile("Markers/Objective.fvdata", """
            { "type": "marker", "id": "Marker.Objective", "tags": [ "Marker.Category.Quest" ], "priority": 2,
              "visibleWhen": { "conditions": [ { "$type": "questState", "quest": "Quest.Cellar", "state": "Active" } ] },
              "fragments": [ { "$type": "worldMap" } ] }
            """);
        WithFile("Markers/Waypoint.fvdata", """
            { "type": "marker", "id": "Marker.Waypoint", "display": { "name": { "key": "Test.Waypoint", "text": "Waypoint" } }, "priority": 3,
              "fragments": [ { "$type": "worldMap" } ] }
            """);
        WithFile("Quests/Cellar.fvdata", """
            { "type": "quest", "id": "Quest.Cellar", "display": { "name": { "key": "Test.TheCellarKey", "text": "The cellar key" } },
              "objectives": [ { "fact": "Quest.Cellar.FoundKey", "description": { "key": "Test.FindTheCellarKey", "text": "Find the cellar key" } } ] }
            """);
        WithFile("Music/Hub.fvmusic", """{ "type": "music", "tempo": 96, "layers": [] }""");
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public MapSystem Maps => Game.Services.GetService<MapSystem>()!;

    public Entity Protagonist { get; private set; }

    public InputActions Actions { get; private set; } = null!;

    /// <summary>Puts the player somewhere else than in the Gilded Fox at (3, 0, 0).</summary>
    public MapViewModelTestsBuilder WithPlayerAt(Vector3 position)
    {
        _player = position;
        return this;
    }

    /// <summary>Leaves the street's map out, so there is no map at all.</summary>
    public MapViewModelTestsBuilder WithoutAMap()
    {
        _withMap = false;
        return this;
    }

    public HubViewModel Build()
    {
        if (_withMap)
        {
            WithFile("Maps/Street.fvdata", """
                { "type": "map", "id": "Map.Street", "display": { "name": { "key": "Test.TheStreet", "text": "The street" } },
                  "layers": [
                    { "name": "Upper", "displayName": { "key": "Test.Upper", "text": "Upper" }, "min": [-32, -20], "max": [32, 20], "limitHeight": true, "minHeight": 2.5, "maxHeight": 12 },
                    { "name": "Ground", "displayName": { "key": "Test.Ground", "text": "Ground" }, "min": [-32, -20], "max": [32, 20] },
                    { "name": "Cellar", "displayName": { "key": "Test.Cellar", "text": "Cellar" }, "min": [-32, -20], "max": [32, 20], "limitHeight": true, "minHeight": -6, "maxHeight": -1 } ] }
                """);
        }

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
        string json = $$"""
            { "entities": [
                { "name": "Fox", "components": { "transform": { "position": [{{_player.X}}, {{_player.Y}}, {{_player.Z}}] }, "protagonist": {}, "navigator": {} } },
                { "name": "Shack", "components": { "transform": { "position": [-14, 0, 0] },
                    "mapMarker": { "definition": "Markers/Place.fvdata", "label": { "key": "Test.TheShack", "text": "The shack" } } } },
                { "name": "Innkeeper", "components": { "transform": { "position": [0, 0, 0] },
                    "mapMarker": { "definition": "Markers/Person.fvdata", "label": { "key": "Test.Innkeeper", "text": "Innkeeper" } } } },
                { "name": "Door", "components": { "transform": { "position": [3, 0, -4] },
                    "mapMarker": { "definition": "Markers/Objective.fvdata", "label": { "key": "Test.CellarDoor", "text": "Cellar door" } } } },
                { "name": "Wine Cellar", "components": { "transform": { "position": [-14, -3, 0] },
                    "mapMarker": { "definition": "Markers/Place.fvdata", "label": { "key": "Test.TheWineCellar", "text": "The wine cellar" } } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Protagonist = spawned[0];
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        QuestTrackerViewModel tracker = new(quests, Game.Events, Game.Localization);
        HubViewModel hub = new(Game, tracker);
        Game.Lifecycle.Play(Game.World);
        Game.Events.Dispatch();
        return hub;
    }

    /// <summary>Opens the hub on the journal's map and gives it.</summary>
    public static MapViewModel Open(HubViewModel hub)
    {
        hub.Open();
        hub.Root.Select(hub.Pages[2]);
        hub.SelectSection(1);
        return hub.Map;
    }

    /// <summary>The marker shown with the name.</summary>
    public static MapMarkerViewModel Marker(MapViewModel map, string name) => map.Markers.Single(marker => marker.Name == name);

    public static MapStoreyViewModel Storey(MapViewModel map, string name) => map.Storeys.Single(storey => storey.Name == name);

    /// <summary>The button the view shows for the marker.</summary>
    public static Noesis.RadioButton Button(XamlView view, MapMarkerViewModel marker) =>
        Views.Find<Noesis.RadioButton>(view.Content, button => button.DataContext == marker);

    /// <summary>A part of a control's template, by its name.</summary>
    public static Noesis.FrameworkElement Part(Noesis.Control control, string name) => (Noesis.FrameworkElement)control.Template.FindName(name, control);

    public void StartQuest(string id)
    {
        QuestSystem quests = Game.Services.GetService<QuestSystem>()!;
        quests.Start(new Tag(id));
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
        Click(centre, hub);
    }

    /// <summary>Points at a point of the view and clicks it.</summary>
    public void Click(Noesis.Point point, HubViewModel hub)
    {
        _input.MoveMouse(new Vector2(point.X, point.Y));
        Frame(hub);
        _input.PressButton(MouseButton.Left);
        Frame(hub);
        _input.ReleaseButton(MouseButton.Left);
        Frame(hub);
    }

    /// <summary>Drags with the left button from one point of the view to another.</summary>
    public void Drag(Vector2 from, Vector2 to, HubViewModel hub)
    {
        _input.MoveMouse(from);
        Frame(hub);
        _input.PressButton(MouseButton.Left);
        Frame(hub);
        _input.MoveMouse(to);
        Frame(hub);
        _input.ReleaseButton(MouseButton.Left);
        Frame(hub);
    }

    public MapViewModelTestsBuilder WithFile(string path, string json)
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
}
