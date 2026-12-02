using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Gameplay.Protagonist.Resources.Knowledge.Scanning;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// The actions the player may bind, in the bindings screen's three groups (WORLD, MENUS, GAME), and the names of those and of the
/// menus' own keys (moving, taking, the sections, Reset, Delete), which the player can't bind, so nobody can unbind their way out of a
/// menu, but which a key pressed may be taken by.
/// </summary>
public static class BindingActions
{
    private static readonly Tag QuickSave = new("Input.QuickSave");
    private static readonly Tag QuickLoad = new("Input.QuickLoad");

    private static readonly Dictionary<Tag, LocalizedText> Names = new()
    {
        [ClickControlSystem.Use] = BindingTexts.Use,
        [WalkControlSystem.Move] = BindingTexts.Move,
        [WalkControlSystem.Run] = BindingTexts.Run,
        [ScannerSystem.ScanMode] = BindingTexts.ScanMode,
        [ScannerSystem.Scan] = BindingTexts.Scan,
        [DriveControlSystem.Drive] = BindingTexts.Drive,
        [DriveControlSystem.HandBrake] = BindingTexts.HandBrake,
        [MenuInput.Hub] = BindingTexts.Hub,
        [MenuInput.NextPage] = BindingTexts.NextPage,
        [MenuInput.PreviousPage] = BindingTexts.PreviousPage,
        [MenuInput.Back] = BindingTexts.Back,
        [CameraControlSystem.Skip] = BindingTexts.Skip,
        [QuickSave] = BindingTexts.QuickSave,
        [QuickLoad] = BindingTexts.QuickLoad,
        [MenuInput.Navigate] = BindingTexts.Navigate,
        [MenuInput.Accept] = BindingTexts.Accept,
        [MenuInput.First] = BindingTexts.Sections,
        [MenuInput.Second] = BindingTexts.Sections,
        [MenuInput.Third] = BindingTexts.Sections,
        [MenuInput.Reset] = BindingTexts.Reset,
        [MenuInput.Delete] = BindingTexts.Delete,
    };

    public static IReadOnlyList<BindingGroup> Groups { get; } =
    [
        new(BindingTexts.World,
            [ClickControlSystem.Use, WalkControlSystem.Move, WalkControlSystem.Run, ScannerSystem.ScanMode, ScannerSystem.Scan, DriveControlSystem.Drive, DriveControlSystem.HandBrake]),
        new(BindingTexts.Menus, [MenuInput.Hub, MenuInput.NextPage, MenuInput.PreviousPage, MenuInput.Back]),
        new(BindingTexts.Game, [CameraControlSystem.Skip, QuickSave, QuickLoad]),
    ];

    /// <summary>The action's name, or the last part of its id (<c>Input.Look</c>: "Look", keyed <c>Binding.Look</c>) for one the screen doesn't name.</summary>
    public static LocalizedText NameOf(Tag action)
    {
        if (Names.TryGetValue(action, out LocalizedText? name))
        {
            return name;
        }

        string id = action.Name;
        int dot = id.LastIndexOf('.');
        string leaf = id[(dot + 1)..];
        return new LocalizedText("Binding." + leaf, leaf);
    }
}
