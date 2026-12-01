using System.Collections.ObjectModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Quests;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>The journal's Quests: the active ones with their visible objectives, and the finished ones.</summary>
public sealed class QuestsViewModel : HubContent
{
    private readonly QuestSystem _quests;

    public QuestsViewModel(Game game)
        : base(game)
    {
        _quests = game.Services.GetService<QuestSystem>()!;
        game.Events.Handle((in QuestChangedEvent _) => RefreshShown());
    }

    public ObservableCollection<JournalQuestViewModel> ActiveQuests { get; } = [];

    /// <summary>Completed and failed quests.</summary>
    public ObservableCollection<JournalEntryViewModel> FinishedQuests { get; } = [];

    protected override void Refresh()
    {
        ActiveQuests.Clear();
        foreach (QuestDefinition quest in _quests.GetQuests(QuestState.Active))
        {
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
            ActiveQuests.Add(new JournalQuestViewModel(name, description, objectives));
        }

        FinishedQuests.Clear();
        AddFinished(QuestState.Completed, InterfaceTexts.Completed);
        AddFinished(QuestState.Failed, InterfaceTexts.Failed);
    }

    private void AddFinished(QuestState state, LocalizedText label)
    {
        string shown = Localizer.Get(label);
        foreach (QuestDefinition quest in _quests.GetQuests(state))
        {
            string name = DisplayNames.Of(quest, Localizer);
            FinishedQuests.Add(new JournalEntryViewModel(name, shown));
        }
    }
}
