using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// One value a choice row takes: the variable's value as text, and the name it shows as, a text of the game's (a format filled with
/// values, such as a resolution's) or a name shown as it is, such as a language's own.
/// </summary>
public sealed class SettingOption
{
    private readonly LocalizedText? _label;
    private readonly object[] _values;
    private readonly string _shown;

    public SettingOption(string value, LocalizedText label, params object[] values)
    {
        Value = value;
        _label = label;
        _values = values;
        _shown = string.Empty;
    }

    public SettingOption(string value, string shown)
    {
        Value = value;
        _values = [];
        _shown = shown;
    }

    /// <summary>The variable's value for it, as the console writes it.</summary>
    public string Value { get; }

    /// <summary>Its name in the chosen language.</summary>
    public string Show(TextLocalizer localizer)
    {
        if (_label is null)
        {
            return _shown;
        }

        return MenuTimes.Format(localizer, _label, _values);
    }
}
