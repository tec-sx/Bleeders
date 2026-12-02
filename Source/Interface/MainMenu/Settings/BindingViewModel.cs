using System.Numerics;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// A row of the key bindings: the action's name, its keys in capitals, one for each way it is bound (W, A, S and D for moving), and
/// while it listens, the way it waits for a key for (PRESS A KEY FOR UP) or what took the key just pressed (TAKEN BY ...).
/// </summary>
public sealed partial class BindingViewModel : ObservableObject
{
    private readonly LocalizedText _name;
    private readonly TextLocalizer _localizer;
    private readonly Action<BindingViewModel> _listen;

    public BindingViewModel(Tag action, LocalizedText name, IReadOnlyList<Vector2> ways, TextLocalizer localizer, Action<BindingViewModel> listen)
    {
        Action = action;
        Ways = ways;
        _name = name;
        _localizer = localizer;
        _listen = listen;
    }

    public Tag Action { get; }

    /// <summary>The ways the game's map binds the action, in its order: up, left, down and right for moving, one for a press.</summary>
    public IReadOnlyList<Vector2> Ways { get; }

    public string Name => _localizer.Get(_name);

    /// <summary>The name of the key or button bound to each way, in capitals; empty for a way bound to none.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<string> Keys { get; private set; } = [];

    [ObservableProperty]
    public partial bool IsListening { get; private set; }

    /// <summary>The way it waits for a key for while it listens, by its place among <see cref="Ways"/>.</summary>
    public int Way { get; private set; }

    /// <summary>What it waits for while it listens: PRESS A KEY, or PRESS A KEY FOR UP for a way of moving; empty otherwise.</summary>
    [ObservableProperty]
    public partial string Prompt { get; private set; } = string.Empty;

    /// <summary>What took the key just pressed while it listens, such as TAKEN BY GET IN, GET OUT; empty otherwise.</summary>
    [ObservableProperty]
    public partial string Clash { get; private set; } = string.Empty;

    /// <summary>The name of the key bound to the way it waits for, in capitals, as Back keeps it.</summary>
    public string OldKey => Way < Keys.Count ? Keys[Way] : string.Empty;

    /// <summary>Shows the keys the map binds to each way.</summary>
    public void Show(InputMap map)
    {
        InputActionDefinition? action = map.FindAction(Action);
        List<string> keys = [];
        foreach (Vector2 way in Ways)
        {
            InputBinding? binding = action?.Bindings.Find(candidate => candidate.Value == way && !candidate.MouseMovement);
            LocalizedText? name = binding is null ? null : KeyNames.Of(binding);
            string text = string.Empty;
            if (name is not null)
            {
                text = _localizer.Get(name);
            }

            keys.Add(text.ToUpperInvariant());
        }

        Keys = keys;
    }

    /// <summary>Waits for a key for its first way.</summary>
    public void StartListening()
    {
        IsListening = true;
        Way = 0;
        Clash = string.Empty;
        Prompt = Describe();
    }

    /// <summary>Waits for a key for its next way; false when it has none left.</summary>
    public bool NextWay()
    {
        if (Way + 1 >= Ways.Count)
        {
            return false;
        }

        Way++;
        Clash = string.Empty;
        Prompt = Describe();
        return true;
    }

    /// <summary>Says what took the key just pressed, by the action's name.</summary>
    public void ShowClash(LocalizedText takenBy)
    {
        string name = _localizer.Get(takenBy);
        string clash = MenuTimes.Format(_localizer, BindingTexts.TakenBy, name);
        Clash = clash.ToUpperInvariant();
    }

    public void StopListening()
    {
        IsListening = false;
        Way = 0;
        Clash = string.Empty;
        Prompt = string.Empty;
    }

    /// <summary>Shows its name, and what it waits for, in the language chosen now.</summary>
    public void Relabel()
    {
        OnPropertyChanged(nameof(Name));
        if (IsListening)
        {
            Prompt = Describe();
        }
    }

    private static LocalizedText NameOfWay(Vector2 way)
    {
        if (MathF.Abs(way.Y) > MathF.Abs(way.X))
        {
            return way.Y > 0 ? BindingTexts.Up : BindingTexts.Down;
        }

        return way.X < 0 ? BindingTexts.Left : BindingTexts.Right;
    }

    private string Describe()
    {
        if (Ways.Count < 2)
        {
            return _localizer.Get(BindingTexts.PressAKey);
        }

        Vector2 way = Ways[Way];
        LocalizedText name = NameOfWay(way);
        string text = _localizer.Get(name);
        return MenuTimes.Format(_localizer, BindingTexts.PressAKeyFor, text);
    }

    [RelayCommand]
    private void Listen() => _listen(this);
}
