using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Hub.Journal.Map;

/// <summary>The map page's fixed words, in the chosen language: the card's labels and north.</summary>
public sealed class MapLabels : ObservableObject
{
    private readonly TextLocalizer _localizer;

    public MapLabels(TextLocalizer localizer)
    {
        _localizer = localizer;
        localizer.Changed += () => OnPropertyChanged(string.Empty);
    }

    public string Quest => _localizer.Get(MapTexts.Quest);

    public string Next => _localizer.Get(MapTexts.Next);

    public string Away => _localizer.Get(MapTexts.Away);

    public string Tracked => _localizer.Get(MapTexts.Tracked);

    public string North => _localizer.Get(MapTexts.North);
}
