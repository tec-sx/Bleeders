using System.Collections.ObjectModel;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Inventory.Items;
using FlickerVoid.Engine.Inventory.Outfits;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Ui.Stages;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>
/// The inventory's Gear: the protagonist turning on a stage between its outfit slots, three a side. Choosing a slot lists the carried
/// stacks that can be worn there, each with Wear, and Take off for what is worn there.
/// </summary>
public sealed partial class GearViewModel : HubContent
{
    /// <summary>The protagonist on the stage in the middle of the gear.</summary>
    public const string StageScene = "Stages/Protagonist.fvscene";

    private readonly InventorySystem _inventories;
    private readonly EquipmentSystem _equipment;
    private Tag _chosen;
    private bool _filling;

    public GearViewModel(Game game)
        : base(game)
    {
        _inventories = game.Services.GetService<InventorySystem>()!;
        _equipment = game.Services.GetService<EquipmentSystem>()!;
        StageSystem? stages = game.Services.GetService<StageSystem>();
        Stage = stages?.Create(StageScene);
        foreach (OutfitSlot slot in OutfitSlots)
        {
            Slots.Add(new OutfitSlotViewModel(slot, Choose));
        }

        LeftSlots = [.. Slots.Take(3)];
        RightSlots = [.. Slots.Skip(3)];

        game.Events.Handle((in StackChangedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in EquipmentChangedEvent e) => RefreshFor(e.Owner));
    }

    /// <summary>The slots, the first three at the left of the stage and the rest at its right.</summary>
    public static IReadOnlyList<OutfitSlot> OutfitSlots { get; } =
    [
        new(new Tag("Equipment.Slot.Head"), InterfaceTexts.Head),
        new(new Tag("Equipment.Slot.UpperBody"), InterfaceTexts.UpperBody),
        new(new Tag("Equipment.Slot.Coat"), InterfaceTexts.Coat),
        new(new Tag("Equipment.Slot.LowerBody"), InterfaceTexts.LowerBody),
        new(new Tag("Equipment.Slot.Shoes"), InterfaceTexts.Shoes),
        new(new Tag("Equipment.Slot.Storage"), InterfaceTexts.Storage),
    ];

    /// <summary>The protagonist turning in the middle; null in a game without stages.</summary>
    public Stage? Stage { get; }

    public ObservableCollection<OutfitSlotViewModel> Slots { get; } = [];

    /// <summary>The slots at the left of the stage: head, upper body, coat.</summary>
    public IReadOnlyList<OutfitSlotViewModel> LeftSlots { get; }

    /// <summary>The slots at the right of the stage: lower body, shoes, storage.</summary>
    public IReadOnlyList<OutfitSlotViewModel> RightSlots { get; }

    /// <summary>The carried stacks that can be worn in the chosen slot.</summary>
    public ObservableCollection<FittingItemViewModel> Fitting { get; } = [];

    /// <summary>The chosen slot's name; empty before one is chosen.</summary>
    [ObservableProperty]
    public partial string ChosenSlot { get; private set; } = string.Empty;

    /// <summary>Whether what is worn in the chosen slot can be taken off.</summary>
    [ObservableProperty]
    public partial bool CanTakeOff { get; private set; }

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Of(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(MenuTexts.Select, MenuInput.Accept);
    }

    protected override void Refresh()
    {
        _filling = true;
        foreach (OutfitSlotViewModel slot in Slots)
        {
            ItemDefinition? shown = _equipment.GetEquipped(Owner, slot.Slot.Slot);
            bool blocked = false;
            if (shown is null)
            {
                shown = _equipment.GetBlockingItem(Owner, slot.Slot.Slot);
                blocked = shown is not null;
            }

            string name = string.Empty;
            string picture = string.Empty;
            if (shown is not null)
            {
                name = DisplayNames.Of(shown, Localizer);
                picture = shown.Display.Icon;
            }

            string label = Localizer.Get(slot.Slot.Label);
            slot.Fill(label, name, picture, blocked);
            slot.IsSelected = slot.Slot.Slot == _chosen;
        }

        _filling = false;
        RefreshChosen();
    }

    [RelayCommand]
    private void TakeOff()
    {
        if (_chosen.IsValid)
        {
            _equipment.Unequip(Owner, _chosen);
            Refresh();
        }
    }

    private void Choose(OutfitSlotViewModel slot)
    {
        if (!_filling)
        {
            _chosen = slot.Slot.Slot;
            Refresh();
        }
    }

    private void Wear(FittingItemViewModel item)
    {
        _equipment.EquipStack(Owner, item.Stack.Id, _chosen);
        Refresh();
    }

    private void RefreshChosen()
    {
        Fitting.Clear();
        OutfitSlotViewModel? chosen = Slots.FirstOrDefault(slot => slot.IsSelected);
        ChosenSlot = chosen?.Label ?? string.Empty;
        CanTakeOff = chosen is not null && _equipment.GetEquipped(Owner, _chosen) is not null && _equipment.CanUnequip(Owner, _chosen);
        if (chosen is null)
        {
            return;
        }

        foreach (ItemStack stack in _inventories.GetStacks(Owner))
        {
            if (_equipment.IsStackEquipped(Owner, stack.Id) || !_equipment.CanEquipStack(Owner, stack.Id, _chosen))
            {
                continue;
            }

            string name = DisplayNames.Of(stack.Item, Localizer);
            Fitting.Add(new FittingItemViewModel(stack, name, Wear));
        }
    }
}
