using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Settings;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// A part of the settings page: its rows in groups of up to three, each over a console variable, and the card telling of the row in
/// focus. A change applies at once, and the player's settings are saved as the part hides; a new display asks to be kept and goes
/// back by itself unless it is within <see cref="KeepSeconds"/>. Reset puts the row in focus back to its default.
/// </summary>
public sealed partial class SettingsViewModel : MenuContent
{
    /// <summary>How long a new display waits to be kept before it goes back by itself.</summary>
    public const float KeepSeconds = 10;

    private readonly TextLocalizer _localizer;
    private readonly UserSettings? _userSettings;
    private bool _changed;

    public SettingsViewModel(Game game, params IReadOnlyList<SettingGroupViewModel> groups)
    {
        _localizer = game.Localization;
        _userSettings = game.Services.GetService<UserSettings>();
        Groups = groups;
        Rows = [.. groups.SelectMany(group => group.Rows)];
        Labels = new MenuLabels(_localizer);
        foreach (SettingViewModel row in Rows)
        {
            row.Changed += HandleChanged;
        }

        Card = Rows.Count > 0 ? Rows[0] : null;
        _localizer.Changed += Relabel;
    }

    public IReadOnlyList<SettingGroupViewModel> Groups { get; }

    /// <summary>Every group's rows, in order.</summary>
    public IReadOnlyList<SettingViewModel> Rows { get; }

    public MenuLabels Labels { get; }

    /// <summary>What has the focus among the rows, as the view hands it; the card follows the rows it is.</summary>
    [ObservableProperty]
    public partial object? Focused { get; set; }

    /// <summary>The row the card tells of: the one in focus, or the last that was.</summary>
    [ObservableProperty]
    public partial SettingViewModel? Card { get; private set; }

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Vertical(SettingTexts.Row, MenuInput.Navigate);
        yield return keys.Horizontal(SettingTexts.Change, MenuInput.Navigate);
        yield return keys.Of(SettingTexts.Default, MenuInput.Reset);
    }

    public override void Read(InputActions actions)
    {
        if (actions.WasPressed(MenuInput.Reset) && Card is { IsEnabled: true } row)
        {
            row.Reset();
        }
    }

    protected override void Refresh()
    {
        foreach (SettingViewModel row in Rows)
        {
            row.Refresh();
        }
    }

    /// <summary>Saves what the player changed while it showed.</summary>
    protected override void Hidden()
    {
        if (!_changed)
        {
            return;
        }

        _changed = false;
        _userSettings?.Save();
    }

    partial void OnFocusedChanged(object? value)
    {
        if (value is SettingViewModel row)
        {
            Card = row;
        }
    }

    private void HandleChanged(SettingViewModel row, string before)
    {
        _changed = true;

        // Rows that need the one changed follow it, such as the resolution the window's mode.
        Refresh();
        if (row.AsksToKeep)
        {
            AskToKeep(row, before);
        }
    }

    private void AskToKeep(SettingViewModel row, string before)
    {
        string question = _localizer.Get(SettingTexts.KeepQuestion);
        string line = _localizer.Get(SettingTexts.KeepLine);
        string keep = _localizer.Get(SettingTexts.Keep);
        string goBack = _localizer.Get(SettingTexts.GoBack);
        QuestionViewModel ask = new(question, line, keep, goBack, onYes: static () => { }, onNo: GoBack, timeLimit: KeepSeconds);
        Ask?.Invoke(ask);

        void GoBack()
        {
            row.Restore(before);
            Refresh();
        }
    }

    private void Relabel()
    {
        foreach (SettingGroupViewModel group in Groups)
        {
            group.Relabel();
        }
    }
}
