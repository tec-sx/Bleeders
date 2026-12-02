using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>The abilities' fixed words, in the chosen language: the skills' and perks' cards, the trees' legend and the kinks' headings.</summary>
public sealed class AbilityLabels : ObservableObject
{
    private readonly TextLocalizer _localizer;

    public AbilityLabels(TextLocalizer localizer)
    {
        _localizer = localizer;
        localizer.Changed += () => OnPropertyChanged(string.Empty);
    }

    public string Level => _localizer.Get(AbilityTexts.Level);

    public string Checks => _localizer.Get(AbilityTexts.Checks);

    public string GrowsBy => _localizer.Get(AbilityTexts.GrowsBy);

    public string Perks => _localizer.Get(AbilityTexts.Perks);

    public string ItsPerks => _localizer.Get(AbilityTexts.ItsPerks);

    public string Perk => _localizer.Get(AbilityTexts.Perk);

    public string Gives => _localizer.Get(AbilityTexts.Gives);

    public string Needs => _localizer.Get(AbilityTexts.Needs);

    public string Cost => _localizer.Get(AbilityTexts.Cost);

    public string Take => _localizer.Get(AbilityTexts.Take);

    public string Taken => _localizer.Get(AbilityTexts.Taken);

    public string CanBeTaken => _localizer.Get(AbilityTexts.CanBeTaken);

    public string Locked => _localizer.Get(AbilityTexts.Locked);

    public string Yours => _localizer.Get(AbilityTexts.Yours);

    public string DeepensBy => _localizer.Get(AbilityTexts.DeepensBy);

    public string NoKink => _localizer.Get(AbilityTexts.NoKink);

    public string NoKinkLine => _localizer.Get(AbilityTexts.NoKinkLine);

    public string TakingHold => _localizer.Get(AbilityTexts.TakingHold);
}
