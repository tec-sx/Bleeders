using System.Numerics;
using System.Text.Json;

using Arch.Core;

using FlickerVoid.Engine.Flow;
using FlickerVoid.Engine.Flow.Graphs;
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

namespace Bleeders.Interface.Tests.Hub.Inventory;

/// <summary>
/// Builds the hub over a playing game with Bleeders' gameplay and a fox carrying two mugs of ale (a picture, a price and a use called
/// Drink) and a cap it can wear, for the items' view: shown at 1920 by 1080, its focus moved by the menu's keys.
/// </summary>
internal sealed class ItemsViewTestsBuilder : IDisposable
{
    private readonly string _folder;
    private readonly InputState _input = new();
    private DataAssets? _data;
    private XamlView? _view;

    public ItemsViewTestsBuilder()
    {
        string folderName = Guid.NewGuid().ToString("N");
        _folder = Path.Combine(Path.GetTempPath(), folderName);
        Directory.CreateDirectory(_folder);
        WithFile("Items/Ale.fvdata", """
            { "type": "item", "id": "Item.Ale", "display": { "name": { "key": "Test.MugOfAle", "text": "Mug of ale" }, "icon": "Stein" },
              "category": "Item.Drink", "weight": 0.5,
              "fragments": [ { "$type": "usable", "label": { "key": "Test.Drink", "text": "Drink" } }, { "$type": "value", "basePrice": 2 } ] }
            """);
        WithFile("Items/Cap.fvdata", """
            { "type": "item", "id": "Item.Cap", "display": { "name": { "key": "Test.FlatCap", "text": "Flat cap" }, "icon": "Cap" }, "maxQuantity": 1,
              "fragments": [ { "$type": "equippable", "slots": [ "Equipment.Slot.Head" ] } ] }
            """);
        WithFile("Music/Hub.fvmusic", """{ "type": "music", "tempo": 96, "layers": [] }""");
    }

    public Game Game { get; } = new(NullLoggerFactory.Instance);

    public Entity Fox { get; private set; }

    public HubViewModel Build()
    {
        ContentManager content = new(_folder);
        Game.Localization.Load(content);
        _data = new DataAssets(content, Game.Data);
        Game.Services.AddService(_data);
        InputActions actions = Game.AddInputActions(_input);
        actions.Map = BuildMap();
        Game.AddFlow();
        FlowGraphs graphs = new(content, Game.Data);
        Game.Services.AddService(graphs);
        GameplayModule gameplay = new();
        gameplay.Add(Game);
        string json = """
            { "entities": [
                { "name": "Fox", "components": { "transform": {}, "protagonist": {}, "equipment": {},
                    "inventory": { "items": [ { "item": "Items/Ale.fvdata", "quantity": 2 }, { "item": "Items/Cap.fvdata" } ], "money": 12 } } } ] }
            """;
        SceneData scene = JsonSerializer.Deserialize(json, RuntimeJsonContext.Default.SceneData)!;
        IReadOnlyList<Entity> spawned = Game.Spawner.Spawn(scene, Game.World);
        Fox = spawned[0];
        HubViewModel hub = new(Game);
        Game.Lifecycle.Play(Game.World);
        Game.Events.Dispatch();
        return hub;
    }

    /// <summary>Shows the hub's view at 1920 by 1080, its focus moved by the menu's keys, laid out and settled.</summary>
    public XamlView ShowView(HubViewModel hub)
    {
        Views.Start();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", hub);
        InputActions actions = Game.Services.GetService<InputActions>()!;
        XamlNavigation navigation = new(actions, MenuInput.Navigate, MenuInput.Accept);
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
            InputActions actions = Game.Services.GetService<InputActions>()!;
            hub.Read(actions);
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

    public ItemsViewTestsBuilder WithFile(string path, string json)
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
