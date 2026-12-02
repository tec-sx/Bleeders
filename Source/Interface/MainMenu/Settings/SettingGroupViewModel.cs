using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>A titled group of up to three rows of the settings page, such as DISPLAY.</summary>
public sealed class SettingGroupViewModel(LocalizedText title, TextLocalizer localizer, params IReadOnlyList<SettingViewModel> rows) : ObservableObject
{
    public string Title => localizer.Get(title);

    public IReadOnlyList<SettingViewModel> Rows => rows;

    /// <summary>Shows its title and its rows' texts again, in the language chosen now.</summary>
    public void Relabel()
    {
        OnPropertyChanged(nameof(Title));
        foreach (SettingViewModel row in rows)
        {
            row.Relabel();
        }
    }
}
