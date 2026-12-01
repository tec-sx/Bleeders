using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Inventory.Inventories;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>
/// A cell of the items' grid: a carried stack, or an empty cell when <see cref="Stack"/> is null. The grid keeps its cells and fills
/// them again when the inventory changes, so the cell with the focus keeps it.
/// </summary>
public sealed partial class InventoryCellViewModel(Action<InventoryCellViewModel> select) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEmpty))]
    public partial ItemStack? Stack { get; private set; }

    public bool IsEmpty => Stack is null;

    [ObservableProperty]
    public partial bool IsWorn { get; private set; }

    [ObservableProperty]
    public partial string Name { get; private set; } = string.Empty;

    /// <summary>The units in the stack when more than one.</summary>
    [ObservableProperty]
    public partial string Quantity { get; private set; } = string.Empty;

    /// <summary>Whether it is the cell chosen; checking it, as its tab does, chooses it.</summary>
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>Shows a stack in the cell, or none.</summary>
    public void Fill(ItemStack? stack, string name, bool worn)
    {
        Stack = stack;
        Name = name;
        IsWorn = worn;
        Quantity = string.Empty;
        if (stack is { Quantity: > 1 })
        {
            Quantity = stack.Quantity.ToString(CultureInfo.InvariantCulture);
        }
    }

    [RelayCommand]
    private void Select() => IsSelected = true;

    partial void OnIsSelectedChanged(bool value)
    {
        if (value)
        {
            select(this);
        }
    }
}
