using System.Globalization;

using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>The journal's Diary: what happened, day by day, the latest first, three entries to a page; stand-in entries until the game writes them.</summary>
public sealed class DiaryViewModel : HubContent
{
    public const int EntriesPerPage = 3;

    private readonly List<DiaryEntrySample> _entries;

    public DiaryViewModel(Game game, IReadOnlyList<DiaryEntrySample> entries)
        : base(game)
    {
        _entries = [.. entries.OrderByDescending(entry => entry.Day).ThenByDescending(entry => entry.At)];
        Pages = new PagerViewModel(EntriesPerPage, Localizer, FillPage);
        Entries = [new DiaryEntryViewModel(), new DiaryEntryViewModel(), new DiaryEntryViewModel()];
    }

    /// <summary>The three places of the page shown.</summary>
    public IReadOnlyList<DiaryEntryViewModel> Entries { get; }

    public PagerViewModel Pages { get; }

    /// <summary>Whether nothing is written yet.</summary>
    public bool IsEmpty => _entries.Count == 0;

    protected override void Refresh()
    {
        Pages.SetItems(_entries.Count);
        FillPage();
    }

    private void FillPage()
    {
        for (int place = 0; place < Entries.Count; place++)
        {
            DiaryEntryViewModel shown = Entries[place];
            int index = Pages.First + place;
            if (index >= _entries.Count)
            {
                shown.Clear();
                continue;
            }

            DiaryEntrySample entry = _entries[index];
            string time = entry.At.ToString("HH:mm", CultureInfo.InvariantCulture);
            string when = MenuTimes.Format(Localizer, InterfaceTexts.DiaryWhen, entry.Day, time);
            string title = Localizer.Get(entry.Title);
            string text = Localizer.Get(entry.Text);
            shown.Fill(when, title.ToUpperInvariant(), text);
        }
    }
}
