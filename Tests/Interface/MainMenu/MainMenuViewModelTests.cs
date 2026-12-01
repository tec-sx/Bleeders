using Arch.Core;

using FlickerVoid.Engine.Audio.Sounds;
using FlickerVoid.Engine.Gameplay.Tags;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.Menus;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu;

public sealed class MainMenuViewModelTests : IDisposable
{
    private static readonly Tag FoundKey = new("Found.Key");
    private static readonly Tag OnTheTitle = new("App.Screen.Title");
    private static readonly Tag PausedByIt = new("App.Screen.Pause");

    private readonly MainMenuViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void OpensByItselfOnTheTitleWithContinueANewGameAndExit()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        menu.IsOpen.Should().BeTrue();
        menu.IsTitle.Should().BeTrue();
        menu.CanClose.Should().BeFalse();
        menu.ShowsSplash.Should().BeTrue();
        menu.BarLabel.Should().BeNull();
        menu.Path.Should().Be("BLEEDERS  /  GAME");
        menu.Flow.Actions.Select(action => action.Title).Should().Equal("CONTINUE", "NEW GAME", "EXIT");
        menu.Flow.Actions[0].IsEnabled.Should().BeFalse("nothing has been saved");
        menu.Flow.Actions[0].Line.Should().Be("No game saved yet");
        menu.Flow.ShowsNow.Should().BeFalse();
        menu.Flow.Version.Should().StartWith("VERSION ");
        _builder.Game.IsPaused.Should().BeTrue();
        _builder.Actions.Context.Should().Be(MenuInput.MenuContext);
        _builder.Game.Facts.GetFact(OnTheTitle).Should().Be(1);
    }

    [Fact]
    public void BackLeavesTheTitlesMenuOpen()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        _builder.Press(Key.Escape, menu);

        menu.IsOpen.Should().BeTrue();
        menu.Hints.Select(hint => hint.Label).Should().NotContain("RESUME");
    }

    [Fact]
    public void ANewGameStartsTheStorysFirstSceneAndPlays()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        menu.Flow.Actions[1].TakeCommand.Execute(null);
        _builder.Tick();

        _builder.Travel.Current.Should().Be(GameFlow.FirstScene);
        _builder.Find("Fox").Should().NotBe(Entity.Null);
        menu.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeFalse();
        _builder.Actions.IsInContext(MenuInput.MenuContext).Should().BeFalse();
        _builder.Game.Facts.IsFactDefined(OnTheTitle).Should().BeFalse();
    }

    [Fact]
    public void ContinueLoadsTheNewestSave()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Game.Facts.SetFact(FoundKey, 1);
        _builder.Saves.Save("Older");
        _builder.Tick();
        _builder.Game.Facts.SetFact(FoundKey, 2);
        _builder.Saves.Save("Newer");
        _builder.LeaveForTheTitle(menu);

        bool canContinue = menu.Flow.Actions[0].IsEnabled;
        string line = menu.Flow.Actions[0].Line;
        menu.Flow.Actions[0].TakeCommand.Execute(null);
        _builder.Tick();

        canContinue.Should().BeTrue();
        line.Should().StartWith("0 min  /  ", "it says how long the save was played, then when it was made");
        _builder.Travel.Current.Should().Be(GameFlow.FirstScene);
        _builder.Game.Facts.GetFact(FoundKey).Should().Be(2);
        menu.IsOpen.Should().BeFalse();
    }

    [Fact]
    public void PausesTheGameWithResumeMainMenuExitAndWhatIsGoingOnNow()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.StartQuest("Quest.Cellar");
        _builder.Game.Clock.Set(0, 18);

        menu.Pause();

        menu.IsOpen.Should().BeTrue();
        menu.IsTitle.Should().BeFalse();
        menu.CanClose.Should().BeTrue();
        menu.ShowsSplash.Should().BeFalse();
        menu.BarLabel.Should().Be("PAUSED");
        menu.Path.Should().Be("BLEEDERS  /  PAUSED  /  GAME");
        menu.Flow.Actions.Select(action => action.Title).Should().Equal("RESUME", "MAIN MENU", "EXIT");
        menu.Flow.ShowsNow.Should().BeTrue();
        menu.Flow.Place.Should().NotBeEmpty();
        menu.Flow.Time.Should().Be("Day 1, 18:00, dusk");
        menu.Flow.Tracked.Should().Be("The cellar key: Find the cellar key");
        menu.Flow.Played.Should().Be("0 min");
        menu.Flow.LastSave.Should().Be("Not saved yet");
        _builder.Game.IsPaused.Should().BeTrue();
        _builder.Game.Facts.GetFact(PausedByIt).Should().Be(1);
    }

    [Fact]
    public void LowersTheMusicWhilePaused()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        AudioSystem audio = _builder.Game.Services.GetService<AudioSystem>()!;

        menu.Pause();
        _builder.Wait(1);
        float paused = audio.GetMixWeight("Paused");
        menu.Close();
        _builder.Wait(1);

        paused.Should().BeGreaterThan(0);
        audio.GetMixWeight("Paused").Should().BeLessThan(paused);
    }

    [Fact]
    public void ResumeAndBackCloseThePauseMenu()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        menu.Pause();

        menu.Flow.Actions[0].TakeCommand.Execute(null);
        bool openAfterResume = menu.IsOpen;
        menu.Pause();
        _builder.Press(Key.Escape, menu);

        openAfterResume.Should().BeFalse();
        menu.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeFalse();
        _builder.Game.Facts.IsFactDefined(PausedByIt).Should().BeFalse();
    }

    [Fact]
    public void LeavingTheGameAsksFirstThenShowsTheTitleForAGameAnew()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Game.Facts.SetFact(FoundKey, 1);
        menu.Pause();

        menu.Flow.Actions[1].TakeCommand.Execute(null);
        QuestionViewModel question = menu.Question!;
        question.Accept();
        _builder.Tick();

        question.Question.Should().Be("LEAVE THIS GAME?");
        question.Line.Should().Be("This game has never been saved: all 0 min of play will be lost.");
        _builder.Travel.Current.Should().Be(GameFlow.TitleScene);
        menu.IsOpen.Should().BeTrue();
        menu.IsTitle.Should().BeTrue();
        _builder.Game.Facts.IsFactDefined(FoundKey).Should().BeFalse("the game left is forgotten");
        _builder.Game.Facts.IsFactDefined(PausedByIt).Should().BeFalse();
        _builder.Game.Facts.GetFact(OnTheTitle).Should().Be(1);
    }

    [Fact]
    public void SaysHowMuchPlaySinceTheLastSaveExitingWouldLose()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Saves.Save("Quick");
        menu.Pause();

        menu.Flow.Actions[2].TakeCommand.Execute(null);

        menu.Question!.Question.Should().Be("EXIT THE GAME?");
        menu.Question.Line.Should().Be("0 min of play since the last save will be lost.");
        menu.Flow.LastSave.Should().Be("just now");
        _builder.WindowClosed.Should().BeFalse();
    }

    [Fact]
    public void ExitClosesTheWindowAtOnceFromTheTitleAndOnceAnsweredFromAGame()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        menu.Pause();
        menu.Flow.Actions[2].TakeCommand.Execute(null);
        bool closedBeforeTheAnswer = _builder.WindowClosed;

        menu.Question!.Accept();

        closedBeforeTheAnswer.Should().BeFalse();
        _builder.WindowClosed.Should().BeTrue();
    }

    [Fact]
    public void ExitClosesTheWindowAtOnceFromTheTitle()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        menu.Flow.Actions[2].TakeCommand.Execute(null);

        _builder.WindowClosed.Should().BeTrue();
        menu.Question.Should().BeNull();
    }

    [Fact]
    public void ALoadClosesThePauseMenu()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Saves.Save("Quick");
        menu.Pause();

        _builder.Saves.Load("Quick");

        menu.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeFalse();
    }
}
