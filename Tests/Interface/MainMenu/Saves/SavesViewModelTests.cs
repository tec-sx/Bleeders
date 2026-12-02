using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Saves;
using Bleeders.Interface.Menus;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Saves;

public sealed class SavesViewModelTests : IDisposable
{
    private readonly SavesViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void LoadListsTheSavesNewestFirstThreeToAPage()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.Write("Checkpoint", SaveKind.Automatic);
        _builder.Write("Save2");
        _builder.Write("Quick", SaveKind.Quick);

        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        string[] first = [.. load.Cards.Select(card => card.Chip)];
        string firstPage = load.PageText;
        load.NextPageCommand.Execute(null);

        first.Should().Equal("QUICK SAVE", "SAVE 02", "AUTOSAVE");
        firstPage.Should().Be("1  /  2");
        load.PageText.Should().Be("2  /  2");
        load.HasPages.Should().BeTrue();
        load.Cards[0].Chip.Should().Be("SAVE 01");
        load.Cards[0].IsShown.Should().BeTrue();
        load.Cards[1].IsShown.Should().BeFalse();
        load.Cards[2].IsShown.Should().BeFalse();
        load.Chosen.Should().BeSameAs(load.Cards[0]);
    }

    [Fact]
    public void ACardTellsWhenASaveWasWrittenWhatAboutWhereAndThePlay()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Game.Clock.Set(0, 18);
        _builder.StartQuest("Quest.Cellar");
        _builder.Write("Quick", SaveKind.Quick, played: 61);

        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        SaveSlotViewModel card = load.Cards[0];

        card.Slot.Should().Be("Quick");
        card.IsEmpty.Should().BeFalse();
        card.When.Should().StartWith("TODAY, ");
        card.Title.Should().Be("THE CELLAR KEY");
        card.Line.Should().Be("The Gilded Fox, hall");
        card.Played.Should().Be("1 min");
        card.Time.Should().Be("Day 1, 18:00, dusk");
        card.Picture.Should().BeNull("the picture comes once the save's frame is drawn");
        card.Labels.Played.Should().Be("PLAYED");
    }

    [Fact]
    public void SaveListsTheSevenSlotsByHandUsedOrNot()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save2");
        _builder.Write("Quick", SaveKind.Quick);

        SavesViewModel save = SavesViewModelTestsBuilder.Open(menu, 1);
        string[] chips = [.. save.Cards.Select(card => card.Chip)];
        bool[] empty = [.. save.Cards.Select(card => card.IsEmpty)];
        string firstTitle = save.Cards[0].Title;
        save.NextPageCommand.Execute(null);
        save.NextPageCommand.Execute(null);

        chips.Should().Equal("SAVE 01", "SAVE 02", "SAVE 03");
        empty.Should().Equal(true, false, true);
        firstTitle.Should().Be("EMPTY SLOT");
        save.PageText.Should().Be("3  /  3");
        save.Cards[0].Chip.Should().Be("SAVE 07");
        save.Cards[1].IsShown.Should().BeFalse();
    }

    [Fact]
    public void ThePagesGoRound()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        SavesViewModel save = SavesViewModelTestsBuilder.Open(menu, 1);

        save.PreviousPageCommand.Execute(null);
        string last = save.PageText;
        save.NextPageCommand.Execute(null);

        last.Should().Be("3  /  3");
        save.PageText.Should().Be("1  /  3");
        save.Chosen.Should().BeSameAs(save.Cards[0]);
    }

    [Fact]
    public void SavingInAnEmptySlotWritesAtOnceAndOverAUsedOneAsksFirst()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        SavesViewModel save = SavesViewModelTestsBuilder.Open(menu, 1);

        save.Cards[0].TakeCommand.Execute(null);
        bool askedForAnEmptySlot = menu.Question is not null;
        _builder.Wait(2);
        save.Cards[0].TakeCommand.Execute(null);
        QuestionViewModel question = menu.Question!;
        TimeSpan before = _builder.Saves.GetSlots().Single().PlayTime;
        question.Accept();

        askedForAnEmptySlot.Should().BeFalse();
        question.Question.Should().Be("WRITE OVER THIS SAVE?");
        question.Line.Should().StartWith("SAVE 01, THE GILDED FOX, saved today, ");
        question.Yes.Should().Be("SAVE");
        question.No.Should().Be("KEEP");
        SaveMetadata written = _builder.Saves.GetSlots().Single();
        written.Slot.Should().Be("Save1");
        written.Kind.Should().Be(SaveKind.Manual);
        written.PlayTime.Should().BeGreaterThan(before);
        save.Cards[0].IsEmpty.Should().BeFalse();
        save.Cards[0].Title.Should().Be("THE GILDED FOX");
    }

    [Fact]
    public void LoadingOnTheTitleLoadsAtOnce()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.LeaveForTheTitle(menu);
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);

        load.Cards[0].TakeCommand.Execute(null);
        _builder.Tick(menu);

        menu.Question.Should().BeNull();
        menu.IsOpen.Should().BeFalse("the game arrived in the save's scene");
        _builder.Saves.LastSaved!.Slot.Should().Be("Save1");
    }

    [Fact]
    public void LoadingInAGameAsksFirstSayingWhatPlayItLoses()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.Wait(120);
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);

        load.TakeChosenCommand.Execute(null);
        QuestionViewModel question = menu.Question!;
        _builder.Tick(menu);
        bool loadedBeforeTheAnswer = !menu.IsOpen;
        question.Accept();
        _builder.Tick(menu);

        question.Question.Should().Be("LOAD THIS SAVE?");
        question.Line.Should().Be("2 min of play since the last save will be lost.");
        question.Yes.Should().Be("LOAD");
        question.No.Should().Be("STAY");
        loadedBeforeTheAnswer.Should().BeFalse();
        menu.IsOpen.Should().BeFalse();
        _builder.Saves.LastSaved!.Slot.Should().Be("Save1");
    }

    [Fact]
    public void DeleteAsksThenDeletesTheChosenSaveAndItsPicture()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.Write("Save2");
        _builder.WritePicture("Save1");
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        load.Focused = load.Cards[1];

        _builder.Press(Key.Delete, menu);
        QuestionViewModel question = menu.Question!;
        question.Accept();

        question.Question.Should().Be("DELETE THIS SAVE?");
        question.Line.Should().Be("SAVE 01, THE GILDED FOX, will be gone for good.");
        question.Yes.Should().Be("DELETE");
        question.No.Should().Be("KEEP");
        _builder.Saves.GetSlots().Select(slot => slot.Slot).Should().Equal("Save2");
        File.Exists(_builder.Saves.GetPicturePath("Save1")).Should().BeFalse();
        load.Cards[0].Chip.Should().Be("SAVE 02");
        load.Cards[1].IsShown.Should().BeFalse();
        load.Chosen.Should().BeSameAs(load.Cards[0]);
    }

    [Fact]
    public void TheCardInFocusIsChosenAndTheButtonsActOnIt()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.Write("Save2");
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        SaveSlotViewModel first = load.Chosen!;

        load.Focused = load.Cards[1];
        load.Focused = load;

        first.Should().BeSameAs(load.Cards[0]);
        load.Chosen.Should().BeSameAs(load.Cards[1], "the buttons take the focus without changing the card chosen");
        load.Cards[1].IsChosen.Should().BeTrue();
        load.Cards[0].IsChosen.Should().BeFalse();
        load.DeleteChosenCommand.CanExecute(null).Should().BeTrue();
        load.TakeChosenCommand.Execute(null);
        menu.Question!.Accept();
        _builder.Tick(menu);
        _builder.Saves.LastSaved!.Slot.Should().Be("Save1");
    }

    [Fact]
    public void WithNothingSavedLoadSaysSoAndOffersNothing()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);

        load.IsEmpty.Should().BeTrue();
        load.Note.Should().Be("No game saved yet");
        load.Cards.Should().OnlyContain(card => !card.IsShown);
        load.HasPages.Should().BeFalse();
        load.TakeChosenCommand.CanExecute(null).Should().BeFalse();
        load.DeleteChosenCommand.CanExecute(null).Should().BeFalse();
    }

    [Fact]
    public void SaveIsOffOnTheTitle()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        menu.Root.Select(menu.Pages[2]);
        menu.SelectSection(1);

        menu.Pages[2].IsEnabled.Should().BeTrue();
        menu.Pages[2].Children[1].IsEnabled.Should().BeFalse();
        SavesViewModelTestsBuilder.Shown(menu).IsSaving.Should().BeFalse();
    }

    [Fact]
    public void NothingIsSavedWhileSavingIsHeldOff()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Saves.AddBlock(new("Save.Block.Dialogue"));

        SavesViewModel save = SavesViewModelTestsBuilder.Open(menu, 1);
        save.Cards[0].TakeCommand.Execute(null);

        save.Note.Should().Be("The game can't be saved right now.");
        save.TakeChosenCommand.CanExecute(null).Should().BeFalse();
        _builder.Saves.GetSlots().Should().BeEmpty();
    }

    [Fact]
    public void ACardShowsItsPictureOnceItIsWritten()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        string? before = load.Cards[0].Picture;

        _builder.WritePicture("Save1");
        _builder.Wait(1, menu);

        string path = _builder.Saves.GetPicturePath("Save1")!;
        Uri uri = new(path);
        before.Should().BeNull();
        load.Cards[0].Picture.Should().StartWith(uri.AbsoluteUri + "?");
    }

    [Fact]
    public void TellsWhatTheKeysDo()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");

        SavesViewModelTestsBuilder.Open(menu, 0);
        string[] loading = [.. menu.Hints.Select(hint => hint.Label)];
        menu.SelectSection(1);
        string[] saving = [.. menu.Hints.Select(hint => hint.Label)];

        loading.Should().StartWith(["CHOOSE", "LOAD", "DELETE"]);
        saving.Should().StartWith(["CHOOSE", "SAVE", "DELETE"]);
    }
}
