using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Story.Knowledge;
using Bleeders.Interface.Hub.Journal;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Character;

/// <summary>The character's Memory: what the protagonist knows, each topic with what it knows of it, six to a page, as of when it shows.</summary>
public sealed partial class MemoryViewModel : HubContent
{
    public const int TopicsPerPage = 6;

    private readonly KnowledgeSystem _knowledge;
    private readonly List<KnowledgeDefinition> _known = [];

    public MemoryViewModel(Game game)
        : base(game)
    {
        _knowledge = game.Services.GetService<KnowledgeSystem>()!;
        Pages = new PagerViewModel(TopicsPerPage, Localizer, FillPage);
        List<JournalEntryViewModel> places = [];
        for (int place = 0; place < TopicsPerPage; place++)
        {
            places.Add(new JournalEntryViewModel());
        }

        Knowledge = places;
    }

    /// <summary>The six places of the page shown.</summary>
    public IReadOnlyList<JournalEntryViewModel> Knowledge { get; }

    public PagerViewModel Pages { get; }

    /// <summary>Whether nothing is known yet.</summary>
    [ObservableProperty]
    public partial bool IsEmpty { get; private set; }

    protected override void Refresh()
    {
        _known.Clear();
        _known.AddRange(_knowledge.GetKnown());
        IsEmpty = _known.Count == 0;
        Pages.SetItems(_known.Count);
        FillPage();
    }

    private void FillPage()
    {
        for (int place = 0; place < Knowledge.Count; place++)
        {
            JournalEntryViewModel shown = Knowledge[place];
            int index = Pages.First + place;
            if (index >= _known.Count)
            {
                shown.Clear();
                continue;
            }

            KnowledgeDefinition known = _known[index];
            string name = DisplayNames.Of(known, Localizer);
            string description = Localizer.Get(known.Display.ShortDescription);
            shown.Fill(name, description);
        }
    }
}
