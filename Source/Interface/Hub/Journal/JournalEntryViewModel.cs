using CommunityToolkit.Mvvm.ComponentModel;

namespace Bleeders.Interface.Hub.Journal;

/// <summary>A line of the journal with its description, such as a topic the protagonist knows: a place on a page, kept and filled there.</summary>
public sealed partial class JournalEntryViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; private set; } = string.Empty;

    /// <summary>Whether it holds an entry; the places past the list's end on its last page hold none.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; private set; }

    public void Fill(string name, string description)
    {
        Name = name;
        Description = description;
        IsShown = true;
    }

    public void Clear()
    {
        Name = string.Empty;
        Description = string.Empty;
        IsShown = false;
    }
}
