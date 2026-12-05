using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>
/// The key bindings' texts: their groups, the name of each action the player may bind or that may take a key, what a row says while
/// it waits for a key, and the hints. Texts with {0} are formats.
/// </summary>
public static class BindingTexts
{
    public static LocalizedText World { get; } = new("Binding.Group.World", "WORLD", "A group of key bindings: walking about, scanning and driving; in capitals.");

    public static LocalizedText Menus { get; } = new("Binding.Group.Menus", "MENUS", "A group of key bindings: the hub and the menus' pages; in capitals.");

    public static LocalizedText Game { get; } = new("Binding.Group.Game", "GAME", "A group of key bindings: skipping and quick saves; in capitals.");

    public static LocalizedText Use { get; } = new("Binding.Use", "Walk to, use", "A key binding: walking to what was clicked and using it.");

    public static LocalizedText Move { get; } = new("Binding.Move", "Move", "A key binding: walking with keys, one for each way.");

    public static LocalizedText Run { get; } = new("Binding.Run", "Run", "A key binding: running instead of walking, held with the keys or while clicking.");

    public static LocalizedText ScanMode { get; } = new("Binding.ScanMode", "Scan mode", "A key binding: turning scan mode on and off.");

    public static LocalizedText Scan { get; } = new("Binding.Scan", "Scan", "A key binding: scanning what scan mode focuses, held.");

    public static LocalizedText Drive { get; } = new("Binding.Drive", "Get in, get out", "A key binding: getting in a vehicle and out of it.");

    public static LocalizedText HandBrake { get; } = new("Binding.HandBrake", "Hand brake", "A key binding: the vehicle's hand brake, held.");

    public static LocalizedText Hub { get; } = new("Binding.Hub", "Hub", "A key binding: opening and closing the hub.");

    public static LocalizedText NextPage { get; } = new("Binding.NextPage", "Next page", "A key binding: a menu's next page.");

    public static LocalizedText PreviousPage { get; } = new("Binding.PreviousPage", "Previous page", "A key binding: a menu's page before.");

    public static LocalizedText Back { get; } = new("Binding.Back", "Back", "A key binding: going back in a menu, or opening the pause menu.");

    public static LocalizedText Skip { get; } = new("Binding.Skip", "Skip", "A key binding: skipping a cutscene.");

    public static LocalizedText QuickSave { get; } = new("Binding.QuickSave", "Quick save", "A key binding: saving to the quick slot.");

    public static LocalizedText QuickLoad { get; } = new("Binding.QuickLoad", "Quick load", "A key binding: loading the quick slot.");

    public static LocalizedText Navigate { get; } = new("Binding.Navigate", "Moving in menus", "An action that can't be bound, named when a key is taken by it: moving the focus in menus.");

    public static LocalizedText Accept { get; } = new("Binding.Accept", "Taking in menus", "An action that can't be bound, named when a key is taken by it: taking what has the focus.");

    public static LocalizedText Sections { get; } = new("Binding.Sections", "A menu's sections", "Actions that can't be bound, named when a key is taken by one: the first to third section of a page.");

    public static LocalizedText Reset { get; } = new("Binding.Reset", "Default", "An action that can't be bound, named when a key is taken by it: putting a setting back.");

    public static LocalizedText Delete { get; } = new("Binding.Delete", "Delete", "An action that can't be bound, named when a key is taken by it: deleting a save.");

    public static LocalizedText Up { get; } = new("Binding.Way.Up", "UP", "A way of moving, while its key is waited for; in capitals.");

    public static LocalizedText Down { get; } = new("Binding.Way.Down", "DOWN", "A way of moving, while its key is waited for; in capitals.");

    public static LocalizedText Left { get; } = new("Binding.Way.Left", "LEFT", "A way of moving, while its key is waited for; in capitals.");

    public static LocalizedText Right { get; } = new("Binding.Way.Right", "RIGHT", "A way of moving, while its key is waited for; in capitals.");

    public static LocalizedText PressAKey { get; } = new("Binding.PressAKey", "PRESS A KEY", "On a key binding's row while it waits for the key to bind; in capitals.");

    public static LocalizedText PressAKeyFor { get; } = new("Binding.PressAKeyFor", "PRESS A KEY FOR {0}", "On a key binding's row while it waits for the key of one way of moving ({0}: UP, LEFT...); in capitals.");

    public static LocalizedText TakenBy { get; } = new("Binding.TakenBy", "TAKEN BY {0}", "On a key binding's row when the key pressed already does something where this action is read too ({0}: what it does); in capitals.");

    public static LocalizedText Bind { get; } = new("Binding.Hint.Bind", "BIND", "A key hint: choosing a row waits for a key to bind, or the key pressed is bound; shown in capitals.");

    public static LocalizedText AnyKey { get; } = new("Binding.Hint.AnyKey", "Any key", "On a key's cap in a hint: whichever key or mouse button the player presses.");

    public static LocalizedText Keep { get; } = new("Binding.Hint.Keep", "KEEP {0}", "A key hint: this key keeps the key bound before ({0}: its name); shown in capitals.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        World, Menus, Game, Use, Move, Run, ScanMode, Scan, Drive, HandBrake, Hub, NextPage, PreviousPage, Back, Skip, QuickSave, QuickLoad,
        Navigate, Accept, Sections, Reset, Delete, Up, Down, Left, Right, PressAKey, PressAKeyFor, TakenBy, Bind, AnyKey, Keep,
    ];
}
