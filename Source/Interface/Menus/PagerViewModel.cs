using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Menus;

/// <summary>
/// A list shown a page at a time, the pages going round: the page shown of how many, between arrows shown while there is more than
/// one. Its list counts its items in (<see cref="SetItems"/>) and fills the page shown each time it turns.
/// </summary>
public sealed partial class PagerViewModel : ObservableObject
{
    private readonly TextLocalizer _localizer;
    private readonly Action _turned;

    public PagerViewModel(int perPage, TextLocalizer localizer, Action turned)
    {
        PerPage = perPage;
        _localizer = localizer;
        _turned = turned;
        Text = Describe();
    }

    public int PerPage { get; }

    /// <summary>The page shown, from 0.</summary>
    [ObservableProperty]
    public partial int Page { get; private set; }

    [ObservableProperty]
    public partial int Count { get; private set; } = 1;

    /// <summary>The page shown of how many, between the arrows: 1  /  2.</summary>
    [ObservableProperty]
    public partial string Text { get; private set; }

    /// <summary>Whether there is more than one page, so the arrows show.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PreviousCommand), nameof(NextCommand))]
    public partial bool HasPages { get; private set; }

    /// <summary>Where the page shown starts in the list.</summary>
    public int First => Page * PerPage;

    /// <summary>Counts the pages of a list of so many items, keeping the page shown while the list still reaches it.</summary>
    public void SetItems(int items)
    {
        int pages = (items + PerPage - 1) / PerPage;
        Count = Math.Max(1, pages);
        HasPages = Count > 1;
        Page = Math.Clamp(Page, 0, Count - 1);
        Text = Describe();
    }

    /// <summary>Shows the first page.</summary>
    public void Rewind()
    {
        Page = 0;
        Text = Describe();
    }

    /// <summary>Shows the page before, the last from the first.</summary>
    [RelayCommand(CanExecute = nameof(HasPages))]
    private void Previous() => Turn((Page + Count - 1) % Count);

    /// <summary>Shows the page after, the first from the last.</summary>
    [RelayCommand(CanExecute = nameof(HasPages))]
    private void Next() => Turn((Page + 1) % Count);

    private void Turn(int page)
    {
        Page = page;
        Text = Describe();
        _turned();
    }

    private string Describe() => MenuTimes.Format(_localizer, MenuTexts.PageOf, Page + 1, Count);
}
