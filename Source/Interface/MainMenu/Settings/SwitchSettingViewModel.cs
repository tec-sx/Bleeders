using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Debugging;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>A row that is on or off, held by its editor as a slider of two steps (0 off, 1 on), so left and right flip it.</summary>
public sealed partial class SwitchSettingViewModel : SettingViewModel
{
    private readonly ConsoleVariable<bool> _variable;

    public SwitchSettingViewModel(ConsoleVariable<bool> variable, SettingInfo info, TextLocalizer localizer, Func<bool>? isAvailable = null)
        : base(variable, info, localizer, isAvailable)
    {
        _variable = variable;
        Refresh();
    }

    /// <summary>0 off, 1 on.</summary>
    [ObservableProperty]
    public partial double Value { get; set; }

    public string Off => Localizer.Get(SettingTexts.Off);

    public string On => Localizer.Get(SettingTexts.On);

    protected override void Read() => Value = _variable.Value ? 1 : 0;

    partial void OnValueChanged(double value) => Change(() => _variable.Value = value >= 0.5);
}
