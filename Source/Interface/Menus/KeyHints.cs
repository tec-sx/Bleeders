using System.Numerics;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.Menus;

/// <summary>
/// Makes key hints from the input map, so a rebound key shows: each action's keys by name, the first key of each way it is bound
/// (W, A, S and D, not the arrows too; Enter, not Space too), in capitals, in the chosen language.
/// </summary>
public sealed class KeyHints(InputActions? actions, TextLocalizer localizer)
{
    /// <summary>Raised when the keys change, such as when the player binds one, so hints are made again.</summary>
    public event Action? Changed
    {
        add
        {
            if (actions is not null)
            {
                actions.MapChanged += value;
            }
        }

        remove
        {
            if (actions is not null)
            {
                actions.MapChanged -= value;
            }
        }
    }

    /// <summary>A hint for the actions' keys, or null when none of them is bound to a key or button.</summary>
    public KeyHintViewModel? Of(LocalizedText label, params ReadOnlySpan<Tag> actions)
    {
        string text = localizer.Get(label);
        return Of(text, HintAxis.Any, actions);
    }

    /// <summary>A hint for the keys of an action's ways up and down only, such as W and S.</summary>
    public KeyHintViewModel? Vertical(LocalizedText label, Tag action)
    {
        string text = localizer.Get(label);
        return Of(text, HintAxis.Vertical, [action]);
    }

    /// <summary>A hint for the keys of an action's ways left and right only, such as A and D.</summary>
    public KeyHintViewModel? Horizontal(LocalizedText label, Tag action)
    {
        string text = localizer.Get(label);
        return Of(text, HintAxis.Horizontal, [action]);
    }

    /// <summary>A hint for the actions' keys under a label already in the chosen language, such as a question's answer.</summary>
    public KeyHintViewModel? Of(string label, params ReadOnlySpan<Tag> actions) => Of(label, HintAxis.Any, actions);

    /// <summary>A hint for a move of the mouse that no input action names, such as dragging or the wheel, its name on the key cap.</summary>
    public KeyHintViewModel Gesture(LocalizedText label, LocalizedText gesture)
    {
        string text = localizer.Get(label);
        string name = localizer.Get(gesture);
        string key = name.ToUpperInvariant();
        return new KeyHintViewModel([key], text);
    }

    private static bool Matches(Vector2 value, HintAxis axis)
    {
        switch (axis)
        {
            case HintAxis.Vertical:
                return value.Y != 0;
            case HintAxis.Horizontal:
                return value.X != 0;
            default:
                return true;
        }
    }

    private KeyHintViewModel? Of(string label, HintAxis axis, ReadOnlySpan<Tag> tags)
    {
        if (actions is null)
        {
            return null;
        }

        List<string> keys = [];
        foreach (Tag tag in tags)
        {
            InputActionDefinition? action = actions.Map.Actions.Find(definition => definition.Id == tag);
            if (action is not null)
            {
                AddKeys(action, axis, keys);
            }
        }

        if (keys.Count == 0)
        {
            return null;
        }

        return new KeyHintViewModel(keys, label);
    }

    private void AddKeys(InputActionDefinition action, HintAxis axis, List<string> keys)
    {
        List<Vector2> ways = [];
        foreach (InputBinding binding in action.Bindings)
        {
            LocalizedText? name = KeyNames.Of(binding);
            if (name is null || !Matches(binding.Value, axis) || ways.Contains(binding.Value))
            {
                continue;
            }

            ways.Add(binding.Value);
            string text = localizer.Get(name);
            keys.Add(text.ToUpperInvariant());
        }
    }

    private enum HintAxis
    {
        Any,
        Vertical,
        Horizontal,
    }
}
