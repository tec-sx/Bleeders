using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Interaction.Interactors;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Gameplay.Protagonist.Resources.Knowledge.Scanning;
using Bleeders.Interface.Hud.Conversations;
using Bleeders.Interface.Hud.Prompts;
using Bleeders.Interface.Hud.Scanning;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hud.Actions;

/// <summary>
/// The HUD's action area along the bottom, in one of three ways: the conversation while the protagonist talks; else what scan mode
/// focuses; else what the pointer is over with its offers and their keys. Beside them, the keys to scan and, at the right, to open
/// the hub.
/// </summary>
public sealed partial class ActionAreaViewModel : ObservableObject
{
    private static readonly Tag ScanModeAction = new("Input.ScanMode");
    private static readonly Tag ScanAction = new("Input.Scan");

    private readonly KeyHints _keys;

    public ActionAreaViewModel(Game game, KeyHints keys)
    {
        _keys = keys;
        DialogueSystem dialogue = game.Services.GetService<DialogueSystem>()!;
        InteractionSystem interaction = game.Services.GetService<InteractionSystem>()!;
        TextLocalizer localizer = game.Localization;
        Dialogue = new DialogueBoxViewModel(dialogue, game.World, game.Events, localizer, keys);
        Prompt = new InteractionPromptViewModel(interaction, dialogue, game.World, localizer, keys);
        ScannerSystem? scanner = game.Services.GetService<ScannerSystem>();
        if (scanner is not null)
        {
            Scan = new ScanCardViewModel(scanner, game.World, localizer);
        }

        Dialogue.PropertyChanged += (_, change) =>
        {
            if (change.PropertyName == nameof(DialogueBoxViewModel.IsOpen))
            {
                RefreshWay();
            }
        };
        localizer.Changed += RefreshHints;
        keys.Changed += RefreshHints;
        RefreshHints();
    }

    public DialogueBoxViewModel Dialogue { get; }

    public InteractionPromptViewModel Prompt { get; }

    /// <summary>What scan mode shows, where there is a scanner (a window to point in).</summary>
    public ScanCardViewModel? Scan { get; }

    [ObservableProperty]
    public partial bool IsTalking { get; private set; }

    [ObservableProperty]
    public partial bool IsScanning { get; private set; }

    /// <summary>Whether the pointer is over something to use, outside a conversation and scan mode.</summary>
    [ObservableProperty]
    public partial bool IsPointing { get; private set; }

    /// <summary>The keys that turn scan mode on, outside it, where there is a scanner.</summary>
    [ObservableProperty]
    public partial KeyHintViewModel? ScanModeHint { get; private set; }

    /// <summary>The keys that scan what scan mode focuses.</summary>
    [ObservableProperty]
    public partial KeyHintViewModel? ScanHint { get; private set; }

    /// <summary>The keys that open the hub.</summary>
    [ObservableProperty]
    public partial KeyHintViewModel? HubHint { get; private set; }

    /// <summary>Follows scan mode and what the pointer is over (nothing in scan mode, as the scanner points then).</summary>
    public void Update(Entity hovered)
    {
        Scan?.Update();
        Entity pointed = hovered;
        if (Scan is { IsVisible: true })
        {
            pointed = Entity.Null;
        }

        Prompt.Update(pointed);
        RefreshWay();
    }

    /// <summary>Shows the conversation as soon as it opens or ends, and otherwise scan mode or what the pointer is over.</summary>
    private void RefreshWay()
    {
        IsTalking = Dialogue.IsOpen;
        IsScanning = !IsTalking && Scan is { IsVisible: true };
        IsPointing = !IsTalking && !IsScanning && Prompt.IsVisible;
    }

    private void RefreshHints()
    {
        ScanModeHint = null;
        ScanHint = null;
        if (Scan is not null)
        {
            ScanModeHint = _keys.Of(InterfaceTexts.Scan, ScanModeAction);
            ScanHint = _keys.Of(InterfaceTexts.Scan, ScanAction);
        }

        HubHint = _keys.Of(InterfaceTexts.HubHint, MenuInput.Hub);
    }
}
