using System.Collections.ObjectModel;
using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Inventory.Items;
using FlickerVoid.Engine.Inventory.Outfits;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>
/// The inventory's Items: the carried weight and money, a grid of the carried stacks filled up to the inventory's cells, and the
/// chosen stack's card with Use, and Wear or Take off.
/// </summary>
public sealed partial class ItemsViewModel : HubContent
{
    private readonly InventorySystem _inventories;
    private readonly EquipmentSystem _equipment;
    private Guid _selectedStack;
    private bool _filling;

    public ItemsViewModel(Game game)
        : base(game)
    {
        _inventories = game.Services.GetService<InventorySystem>()!;
        _equipment = game.Services.GetService<EquipmentSystem>()!;
        game.Events.Handle((in StackChangedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in MoneyChangedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in CapacityChangedEvent e) => RefreshFor(e.Owner));
        game.Events.Handle((in EquipmentChangedEvent e) => RefreshFor(e.Owner));
    }

    public ObservableCollection<InventoryCellViewModel> Cells { get; } = [];

    [ObservableProperty]
    public partial string Weight { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Money { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial InventoryCellViewModel? Selected { get; private set; }

    [ObservableProperty]
    public partial string SelectedName { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string SelectedDescription { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool CanUse { get; private set; }

    [ObservableProperty]
    public partial bool CanWear { get; private set; }

    [ObservableProperty]
    public partial string WearLabel { get; private set; } = InterfaceTexts.Wear.Text;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Of(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(MenuTexts.Select, MenuInput.Accept);
    }

    protected override void Refresh()
    {
        float weight = _inventories.GetTotalWeight(Owner);
        float limit = _inventories.GetWeightLimit(Owner);
        int money = _inventories.GetMoney(Owner);
        Weight = string.Create(CultureInfo.InvariantCulture, $"{weight:0.#} / {limit:0.#} kg");
        Money = money.ToString(CultureInfo.InvariantCulture);
        RefreshCells();
        RefreshSelected();
    }

    [RelayCommand]
    private void Use()
    {
        _inventories.UseStack(Owner, _selectedStack);
        Refresh();
    }

    [RelayCommand]
    private void ToggleWorn()
    {
        Tag worn = FindWornSlot(_selectedStack);
        if (worn.IsValid)
        {
            _equipment.Unequip(Owner, worn);
        }
        else
        {
            _equipment.EquipStack(Owner, _selectedStack);
        }

        Refresh();
    }

    private void SelectCell(InventoryCellViewModel cell)
    {
        if (_filling)
        {
            return;
        }

        _filling = true;
        _selectedStack = cell.Stack?.Id ?? Guid.Empty;
        foreach (InventoryCellViewModel each in Cells)
        {
            each.IsSelected = each == cell && !cell.IsEmpty;
        }

        _filling = false;
        RefreshSelected();
    }

    /// <summary>Fills the cells kept in place, adding or taking away only as many as the capacity changed by.</summary>
    private void RefreshCells()
    {
        _filling = true;
        IReadOnlyList<ItemStack> stacks = _inventories.GetStacks(Owner);
        int capacity = _inventories.GetCellCapacity(Owner);
        int count = Math.Max(capacity, stacks.Count);
        while (Cells.Count > count)
        {
            Cells.RemoveAt(Cells.Count - 1);
        }

        while (Cells.Count < count)
        {
            Cells.Add(new InventoryCellViewModel(SelectCell));
        }

        for (int index = 0; index < count; index++)
        {
            InventoryCellViewModel cell = Cells[index];
            if (index >= stacks.Count)
            {
                cell.Fill(null, string.Empty, false);
                cell.IsSelected = false;
                continue;
            }

            ItemStack stack = stacks[index];
            bool worn = _equipment.IsStackEquipped(Owner, stack.Id);
            string name = DisplayNames.Of(stack.Item, Localizer);
            cell.Fill(stack, name, worn);
            cell.IsSelected = stack.Id == _selectedStack;
        }

        _filling = false;
    }

    private void RefreshSelected()
    {
        Selected = Cells.FirstOrDefault(cell => cell.IsSelected);
        ItemStack? stack = Selected?.Stack;
        if (stack is null)
        {
            _selectedStack = Guid.Empty;
            SelectedName = string.Empty;
            SelectedDescription = string.Empty;
            CanUse = false;
            CanWear = false;
            WearLabel = Localizer.Get(InterfaceTexts.Wear);
            return;
        }

        ShowItemText(stack.Item);
        CanUse = stack.Item.IsUsable && _inventories.CanUseStack(Owner, stack.Id);
        Tag worn = FindWornSlot(stack.Id);
        if (worn.IsValid)
        {
            CanWear = _equipment.CanUnequip(Owner, worn);
            WearLabel = Localizer.Get(InterfaceTexts.TakeOff);
        }
        else
        {
            CanWear = _equipment.CanEquipStack(Owner, stack.Id);
            WearLabel = Localizer.Get(InterfaceTexts.Wear);
        }
    }

    private void ShowItemText(ItemDefinition item)
    {
        SelectedName = DisplayNames.Of(item, Localizer);
        LocalizedText description = item.Display.LongDescription;
        if (description.IsEmpty)
        {
            description = item.Display.ShortDescription;
        }

        SelectedDescription = Localizer.Get(description);
    }

    private Tag FindWornSlot(Guid stack)
    {
        if (stack == Guid.Empty)
        {
            return Tag.None;
        }

        IReadOnlyList<EquippedItem> worn = _equipment.GetAllEquipped(Owner);
        EquippedItem? found = worn.FirstOrDefault(item => item.Stack == stack);
        return found?.Slot ?? Tag.None;
    }
}
