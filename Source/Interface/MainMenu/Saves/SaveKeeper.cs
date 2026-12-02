using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Runtime.Scenes;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.MainMenu.Flow;

namespace Bleeders.Interface.MainMenu.Saves;

/// <summary>
/// The game's own part in its saves: it tells each save what it is about as it is written, the quest followed first and where (a
/// stand-in until places are named), and writes the automatic save, the checkpoint, on arriving in a scene other than the title
/// unless a load brought the game there, as soon as nothing holds saving off.
/// </summary>
public sealed class SaveKeeper
{
    private readonly SaveSystem? _saves;
    private readonly QuestTrackerViewModel? _tracker;
    private bool _loading;

    public SaveKeeper(Game game, QuestTrackerViewModel? tracker)
    {
        _saves = game.Services.GetService<SaveSystem>();
        _tracker = tracker;
        if (_saves is null)
        {
            return;
        }

        _saves.Describing += Describe;
        _saves.Loading += save => _loading = save.Metadata.Slot.Length > 0;
        _saves.Loaded += _ => _loading = false;
        SceneTravel? travel = game.Services.GetService<SceneTravel>();
        if (travel is not null)
        {
            travel.Arrived += HandleArrived;
        }
    }

    /// <summary>Whether the automatic save waits to be written.</summary>
    public bool IsWaiting { get; private set; }

    /// <summary>Writes the automatic save once it waits and nothing holds saving off; the game's interface calls it each frame.</summary>
    public void Update()
    {
        if (IsWaiting && _saves is { CanSave: true } saves)
        {
            IsWaiting = false;
            saves.SaveCheckpoint();
        }
    }

    /// <summary>The quest's name, or the leaf of its id as written when it has none.</summary>
    private static LocalizedText NameOf(QuestDefinition quest)
    {
        if (!quest.Display.Name.IsEmpty)
        {
            return quest.Display.Name;
        }

        string leaf = DisplayNames.Leaf(quest.Id);
        return new LocalizedText(string.Empty, leaf);
    }

    private void HandleArrived(string scene)
    {
        IsWaiting = scene != GameFlow.TitleScene && !_loading;
    }

    private void Describe(SaveMetadata save)
    {
        if (_tracker?.First is not { } quest)
        {
            save.Title = Samples.PlaceName;
            save.Line = Samples.PlaceLine;
            return;
        }

        save.Title = NameOf(quest);
        save.Line = Samples.SavePlace;
    }
}
