using Arch.Core;

using FlickerVoid.Engine.Maps.Navigation;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud.Actions;
using Bleeders.Interface.Hud.Character;
using Bleeders.Interface.Hud.Minimap;
using Bleeders.Interface.Hud.Notifications;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hud;

/// <summary>
/// The HUD in its three places: the character at the top left (<see cref="CharacterPanelViewModel"/>), the notifications at the top
/// right (the minimap, the quest tracked and the latest notes) and the action area along the bottom (what the pointer is over, scan
/// mode, or the conversation).
/// </summary>
public sealed class HudViewModel
{
    private static readonly QueryDescription Protagonists = new QueryDescription().WithAll<Gameplay.Protagonist.Protagonist>();

    private readonly World _world;

    public HudViewModel(Game game)
    {
        _world = game.World;
        QuestSystem quests = game.Services.GetService<QuestSystem>()!;
        TextLocalizer localizer = game.Localization;
        InputActions? actions = game.Services.GetService<InputActions>();
        KeyHints keys = new(actions, localizer);
        Labels = new InterfaceLabels(localizer);
        Tracker = new QuestTrackerViewModel(quests, game.Events, localizer);
        Character = new CharacterPanelViewModel(game);
        MapSystem? maps = game.Services.GetService<MapSystem>();
        MinimapViewModel minimap = new(game.World, maps);
        Notifications = new NotificationAreaViewModel(game, Tracker, minimap);
        Actions = new ActionAreaViewModel(game, keys);
    }

    /// <summary>The fixed labels, in the chosen language.</summary>
    public InterfaceLabels Labels { get; }

    /// <summary>The quests followed, the latest changed first, which the hub and the menus share.</summary>
    public QuestTrackerViewModel Tracker { get; }

    public CharacterPanelViewModel Character { get; }

    public NotificationAreaViewModel Notifications { get; }

    public ActionAreaViewModel Actions { get; }

    /// <summary>
    /// Follows the frame: the protagonist, the minimap, scan mode and what the pointer is over, and the notes' time while the HUD
    /// <paramref name="shown"/> (not under a menu).
    /// </summary>
    public void Update(float seconds, Entity hovered, bool shown = true)
    {
        Entity protagonist = FindProtagonist();
        Character.Update(protagonist);
        Notifications.Minimap.Update();
        Actions.Update(hovered);
        if (shown)
        {
            Notifications.Update(seconds);
        }
    }

    /// <summary>Takes the conversation's keys while the protagonist talks; false, reading nothing, otherwise.</summary>
    public bool Read(InputActions actions)
    {
        if (!Actions.Dialogue.IsOpen)
        {
            return false;
        }

        Actions.Dialogue.Read(actions);
        return true;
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
