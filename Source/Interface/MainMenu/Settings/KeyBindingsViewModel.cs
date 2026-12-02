using System.Numerics;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

using Microsoft.Extensions.Logging;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// The settings' KEY BINDINGS: the actions the player may bind in three columns (<see cref="BindingActions"/>), each row with its keys.
/// Choosing a row listens for a key for each of its ways in turn (up, left, down and right for moving) while the game reads no action:
/// Back's key keeps the old one, a key that another action takes where this one is read too names that action and waits on, and any
/// other is bound at once. Reset puts the row in focus back to the game's keys, and the player's bindings are saved as it hides.
/// </summary>
public sealed partial class KeyBindingsViewModel : MenuContent
{
    private readonly InputActions _actions;
    private readonly UserBindings _bindings;
    private readonly TextLocalizer _localizer;
    private readonly ILogger<KeyBindingsViewModel> _logger;
    private BindingViewModel? _listening;
    private bool _changed;

    public KeyBindingsViewModel(Game game, InputActions actions, UserBindings bindings)
    {
        _actions = actions;
        _bindings = bindings;
        _localizer = game.Localization;
        _logger = game.LoggerFactory.CreateLogger<KeyBindingsViewModel>();
        List<BindingGroupViewModel> groups = [];
        foreach (BindingGroup group in BindingActions.Groups)
        {
            List<BindingViewModel> rows = BuildRows(group);
            if (rows.Count > 0)
            {
                groups.Add(new BindingGroupViewModel(group.Title, _localizer, rows));
            }
        }

        Groups = groups;
        Rows = [.. groups.SelectMany(group => group.Rows)];
        actions.MapChanged += RefreshShown;
        _localizer.Changed += Relabel;
    }

    /// <summary>The columns: WORLD, MENUS and GAME, each with the rows of the actions the game's map has.</summary>
    public IReadOnlyList<BindingGroupViewModel> Groups { get; }

    /// <summary>Every column's rows, in order.</summary>
    public IReadOnlyList<BindingViewModel> Rows { get; }

    /// <summary>What has the focus among the rows, as the view hands it; Reset puts that row back.</summary>
    [ObservableProperty]
    public partial object? Focused { get; set; }

    public override bool TakesKeys => _listening is not null;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        if (_listening is { } row)
        {
            yield return keys.Gesture(BindingTexts.Bind, BindingTexts.AnyKey);
            string keep = MenuTimes.Format(_localizer, BindingTexts.Keep, row.OldKey);
            yield return keys.Of(keep, MenuInput.Back);
            yield break;
        }

        yield return keys.Vertical(SettingTexts.Row, MenuInput.Navigate);
        yield return keys.Of(BindingTexts.Bind, MenuInput.Accept);
        yield return keys.Of(SettingTexts.Default, MenuInput.Reset);
    }

    /// <summary>Hears the key pressed while a row listens; otherwise Reset puts the row in focus back.</summary>
    public override void Read(InputActions actions)
    {
        if (_listening is { } row)
        {
            Hear(row, actions.Heard);
            return;
        }

        if (actions.WasPressed(MenuInput.Reset) && Focused is BindingViewModel focused)
        {
            _changed = true;
            _bindings.Reset(focused.Action);
        }
    }

    /// <summary>Stops listening, keeping the old key, in place of the menu going back.</summary>
    public override bool Back()
    {
        if (_listening is null)
        {
            return false;
        }

        StopListening();
        return true;
    }

    protected override void Refresh()
    {
        foreach (BindingViewModel row in Rows)
        {
            row.Show(_actions.Map);
        }
    }

    /// <summary>Stops listening, keeping the old key, and saves what the player bound while it showed.</summary>
    protected override void Hidden()
    {
        StopListening();
        if (!_changed)
        {
            return;
        }

        _changed = false;
        string? problem = _bindings.Save();
        if (problem is not null)
        {
            LogNotSaved(problem);
        }
    }

    /// <summary>The ways the game's map binds an action, in its order, leaving out the mouse's movement.</summary>
    private static List<Vector2> WaysOf(InputActionDefinition action)
    {
        List<Vector2> ways = [];
        foreach (InputBinding binding in action.Bindings)
        {
            if (!binding.MouseMovement && !ways.Contains(binding.Value))
            {
                ways.Add(binding.Value);
            }
        }

        return ways;
    }

    private List<BindingViewModel> BuildRows(BindingGroup group)
    {
        List<BindingViewModel> rows = [];
        foreach (Tag action in group.Actions)
        {
            InputActionDefinition? definition = _bindings.Project.FindAction(action);
            if (definition is null)
            {
                continue;
            }

            List<Vector2> ways = WaysOf(definition);
            if (ways.Count == 0)
            {
                continue;
            }

            LocalizedText name = BindingActions.NameOf(action);
            rows.Add(new BindingViewModel(action, name, ways, _localizer, Listen));
        }

        return rows;
    }

    /// <summary>Listens for a key for the row's first way, in place of any row listening.</summary>
    private void Listen(BindingViewModel row)
    {
        StopListening();
        _listening = row;
        row.StartListening();
        _actions.Listen();
        OnHintsChanged();
    }

    private void Hear(BindingViewModel row, InputBinding? heard)
    {
        if (heard is null)
        {
            return;
        }

        if (IsBacksKey(heard))
        {
            StopListening();
            return;
        }

        Tag clash = _actions.Map.FindClash(row.Action, heard);
        if (clash.IsValid)
        {
            LocalizedText name = BindingActions.NameOf(clash);
            row.ShowClash(name);
            _actions.Listen();
            return;
        }

        _changed = true;
        Vector2 way = row.Ways[row.Way];
        _bindings.Bind(row.Action, way, heard);
        if (!row.NextWay())
        {
            StopListening();
            return;
        }

        _actions.Listen();
        OnHintsChanged();
    }

    private bool IsBacksKey(InputBinding heard)
    {
        InputActionDefinition? back = _actions.Map.FindAction(MenuInput.Back);
        return back is not null && back.Bindings.Exists(binding => binding.SharesInput(heard));
    }

    private void StopListening()
    {
        if (_listening is not { } row)
        {
            return;
        }

        _listening = null;
        row.StopListening();
        _actions.StopListening();
        OnHintsChanged();
    }

    private void Relabel()
    {
        foreach (BindingGroupViewModel group in Groups)
        {
            group.Relabel();
        }

        // The keys' names are texts too.
        RefreshShown();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Problem}")]
    private partial void LogNotSaved(string problem);
}
