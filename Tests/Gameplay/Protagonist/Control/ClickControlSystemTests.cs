using System.Numerics;

using Arch.Core;

using FlickerVoid.Engine.Ai.Senses;
using FlickerVoid.Engine.Animation.Animators;
using FlickerVoid.Engine.Animation.Frames;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Interaction.Interactables;
using FlickerVoid.Engine.Interaction.Locks;
using FlickerVoid.Engine.Interaction.Toggles;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Entities;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Gameplay.World.Objects.Doors;

namespace Bleeders.Gameplay.Tests.Protagonist.Control;

public sealed class ClickControlSystemTests : IDisposable
{
    private const string Hero = """
        { "name": "Hero", "components": { "transform": { "position": [4, 0, 0] }, "protagonist": {}, "characterMover": {}, "interactor": { "reach": 1.5 },
          "inventory": {} } }
        """;

    private const string Runner = """
        { "name": "Hero", "components": { "transform": { "position": [4, 0, 0] }, "protagonist": {}, "characterMover": { "runSpeed": 5 }, "interactor": {} } }
        """;

    private const string LockedDoor = """
        { "type": "interactable", "offers": [ { "input": "Input.Use", "action": "Interaction.Action.Toggle", "display": { "name": { "key": "Test.Open", "text": "Open" } } } ] }
        """;

    private const string Door = """
        { "name": "Door", "components": { "transform": {},
          "staticBody": { "collider": { "type": "box", "size": [1, 2, 0.1], "offset": [0.5, 1, 0] } },
          "interactable": { "definition": "Door.fvdata" },
          "lock": { "key": "Key.Cellar", "consumeKey": true },
          "toggle": { "action": "Interaction.Action.Toggle" },
          "doorSwing": {} } }
        """;

    private const string KeyPickup = """
        { "type": "interactable", "offers": [ { "input": "Input.Use", "action": "Interaction.Action.PickUp", "display": { "name": { "key": "Test.Take", "text": "Take" } },
          "effects": { "effects": [ { "$type": "pickUp" } ] } } ] }
        """;

    private const string CellarKey = """{ "type": "item", "category": "Item.Key", "tags": [ "Key.Cellar" ] }""";

    private const string Key = """
        { "name": "Key", "components": { "transform": { "position": [2.5, 0, 2] },
          "staticBody": { "collider": { "type": "box", "size": [0.3, 0.1, 0.3], "offset": [0, 0.05, 0] } },
          "interactable": { "definition": "Pickup.fvdata" },
          "pickup": { "item": "CellarKey.fvdata" } } }
        """;

    private const string Talk = """
        { "type": "interactable", "offers": [ { "input": "Input.Use", "action": "Interaction.Action.Talk", "display": { "name": { "key": "Test.Talk", "text": "Talk" } },
          "effects": { "effects": [ { "$type": "startConversation" } ] } } ] }
        """;

    private const string Innkeeper = """
        { "name": "Innkeeper", "components": { "transform": { "position": [-2, 0, 0] },
          "staticBody": { "collider": { "type": "box", "size": [0.6, 1.7, 0.4], "offset": [0, 0.85, 0] } },
          "interactable": { "definition": "Talk.fvdata" },
          "dialogueParticipant": { "speaker": "Character.Innkeeper", "dialogue": "Innkeeper.fvflow" } } }
        """;

    private const string Quest = """
        { "type": "quest", "id": "Quest.Cellar", "objectives": [
          { "fact": "Quest.Cellar.FoundKey", "completeWhen": { "conditions": [ { "$type": "hasItem", "item": "CellarKey.fvdata" } ] } },
          { "fact": "Quest.Cellar.ReturnedKey" } ],
          "onCompleted": { "effects": [ { "$type": "giveMoney", "amount": 5 } ] } }
        """;

