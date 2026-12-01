using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>
/// The journal's Quests: the active ones with their visible objectives, the one tracked (the HUD's first) first and marked, three to
/// a page, and the completed and failed ones, six to a page.
/// </summary>
public sealed partial class QuestsViewModel : HubContent
{
    public const int ActivePerPage = 3;

    public const int FinishedPerPage = 6;

    private readonly QuestSystem _quests;
    private readonly QuestTrackerViewModel? _tracker;
    private readonly List<QuestDefinition> _active = [];
    private readonly List<(QuestDefinition Quest, string State)> _finished = [];

    /// <summary>Makes the quests; the tracker, when given, tells which quest is tracked.</summary>
    public QuestsViewModel(Game game, QuestTrackerViewModel? tracker = null)
        : base(game)
    {
        _quests = game.Services.GetService<QuestSystem>()!;
        _tracker = tracker;
        ActivePages = new PagerViewModel(ActivePerPage, Localizer, FillActive);
        FinishedPages = new PagerViewModel(FinishedPerPage, Localizer, FillFinished);
        ActiveQuests = [new JournalQuestViewModel(), new JournalQuestViewModel(), new JournalQuestViewModel()];
        List<JournalEntryViewModel> finished = [];
        for (int place = 0; place < FinishedPerPage; place++)
        {
            finished.Add(new JournalEntryViewModel());
        }

        FinishedQuests = finished;
        game.Events.Handle((in QuestChangedEvent _) => RefreshShown());
    }

    /// <summary>The three places of the active quests' page shown.</summary>
    public IReadOnlyList<JournalQuestViewModel> ActiveQuests { get; }

    /// <summary>The six places of the completed and failed quests' page shown.</summary>
    public IReadOnlyList<JournalEntryViewModel> FinishedQuests { get; }

    public PagerViewModel ActivePages { get; }

    public PagerViewModel FinishedPages { get; }

    /// <summary>Whether no quest is active.</summary>
    [ObservableProperty]
    public partial bool HasNoActive { get; private set; }

    /// <summary>Whether no quest has ended.</summary>
    [ObservableProperty]
    public partial bool HasNoFinished { get; private set; }

    protected override void Refresh()
    {
        _active.Clear();
        _active.AddRange(_quests.GetQuests(QuestState.Active));
        if (_tracker?.First is { } tracked && _active.Remove(tracked))
        {
            _active.Insert(0, tracked);
        }

        _finished.Clear();
        AddFinished(QuestState.Completed, Localizer.Get(InterfaceTexts.Completed));
        AddFinished(QuestState.Failed, Localizer.Get(InterfaceTexts.Failed));
        HasNoActive = _active.Count == 0;
        HasNoFinished = _finished.Count == 0;
        ActivePages.SetItems(_active.Count);
        FinishedPages.SetItems(_finished.Count);
        FillActive();
        FillFinished();
    }

    private void AddFinished(QuestState state, string shown)
    {
        foreach (QuestDefinition quest in _quests.GetQuests(state))
        {
            _finished.Add((quest, shown));
        }
    }

    private void FillActive()
    {
        for (int place = 0; place < ActiveQuests.Count; place++)
        {
            JournalQuestViewModel shown = ActiveQuests[place];
            int index = ActivePages.First + place;
            if (index >= _active.Count)
            {
                shown.Clear();
                continue;
            }

            QuestDefinition quest = _active[index];
            List<string> objectives = [];
            foreach (QuestObjective objective in quest.Objectives)
            {
                if (_quests.IsObjectiveVisible(objective))
                {
                    objectives.Add(Localizer.Get(objective.Description));
                }
            }

            string name = DisplayNames.Of(quest, Localizer);
            string description = Localizer.Get(quest.Display.ShortDescription);
            bool tracked = quest == _tracker?.First;
            shown.Fill(name, description, objectives, tracked);
        }
    }

    private void FillFinished()
    {
        for (int place = 0; place < FinishedQuests.Count; place++)
        {
            JournalEntryViewModel shown = FinishedQuests[place];
            int index = FinishedPages.First + place;
            if (index >= _finished.Count)
            {
                shown.Clear();
                continue;
            }

            (QuestDefinition quest, string state) = _finished[index];
            string name = DisplayNames.Of(quest, Localizer);
            shown.Fill(name, state);
        }
    }
}
