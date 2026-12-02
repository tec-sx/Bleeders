using System.Collections.ObjectModel;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud.Minimap;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hud.Notifications;

/// <summary>
/// The HUD's notification area at the top right: the minimap, the quest tracked (the one changed last) with its objective, and the
/// latest three notes of what just happened, the oldest first: an item the protagonist took, a quest new, updated, done or failed, a
/// save written. Each note leaves after <see cref="NoteSeconds"/> of the HUD showing. A quest is noted only when what the player
/// sees of it changes, and a load (or a new game) starts the notes anew, so the quests it puts back are no news.
/// </summary>
public sealed partial class NotificationAreaViewModel : ObservableObject
{
    public const int MaxNotes = 3;

    public const float NoteSeconds = 6;

    private static readonly QuestState[] Begun = [QuestState.Active, QuestState.Completed, QuestState.Failed];

    private readonly World _world;
    private readonly QuestSystem _quests;
    private readonly DataAssets? _data;
    private readonly QuestTrackerViewModel _tracker;
    private readonly TextLocalizer _localizer;
    private readonly Dictionary<Tag, QuestProgress> _progress = [];

    public NotificationAreaViewModel(Game game, QuestTrackerViewModel tracker, MinimapViewModel minimap)
    {
        _world = game.World;
        _quests = game.Services.GetService<QuestSystem>()!;
        _data = game.Services.GetService<DataAssets>();
        _tracker = tracker;
        _localizer = game.Localization;
        Minimap = minimap;
        tracker.Changed += ShowTracked;
        game.Events.Handle((in ItemChangedEvent e) => NoteItem(e));
        game.Events.Handle((in QuestChangedEvent e) => NoteQuest(e.Quest));
        SaveSystem? saves = game.Services.GetService<SaveSystem>();
        if (saves is not null)
        {
            saves.Saved += NoteSave;
            saves.Loaded += _ => StartAnew();
        }

        RememberQuests();
        ShowTracked();
    }

    public MinimapViewModel Minimap { get; }

    [ObservableProperty]
    public partial bool HasTracked { get; private set; }

    /// <summary>The tracked quest's name, in capitals.</summary>
    [ObservableProperty]
    public partial string TrackedName { get; private set; } = string.Empty;

    /// <summary>The tracked quest's first visible objective not done yet.</summary>
    [ObservableProperty]
    public partial string TrackedObjective { get; private set; } = string.Empty;

    /// <summary>The latest three notes, the oldest first.</summary>
    public ObservableCollection<NoteViewModel> Notes { get; } = [];

    /// <summary>Lets the notes' time go by, by the seconds the HUD showed for; a note whose time is up leaves.</summary>
    public void Update(float seconds)
    {
        for (int index = Notes.Count - 1; index >= 0; index--)
        {
            NoteViewModel note = Notes[index];
            note.Remaining -= seconds;
            if (note.Remaining <= 0)
            {
                Notes.RemoveAt(index);
            }
        }
    }

    private void ShowTracked()
    {
        HasTracked = _tracker.Quests.Count > 0;
        if (!HasTracked)
        {
            TrackedName = string.Empty;
            TrackedObjective = string.Empty;
            return;
        }

        TrackedQuestViewModel first = _tracker.Quests[0];
        TrackedName = first.Name.ToUpperInvariant();
        TrackedObjective = first.Objective;
    }

    private void NoteItem(ItemChangedEvent changed)
    {
        int taken = changed.NewQuantity - changed.OldQuantity;
        bool protagonist = _world.IsAlive(changed.Owner) && _world.Has<Gameplay.Protagonist.Protagonist>(changed.Owner);
        if (taken <= 0 || !protagonist)
        {
            return;
        }

        string name = DisplayNames.Of(changed.Item, _localizer);
        string text = name;
        if (taken > 1)
        {
            text = MenuTimes.Format(_localizer, InterfaceTexts.TakenCount, name, taken);
        }

        string verb = _localizer.Get(InterfaceTexts.Taken);
        Add(new NoteViewModel(NoteKind.Item, changed.Item.Display.Icon, text, verb));
    }

    private void NoteQuest(Tag quest)
    {
        QuestDefinition? definition = _data?.Find<QuestDefinition>(quest);
        if (definition is null)
        {
            return;
        }

        QuestProgress now = ProgressOf(definition);
        _progress.TryGetValue(quest, out QuestProgress before);
        if (now == before)
        {
            return;
        }

        _progress[quest] = now;
        LocalizedText? verb = VerbOf(before, now);
        if (verb is null)
        {
            return;
        }

        string name = DisplayNames.Of(definition, _localizer);
        string said = _localizer.Get(verb);
        Add(new NoteViewModel(NoteKind.Quest, string.Empty, name, said));
    }

    private void NoteSave(SaveMetadata save)
    {
        string text = _localizer.Get(save.Title);
        if (text.Length == 0)
        {
            text = _localizer.Get(InterfaceTexts.SavedGame);
        }

        string verb = _localizer.Get(InterfaceTexts.Saved);
        Add(new NoteViewModel(NoteKind.Save, string.Empty, text, verb));
    }

    private void StartAnew()
    {
        Notes.Clear();
        RememberQuests();
    }

    private void Add(NoteViewModel note)
    {
        note.Remaining = NoteSeconds;
        Notes.Add(note);
        while (Notes.Count > MaxNotes)
        {
            Notes.RemoveAt(0);
        }
    }

    /// <summary>Remembers where every begun quest stands, so only what changes after is noted.</summary>
    private void RememberQuests()
    {
        _progress.Clear();
        foreach (QuestState state in Begun)
        {
            foreach (QuestDefinition quest in _quests.GetQuests(state))
            {
                _progress[quest.Id] = ProgressOf(quest);
            }
        }
    }

    private static LocalizedText? VerbOf(QuestProgress before, QuestProgress now)
    {
        switch (now.State)
        {
            case QuestState.Completed:
                return InterfaceTexts.Done;
            case QuestState.Failed:
                return InterfaceTexts.Lost;
            case QuestState.Active when before.State != QuestState.Active:
                return InterfaceTexts.Started;
            case QuestState.Active:
                return InterfaceTexts.Updated;
            default:
                return null;
        }
    }

    /// <summary>The quest's state and which of its objectives are done, one bit each in order.</summary>
    private QuestProgress ProgressOf(QuestDefinition quest)
    {
        QuestState state = _quests.GetState(quest.Id);
        ulong done = 0;
        int count = Math.Min(quest.Objectives.Count, 64);
        for (int index = 0; index < count; index++)
        {
            if (_quests.IsObjectiveComplete(quest.Objectives[index].Fact))
            {
                done |= 1UL << index;
            }
        }

        return new QuestProgress(state, done);
    }

    private readonly record struct QuestProgress(QuestState State, ulong Done);
}
