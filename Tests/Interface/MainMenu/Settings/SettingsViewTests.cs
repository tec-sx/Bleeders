using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;

using Silk.NET.Input;
using Silk.NET.Maths;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

public sealed class SettingsViewTests : IDisposable
{
    private readonly SettingsViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheGraphicsWithTheFirstRowInFocusAndItsCard()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);

        XamlView view = _builder.ShowView(menu);

        Noesis.TextBlock heading = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "WINDOW");
        Noesis.TextBlock size = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "1280 × 720");
        heading.IsVisible.Should().BeTrue();
        size.IsVisible.Should().BeTrue();
        _builder.Focused().Should().BeSameAs(graphics.Rows[0]);
        graphics.Focused.Should().BeSameAs(graphics.Rows[0]);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysMoveBetweenRowsAndChangeTheOneInFocus()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        _builder.ShowView(menu);

        _builder.Press(Key.S, menu);
        _builder.Press(Key.S, menu);
        _builder.Press(Key.D, menu);

        SwitchSettingViewModel vsync = SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "V-sync");
        _builder.Focused().Should().BeSameAs(vsync);
        graphics.Card.Should().BeSameAs(vsync);
        _builder.Rendering.VSync.Value.Should().BeTrue();

        _builder.Press(Key.A, menu);

        _builder.Rendering.VSync.Value.Should().BeFalse();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysPassOverARowThatCantBeChanged()
    {
        _builder.Window.Mode.Value = WindowMode.Borderless;
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        _builder.ShowView(menu);

        _builder.Press(Key.S, menu);

        _builder.Focused().Should().BeSameAs(SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "V-sync"));
    }

    [Fact]
    public void AChoiceOfManyOptionsKeepsTheOneChosen()
    {
        Vector2D<int>[] sizes = [.. Enumerable.Range(0, 14).Select(index => new Vector2D<int>(3840 - (index * 160), 2160 - (index * 90)))];
        _builder.WithDisplaySizes(sizes);
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel resolution = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Resolution");

        _builder.ShowView(menu);

        resolution.Options.Should().HaveCount(15);
        resolution.Value.Should().Be(14);
        _builder.Window.Size.Value.Should().Be(new WindowSize(1280, 720));
        menu.Question.Should().BeNull();
    }

    [Fact]
    public void AClickOnASwitchsCellTakesIt()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        XamlView view = _builder.ShowView(menu);
        Noesis.TextBlock on = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "ON");

        _builder.Click(on, menu);

        _builder.Rendering.VSync.Value.Should().BeTrue("the first switch is v-sync's");
    }

    [Fact]
    public void ANewDisplayAsksOverTheSettingsWithKeepInFocus()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        XamlView view = _builder.ShowView(menu);

        _builder.Press(Key.D, menu);

        Noesis.TextBlock question = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "KEEP THIS DISPLAY?");
        question.IsVisible.Should().BeTrue();
        _builder.Focused().Should().BeSameAs(menu.Question);
        _builder.Window.Mode.Value.Should().Be(WindowMode.Borderless);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsTheSoundAndTheLanguageWithoutProblems()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        XamlView view = _builder.ShowView(menu);

        _builder.Press(Key.S, menu);
        SettingsViewModelTestsBuilder.Open(menu, 0, 1);
        _builder.Press(Key.S, menu);
        SettingsViewModelTestsBuilder.Open(menu, 0, 2);
        _builder.Press(Key.S, menu);
        menu.SelectSection(1);
        _builder.Press(Key.S, menu);
        menu.SelectSection(2);
        _builder.Press(Key.S, menu);

        Noesis.TextBlock percent = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "100%");
        percent.Should().NotBeNull();
        Views.Problems.Should().BeEmpty();
    }
}
