using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Debugging;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// A row that takes an amount between two, such as a volume from 0 to 1, held by its editor as a slider in percent that moves a step a
/// key, with the percent beside it; the amount snaps to the steps.
/// </summary>
public sealed partial class AmountSettingViewModel : SettingViewModel
{
    private const double Percent = 100;

    private readonly ConsoleVariable<float> _variable;

    public AmountSettingViewModel(
        ConsoleVariable<float> variable, SettingInfo info, TextLocalizer localizer, float minimum = 0, float maximum = 1, float step = 0.05f)
        : base(variable, info, localizer, null)
    {
        _variable = variable;
        Minimum = Math.Round(minimum * Percent);
        Maximum = Math.Round(maximum * Percent);
        Step = Math.Round(step * Percent);
        Refresh();
    }

    /// <summary>The least it takes, in percent.</summary>
    public double Minimum { get; }

    /// <summary>The most it takes, in percent.</summary>
    public double Maximum { get; }

    /// <summary>How far a key moves it, in percent.</summary>
    public double Step { get; }

    /// <summary>The amount in percent.</summary>
    [ObservableProperty]
    public partial double Value { get; set; }

    /// <summary>The amount as the chosen language writes a percent, beside the slider.</summary>
    [ObservableProperty]
    public partial string ValueText { get; private set; } = string.Empty;

    protected override void Read()
    {
        double percent = Math.Round(_variable.Value * Percent);
        Value = percent;
        ValueText = MenuTimes.Format(Localizer, SettingTexts.Percent, percent);
    }

    partial void OnValueChanged(double value)
    {
        double steps = Math.Round(value / Step);
        double snapped = Math.Clamp(steps * Step, Minimum, Maximum);
        Change(() => _variable.Value = (float)(snapped / Percent));
    }
}
