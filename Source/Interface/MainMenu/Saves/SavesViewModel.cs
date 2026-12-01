using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.Localization;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Saves;

/// <summary>
/// A section of the SAVES page, LOAD or SAVE: three cards to a page (<see cref="SaveSlotViewModel"/>), kept and filled in place. LOAD
/// lists the saves there are, newest first, and SAVE the seven slots by hand, used or not. The card in focus is the one chosen, which
/// DELETE (and the Delete key) and LOAD or SAVE act on, as a click or Enter on a card does; deleting, saving over a save and loading
/// in a game ask first. Pictures written after the page showed appear as they are written.
/// </summary>
public sealed partial class SavesViewModel : MenuContent
{
    public const int CardsPerPage = 3;

    private const float PictureCheckSeconds = 0.5f;

    private readonly SaveSystem? _saves;
    private readonly GameFlow _flow;
    private readonly TimeProvider _time;
    private readonly List<(string Slot, SaveMetadata? Save)> _entries = [];
    private float _sincePictureCheck;

    public SavesViewModel(Game game, GameFlow flow, bool saving)
    {
        _saves = game.Services.GetService<SaveSystem>();
        _flow = flow;
        _time = game.Services.GetService<TimeProvider>() ?? TimeProvider.System;
        Localizer = game.Localization;
        IsSaving = saving;
        MenuLabels labels = new(Localizer);
        Cards = [new SaveSlotViewModel(this, Localizer, labels), new SaveSlotViewModel(this, Localizer, labels), new SaveSlotViewModel(this, Localizer, labels)];
        Localizer.Changed += HandleLanguageChanged;
    }

    /// <summary>The slots the player saves in by hand, in the SAVE section's order.</summary>
    public static IReadOnlyList<string> HandSlots { get; } = ["Save1", "Save2", "Save3", "Save4", "Save5", "Save6", "Save7"];

    /// <summary>Whether it is the SAVE section rather than LOAD.</summary>
    public bool IsSaving { get; }

    /// <summary>The three cards of the page shown.</summary>
    public IReadOnlyList<SaveSlotViewModel> Cards { get; }

    /// <summary>The page of cards shown, from 0.</summary>
    [ObservableProperty]
    public partial int Page { get; private set; }

    [ObservableProperty]
    public partial int PageCount { get; private set; } = 1;

    /// <summary>The page shown of how many, between the arrows: 1  /  2.</summary>
    [ObservableProperty]
    public partial string PageText { get; private set; } = string.Empty;

    /// <summary>Whether there is more than one page, so the arrows show.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand), nameof(NextPageCommand))]
    public partial bool HasPages { get; private set; }

    /// <summary>Whether there is nothing to list: no save to load.</summary>
    [ObservableProperty]
    public partial bool IsEmpty { get; private set; }

    /// <summary>A line under the cards: that nothing is saved yet, or that the game can't be saved now; empty otherwise.</summary>
    [ObservableProperty]
    public partial string Note { get; private set; } = string.Empty;

    /// <summary>The card the buttons act on: the one with the focus last.</summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(TakeChosenCommand), nameof(DeleteChosenCommand))]
    public partial SaveSlotViewModel? Chosen { get; private set; }

    /// <summary>The data context of the control in focus, set by the view: a card chooses it.</summary>
    [ObservableProperty]
    public partial object? Focused { get; set; }

    /// <summary>LOAD or SAVE, on the button that takes the card chosen.</summary>
    public string ActionLabel => Localizer.Get(ActionText);

    public string DeleteLabel => Localizer.Get(SaveTexts.Delete);

    private TextLocalizer Localizer { get; }

    private LocalizedText ActionText => IsSaving ? SaveTexts.Save : SaveTexts.Load;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Horizontal(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(ActionText, MenuInput.Accept);
        yield return keys.Of(SaveTexts.Delete, MenuInput.Delete);
    }

    public override void Read(InputActions actions)
    {
        if (actions.WasPressed(MenuInput.Delete))
        {
            DeleteChosen();
        }
    }

    /// <summary>Looks for the pictures not written yet, twice a second.</summary>
    public override void Update(float deltaSeconds)
    {
        _sincePictureCheck += deltaSeconds;
        if (_sincePictureCheck < PictureCheckSeconds)
        {
            return;
        }

        _sincePictureCheck = 0;
        foreach (SaveSlotViewModel card in Cards)
        {
            card.FindPicture();
        }
    }

