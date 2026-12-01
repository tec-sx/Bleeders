using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Inventory.Inventories;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>A carried stack that can be worn in the chosen slot, which Wear puts on there.</summary>
public sealed partial class FittingItemViewModel(ItemStack stack, string name, Action<FittingItemViewModel> wear)
{
    public ItemStack Stack { get; } = stack;

    public string Name { get; } = name;

    [RelayCommand]
    private void Wear() => wear(this);
}
