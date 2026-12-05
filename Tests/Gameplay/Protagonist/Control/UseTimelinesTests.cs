using System.Numerics;

using FlickerVoid.Engine.Buildings;
using FlickerVoid.Engine.Interaction.Interactables;
using FlickerVoid.Engine.Interaction.Toggles;
using FlickerVoid.Engine.Inventory.Pickups;
using FlickerVoid.Engine.Runtime.Components;
using Bleeders.Gameplay.Protagonist.Control;

namespace Bleeders.Gameplay.Tests.Protagonist.Control;

public sealed class UseTimelinesTests : IDisposable
{
    private readonly UseTimelinesTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void APickupIsPickedUpByHand()
    {
        _builder.With(new Pickup()).With(new Toggle());

        UseTimelines.Find(_builder.World, _builder.Target).Should().Be(UseTimelines.PickUp);
    }

    [Fact]
    public void ACallButtonIsPressed()
    {
        _builder.With(new ElevatorCall()).With(new Toggle()).With(new UsePoint());

        UseTimelines.Find(_builder.World, _builder.Target).Should().Be(UseTimelines.Button);
    }

    [Fact]
    public void ADoorIsPushedByItsHandle()
    {
        _builder.With(new Toggle());

        UseTimelines.Find(_builder.World, _builder.Target).Should().Be(UseTimelines.Door);
    }

    [Fact]
    public void APlatformStoodOnIsNotUsedByHand()
    {
        _builder.With(new Toggle()).With(new UsePoint { Offset = Vector3.UnitY, StandOn = true });

        UseTimelines.Find(_builder.World, _builder.Target).Should().BeEmpty();
    }

    [Fact]
    public void WhoIsTalkedToIsNotUsedByHand()
    {
        _builder.With(new Transform());

        UseTimelines.Find(_builder.World, _builder.Target).Should().BeEmpty();
    }
}
