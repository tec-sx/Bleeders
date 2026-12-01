using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>A quest in the journal with the objectives it shows and whether it is the one tracked: a place on a page, kept and filled there.</summary>
public sealed partial class JournalQuestViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; private set; } = string.Empty;

    /// <summary>Whether it is the quest followed, the one the HUD shows first.</summary>
    [ObservableProperty]
    public partial bool IsTracked { get; private set; }

    /// <summary>Whether it holds a quest; the places past the list's end on its last page hold none.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; private set; }

    public ObservableCollection<string> Objectives { get; } = [];

    public void Fill(string name, string description, IReadOnlyList<string> objectives, bool tracked)
    {
        Name = name;
        Description = description;
        IsTracked = tracked;
        Objectives.Clear();
        foreach (string objective in objectives)
        {
            Objectives.Add(objective);
        }

        IsShown = true;
    }

    public void Clear()
    {
        Name = string.Empty;
        Description = string.Empty;
        IsTracked = false;
        Objectives.Clear();
        IsShown = false;
    }
}
