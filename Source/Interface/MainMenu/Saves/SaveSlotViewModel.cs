using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Saves;

/// <summary>
/// A card of the saves page, kept and filled in place: a save's picture, who wrote it and when, what it is about and where, its play
/// time and the world's time then; or a slot by hand nothing is saved in yet; or nothing, past the last save. A click or Enter takes it.
/// </summary>
public sealed partial class SaveSlotViewModel : ObservableObject
{
    private readonly SavesViewModel _page;
    private readonly TextLocalizer _localizer;
    private string? _picturePath;

    public SaveSlotViewModel(SavesViewModel page, TextLocalizer localizer, MenuLabels labels)
    {
        _page = page;
        _localizer = localizer;
        Labels = labels;
    }

    /// <summary>PLAYED and TIME, in the chosen language.</summary>
    public MenuLabels Labels { get; }

    [ObservableProperty]
    public partial string Slot { get; private set; } = string.Empty;

    /// <summary>The save it shows; null for a slot nothing is saved in.</summary>
    [ObservableProperty]
    public partial SaveMetadata? Save { get; private set; }

    /// <summary>Whether it shows a save or a slot on the page shown.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; private set; }

    /// <summary>Whether it is a slot nothing is saved in yet.</summary>
    [ObservableProperty]
    public partial bool IsEmpty { get; private set; }

    /// <summary>Who wrote the save, or which slot it is: QUICK SAVE, AUTOSAVE, SAVE 02.</summary>
    [ObservableProperty]
    public partial string Chip { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string When { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Title { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Line { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Played { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Time { get; private set; } = string.Empty;

    /// <summary>The save's picture by its file URI and the time it was written, once written; null before.</summary>
    [ObservableProperty]
    public partial string? Picture { get; private set; }

    /// <summary>Whether it is the card the page's buttons act on; the view sets it when the card is clicked.</summary>
    [ObservableProperty]
    public partial bool IsChosen { get; set; }

    /// <summary>Shows a save, or a slot nothing is saved in, with its picture from the file beside it once written.</summary>
    internal void Fill(string slot, string chip, SaveMetadata? save, DateTimeOffset now, string? picturePath)
    {
        Slot = slot;
        Save = save;
        Chip = chip;
        IsEmpty = save is null;
        _picturePath = picturePath;
        if (save is null)
        {
            When = string.Empty;
            Title = _localizer.Get(SaveTexts.Empty);
            Line = _localizer.Get(SaveTexts.EmptyLine);
            Played = string.Empty;
            Time = string.Empty;
        }
        else
        {
            string when = MenuTimes.When(save.Timestamp, now, _localizer);
            When = when.ToUpperInvariant();
            Title = DescribeTitle(save);
            Line = _localizer.Get(save.Line);
            Played = MenuTimes.Played(save.PlayTime, _localizer);
            Time = MenuTimes.Clock(save.Day, save.Hour, _localizer);
        }

        IsShown = true;
        FindPicture();
    }

    /// <summary>Shows nothing, past the last save.</summary>
    internal void Hide()
    {
        IsShown = false;
        IsChosen = false;
        Save = null;
        Slot = string.Empty;
        _picturePath = null;
        Picture = null;
    }

    /// <summary>Shows the save's picture once it is written; a picture written again shows anew, as its URI carries the time it was written.</summary>
    internal void FindPicture()
    {
        if (Save is null || _picturePath is null || !File.Exists(_picturePath))
        {
            Picture = null;
            return;
        }

        DateTime written = File.GetLastWriteTimeUtc(_picturePath);
        Uri file = new(_picturePath);
        Picture = $"{file.AbsoluteUri}?{written.Ticks}";
    }

    [RelayCommand]
    private void Take() => _page.Take(this);

    private string DescribeTitle(SaveMetadata save)
    {
        if (save.Title.IsEmpty)
        {
            return _localizer.Get(SaveTexts.Untitled);
        }

        string title = _localizer.Get(save.Title);
        return title.ToUpperInvariant();
    }

    partial void OnIsChosenChanged(bool value)
    {
        if (value)
        {
            _page.Choose(this);
        }
    }
}
