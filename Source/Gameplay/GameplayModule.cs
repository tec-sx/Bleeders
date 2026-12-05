using Arch.Core;

using FlickerVoid.Engine.Audio;
using FlickerVoid.Engine.Audio.Mixing;
using FlickerVoid.Engine.Audio.Sounds;
using FlickerVoid.Engine.Abilities;
using FlickerVoid.Engine.Abilities.Activation;
using FlickerVoid.Engine.Ai;
using FlickerVoid.Engine.Ai.Paths;
using FlickerVoid.Engine.Ai.Senses;
using FlickerVoid.Engine.Animation;
using FlickerVoid.Engine.Animation.Frames;
using FlickerVoid.Engine.Attributes;
using FlickerVoid.Engine.Attributes.Checks;
using FlickerVoid.Engine.Buildings;
using FlickerVoid.Engine.Props;
using FlickerVoid.Engine.Foliage;
using FlickerVoid.Engine.Cameras;
using FlickerVoid.Engine.Cameras.Cutaways;
using FlickerVoid.Engine.Cameras.Directing;
using FlickerVoid.Engine.Characters;
using FlickerVoid.Engine.Dialogue;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Interaction;
using FlickerVoid.Engine.Maps;
using FlickerVoid.Engine.Maps.Navigation;
using FlickerVoid.Engine.Inventory;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Physics;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Runtime.Entities;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story;
using FlickerVoid.Engine.Story.Knowledge;
using FlickerVoid.Engine.Story.Quests;
using FlickerVoid.Engine.Vehicles;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Gameplay.Protagonist.Resources.Knowledge.Scanning;
using Bleeders.Gameplay.Protagonist.Resources.Possessions;
using Bleeders.Gameplay.Serialization;
using Bleeders.Gameplay.World.Objects.Doors;
using Bleeders.Gameplay.World.Society.Residents;

namespace Bleeders.Gameplay;

/// <summary>
/// Bleeders' gameplay: physics, point and click characters, their animation, directed cameras, sound, interaction, attributes and abilities, possessions, quests and knowledge for the protagonist,
/// conversations, vehicles built from their files, doors that keys open and lockpicks pick, residents who wander, watch and listen, maps with their markers, and outlines on what the
/// protagonist can use nearby; the input contexts of conversations and cutscenes and the walk control where input is read, and the
/// click control, the camera control and the scanner only where there is a window to click in.
/// </summary>
public sealed class GameplayModule : IGameModule
{
    public void Add(Game game)
    {
        IPhysicsSystem physics = game.AddPhysics();
        game.AddCharacters();
        AnimationSystem animation = game.AddAnimation();
        CameraDirector cameras = game.AddCameras();
        AudioSystem audio = game.AddAudio();
        game.Events.Handle((in ConversationStartedEvent _) => audio.SetMixState(MixSet.Talking, true));
        game.Events.Handle((in ConversationEndedEvent _) => audio.SetMixState(MixSet.Talking, false));
        PathSystem paths = game.AddAi();
        game.AddInteraction();
        game.AddAttributes();
        AbilitySystem abilities = game.AddAbilities();
        InventorySettings possessions = new() { KeyItemCategories = [new Tag("Item.Key")] };
        InventorySystem inventories = game.AddInventory(possessions);
        game.AddStory();
        DialogueSystem dialogue = game.AddDialogue();
        game.AddVehicles();
        game.AddBuildings();
        game.AddProps();
        game.AddFoliage();
        game.Spawner.Register("protagonist", BleedersJsonContext.Default.Protagonist);
        AddPlayer(game);
        game.Spawner.Register("doorSwing", BleedersJsonContext.Default.DoorSwing);
        game.Data.AddResolver(BleedersJsonContext.Default);
        FlowNodeTypes.Register(game.Data);
        game.Data.Register<ScanDefinition>("scan");
        game.Spawner.Register("scanner", BleedersJsonContext.Default.Scanner);
        game.Spawner.Register("scannable", BleedersJsonContext.Default.Scannable);
        game.Spawner.Register("interactableHighlight", BleedersJsonContext.Default.InteractableHighlight);

        // Keys hear a blocked door before lockpicks, and both before the door rattles.
        _ = new KeySystem(game.World, game.Events, inventories);
        CheckSystem checks = game.Services.GetService<CheckSystem>()!;
        _ = new LockpickSystem(game, abilities, checks);
        DoorSwingSystem doors = new(game);
        game.FixedSystems.Add(doors);
        InteractableHighlightSystem highlights = new(game.World);
        game.FrameSystems.Add(highlights);

        game.AddMaps(new MapSettings { WaypointMarker = "Markers/Waypoint.fvdata" });

        game.Spawner.Register("resident", BleedersJsonContext.Default.Resident);
        PerceptionSystem perception = game.Services.GetService<PerceptionSystem>()!;
        ResidentSystem residents = new(game, paths, perception, dialogue, game.Random);
        game.FixedSystems.Add(residents);

        IGameWindow? window = game.Services.GetService<IGameWindow>();
        IInputState? input = game.Services.GetService<IInputState>();
        InputActions? actions = game.Services.GetService<InputActions>();
        if (window is not null && input is not null)
        {
            CutawaySystem cutaways = game.Services.GetService<CutawaySystem>()!;
            PointerPicker picker = new(game.World, input, window, physics, cutaways);
            game.Services.AddService(picker);
            _ = new ClickControlSystem(game.World, game.Events, picker, dialogue, actions, animation);
            AddScanner(game, physics, picker);
        }

        if (actions is not null)
        {
            InputContextSystem contexts = new(game.World, actions, dialogue, cameras);
            game.FrameSystems.Add(contexts);
            WalkControlSystem walk = new(game.World, game.Events, actions, dialogue);
            game.FrameSystems.Add(walk);
            VehicleDriveSystem? vehicles = game.Services.GetService<VehicleDriveSystem>();
            DriveControlSystem drive = new(game.World, game.Events, actions, physics, dialogue, vehicles);
            game.FrameSystems.Add(drive);
        }

        if (actions is not null && window is not null && input is not null)
        {
            CameraControlSystem cameraControl = new(game.World, actions, input, window, cameras);
            game.FrameSystems.Add(cameraControl);
        }
    }

    /// <summary>Adds the scanner, which focuses what the pointer is on.</summary>
    private static void AddScanner(Game game, IPhysicsSystem physics, PointerPicker picker)
    {
        ScannerSystem scanner = new(game, physics, picker);
        game.FixedSystems.Add(scanner);
        game.Services.AddService(scanner);
    }

    /// <summary>Makes the protagonist the player that quests and knowledge apply their rules for while it is active.</summary>
    private static void AddPlayer(Game game)
    {
        QuestSystem quests = game.Services.GetService<QuestSystem>()!;
        KnowledgeSystem knowledge = game.Services.GetService<KnowledgeSystem>()!;
        game.Lifecycle.OnActivate((Entity entity, ref Protagonist.Protagonist _) =>
        {
            WorldEntityView player = new(game.World, entity);
            quests.Player = player;
            knowledge.Player = player;
        });
        game.Lifecycle.OnDeactivate((Entity entity, ref Protagonist.Protagonist _) =>
        {
            quests.Player = null;
            knowledge.Player = null;
        });
    }
}