    private const string InnkeeperDialogue = """
        { "nodes": [
            { "$type": "start", "id": "start" },
            { "$type": "choice", "id": "ask", "options": [
              { "text": { "key": "Test.AnythingICanDo", "text": "Anything I can do?" }, "conditions": { "conditions": [ { "$type": "questState", "quest": "Quest.Cellar", "state": "NotStarted" } ] },
                "onChosen": { "effects": [ { "$type": "setQuestState", "quest": "Quest.Cellar", "state": "Active" } ] } },
              { "text": { "key": "Test.IFoundYourKey", "text": "I found your key." }, "conditions": { "conditions": [ { "$type": "hasItem", "item": "CellarKey.fvdata" } ] } } ] },
            { "$type": "completeObjective", "id": "returned", "objective": "Quest.Cellar.ReturnedKey" },
            { "$type": "finish", "id": "end" } ],
          "links": [ { "from": "start", "to": "ask" }, { "from": "ask", "output": "First", "to": "end" },
            { "from": "ask", "output": "Second", "to": "returned" }, { "from": "returned", "to": "end" } ] }
        """;

    private const string OpenDoor = """
        { "type": "interactable", "offers": [ { "input": "Input.Use", "action": "Interaction.Action.Toggle", "display": { "name": { "key": "Test.Open", "text": "Open" } } } ] }
        """;

    /// <summary>A door the fox's paw reaches for at its <c>Paw</c>, its handle, nested under it.</summary>
    private const string FoxDoor = """
        { "name": "Door", "components": { "transform": {},
          "staticBody": { "collider": { "type": "box", "size": [1, 2, 0.1], "offset": [0.5, 1, 0] } },
          "interactable": { "definition": "Door.fvdata" },
          "toggle": { "action": "Interaction.Action.Toggle" },
          "doorSwing": {} } },
        { "name": "Paw", "parent": "Door", "components": { "transform": { "position": [0.8, 0.45, 0.06] } } }
        """;

    private const string ForePaw = "b_RightHand_08";

    private const string Ride = """
        { "type": "interactable", "offers": [ { "input": "Input.Use", "action": "Interaction.Action.Toggle", "display": { "name": { "key": "Test.Ride", "text": "Ride" } } } ] }
        """;

    private const string Platform = """
        { "name": "Platform", "components": { "transform": { "position": [1, 0, 0] },
          "rigidBody": { "collider": { "type": "box", "size": [1.4, 0.1, 1.4], "offset": [0, 0.05, 0] }, "kinematic": true, "obstacle": false },
          "interactable": { "definition": "Ride.fvdata" },
          "toggle": { "action": "Interaction.Action.Toggle" } } }
        """;

