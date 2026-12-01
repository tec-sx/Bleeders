using System.Collections.ObjectModel;
using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Attributes.Modifiers;
using FlickerVoid.Engine.Attributes.Rules;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Gameplay.Conditions;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Inventory.Inventories;
using FlickerVoid.Engine.Inventory.Items;
using FlickerVoid.Engine.Inventory.Outfits;
using FlickerVoid.Engine.Runtime.Data;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>
/// The inventory's Items: the carried weight and money, a grid of the carried stacks filled up to the inventory's cells, and the
/// chosen stack's card (its picture, kind, weight and worth, what using it does) with Use, and Wear or Take off. The cell in focus is
/// the one chosen; Enter on it uses it, or wears it or takes it off when it can't be used.
/// </summary>
public sealed partial class ItemsViewModel : HubContent
{
    private const string Separator = ", ";

    private readonly InventorySystem _inventories;
    private readonly EquipmentSystem _equipment;
    private readonly AttributeSystem? _attributes;
    private readonly DataAssets? _data;
    private Guid _selectedStack;
    private bool _filling;

    public ItemsViewModel(Game game)
        : base(game)
    {
        _inventories = game.Services.GetService<InventorySystem>()!;
        _equipment = game.Services.GetService<EquipmentSystem>()!;
        _attributes = game.Services.GetService<AttributeSystem>();
        _data = game.Services.GetService<DataAssets>();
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

    /// <summary>The cell in focus in the view, handed over by its focused item; a cell with a stack becomes the one chosen.</summary>
    public object? Focused
    {
        get => Selected;
        set
        {
            if (value is InventoryCellViewModel { IsEmpty: false } cell)
            {
                cell.IsSelected = true;
            }
        }
    }

    /// <summary>The chosen stack's name in capitals.</summary>
    [ObservableProperty]
    public partial string SelectedName { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string SelectedPicture { get; private set; } = string.Empty;

    /// <summary>The kind of item, its category's last part in capitals: DRINK.</summary>
    [ObservableProperty]
    public partial string SelectedCategory { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string SelectedDescription { get; private set; } = string.Empty;

    /// <summary>What the stack weighs: 0.5 kg each, 1 kg.</summary>
    [ObservableProperty]
    public partial string SelectedWeight { get; private set; } = string.Empty;

    /// <summary>What the stack is worth: 2 each; empty for an item without a price.</summary>
    [ObservableProperty]
    public partial string SelectedWorth { get; private set; } = string.Empty;

    /// <summary>What using it does: the attributes it changes and the modifiers it puts on, such as Intoxication +30, Drunk.</summary>
    [ObservableProperty]
    public partial string SelectedDoes { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool CanUse { get; private set; }

    /// <summary>What using the chosen stack is called: its own word (DRINK), else USE.</summary>
    [ObservableProperty]
    public partial string UseLabel { get; private set; } = InterfaceTexts.Use.Text;

    [ObservableProperty]
    public partial bool CanWear { get; private set; }

    [ObservableProperty]
    public partial string WearLabel { get; private set; } = InterfaceTexts.Wear.Text;

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Of(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(InterfaceTexts.Use, MenuInput.Accept);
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

    /// <summary>Chooses the cell and uses its stack, or wears it or takes it off when it can't be used.</summary>
    private void Act(InventoryCellViewModel cell)
    {
        if (cell.IsEmpty)
        {
            return;
        }

        cell.IsSelected = true;
        if (CanUse)
        {
            Use();
        }
        else if (CanWear)
        {
            ToggleWorn();
        }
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
            Cells.Add(new InventoryCellViewModel(SelectCell, Act));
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
            SelectedPicture = string.Empty;
            SelectedCategory = string.Empty;
            SelectedDescription = string.Empty;
            SelectedWeight = string.Empty;
            SelectedWorth = string.Empty;
            SelectedDoes = string.Empty;
            CanUse = false;
            UseLabel = Localizer.Get(InterfaceTexts.Use);
            CanWear = false;
            WearLabel = Localizer.Get(InterfaceTexts.Wear);
            return;
        }

        ShowItemText(stack.Item);
        ShowItemFacts(stack);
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
        string name = DisplayNames.Of(item, Localizer);
        SelectedName = name.ToUpperInvariant();
        SelectedPicture = item.Display.Icon;
        SelectedCategory = string.Empty;
        if (item.Category.IsValid)
        {
            string category = DisplayNames.Leaf(item.Category);
            SelectedCategory = category.ToUpperInvariant();
        }

        LocalizedText description = item.Display.LongDescription;
        if (description.IsEmpty)
        {
            description = item.Display.ShortDescription;
        }

        SelectedDescription = Localizer.Get(description);
        UsableFragment? usable = item.FindFragment<UsableFragment>();
        LocalizedText use = InterfaceTexts.Use;
        if (usable is not null && !usable.Label.IsEmpty)
        {
            use = usable.Label;
        }

        string useLabel = Localizer.Get(use);
        UseLabel = useLabel.ToUpperInvariant();
        SelectedDoes = DescribeUse(usable);
    }

    /// <summary>The stack's weight and worth, each and in all when it holds more than one.</summary>
    private void ShowItemFacts(ItemStack stack)
    {
        float weight = stack.Item.Weight;
        if (stack.Quantity > 1)
        {
            float total = weight * stack.Quantity;
            SelectedWeight = MenuTimes.Format(Localizer, InterfaceTexts.WeightEach, weight, total);
        }
        else
        {
            SelectedWeight = MenuTimes.Format(Localizer, InterfaceTexts.WeightOf, weight);
        }

        ValueFragment? value = stack.Item.FindFragment<ValueFragment>();
        if (value is null)
        {
            SelectedWorth = string.Empty;
        }
        else if (stack.Quantity > 1)
        {
            SelectedWorth = MenuTimes.Format(Localizer, InterfaceTexts.WorthEach, value.BasePrice);
        }
        else
        {
            SelectedWorth = value.BasePrice.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>What using an item does, as the player reads it: each attribute it changes and by how much, each modifier it puts on.</summary>
    private string DescribeUse(UsableFragment? usable)
    {
        if (usable is null)
        {
            return string.Empty;
        }

        List<string> parts = [];
        foreach (Effect effect in usable.Effects.Effects)
        {
            switch (effect)
            {
                case ModifyAttributeEffect modify:
                    string attribute = DisplayNames.OfAttribute(modify.Attribute, _attributes, Localizer);
                    string delta = modify.Delta.ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture);
                    parts.Add(attribute + " " + delta);
                    break;
                case ApplyModifierEffect apply:
                    ModifierDefinition? modifier = LoadModifier(apply.Modifier);
                    if (modifier is not null)
                    {
                        parts.Add(DisplayNames.Of(modifier, Localizer));
                    }

                    break;
            }
        }

        return string.Join(Separator, parts);
    }

    private ModifierDefinition? LoadModifier(string path)
    {
        if (_data is null || path.Length == 0)
        {
            return null;
        }

        try
        {
            return _data.Load<ModifierDefinition>(path);
        }
        catch (Exception exception) when (exception is InvalidDataException or IOException)
        {
            return null;
        }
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
