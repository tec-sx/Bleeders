using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Debugging;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// A row that takes one of a few values, held by its editor as a slider of whole steps, one an option, with the option's name between
/// arrows. A value none of its options names, such as one typed in the console, shows as the console writes it.
/// </summary>
public sealed partial class ChoiceSettingViewModel : SettingViewModel
{
    public ChoiceSettingViewModel(
        ConsoleVariable variable, SettingInfo info, IReadOnlyList<SettingOption> options, TextLocalizer localizer, Func<bool>? isAvailable = null)
        : base(variable, info, localizer, isAvailable)
    {
        Options = options;
        Maximum = Math.Max(options.Count - 1, 0);
        Refresh();
    }

    public IReadOnlyList<SettingOption> Options { get; }

    /// <summary>The last option's place, the slider's maximum.</summary>
    public int Maximum { get; }

    /// <summary>The place of the option chosen.</summary>
    [ObservableProperty]
    public partial double Value { get; set; }

    /// <summary>The name of the option chosen, between the arrows.</summary>
    [ObservableProperty]
    public partial string ValueText { get; private set; } = string.Empty;

    protected override void Read()
    {
        int index = IndexOf(Variable.Text);
        if (index < 0)
        {
            ValueText = Variable.Text;
            return;
        }

        Value = index;
        ValueText = Options[index].Show(Localizer);
    }

    partial void OnValueChanged(double value)
    {
        if (Options.Count == 0)
        {
            return;
        }

        int index = (int)Math.Round(value);
        SettingOption option = Options[Math.Clamp(index, 0, Maximum)];
        Change(() => Variable.TrySet(option.Value));
    }

    private int IndexOf(string text)
    {
        for (int index = 0; index < Options.Count; index++)
        {
            if (string.Equals(Options[index].Value, text, StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }

        return -1;
    }
}