    private readonly ClickControlSystemTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void AClickOnTheGroundWalksTheProtagonistThere()
    {
        _builder.Build();
        IReadOnlyList<Entity> spawned = _builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Hero));
        Vector3 spot = new(1, 0, 2);

        _builder.ClickAt(spawned[0], spot);
        _builder.Run(3);

        Vector3 position = _builder.Game.World.Get<Transform>(spawned[2]).Position;
        Vector3.Distance(position, spot).Should().BeLessThan(0.1f);
    }

    [Theory]
    [InlineData(false, 2.2f)]
    [InlineData(true, -1)]
    public void AClickWithShiftHeldRunsTheProtagonistThere(bool shift, float reached)
    {
        _builder.Build();
        IReadOnlyList<Entity> spawned = _builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Runner));
        if (shift)
        {
            _builder.Hold(Silk.NET.Input.Key.ShiftLeft);
        }

        _builder.Run(0.1f);
        _builder.ClickAt(spawned[0], new Vector3(-6, 0, 0));
        _builder.Run(1);

        _builder.Game.World.Get<Transform>(spawned[2]).Position.X.Should().BeApproximately(reached, 0.15f);
    }

    [Fact]
    public void AClickOnAPlatformStoodOnWalksOntoItBeforeUsingIt()
    {
        _builder.WithFile("Ride.fvdata", Ride).Build();
        IReadOnlyList<Entity> spawned = _builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Hero, Platform));
        Entity platform = spawned[3];
        _builder.Game.World.Add(platform, new UsePoint { Offset = new Vector3(0, 0.1f, 0), StandOn = true });

        _builder.ClickAt(spawned[0], new Vector3(1, 0, 0));
        _builder.Run(4);

        Vector3 position = _builder.Game.World.Get<Transform>(spawned[2]).Position;
        float fromMiddle = Vector2.Distance(new Vector2(position.X, position.Z), new Vector2(1, 0));
        fromMiddle.Should().BeLessThan(0.15f, "it stands on the platform's middle, not within reach of it");
        _builder.Game.World.Get<Toggle>(platform).Open.Should().BeTrue();
    }

    [Fact]
    public void AClickOnTheKeyPicksItUpAndAClickOnTheLockedDoorOpensItWithTheKey()
    {
        _builder.WithFile("Door.fvdata", LockedDoor).WithFile("Pickup.fvdata", KeyPickup).WithFile("CellarKey.fvdata", CellarKey).Build();
        string entities = string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Hero, Door, Key);
        IReadOnlyList<Entity> spawned = _builder.Spawn(entities);
        Entity camera = spawned[0];
        Entity hero = spawned[2];
        Entity door = spawned[3];
        Entity key = spawned[4];
        InventorySystem inventories = _builder.Game.Services.GetService<InventorySystem>()!;

        _builder.ClickAt(camera, new Vector3(2.5f, 0, 2));
        _builder.Run(2.5f);
        bool carried = inventories.FindItemWithTag(hero, new Tag("Key.Cellar")) is not null;
        _builder.ClickAt(camera, new Vector3(0.5f, 0, 0));
        _builder.Run(3);

        carried.Should().BeTrue();
        _builder.Game.World.IsAlive(key).Should().BeFalse();
        _builder.Game.World.Get<Lockable>(door).Locked.Should().BeFalse();
        _builder.Game.World.Get<Toggle>(door).Open.Should().BeTrue();
        inventories.GetStacks(hero).Should().BeEmpty("the lock consumes its key");
        Quaternion rotation = _builder.Game.World.Get<Transform>(door).Rotation;
        Vector3 across = Vector3.Transform(Vector3.UnitX, rotation);
        across.Z.Should().BeApproximately(-1, 1e-3f);
    }

    [Fact]
    public void WithoutTheKeyTheLockedDoorRattlesAndStaysShut()
    {
        _builder.WithFile("Door.fvdata", LockedDoor).Build();
        IReadOnlyList<Entity> spawned = _builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Hero, Door));
        Entity camera = spawned[0];
        Entity door = spawned[3];
        List<float> rattles = [];
        _builder.Game.Events.Handle((in ToggleBlockedEvent _) => rattles.Add(_builder.Game.World.Get<DoorHinge>(door).Rattle));
        List<NoiseEvent> noises = [];
        _builder.Game.Events.Handle((in NoiseEvent noise) => noises.Add(noise));

        _builder.ClickAt(camera, new Vector3(0.5f, 0, 0));
        _builder.Run(2.5f);

        Vector3 position = _builder.Game.World.Get<Transform>(spawned[2]).Position;
        position.X.Should().BeInRange(1.3f, 1.5f, "it stops within reach, its radius clear of the door's edge");
        _builder.Game.World.Get<Lockable>(door).Locked.Should().BeTrue();
        _builder.Game.World.Get<Toggle>(door).Open.Should().BeFalse();
        rattles.Should().ContainSingle().Which.Should().Be(DoorSwingSystem.RattleTime);
        noises.Should().ContainSingle().Which.Should().Be(new NoiseEvent(spawned[2], Vector3.Zero), "a rattling door is heard");
    }

    [Fact]
    public void TalkingToTheInnkeeperGivesTheQuestAndBringingTheKeyCompletesIt()
    {
        _builder.WithFile("Talk.fvdata", Talk).WithFile("Innkeeper.fvflow", InnkeeperDialogue).WithFile("Quests/Cellar.fvdata", Quest)
            .WithFile("Pickup.fvdata", KeyPickup).WithFile("CellarKey.fvdata", CellarKey).Build();
        string entities = string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, Hero, Innkeeper, Key);
        IReadOnlyList<Entity> spawned = _builder.Spawn(entities);
        Entity camera = spawned[0];
        Entity hero = spawned[2];
        DialogueSystem dialogue = _builder.Game.Services.GetService<DialogueSystem>()!;
        QuestSystem quests = _builder.Game.Services.GetService<QuestSystem>()!;
        InventorySystem inventories = _builder.Game.Services.GetService<InventorySystem>()!;

        _builder.ClickAt(camera, new Vector3(-2, 0, 0));
        _builder.Run(6);
        bool talking = dialogue.IsInConversation;
        Vector3 before = _builder.Game.World.Get<Transform>(hero).Position;
        _builder.ClickAt(camera, new Vector3(3, 0, 3));
        _builder.Run(1);
        Vector3 after = _builder.Game.World.Get<Transform>(hero).Position;
        dialogue.Choose(0);
        QuestState given = quests.GetState(new Tag("Quest.Cellar"));
        _builder.ClickAt(camera, new Vector3(2.5f, 0, 2));
        _builder.Run(6);
        _builder.ClickAt(camera, new Vector3(-2, 0, 0));
        _builder.Run(6);
        dialogue.Choose(1);

        talking.Should().BeTrue();
        after.Should().Be(before);
        given.Should().Be(QuestState.Active);
        quests.GetState(new Tag("Quest.Cellar")).Should().Be(QuestState.Completed);
        inventories.GetMoney(hero).Should().Be(5);
        dialogue.IsInConversation.Should().BeFalse();
    }

    [Fact]
    public void TheFoxsMachineMovesWhileItWalksAndIdlesOnceItStands()
    {
        _builder.WithFox().Build();
        IReadOnlyList<Entity> spawned = _builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, ClickControlSystemTestsBuilder.Fox));
        Entity fox = spawned[2];
        AnimationSystem animation = _builder.Game.Services.GetService<AnimationSystem>()!;
        _builder.Run(0.5f);
        string standing = animation.FindLogic(fox)?.GetState("Body") ?? "";

        _builder.ClickAt(spawned[0], new Vector3(1, 0, 0));
        _builder.Run(1);
        string walking = animation.FindLogic(fox)?.GetState("Body") ?? "";
        _builder.Run(3);

        standing.Should().Be("Idle");
        walking.Should().Be("Move");
        animation.FindLogic(fox)!.GetState("Body").Should().Be("Idle");
    }

    [Fact]
    public void TheFoxReachesForTheKeyAndTakesItAsItsPawArrives()
    {
        _builder.WithFox().WithFile("Pickup.fvdata", KeyPickup).WithFile("CellarKey.fvdata", CellarKey).Build();
        string entities = string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, ClickControlSystemTestsBuilder.Fox, Key);
        IReadOnlyList<Entity> spawned = _builder.Spawn(entities);
        Entity fox = spawned[2];
        Entity key = spawned[3];
        AnimationSystem animation = _builder.Game.Services.GetService<AnimationSystem>()!;
        _builder.Run(0.5f);

        _builder.ClickAt(spawned[0], new Vector3(2.5f, 0, 2));
        int reached = -1;
        int taken = -1;
        for (int step = 0; step < 300 && taken < 0; step++)
        {
            _builder.Step();
            if (reached < 0 && animation.FindTimeline(fox)?.Timeline.Name == UseTimelines.PickUp)
            {
                reached = step;
            }

            if (!_builder.Game.World.IsAlive(key))
            {
                taken = step;
            }
        }

        reached.Should().BePositive("the fox plays the pick up timeline once there");
        taken.Should().BePositive();
        float waited = (taken - reached) / 60f;
        waited.Should().BeApproximately(0.35f, 0.05f, "the key is taken at the timeline's use event, as the paw arrives");
        InventorySystem inventories = _builder.Game.Services.GetService<InventorySystem>()!;
        inventories.FindItemWithTag(fox, new Tag("Key.Cellar")).Should().NotBeNull();
    }

    [Fact]
    public void TheFoxsPawReachesForTheDoorsHandleAndTheDoorOpensAsItArrives()
    {
        _builder.WithFox().WithFile("Door.fvdata", OpenDoor).Build();
        string entities = string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, ClickControlSystemTestsBuilder.Fox, FoxDoor);
        IReadOnlyList<Entity> spawned = _builder.Spawn(entities);
        Entity fox = spawned[2];
        Entity door = spawned[3];
        AnimationSystem animation = _builder.Game.Services.GetService<AnimationSystem>()!;
        _builder.Run(0.5f);
        Vector3 handle = new(0.8f, 0.45f, 0.06f);

        _builder.ClickAt(spawned[0], new Vector3(0.5f, 0, 0));
        int reached = -1;
        int opened = -1;
        float startDistance = 0;
        float openDistance = 0;
        for (int step = 0; step < 300 && opened < 0; step++)
        {
            _builder.Step();
            animation.TryFindPlace(fox, ForePaw, out AnimationTarget paw).Should().BeTrue();
            float distance = Vector3.Distance(paw.Position, handle);
            if (reached < 0 && animation.FindTimeline(fox)?.Timeline.Name == UseTimelines.Door)
            {
                reached = step;
                startDistance = distance;
            }

            if (_builder.Game.World.Get<Toggle>(door).Open)
            {
                opened = step;
                openDistance = distance;
            }
        }

        reached.Should().BePositive("the fox plays the door's timeline once there");
        opened.Should().BePositive();
        float waited = (opened - reached) / 60f;
        waited.Should().BeApproximately(0.45f, 0.05f, "the door opens at the timeline's use event");
        openDistance.Should().BeLessThan(startDistance - 0.1f, "the paw reaches toward the handle");
    }

    [Fact]
    public void AClickElsewhereWhileTheFoxReachesCutsTheReachAndNothingIsTaken()
    {
        _builder.WithFox().WithFile("Pickup.fvdata", KeyPickup).WithFile("CellarKey.fvdata", CellarKey).Build();
        string entities = string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, ClickControlSystemTestsBuilder.Fox, Key);
        IReadOnlyList<Entity> spawned = _builder.Spawn(entities);
        Entity fox = spawned[2];
        Entity key = spawned[3];
        AnimationSystem animation = _builder.Game.Services.GetService<AnimationSystem>()!;
        _builder.Run(0.5f);
        _builder.ClickAt(spawned[0], new Vector3(2.5f, 0, 2));
        for (int step = 0; step < 300 && animation.FindTimeline(fox) is null; step++)
        {
            _builder.Step();
        }

        _builder.Run(0.1f);
        _builder.ClickAt(spawned[0], new Vector3(5, 0, -2));
        _builder.Run(3);

        _builder.Game.World.IsAlive(key).Should().BeTrue();
        animation.FindTimeline(fox).Should().BeNull();
    }

    [Fact]
    public void ADrunkFoxWalksWithAnotherGait()
    {
        using ClickControlSystemTestsBuilder sober = new();
        IReadOnlyList<Vector3> soberHead = WalkTheFox(sober, drunk: false);

        IReadOnlyList<Vector3> drunkHead = WalkTheFox(_builder, drunk: true);

        float most = 0;
        for (int step = 0; step < soberHead.Count; step++)
        {
            float apart = Vector3.Distance(soberHead[step], drunkHead[step]);
            most = MathF.Max(most, apart);
        }

        most.Should().BeGreaterThan(0.02f, "the drunk style sways the walk");
    }

    /// <summary>The fox's head, from where it stands, on each step of a walk of a second and a half, the fox granted the drunk status or not.</summary>
    private static List<Vector3> WalkTheFox(ClickControlSystemTestsBuilder builder, bool drunk)
    {
        builder.WithFox().Build();
        IReadOnlyList<Entity> spawned = builder.Spawn(string.Join(", ", ClickControlSystemTestsBuilder.Camera, ClickControlSystemTestsBuilder.Floor, ClickControlSystemTestsBuilder.Fox));
        Entity fox = spawned[2];
        if (drunk)
        {
            GrantedTags.Replace(builder.Game.World, fox, [], [new Tag("Status.Drunk")]);
        }

        AnimationSystem animation = builder.Game.Services.GetService<AnimationSystem>()!;
        builder.Run(0.5f);
        builder.ClickAt(spawned[0], new Vector3(0, 0, 0));
        List<Vector3> heads = [];
        for (int step = 0; step < 90; step++)
        {
            builder.Step();
            animation.TryFindPlace(fox, "b_Head_05", out AnimationTarget head);
            Vector3 position = builder.Game.World.Get<Transform>(fox).Position;
            heads.Add(head.Position - position);
        }

        return heads;
    }
}
