using System.Collections.ObjectModel;

using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Knowledge;
using Bleeders.Interface.Hub.Journal;

namespace Bleeders.Interface.Hub.Character;

/// <summary>The character's Memory: what the protagonist knows, each topic with what it knows of it, as of when it shows.</summary>
public sealed class MemoryViewModel : HubContent
{
    private readonly KnowledgeSystem _knowledge;

    public MemoryViewModel(Game game)
        : base(game)
    {
        _knowledge = game.Services.GetService<KnowledgeSystem>()!;
    }

    public ObservableCollection<JournalEntryViewModel> Knowledge { get; } = [];

    protected override void Refresh()
    {
        Knowledge.Clear();
        foreach (KnowledgeDefinition known in _knowledge.GetKnown())
        {
            string name = DisplayNames.Of(known, Localizer);
            string description = Localizer.Get(known.Display.ShortDescription);
            Knowledge.Add(new JournalEntryViewModel(name, description));
        }
    }
}