    /// <summary>Chooses a card shown, for the buttons to act on.</summary>
    public void Choose(SaveSlotViewModel card)
    {
        if (!card.IsShown)
        {
            card.IsChosen = false;
            return;
        }

        Chosen = card;
        foreach (SaveSlotViewModel other in Cards)
        {
            other.IsChosen = other == card;
        }
    }

    /// <summary>Takes a card: loads its save or saves in its slot, asking first where that loses something.</summary>
    public void Take(SaveSlotViewModel card)
    {
        if (!card.IsShown)
        {
            return;
        }

        Choose(card);
        if (IsSaving)
        {
            SaveIn(card);
        }
        else
        {
            LoadFrom(card);
        }
    }

    protected override void Refresh()
    {
        string? chosenSlot = Chosen?.Slot;
        int chosenPlace = 0;
        if (Chosen is { } chosen)
        {
            chosenPlace = IndexOf(chosen);
        }

        ListEntries();
        int pages = (_entries.Count + CardsPerPage - 1) / CardsPerPage;
        PageCount = Math.Max(1, pages);
        HasPages = PageCount > 1;
        IsEmpty = _entries.Count == 0;
        Note = DescribeNote();
        int page = Math.Clamp(Page, 0, PageCount - 1);
        int listed = _entries.FindIndex(entry => entry.Slot == chosenSlot);
        if (listed >= 0)
        {
            page = listed / CardsPerPage;
            chosenPlace = listed % CardsPerPage;
        }

        FillPage(page, chosenPlace);
        TakeChosenCommand.NotifyCanExecuteChanged();
    }

    protected override void Shown() => _sincePictureCheck = 0;

    /// <summary>Shows the page before, the last from the first, as the pages go round.</summary>
    [RelayCommand(CanExecute = nameof(HasPages))]
    private void PreviousPage()
    {
        int page = (Page + PageCount - 1) % PageCount;
        FillPage(page, 0);
    }

    /// <summary>Shows the page after, the first from the last.</summary>
    [RelayCommand(CanExecute = nameof(HasPages))]
    private void NextPage()
    {
        int page = (Page + 1) % PageCount;
        FillPage(page, 0);
    }

    [RelayCommand(CanExecute = nameof(CanTakeChosen))]
    private void TakeChosen()
    {
        if (Chosen is { } card)
        {
            Take(card);
        }
    }

    /// <summary>Asks before deleting the save chosen and its picture.</summary>
    [RelayCommand(CanExecute = nameof(CanDeleteChosen))]
    private void DeleteChosen()
    {
        if (Chosen is not { IsShown: true, Save: not null } card || _saves is not { } saves)
        {
            return;
        }

        string slot = card.Slot;
        string question = Localizer.Get(SaveTexts.DeleteQuestion);
        string line = MenuTimes.Format(Localizer, SaveTexts.DeleteLine, card.Chip, card.Title);
        string yes = Localizer.Get(SaveTexts.Delete);
        string no = Localizer.Get(SaveTexts.Keep);
        QuestionViewModel asked = new(question, line, yes, no, () => Delete(saves, slot));
        Ask?.Invoke(asked);
    }

    private bool CanTakeChosen()
    {
        if (Chosen is not { IsShown: true } card)
        {
            return false;
        }

        if (IsSaving)
        {
            return _saves is { CanSave: true };
        }

        return !card.IsEmpty;
    }

    private bool CanDeleteChosen() => Chosen is { IsShown: true, IsEmpty: false };

    partial void OnFocusedChanged(object? value)
    {
        if (value is SaveSlotViewModel { IsShown: true } card)
        {
            Choose(card);
        }
    }

    /// <summary>The saves to load, newest first, or the slots by hand with what is saved in each.</summary>
    private void ListEntries()
    {
        _entries.Clear();
        IReadOnlyList<SaveMetadata> saves = _saves?.GetSlots() ?? [];
        if (!IsSaving)
        {
            foreach (SaveMetadata save in saves)
            {
                _entries.Add((save.Slot, save));
            }

            return;
        }

        foreach (string slot in HandSlots)
        {
            SaveMetadata? save = saves.FirstOrDefault(candidate => candidate.Slot == slot);
            _entries.Add((slot, save));
        }
    }

