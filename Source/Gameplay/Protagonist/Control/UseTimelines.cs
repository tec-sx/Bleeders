using Arch.Core;

using FlickerVoid.Engine.Buildings;
using FlickerVoid.Engine.Interaction.Interactables;
using FlickerVoid.Engine.Interaction.Toggles;
using FlickerVoid.Engine.Inventory.Pickups;

namespace Bleeders.Gameplay.Protagonist.Control;

using World = Arch.Core.World;

/// <summary>
/// The timelines of the protagonist's setup that use what was clicked by hand: a paw reaching for a pickup, a call button or a
/// door, the use happening at the <see cref="UseEvent"/> as the paw arrives.
/// </summary>
public static class UseTimelines
{
    /// <summary>The event of a use timeline at which the protagonist uses what it reaches for.</summary>
    public const string UseEvent = "Use";

    public const string PickUp = "Use.PickUp";

    public const string Button = "Use.Button";

    public const string Door = "Use.Door";

    /// <summary>The timeline that uses the target by hand; empty for what is used another way (talked to, stood on).</summary>
    public static string Find(World world, Entity target)
    {
        if (world.Has<Pickup>(target))
        {
            return PickUp;
        }

        if (world.Has<ElevatorCall>(target))
        {
            return Button;
        }

        if (world.TryGet(target, out UsePoint use) && use.StandOn)
        {
            return "";
        }

        if (world.Has<Toggle>(target))
        {
            return Door;
        }

        return "";
    }

    /// <summary>Whether the timeline is one of the use timelines.</summary>
    public static bool IsUse(string timeline) => timeline is PickUp or Button or Door;
}
