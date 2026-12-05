using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;
using Bleeders.Interface.Menus;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

public sealed class KeyBindingsViewModelTests : IDisposable
{
    private static readonly Tag ScanMode = new("Input.ScanMode");
    private static readonly Tag Move = new("Input.Move");

    private readonly KeyBindingsViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheActionsThePlayerMayBindInThreeGroupsWithTheirKeys()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();

        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);

        menu.Path.Should().EndWith("CONTROL  /  KEY BINDINGS");
        bindings.Groups.Select(group => group.Title).Should().Equal("WORLD", "MENUS", "GAME");
        bindings.Groups[0].Rows.Select(row => row.Name).Should().Equal("Walk to, use", "Move", "Run", "Scan mode", "Scan", "Get in, get out", "Hand brake");
        bindings.Groups[1].Rows.Select(row => row.Name).Should().Equal("Hub", "Next page", "Previous page", "Back");
        bindings.Groups[2].Rows.Select(row => row.Name).Should().Equal("Skip", "Quick save", "Quick load");
        KeyBindingsViewModelTestsBuilder.Row(bindings, "Walk to, use").Keys.Should().Equal("MOUSE LEFT");
        KeyBindingsViewModelTestsBuilder.Row(bindings, "Move").Keys.Should().Equal("W", "A", "S", "D");
        KeyBindingsViewModelTestsBuilder.Row(bindings, "Run").Keys.Should().Equal("SHIFT");
        KeyBindingsViewModelTestsBuilder.Row(bindings, "Back").Keys.Should().Equal("ESC");
        bindings.Rows.Should().OnlyContain(row => !row.IsListening);
    }

    [Fact]
    public void ChoosingARowListensForAKeyAndTheHintsSayHowToBindOrKeepTheOld()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        string[] before = [.. menu.Hints.Select(hint => hint.Label)];

        scanMode.ListenCommand.Execute(null);

        before.Should().Equal("ROW", "BIND", "DEFAULT", "SECTION", "PAGE", "RESUME");
        scanMode.IsListening.Should().BeTrue();
        scanMode.Prompt.Should().Be("PRESS A KEY");
        _builder.Actions.IsListening.Should().BeTrue();
        menu.Hints.Should().HaveCount(2, "listening takes every key, so the menu's own hints go");
        menu.Hints[0].Keys.Should().Equal("ANY KEY");
        menu.Hints[0].Label.Should().Be("BIND");
        menu.Hints[1].Keys.Should().Equal("ESC");
        menu.Hints[1].Label.Should().Be("KEEP F");
    }

    [Fact]
    public void AFreeKeyIsBoundAndTheRowStopsListening()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);

        _builder.Press(Key.G, menu);

        scanMode.IsListening.Should().BeFalse();
        scanMode.Keys.Should().Equal("G");
        _builder.Actions.IsListening.Should().BeFalse();
        _builder.Actions.Map.FindAction(ScanMode)!.Bindings[0].Key.Should().Be(Key.G);
        menu.Hints.Select(hint => hint.Label).Should().Contain("PAGE", "the menu reads its keys again");
    }

    [Fact]
    public void AKeyTakenWhereTheActionIsReadTooNamesWhatItDoesAndIsNotBound()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);

        _builder.Press(Key.E, menu);
        string clash = scanMode.Clash;
        bool stillListening = scanMode.IsListening;
        _builder.Press(Key.Number1, menu);

        clash.Should().Be("TAKEN BY GET IN, GET OUT");
        stillListening.Should().BeTrue();
        scanMode.Keys.Should().Equal(["1"], "the sections' keys are only read in menus, where scan mode is not");
        scanMode.Clash.Should().BeEmpty();
        menu.Path.Should().EndWith("CONTROL  /  KEY BINDINGS", "the keys pressed while listening drive nothing else");
    }

    [Fact]
    public void BacksKeyKeepsTheOldKeyAndTheMenuStaysWhereItIs()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);

        _builder.Press(Key.Escape, menu);

        scanMode.IsListening.Should().BeFalse();
        scanMode.Keys.Should().Equal("F");
        menu.IsOpen.Should().BeTrue();
        menu.Path.Should().EndWith("CONTROL  /  KEY BINDINGS");
    }

    [Fact]
    public void GoingBackWhileARowListensKeepsTheOldKeyAndStaysInThePart()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);

        menu.Back();

        scanMode.IsListening.Should().BeFalse();
        _builder.Actions.IsListening.Should().BeFalse();
        menu.IsOpen.Should().BeTrue();
        menu.TakesKeys.Should().BeFalse();
        menu.Path.Should().EndWith("CONTROL  /  KEY BINDINGS");
    }

    [Fact]
    public void MovingListensForTheKeyOfEachWayInTurn()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel move = KeyBindingsViewModelTestsBuilder.Row(bindings, "Move");
        List<string> prompts = [];

        move.ListenCommand.Execute(null);
        foreach (Key key in new[] { Key.I, Key.J, Key.K, Key.L })
        {
            prompts.Add(move.Prompt);
            _builder.Press(key, menu);
        }

        prompts.Should().Equal("PRESS A KEY FOR UP", "PRESS A KEY FOR LEFT", "PRESS A KEY FOR DOWN", "PRESS A KEY FOR RIGHT");
        move.IsListening.Should().BeFalse();
        move.Keys.Should().Equal("I", "J", "K", "L");
        _builder.Actions.Map.FindAction(Move)!.Bindings.Select(binding => binding.Key).Should().Equal(Key.I, Key.J, Key.K, Key.L);
    }

    [Fact]
    public void ResetPutsTheRowInFocusBackToTheGamesKeys()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);
        _builder.Press(Key.G, menu);
        bindings.Focused = scanMode;

        _builder.Press(Key.R, menu);

        scanMode.Keys.Should().Equal("F");
        _builder.Bindings.IsChanged(ScanMode).Should().BeFalse();
    }

    [Fact]
    public void TheBindingsAreSavedForThePlayerWhenThePartCloses()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode").ListenCommand.Execute(null);
        _builder.Press(Key.G, menu);
        InputMap? beforeClosing = _builder.ReadPlayerFile();

        menu.Close();

        beforeClosing.Should().BeNull();
        InputMap saved = _builder.ReadPlayerFile()!;
        saved.Actions.Should().ContainSingle().Which.Id.Should().Be(ScanMode);
    }

    [Fact]
    public void LeavingThePartWhileItListensKeepsTheOldKey()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        scanMode.ListenCommand.Execute(null);

        menu.Close();

        scanMode.IsListening.Should().BeFalse();
        _builder.Actions.IsListening.Should().BeFalse();
        _builder.ReadPlayerFile().Should().BeNull("nothing was bound");
    }

    [Fact]
    public void ChoosingAnotherRowListensForItsKeyInstead()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        BindingViewModel skip = KeyBindingsViewModelTestsBuilder.Row(bindings, "Skip");
        scanMode.ListenCommand.Execute(null);

        skip.ListenCommand.Execute(null);
        _builder.Press(Key.K, menu);

        scanMode.IsListening.Should().BeFalse();
        scanMode.Keys.Should().Equal("F");
        skip.Keys.Should().Equal("K");
    }
}
