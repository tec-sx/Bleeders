using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The menus' fixed labels in the chosen language, for views to bind to; they all change when the language does.</summary>
public sealed class MenuLabels : ObservableObject
{
    private readonly TextLocalizer _localizer;

    public MenuLabels(TextLocalizer localizer)
    {
        _localizer = localizer;
        localizer.Changed += () => OnPropertyChanged(string.Empty);
    }

    public string Now => _localizer.Get(MenuTexts.Now);

    public string Time => _localizer.Get(MenuTexts.Time);

    public string Tracked => _localizer.Get(MenuTexts.Tracked);

    public string Played => _localizer.Get(MenuTexts.Played);

    public string LastSave => _localizer.Get(MenuTexts.LastSave);

    /// <summary>Over the settings' card.</summary>
    public string Setting => _localizer.Get(SettingTexts.Setting);

    public string Cost => _localizer.Get(SettingTexts.Cost);

    public string Needs => _localizer.Get(SettingTexts.Needs);

    public string Without => _localizer.Get(SettingTexts.Without);
}
