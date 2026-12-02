using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>A titled column of the key bindings, such as WORLD, and its rows.</summary>
public sealed class BindingGroupViewModel(LocalizedText title, TextLocalizer localizer, IReadOnlyList<BindingViewModel> rows) : ObservableObject
{
    public string Title => localizer.Get(title);

    public IReadOnlyList<BindingViewModel> Rows => rows;

    /// <summary>Shows its title and its rows' texts again, in the language chosen now.</summary>
    public void Relabel()
    {
        OnPropertyChanged(nameof(Title));
        foreach (BindingViewModel row in rows)
        {
            row.Relabel();
        }
    }
}
