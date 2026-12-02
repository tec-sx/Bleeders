using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

public sealed class KeyBindingsViewTests : IDisposable
{
    private readonly KeyBindingsViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheGroupsRowsAndKeysWithTheFirstRowInFocus()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);

        XamlView view = _builder.ShowView(menu);

        string[] shown = ["WORLD", "MENUS", "GAME", "Walk to, use", "MOUSE LEFT", "Move", "W", "Quick load", "F9"];
        foreach (string text in shown)
        {
            Noesis.TextBlock block = Views.Find<Noesis.TextBlock>(view.Content, candidate => candidate.Text == text);
            block.IsVisible.Should().BeTrue($"{text} shows");
        }

        _builder.Focused().Should().BeSameAs(bindings.Rows[0]);
        bindings.Focused.Should().BeSameAs(bindings.Rows[0]);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysMoveDownARowAndAcrossToTheNextGroupAndEnterListens()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        _builder.ShowView(menu);

        _builder.Press(Key.S, menu);
        object? down = _builder.Focused();
        _builder.Press(Key.D, menu);
        object? across = _builder.Focused();
        _builder.Press(Key.Enter, menu);

        down.Should().BeSameAs(KeyBindingsViewModelTestsBuilder.Row(bindings, "Move"));
        across.Should().BeOfType<BindingViewModel>().Which.Should().BeOneOf(bindings.Groups[1].Rows);
        ((BindingViewModel)across!).IsListening.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickedRowWaitsForAKeyAndAClickWhileItWaitsIsHeardNotTaken()
    {
        MainMenuViewModel menu = _builder.BuildOnTheKeyBindings();
        KeyBindingsViewModel bindings = KeyBindingsViewModelTestsBuilder.Shown(menu);
        BindingViewModel scanMode = KeyBindingsViewModelTestsBuilder.Row(bindings, "Scan mode");
        BindingViewModel skip = KeyBindingsViewModelTestsBuilder.Row(bindings, "Skip");
        XamlView view = _builder.ShowView(menu);
        Noesis.TextBlock scanModeName = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "Scan mode");
        Noesis.TextBlock skipName = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "Skip");

        _builder.Click(scanModeName, menu);
        Noesis.TextBlock prompt = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "PRESS A KEY");
        bool promptShown = prompt.IsVisible;
        _builder.Click(skipName, menu);

        promptShown.Should().BeTrue();
        scanMode.IsListening.Should().BeTrue();
        scanMode.Clash.Should().Be("TAKEN BY WALK TO, USE", "the click was heard as the left mouse button, which walks in the world");
        skip.IsListening.Should().BeFalse("the rows take no clicks while one waits for a key");
        Views.Problems.Should().BeEmpty();
    }
}
