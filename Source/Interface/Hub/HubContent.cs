using Arch.Core;

using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub;

/// <summary>
/// A section or part of the hub: the protagonist's state, filled when it shows, kept up while it shows by the events of what it
/// shows (<see cref="RefreshFor"/>), and again in a new language.
/// </summary>
public abstract class HubContent : MenuContent
{
    private static readonly QueryDescription Protagonists = new QueryDescription().WithAll<Gameplay.Protagonist.Protagonist>();

    private readonly World _world;

    protected HubContent(Game game)
    {
        _world = game.World;
        Localizer = game.Localization;
        Labels = new InterfaceLabels(Localizer);
        Localizer.Changed += RefreshShown;
    }

    public InterfaceLabels Labels { get; }

    /// <summary>Whose state it shows while it shows; <see cref="Entity.Null"/> otherwise.</summary>
    protected Entity Owner { get; private set; } = Entity.Null;

    protected TextLocalizer Localizer { get; }

    protected override void Shown() => Owner = FindProtagonist();

    protected override void Hidden() => Owner = Entity.Null;

    /// <summary>Refreshes for a change to <paramref name="changed"/> when it shows its state.</summary>
    protected void RefreshFor(Entity changed)
    {
        if (IsShown && changed == Owner)
        {
            Refresh();
        }
    }

    private Entity FindProtagonist()
    {
        Entity found = Entity.Null;
        _world.Query(in Protagonists, (Entity entity) =>
        {
            if (found == Entity.Null)
            {
                found = entity;
            }
        });
        return found;
    }
}
