using FlickerVoid.Engine.Gameplay.Tags;
using Bleeders.Interface.Menus;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Menus;

public sealed class MenuViewModelTests : IDisposable
{
    private readonly MenuViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheSelectedContentWhileOpen()
    {
        StandInMenu menu = _builder.Build();

        menu.Open();
        bool shownOpen = _builder.Content(0, 0).IsShown;
        menu.Close();

        shownOpen.Should().BeTrue();
        _builder.Content(0, 0).IsShown.Should().BeFalse();
        _builder.Content(0, 1).IsShown.Should().BeFalse();
        menu.Openings.Should().Be(1);
        menu.Closings.Should().Be(1);
    }

    [Fact]
    public void HoldsItsScreenAsAnAppFactWhileOpen()
    {
        StandInMenu menu = _builder.Build();
        Tag fact = new("App.Screen.StandIn");

        menu.Open();
        int open = _builder.Game.Facts.GetFact(fact);
        menu.Close();

        open.Should().Be(1);
        _builder.Game.Facts.IsFactDefined(fact).Should().BeFalse();
    }

    [Fact]
    public void ShowsWhereThePlayerIsAndWhatTheKeysDo()
    {
        StandInMenu menu = _builder.Build();

        menu.Open();
        menu.SelectSection(1);

        menu.Path.Should().Be("TITLE  /  ONE  /  B");
        menu.Hints.Select(hint => string.Join(" ", hint.Keys) + " " + hint.Label)
            .Should().Equal("ENTER TAKE", "1 2 SECTION", "Q E PAGE", "ESC CLOSE");
    }

    [Fact]
    public void ShowsTheHintsAgainWhenTheContentsChange()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();
        IReadOnlyList<KeyHintViewModel> before = menu.Hints;

        _builder.Content(0, 0).ChangeHints();

        menu.Hints.Should().NotBeSameAs(before);
    }

    [Fact]
    public void ReadsThePagesAndSectionsFromTheActions()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();

        _builder.Press(Key.E, menu);
        MenuNode afterNext = menu.Root.Selected!;
        _builder.Press(Key.Number2, menu);
        _builder.Press(Key.Q, menu);

        afterNext.Should().BeSameAs(menu.Pages[1]);
        menu.Pages[1].Selected.Should().BeSameAs(menu.Pages[1].Children[1]);
        menu.Root.Selected.Should().BeSameAs(menu.Pages[0]);
    }

    [Fact]
    public void HandsTheContentShownItsOwnActions()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();

        _builder.Press(Key.R, menu);

        _builder.Content(0, 0).ReadReset.Should().BeTrue();
    }

    [Fact]
    public void BackAnswersAQuestionNoThenLetsTheContentTakeItThenCloses()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();
        bool declined = false;
        menu.Ask(new QuestionViewModel("Leave?", "Lost.", "Leave", "Stay", () => { }, () => declined = true));
        _builder.Content(0, 0).TakesBack = true;

        _builder.Press(Key.Escape, menu);
        bool openAfterQuestion = menu.IsOpen;
        _builder.Press(Key.Escape, menu);
        bool openAfterContent = menu.IsOpen;
        _builder.Press(Key.Escape, menu);

        declined.Should().BeTrue();
        menu.Question.Should().BeNull();
        openAfterQuestion.Should().BeTrue();
        openAfterContent.Should().BeTrue();
        menu.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void AQuestionTakesOnlyBackAndShowsItsAnswersKeys()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();

        menu.Ask(new QuestionViewModel("Leave?", "Lost.", "Leave", "Stay", () => { }));
        _builder.Press(Key.E, menu);

        menu.Root.Selected.Should().BeSameAs(menu.Pages[0]);
        menu.Hints.Select(hint => string.Join(" ", hint.Keys) + " " + hint.Label).Should().Equal("ENTER LEAVE", "ESC STAY");
    }

    [Fact]
    public void AQuestionWithATimeLimitAnswersNoWhenTheTimeRunsOut()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();
        bool declined = false;
        QuestionViewModel question = new("Keep?", "Goes back.", "Keep", "Go back", () => { }, () => declined = true, timeLimit: 10);
        menu.Ask(question);

        menu.Update(4);
        string countdown = question.Countdown;
        menu.Update(6.5f);

        countdown.Should().Be("6");
        declined.Should().BeTrue();
        menu.Question.Should().BeNull();
    }

    [Fact]
    public void MovesTheContentShownOnWhileOpen()
    {
        StandInMenu menu = _builder.Build();

        menu.Update(1);
        menu.Open();
        menu.Update(0.5f);

        _builder.Content(0, 0).Updated.Should().Be(0.5f);
    }

    [Fact]
    public void ClosingDeclinesTheQuestionWaiting()
    {
        StandInMenu menu = _builder.Build();
        menu.Open();
        bool declined = false;
        menu.Ask(new QuestionViewModel("Keep?", "Goes back.", "Keep", "Go back", () => { }, () => declined = true));

        menu.Close();

        declined.Should().BeTrue();
    }
}
