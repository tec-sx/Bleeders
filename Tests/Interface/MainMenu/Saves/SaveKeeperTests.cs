using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Flow;

namespace Bleeders.Interface.Tests.MainMenu.Saves;

public sealed class SaveKeeperTests : IDisposable
{
    private readonly SavesViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void TellsASaveTheQuestFollowedAndThePlace()
    {
        _builder.BuildInTheGame();
        _builder.StartQuest("Quest.Cellar");

        _builder.Write("Save1");
        SaveMetadata save = _builder.Saves.GetSlots().Single();

        save.Title.Key.Should().Be("Test.TheCellarKey");
        save.Title.Text.Should().Be("The cellar key");
        save.Line.Should().Be(Samples.SavePlace);
    }

    [Fact]
    public void TellsASaveWithNoQuestFollowedThePlaceAlone()
    {
        _builder.BuildInTheGame();

        _builder.Write("Save1");
        SaveMetadata save = _builder.Saves.GetSlots().Single();

        save.Title.Should().Be(Samples.PlaceName);
        save.Line.Should().Be(Samples.PlaceLine);
    }

    [Fact]
    public void WritesTheAutomaticSaveOnArrivingInAScene()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        menu.Flow.GameFlow.NewGame();
        _builder.Tick(menu);
        _builder.Tick(menu);

        SaveMetadata save = _builder.Saves.GetSlots().Single();
        save.Slot.Should().Be("Checkpoint");
        save.Kind.Should().Be(SaveKind.Automatic);
        _builder.Travel.Current.Should().Be(GameFlow.FirstScene);
    }

    [Fact]
    public void NeverOnTheTitleNorAfterALoad()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        _builder.Write("Save1");
        _builder.LeaveForTheTitle(menu);
        _builder.Tick(menu);

        _builder.Saves.Load("Save1");
        _builder.Tick(menu);
        _builder.Tick(menu);

        _builder.Saves.GetSlots().Select(save => save.Slot).Should().Equal("Save1");
    }

    [Fact]
    public void WaitsForSavingToBeAllowed()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();
        _builder.Saves.AddBlock(new("Save.Block.Dialogue"));
        menu.Flow.GameFlow.NewGame();
        _builder.Tick(menu);
        _builder.Tick(menu);
        bool waited = _builder.Saves.GetSlots().Count == 0 && _builder.Keeper.IsWaiting;

        _builder.Saves.RemoveBlock(new("Save.Block.Dialogue"));
        _builder.Tick(menu);

        waited.Should().BeTrue();
        _builder.Keeper.IsWaiting.Should().BeFalse();
        _builder.Saves.GetSlots().Select(save => save.Slot).Should().Equal("Checkpoint");
    }
}