    /// <summary>Fills the cards with a page, choosing the card at a place on it, or the last shown before it.</summary>
    private void FillPage(int page, int chosenPlace)
    {
        page = Math.Clamp(page, 0, PageCount - 1);
        Page = page;
        PageText = MenuTimes.Format(Localizer, SaveTexts.PageOf, page + 1, PageCount);
        DateTimeOffset now = _time.GetLocalNow();
        for (int place = 0; place < CardsPerPage; place++)
        {
            SaveSlotViewModel card = Cards[place];
            int index = (page * CardsPerPage) + place;
            if (index >= _entries.Count)
            {
                card.Hide();
                continue;
            }

            (string slot, SaveMetadata? save) = _entries[index];
            string chip = ChipOf(slot, save);
            string? picture = _saves?.GetPicturePath(slot);
            card.Fill(slot, chip, save, now, picture);
        }

        SaveSlotViewModel? chosen = null;
        for (int place = 0; place <= Math.Min(chosenPlace, CardsPerPage - 1); place++)
        {
            if (Cards[place].IsShown)
            {
                chosen = Cards[place];
            }
        }

        if (chosen is null)
        {
            Chosen = null;
            return;
        }

        Choose(chosen);
    }

    /// <summary>Who wrote the save, or which slot by hand it is.</summary>
    private string ChipOf(string slot, SaveMetadata? save)
    {
        SaveKind kind = save?.Kind ?? SaveKind.Manual;
        if (kind == SaveKind.Quick)
        {
            return Localizer.Get(SaveTexts.Quick);
        }

        if (kind == SaveKind.Automatic)
        {
            return Localizer.Get(SaveTexts.Automatic);
        }

        int hand = IndexOfHandSlot(slot);
        if (hand < 0)
        {
            return slot.ToUpperInvariant();
        }

        int number = hand + 1;
        string twoDigits = number.ToString("00", CultureInfo.InvariantCulture);
        return MenuTimes.Format(Localizer, SaveTexts.Numbered, twoDigits);
    }

    private static int IndexOfHandSlot(string slot)
    {
        for (int index = 0; index < HandSlots.Count; index++)
        {
            if (HandSlots[index] == slot)
            {
                return index;
            }
        }

        return -1;
    }

    private int IndexOf(SaveSlotViewModel card)
    {
        for (int place = 0; place < Cards.Count; place++)
        {
            if (Cards[place] == card)
            {
                return place;
            }
        }

        return 0;
    }

    private string DescribeNote()
    {
        if (IsSaving)
        {
            bool held = _saves is not { CanSave: true };
            return held ? Localizer.Get(SaveTexts.Blocked) : string.Empty;
        }

        return _entries.Count == 0 ? Localizer.Get(MenuTexts.NothingSaved) : string.Empty;
    }

    /// <summary>Saves in the card's slot, at once when it is free, else after asking to write over its save.</summary>
    private void SaveIn(SaveSlotViewModel card)
    {
        if (_saves is not { CanSave: true } saves)
        {
            return;
        }

        string slot = card.Slot;
        if (card.Save is not { } old)
        {
            Write(saves, slot);
            return;
        }

        DateTimeOffset now = _time.GetLocalNow();
        string when = MenuTimes.When(old.Timestamp, now, Localizer);
        string question = Localizer.Get(SaveTexts.OverwriteQuestion);
        string line = MenuTimes.Format(Localizer, SaveTexts.OverwriteLine, card.Chip, card.Title, when);
        string yes = Localizer.Get(SaveTexts.Save);
        string no = Localizer.Get(SaveTexts.Keep);
        QuestionViewModel asked = new(question, line, yes, no, () => Write(saves, slot));
        Ask?.Invoke(asked);
    }

    /// <summary>Loads the card's save, at once on the title, else after asking, as a load loses the play since the last save.</summary>
    private void LoadFrom(SaveSlotViewModel card)
    {
        if (card.Save is null)
        {
            return;
        }

        string slot = card.Slot;
        if (_flow.IsOnTitle)
        {
            _flow.Load(slot);
            return;
        }

        string question = Localizer.Get(SaveTexts.LoadQuestion);
        string line = MenuTimes.Lost(_flow.PlayTime, _flow.LastSaved, Localizer);
        string yes = Localizer.Get(SaveTexts.Load);
        string no = Localizer.Get(MenuTexts.Stay);
        QuestionViewModel asked = new(question, line, yes, no, () => _flow.Load(slot));
        Ask?.Invoke(asked);
    }

    private void Write(SaveSystem saves, string slot)
    {
        saves.Save(slot, SaveKind.Manual);
        RefreshShown();
    }

    private void Delete(SaveSystem saves, string slot)
    {
        saves.Delete(slot);
        RefreshShown();
    }

    private void HandleLanguageChanged()
    {
        OnPropertyChanged(nameof(ActionLabel));
        OnPropertyChanged(nameof(DeleteLabel));
        RefreshShown();
    }
}
