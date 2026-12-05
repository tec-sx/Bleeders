using System.Numerics;

using Arch.Core;

using FlickerVoid.Engine.Animation.Frames;
using FlickerVoid.Engine.Animation.Timelines;
using FlickerVoid.Engine.Interaction.Interactors;
using FlickerVoid.Engine.Characters.Movement;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Interaction.Interactables;
using FlickerVoid.Engine.Physics;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Components;
using FlickerVoid.Engine.Runtime.Events;

namespace Bleeders.Gameplay.Protagonist.Control;

using World = Arch.Core.World;

/// <summary>
/// Point and click: a press of <see cref="Use"/> walks the protagonist to where the mouse points, or, on an interactable, focuses it,
/// walks within reach (onto it when it is used standing on it, such as an elevator's platform) and uses it, running there while
/// <see cref="WalkControlSystem.Run"/> is held. A protagonist its setup animates uses a pickup, a call button or a door by hand: it
/// turns to it and plays the use's timeline (<see cref="UseTimelines"/>), using it at the timeline's use event as the paw arrives,
/// or as the timeline ends without one; a click before then cuts the reach short and nothing is used. While the protagonist talks,
/// clicks belong to the conversation and walk nowhere, and while it drives it stays in its seat.
/// </summary>
public sealed class ClickControlSystem
{
    public static readonly Tag Use = new("Input.Use");

    /// <summary>How far into its reach the protagonist walks before using something, so small misses still reach it.</summary>
    public const float ApproachFraction = 0.75f;

    private readonly World _world;
    private readonly EventBus _events;
    private readonly PointerPicker _picker;
    private readonly DialogueSystem _dialogue;
    private readonly InputActions? _actions;
    private readonly AnimationSystem? _animation;
    private Entity _pending = Entity.Null;
    private Entity _using = Entity.Null;

    public ClickControlSystem(World world, EventBus events, PointerPicker picker, DialogueSystem dialogue, InputActions? actions, AnimationSystem? animation = null)
    {
        _world = world;
        _events = events;
        _picker = picker;
        _dialogue = dialogue;
        _actions = actions;
        _animation = animation;
        events.Handle((in InputActionEvent action) => HandleInput(action));
        events.Handle((in ArrivedEvent arrived) => HandleArrived(arrived.Character));
        events.Handle((in AnimationEvent passed) => HandleAnimation(passed));
    }

    private void HandleInput(in InputActionEvent action)
    {
        if (action.Action != Use || action.Phase != InputPhase.Pressed || _dialogue.IsInConversation)
        {
            return;
        }

        if (!Player.TryFind(_world, out Player player) || !_picker.TryPick(out RayHit hit))
        {
            return;
        }

        Entity protagonist = player.Entity;
        if (_world.Has<Driving>(protagonist))
        {
            return;
        }

        StopUsing(protagonist);
        bool run = _actions is not null && _actions.IsDown(WalkControlSystem.Run);
        if (_world.Has<ActiveInteractable>(hit.Entity))
        {
            _events.Send(new FocusCommand(protagonist, hit.Entity));
            _pending = hit.Entity;
            Approach(player, hit.Entity, run);
            return;
        }

        _pending = Entity.Null;
        _events.Send(new FocusCommand(protagonist, Entity.Null));
        _events.Send(new MoveCommand(protagonist, hit.Point, Run: run));
    }

    private void HandleArrived(Entity character)
    {
        if (_pending == Entity.Null || !Player.Is(_world, character))
        {
            return;
        }

        Entity target = _pending;
        _pending = Entity.Null;
        string timeline = UseTimelines.Find(_world, target);
        if (timeline.Length == 0 || _animation is null || _animation.FindInstance(character) is null)
        {
            PressUse(character);
            return;
        }

        Vector3 usePoint = InteractionSystem.GetUsePoint(_world, target);
        _events.Send(new FaceCommand(character, usePoint));
        _using = character;
        TimelineWait ended = new(this, () => FinishUse(character));
        _animation.PlayTimeline(character, timeline, target, wait: ended);
    }

    /// <summary>Uses what the protagonist reaches for as its use timeline passes the use event.</summary>
    private void HandleAnimation(in AnimationEvent passed)
    {
        if (passed.Name == UseTimelines.UseEvent && UseTimelines.IsUse(passed.Clip))
        {
            FinishUse(passed.Character);
        }
    }

    /// <summary>Uses what the character reaches for, once: at its use timeline's use event, or as the timeline ends or is refused.</summary>
    private void FinishUse(Entity character)
    {
        if (_using == Entity.Null || _using != character)
        {
            return;
        }

        _using = Entity.Null;
        if (_world.IsAlive(character))
        {
            PressUse(character);
        }
    }

    private void PressUse(Entity character) => _events.Send(new InteractionInput(character, Use, InputPhase.Pressed));

    /// <summary>Forgets a use by hand that hasn't happened and cuts short the use timeline the protagonist plays, for a new click.</summary>
    private void StopUsing(Entity protagonist)
    {
        if (_animation is null)
        {
            return;
        }

        _using = Entity.Null;
        _animation.CancelTimelineWaits(this);
        string playing = _animation.FindTimeline(protagonist)?.Timeline.Name ?? "";
        if (UseTimelines.IsUse(playing))
        {
            _animation.CutTimeline(protagonist);
        }
    }

    /// <summary>Walks or runs within reach of the target, or onto it when it is used standing on it, or uses it at once when already there.</summary>
    private void Approach(Player player, Entity target, bool run)
    {
        Entity protagonist = player.Entity;
        Vector3 position = player.Transform.Position;
        Vector3 targetPosition = InteractionSystem.GetUsePoint(_world, target);
        if (_world.TryGet(target, out UsePoint use) && use.StandOn)
        {
            _events.Send(new MoveCommand(protagonist, targetPosition, Onto: true, Run: run));
            return;
        }

        float reach = player.Interactor.Reach;
        Vector3 away = position - targetPosition;
        away.Y = 0;
        float distance = away.Length();
        float standOff = reach * ApproachFraction;
        if (distance <= standOff)
        {
            _events.Send(new StopCommand(protagonist));
            HandleArrived(protagonist);
            return;
        }

        Vector3 direction = away / distance;
        Vector3 stand = targetPosition + (direction * standOff);
        stand.Y = position.Y;
        _events.Send(new MoveCommand(protagonist, stand, Run: run));
    }
}
