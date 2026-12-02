using System.Collections.ObjectModel;
using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Facts;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Character.Abilities;

/// <summary>
/// The abilities' Kinks: three places for the stand-in kinks the fox has picked up (a kink's stage is the fact named by its id), and
/// under them the habits taking hold, up to three, as the facts count them; kept up while it shows as the facts change.
/// </summary>
public sealed partial class KinksViewModel : HubContent
{
    /// <summary>The places for kinks, and the most habits shown taking hold.</summary>
    public const int Places = 3;

    private readonly IFactDatabase _facts;
    private readonly IReadOnlyList<KinkSample> _kinks;

    public KinksViewModel(Game game, IReadOnlyList<KinkSample> kinks)
        : base(game)
    {
        _facts = game.Facts;
        _kinks = kinks;
        Abilities = new AbilityLabels(Localizer);
        Slots = [new KinkSlotViewModel(Abilities), new KinkSlotViewModel(Abilities), new KinkSlotViewModel(Abilities)];
        game.Facts.FactsChanged += RefreshShown;
    }

    public AbilityLabels Abilities { get; }

    public IReadOnlyList<KinkSlotViewModel> Slots { get; }

    public ObservableCollection<KinkFormingViewModel> Forming { get; } = [];

    /// <summary>How many places are taken: 2 OF 3.</summary>
    [ObservableProperty]
    public partial string Held { get; private set; } = string.Empty;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Horizontal(MenuTexts.Choose, MenuInput.Navigate);
    }

    protected override void Refresh()
    {
        List<KinkSample> held = [.. _kinks.Where(kink => _facts.GetFact(kink.Id) > 0).Take(Places)];
        for (int index = 0; index < Slots.Count; index++)
        {
            KinkSlotViewModel slot = Slots[index];
            if (index < held.Count)
            {
                Fill(slot, held[index]);
            }
            else
            {
                Empty(slot);
            }
        }

        Held = MenuTimes.Format(Localizer, AbilityTexts.HeldOf, held.Count, Places);
        List<KinkSample> forming = [.. _kinks.Where(kink => _facts.GetFact(kink.Id) <= 0 && _facts.GetFact(kink.Progress) > 0).Take(Places)];
        RefreshForming(forming);
    }

    private static void Empty(KinkSlotViewModel slot)
    {
        slot.IsEmpty = true;
        slot.Picture = string.Empty;
        slot.Name = string.Empty;
        slot.Description = string.Empty;
        slot.Stage = string.Empty;
        slot.Gain = string.Empty;
        slot.Price = string.Empty;
        slot.DeepensBy = string.Empty;
        slot.IsDeepest = false;
        slot.Progress = 0;
        slot.ProgressText = string.Empty;
        PipViewModel.Light(slot.Pips, 0);
    }

    private void Fill(KinkSlotViewModel slot, KinkSample kink)
    {
        int stage = Math.Clamp(_facts.GetFact(kink.Id), 1, KinkSample.Stages);
        int progress = Math.Clamp(_facts.GetFact(kink.Progress), 0, kink.DeepensAfter);
        string name = Localizer.Get(kink.Name);
        slot.IsEmpty = false;
        slot.Picture = kink.Picture;
        slot.Name = name.ToUpperInvariant();
        slot.Description = Localizer.Get(kink.Description);
        slot.Stage = MenuTimes.Format(Localizer, AbilityTexts.Stage, RomanNumerals.Of(stage));
        slot.Gain = Localizer.Get(kink.Gain);
        slot.Price = Localizer.Get(kink.Price);
        slot.IsDeepest = stage >= KinkSample.Stages;
        PipViewModel.Light(slot.Pips, stage);
        if (slot.IsDeepest)
        {
            slot.DeepensBy = Localizer.Get(AbilityTexts.Deepest);
            slot.Progress = 1;
            slot.ProgressText = string.Empty;
            return;
        }

        slot.DeepensBy = Localizer.Get(kink.DeepensBy);
        slot.Progress = (double)progress / kink.DeepensAfter;
        slot.ProgressText = string.Create(CultureInfo.InvariantCulture, $"{progress} / {kink.DeepensAfter}");
    }

    /// <summary>Lists the habits taking hold, keeping the rows of those still listed.</summary>
    private void RefreshForming(List<KinkSample> forming)
    {
        for (int index = Forming.Count - 1; index >= 0; index--)
        {
            if (!forming.Contains(Forming[index].Kink))
            {
                Forming.RemoveAt(index);
            }
        }

        for (int index = 0; index < forming.Count; index++)
        {
            KinkSample kink = forming[index];
            KinkFormingViewModel? row = Forming.FirstOrDefault(each => each.Kink == kink);
            if (row is null)
            {
                row = new KinkFormingViewModel(kink);
                Forming.Insert(index, row);
            }

            int progress = Math.Clamp(_facts.GetFact(kink.Progress), 0, kink.HoldsAfter);
            string name = Localizer.Get(kink.Name);
            row.Name = name.ToUpperInvariant();
            row.Habit = Localizer.Get(kink.Habit);
            row.Progress = (double)progress / kink.HoldsAfter;
            row.ProgressText = string.Create(CultureInfo.InvariantCulture, $"{progress} / {kink.HoldsAfter}");
        }
    }
}
