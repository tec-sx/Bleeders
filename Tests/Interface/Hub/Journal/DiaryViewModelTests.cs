using Bleeders.Interface.Hub.Journal;

namespace Bleeders.Interface.Tests.Hub.Journal;

public sealed class DiaryViewModelTests : IDisposable
{
    private readonly DiaryViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheLatestEntriesFirstThreeToAPage()
    {
        _builder.WithEntry(1, 18, 5, "Arrival").WithEntry(1, 18, 40, "Cellar").WithEntry(2, 9, 30, "Morning").WithEntry(1, 19, 15, "Ale");

        DiaryViewModel diary = _builder.Build();

        diary.Entries.Select(entry => entry.When).Should().Equal("DAY 2  ·  09:30", "DAY 1  ·  19:15", "DAY 1  ·  18:40");
        diary.Entries.Select(entry => entry.Title).Should().Equal("MORNING", "ALE", "CELLAR");
        diary.Entries[0].Text.Should().Be("Morning happened.");
        diary.Pages.Text.Should().Be("1  /  2");
        diary.Pages.HasPages.Should().BeTrue();
        diary.IsEmpty.Should().BeFalse();
    }

    [Fact]
    public void TheArrowsGoRoundThePagesKeepingThePlaces()
    {
        _builder.WithEntry(1, 18, 5, "Arrival").WithEntry(1, 18, 40, "Cellar").WithEntry(2, 9, 30, "Morning").WithEntry(1, 19, 15, "Ale");
        DiaryViewModel diary = _builder.Build();
        DiaryEntryViewModel first = diary.Entries[0];

        diary.Pages.NextCommand.Execute(null);
        string[] second = [.. diary.Entries.Select(entry => entry.Title)];
        bool[] shown = [.. diary.Entries.Select(entry => entry.IsShown)];
        diary.Pages.NextCommand.Execute(null);
        string roundAgain = diary.Entries[0].Title;
        diary.Pages.PreviousCommand.Execute(null);

        second.Should().Equal("ARRIVAL", string.Empty, string.Empty);
        shown.Should().Equal(true, false, false);
        roundAgain.Should().Be("MORNING", "the page after the last is the first");
        diary.Pages.Text.Should().Be("2  /  2", "the page before the first is the last");
        diary.Entries[0].Should().BeSameAs(first, "the places are kept and filled in place");
    }

    [Fact]
    public void SaysNothingIsWrittenWithoutEntries()
    {
        DiaryViewModel diary = _builder.Build();

        diary.IsEmpty.Should().BeTrue();
        diary.Entries.Should().OnlyContain(entry => !entry.IsShown);
        diary.Pages.HasPages.Should().BeFalse();
        diary.Pages.NextCommand.CanExecute(null).Should().BeFalse();
        diary.Pages.Text.Should().Be("1  /  1");
    }
}
