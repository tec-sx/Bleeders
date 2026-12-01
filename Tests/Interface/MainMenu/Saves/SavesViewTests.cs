using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Saves;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Saves;

public sealed class SavesViewTests : IDisposable
{
    private readonly SavesViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheSavesWithTheFirstCardInFocusAndChosen()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.StartQuest("Quest.Cellar");
        _builder.Write("Save1");
        _builder.Write("Quick", SaveKind.Quick);
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);

        XamlView view = _builder.ShowView(menu);

        Noesis.TextBlock chip = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "QUICK SAVE");
        Noesis.TextBlock title = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "THE CELLAR KEY");
        chip.IsVisible.Should().BeTrue();
        title.IsVisible.Should().BeTrue();
        _builder.Focused().Should().BeSameAs(load.Cards[0]);
        load.Chosen.Should().BeSameAs(load.Cards[0]);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysMoveBetweenTheCardsAndChooseTheOneInFocus()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.Write("Save2");
        SavesViewModel load = SavesViewModelTestsBuilder.Open(menu, 0);
        _builder.ShowView(menu);

        _builder.Press(Key.D, menu);

        _builder.Focused().Should().BeSameAs(load.Cards[1]);
        load.Chosen.Should().BeSameAs(load.Cards[1]);
        load.Cards[0].IsChosen.Should().BeFalse();
    }

    [Fact]
    public void EnterOnACardTakesIt()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        SavesViewModelTestsBuilder.Open(menu, 0);
        XamlView view = _builder.ShowView(menu);

        _builder.Press(Key.Enter, menu);

        Noesis.TextBlock question = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "LOAD THIS SAVE?");
        question.IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickOnAnEmptySlotSavesInIt()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        SavesViewModelTestsBuilder.Open(menu, 1);
        XamlView view = _builder.ShowView(menu);
        Noesis.TextBlock second = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "SAVE 02");

        _builder.Click(second, menu);

        _builder.Saves.LastSaved!.Slot.Should().Be("Save2");
        menu.Question.Should().BeNull();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheArrowsTurnThePageByClickOrKeys()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        SavesViewModel save = SavesViewModelTestsBuilder.Open(menu, 1);
        XamlView view = _builder.ShowView(menu);
        Noesis.RepeatButton next = Views.Find<Noesis.RepeatButton>(view.Content, button => button.Command == save.NextPageCommand);

        _builder.Press(Key.S, menu);
        object? focused = _builder.Focused();
        _builder.Press(Key.Enter, menu);
        string byKeys = save.PageText;
        _builder.Click(next, menu);

        focused.Should().BeSameAs(save, "the arrows under the cards stand for the section, not a card");
        byKeys.Should().Be("3  /  3", "the arrow under the first card goes back, round to the last page");
        save.PageText.Should().Be("1  /  3");
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsAPictureWrittenBesideTheSave()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.WritePicture("Save1");
        SavesViewModelTestsBuilder.Open(menu, 0);

        XamlView view = _builder.ShowView(menu);

        Noesis.Image picture = Views.Find<Noesis.Image>(view.Content, image => image.Source is Noesis.BitmapImage { UriSource.IsFile: true });
        picture.IsVisible.Should().BeTrue();
        picture.ActualHeight.Should().BeApproximately(328, 1);
        picture.ActualWidth.Should().BeGreaterThan(580);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsWhyNothingCanBeSavedWithTheButtonOff()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Saves.AddBlock(new("Save.Block.Dialogue"));
        SavesViewModelTestsBuilder.Open(menu, 1);

        XamlView view = _builder.ShowView(menu);

        Noesis.TextBlock note = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "The game can't be saved right now.");
        Noesis.Button save = Views.Find<Noesis.Button>(view.Content, button => button.Content is "SAVE");
        note.IsVisible.Should().BeTrue();
        save.IsEnabled.Should().BeFalse();
        Views.Problems.Should().BeEmpty();
    }
}
