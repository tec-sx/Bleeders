using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.Hub.Inventory;

/// <summary>
/// An outfit slot: what is worn there, or what covers it, and whether it is the slot chosen. The gear keeps its slots and fills
/// them again, so the slot with the focus keeps it.
/// </summary>
public sealed partial class OutfitSlotViewModel(OutfitSlot slot, Action<OutfitSlotViewModel> select) : ObservableObject
{
    public OutfitSlot Slot { get; } = slot;

    /// <summary>The slot's name in the chosen language.</summary>
    [ObservableProperty]
    public partial string Label { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string ItemName { get; private set; } = string.Empty;

    /// <summary>The name of the picture of what is worn there, or covers it; empty for none.</summary>
    [ObservableProperty]
    public partial string ItemPicture { get; private set; } = string.Empty;

    /// <summary>Whether something worn elsewhere covers it, which <see cref="ItemName"/> then names.</summary>
    [ObservableProperty]
    public partial bool IsBlocked { get; private set; }

    /// <summary>Whether it is the slot chosen; checking it, as its tab does, chooses it.</summary>
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public void Fill(string label, string itemName, string itemPicture, bool blocked)
    {
        Label = label;
        ItemName = itemName;
        ItemPicture = itemPicture;
        IsBlocked = blocked;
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
