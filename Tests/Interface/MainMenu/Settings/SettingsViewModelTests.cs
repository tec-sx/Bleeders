using FlickerVoid.Engine.Graphics.Upscaling;
using FlickerVoid.Engine.Platform.Windowing;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Settings;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.MainMenu.Settings;

public sealed class SettingsViewModelTests : IDisposable
{
    private readonly SettingsViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheSystemsGraphicsFirstInGroupsOverTheRenderersAndTheWindowsSettings()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);

        menu.Path.Should().Be("BLEEDERS  /  PAUSED  /  SETTINGS  /  SYSTEM  /  GRAPHICS");
        graphics.Groups.Select(group => group.Title).Should().Equal("DISPLAY", "LIGHT", "IMAGE");
        graphics.Groups[0].Rows.Select(row => row.Name).Should().Equal("Window", "Resolution", "V-sync");
        graphics.Groups[1].Rows.Select(row => row.Name).Should().Equal("Ray tracing", "Live bounce light");
        graphics.Groups[2].Rows.Select(row => row.Name).Should().Equal("Upscaling", "Ray reconstruction", "Interface size");
        SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Window").ValueText.Should().Be("Windowed");
        SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Resolution").ValueText.Should().Be("1280 × 720");
        SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "V-sync").Value.Should().Be(0);
        SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray tracing").Value.Should().Be(1);
        SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Upscaling").ValueText.Should().Be("DLSS Quality");
        SettingsViewModelTestsBuilder.Row<AmountSettingViewModel>(graphics, "Interface size").ValueText.Should().Be("100%");
    }

    [Fact]
    public void ASwitchSetsItsVariableAtOnceAndWhatNeedsItFollows()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        SwitchSettingViewModel rayTracing = SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray tracing");

        rayTracing.Value = 0;

        _builder.Rendering.RayTracing.Value.Should().BeFalse();
        SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Live bounce light").IsEnabled.Should().BeFalse("it needs ray tracing");
        SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray reconstruction").IsEnabled.Should().BeFalse();
    }

    [Fact]
    public void AChoiceSetsItsVariableToTheOptionAndShowsItsName()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel upscaling = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Upscaling");

        upscaling.Value = 2;

        _builder.Rendering.Upscaling.Value.Should().Be(UpscaleMode.Dlaa);
        upscaling.ValueText.Should().Be("DLAA");
        upscaling.Maximum.Should().Be(2);
    }

    [Fact]
    public void AnAmountSnapsToItsStepsAndShowsItsPercent()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        AmountSettingViewModel size = SettingsViewModelTestsBuilder.Row<AmountSettingViewModel>(graphics, "Interface size");

        size.Value = 93;

        _builder.Interface.Size.Value.Should().BeApproximately(0.95f, 0.0001f);
        size.Value.Should().Be(95);
        size.ValueText.Should().Be("95%");
        size.Minimum.Should().Be(75);
        size.Maximum.Should().Be(125);
    }

    [Fact]
    public void TheCardTellsOfTheRowInFocusAndKeepsItWhileTheFocusIsAway()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        SwitchSettingViewModel rayTracing = SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray tracing");

        graphics.Focused = rayTracing;
        graphics.Focused = null;

        graphics.Card.Should().BeSameAs(rayTracing);
        rayTracing.Heading.Should().Be("RAY TRACING");
        rayTracing.Description.Should().StartWith("Traces shadows");
        rayTracing.CostPips.Should().Equal(true, true, true);
        rayTracing.CostLine.Should().Be("High, on the graphics card");
        rayTracing.Needs.Should().Be("A card that traces rays");
        rayTracing.Without.Should().Be("Shadow maps and baked light");
        graphics.Labels.Cost.Should().Be("COST");
    }

    [Fact]
    public void TheCardTellsOfTheFirstRowBeforeAnyHasTheFocus()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);

        graphics.Card!.Name.Should().Be("Window");
        graphics.Card.CostPips.Should().Equal(false, false, false);
        graphics.Card.Needs.Should().BeEmpty();
    }

    [Fact]
    public void ResetPutsTheRowInFocusBackToItsDefault()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        SwitchSettingViewModel rayTracing = SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray tracing");
        rayTracing.Value = 0;
        graphics.Focused = rayTracing;

        _builder.Press(Key.R, menu);

        _builder.Rendering.RayTracing.Value.Should().BeTrue();
        rayTracing.Value.Should().Be(1);
    }

    [Fact]
    public void TheHintsTellHowToMoveBetweenRowsChangeOneAndPutItBack()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        menu.Hints.Select(hint => hint.Label).Should().StartWith(["ROW", "CHANGE", "DEFAULT", "SECTION", "PAGE"]);
        menu.Hints[0].Keys.Should().Equal("W", "S");
        menu.Hints[1].Keys.Should().Equal("A", "D");
        menu.Hints[2].Keys.Should().Equal("R");
    }

    [Fact]
    public void ANewWindowModeAsksToBeKeptAndGoesBackWhenNotKeptInTenSeconds()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel window = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Window");

        window.Value = 2;

        _builder.Window.Mode.Value.Should().Be(WindowMode.Fullscreen);
        menu.Question!.Question.Should().Be("KEEP THIS DISPLAY?");
        menu.Question.Yes.Should().Be("KEEP");
        menu.Question.No.Should().Be("GO BACK");
        menu.Question.Countdown.Should().Be("10");

        menu.Update(9.5f);
        menu.Question.Should().NotBeNull();
        menu.Update(0.5f);

        menu.Question.Should().BeNull();
        _builder.Window.Mode.Value.Should().Be(WindowMode.Windowed);
        window.ValueText.Should().Be("Windowed");
        _builder.Modes.Should().Equal(WindowMode.Fullscreen, WindowMode.Windowed);
    }

    [Fact]
    public void ANewWindowModeKeptStays()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel window = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Window");
        window.Value = 1;

        menu.Question!.Accept();
        menu.Update(10);

        _builder.Window.Mode.Value.Should().Be(WindowMode.Borderless);
        window.ValueText.Should().Be("Borderless");
    }

    [Fact]
    public void BackAnswersTheQuestionGoBack()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel resolution = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Resolution");
        resolution.Value = 0;

        _builder.Press(Key.Escape, menu);

        menu.IsOpen.Should().BeTrue("Back answered the question");
        _builder.Window.Size.Value.Should().Be(new WindowSize(1280, 720));
    }

    [Fact]
    public void TheResolutionsAreTheDisplaysLargestFirstWithTheWindowsOwnAndAreOffWhileBorderless()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        ChoiceSettingViewModel resolution = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Resolution");
        ChoiceSettingViewModel window = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(graphics, "Window");

        resolution.Options.Select(option => option.Value).Should().Equal("2560x1440", "1920x1080", "1280x720");
        resolution.Value.Should().Be(2);
        resolution.IsEnabled.Should().BeTrue();

        window.Value = 1;

        resolution.IsEnabled.Should().BeFalse("a borderless window takes its display's size");
    }

    [Fact]
    public void WhatThePlayerChangedIsSavedForThemWhenThePartCloses()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        SettingsViewModelTestsBuilder.Row<SwitchSettingViewModel>(graphics, "Ray tracing").Value = 0;
        _builder.ReadUserSettings().Should().BeNull("nothing is saved while the part shows");

        menu.Close();

        string saved = _builder.ReadUserSettings()!;
        saved.Should().Contain("\"r.RayTracing\": false");
        saved.Should().NotContain("r.Upscaling");
    }

    [Fact]
    public void NothingIsSavedWhenNothingChanged()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        menu.Close();

        _builder.ReadUserSettings().Should().BeNull();
    }

    [Fact]
    public void TheSoundSetsTheVolumesInThreeGroups()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        SettingsViewModel sound = SettingsViewModelTestsBuilder.Open(menu, 0, 1);
        SettingsViewModelTestsBuilder.Row<AmountSettingViewModel>(sound, "Music").Value = 50;

        menu.Path.Should().EndWith("SYSTEM  /  SOUND");
        sound.Groups.Select(group => group.Title).Should().Equal("VOLUME", "MUSIC", "WORLD");
        sound.Rows.Select(row => row.Name).Should().Equal("Everything", "Music", "Ambience", "World", "Voices", "Interface");
        _builder.Audio.Music.Value.Should().BeApproximately(0.5f, 0.0001f);
    }

    [Fact]
    public void TheLanguageIsTheTextsAsWrittenOrATranslation()
    {
        MainMenuViewModel menu = _builder.WithTranslation("pl").BuildOnTheSettings();
        SettingsViewModel language = SettingsViewModelTestsBuilder.Open(menu, 0, 2);
        ChoiceSettingViewModel row = SettingsViewModelTestsBuilder.Row<ChoiceSettingViewModel>(language, "Language");

        row.Options.Select(option => option.Value).Should().Equal(string.Empty, "pl");
        row.ValueText.Should().Be("English");

        row.Value = 1;

        _builder.Game.Localization.Culture.Value.Should().Be("pl");
        row.ValueText.Should().BeOneOf("Polski", "pl");
        language.Groups[0].Title.Should().Be("TEXT");
    }

    [Fact]
    public void AGameWithoutAWindowLeavesItsRowsOut()
    {
        MainMenuViewModel menu = _builder.WithoutAWindow().BuildOnTheSettings();

        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);

        graphics.Groups[0].Rows.Select(row => row.Name).Should().Equal("V-sync");
    }

    [Fact]
    public void TheControlsOpenOnTheCameraWhileTheKeysCantBeBound()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        menu.SelectSection(2);

        menu.Path.Should().EndWith("CONTROL  /  CAMERA");
        menu.Root.Selected!.Selected!.Children[0].IsEnabled.Should().BeFalse();
        SettingsViewModelTestsBuilder.Shown(menu).Rows.Should().NotBeEmpty();
    }

    [Fact]
    public void TheGameplayShowsItsRowsWithoutParts()
    {
        MainMenuViewModel menu = _builder.BuildOnTheSettings();

        menu.SelectSection(1);

        menu.Path.Should().EndWith("SETTINGS  /  GAMEPLAY");
        SettingsViewModelTestsBuilder.Shown(menu).Rows.Should().NotBeEmpty();
    }

    [Fact]
    public void ShowsItsTextsInTheChosenLanguage()
    {
        MainMenuViewModel menu = _builder.WithTranslation("pl").BuildOnTheSettings();
        SettingsViewModel graphics = SettingsViewModelTestsBuilder.Shown(menu);
        List<string> names = [];
        graphics.Rows.First().PropertyChanged += (_, change) => names.Add(change.PropertyName ?? string.Empty);

        _builder.Game.Localization.Culture.Value = "pl";

        graphics.Rows.First().Name.Should().Be("Okno");
        names.Should().Contain(name => name.Length == 0 || name == nameof(SettingViewModel.Name));
    }
}
