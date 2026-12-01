using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>An entry of the diary, when it was written (DAY 2 · 09:30), its title and its text: a place on a page, kept and filled there.</summary>
public sealed partial class DiaryEntryViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string When { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Title { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Text { get; private set; } = string.Empty;

    /// <summary>Whether it holds an entry; the places past the diary's end on its last page hold none.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; private set; }

    public void Fill(string when, string title, string text)
    {
        When = when;
        Title = title;
        Text = text;
        IsShown = true;
    }

    public void Clear()
    {
        When = string.Empty;
        Title = string.Empty;
        Text = string.Empty;
        IsShown = false;
    }
}
