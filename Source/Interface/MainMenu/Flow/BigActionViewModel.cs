using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.MainMenu.Flow;

/// <summary>One of a page's big choices: its number, its title and the line under it, and what taking it does while it can be taken.</summary>
public sealed partial class BigActionViewModel : ObservableObject
{
    private Action? _take;

    public BigActionViewModel(string number)
    {
        Number = number;
    }

    public string Number { get; }

    [ObservableProperty]
    public partial string Title { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Line { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsEnabled { get; private set; }

    /// <summary>Shows another choice in its place, so the focus on it stays.</summary>
    public void Fill(string title, string line, bool enabled, Action take)
    {
        Title = title;
        Line = line;
        IsEnabled = enabled;
        _take = take;
    }

    [RelayCommand]
    public void Take()
    {
        if (IsEnabled)
        {
            _take?.Invoke();
        }
    }
}
