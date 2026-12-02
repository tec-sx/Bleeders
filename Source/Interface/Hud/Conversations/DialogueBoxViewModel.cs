using System.Collections.ObjectModel;
using System.Globalization;

using Arch.Core;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Events;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hud.Conversations;

/// <summary>
/// The HUD's conversation: who speaks, in capitals, the line, NEXT while the line waits, up to three choices numbered with the keys
/// that take them (a locked one with what it needs), and LEAVE, each with its keys from the input map.
/// </summary>
public sealed partial class DialogueBoxViewModel : ObservableObject
{
    private readonly DialogueSystem _dialogue;
    private readonly World _world;
    private readonly TextLocalizer _localizer;
    private readonly KeyHints _keys;

    public DialogueBoxViewModel(DialogueSystem dialogue, World world, EventBus events, TextLocalizer localizer, KeyHints keys)
    {
        _dialogue = dialogue;
        _world = world;
        _localizer = localizer;
        _keys = keys;
        localizer.Changed += Refresh;
        keys.Changed += Refresh;
        events.Handle((in ConversationStartedEvent _) => Refresh());
        events.Handle((in LineStartedEvent _) => Refresh());
        events.Handle((in LineFinishedEvent _) => Refresh());
        events.Handle((in ChoicesPresentedEvent _) => Refresh());
        events.Handle((in ConversationEndedEvent _) => Refresh());
        Refresh();
    }

    [ObservableProperty]
    public partial bool IsOpen { get; private set; }

    [ObservableProperty]
    public partial string Speaker { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Line { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial bool CanAdvance { get; private set; }

    public ObservableCollection<DialogueChoiceViewModel> Choices { get; } = [];

    /// <summary>The keys that move on to the next line; null when none is bound.</summary>
    [ObservableProperty]
    public partial KeyHintViewModel? NextHint { get; private set; }

    /// <summary>The keys that leave the conversation; null when none is bound.</summary>
    [ObservableProperty]
    public partial KeyHintViewModel? LeaveHint { get; private set; }

    /// <summary>Takes the conversation's keys: the first to third choice with their keys, Accept to move on, Back to leave.</summary>
    public void Read(InputActions actions)
    {
        if (!IsOpen)
        {
            return;
        }

        IReadOnlyList<Tag> sections = MenuInput.Sections;
        for (int index = 0; index < sections.Count; index++)
        {
            if (!actions.WasPressed(sections[index]) || index >= Choices.Count)
            {
                continue;
            }

            IRelayCommand choose = Choices[index].ChooseCommand;
            if (choose.CanExecute(null))
            {
                choose.Execute(null);
            }

            return;
        }

        if (actions.WasPressed(MenuInput.Accept) && CanAdvance)
        {
            Advance();
            return;
        }

        if (actions.WasPressed(MenuInput.Back))
        {
            Leave();
        }
    }

    [RelayCommand]
    private void Advance()
    {
        _dialogue.Advance();
        Refresh();
    }

    [RelayCommand]
    private void Leave()
    {
        _dialogue.End();
        Refresh();
    }

    private void Choose(int index)
    {
        _dialogue.Choose(index);
        Refresh();
    }

    private void Refresh()
    {
        IsOpen = _dialogue.IsInConversation;
        DialogueLine line = _dialogue.CurrentLine;
        if (!IsOpen)
        {
            line = DialogueLine.None;
        }

        Line = _localizer.Get(line.Text);
        Speaker = FindSpeaker(line).ToUpperInvariant();
        bool skippable = line.Skippable || line.WaitForInput;
        CanAdvance = IsOpen && !line.Text.IsEmpty && !_dialogue.IsWaitingForChoice && skippable;
        NextHint = _keys.Of(InterfaceTexts.Next, MenuInput.Accept);
        LeaveHint = _keys.Of(InterfaceTexts.Leave, MenuInput.Back);
        Choices.Clear();
        if (!IsOpen)
        {
            return;
        }

        IReadOnlyList<Tag> sections = MenuInput.Sections;
        int count = 0;
        foreach (DialogueChoice choice in _dialogue.Choices)
        {
            if (count == sections.Count)
            {
                break;
            }

            int index = choice.Index;
            string text = _localizer.Get(choice.Text);
            string reason = _localizer.Get(choice.LockedReason);
            KeyHintViewModel? hint = _keys.Of(text, sections[count]);
            IReadOnlyList<string> keys = hint?.Keys ?? [(count + 1).ToString(CultureInfo.InvariantCulture)];
            DialogueChoiceViewModel option = new(text, keys, choice.Available, reason, () => Choose(index));
            Choices.Add(option);
            count++;
        }
    }

    /// <summary>The speaker's character id without its parents (Character.Innkeeper is "Innkeeper"), the conversation's owner when the line names none.</summary>
    private string FindSpeaker(DialogueLine line)
    {
        Entity speaker = line.SpeakerEntity;
        if (speaker == Entity.Null)
        {
            speaker = _dialogue.Owner;
        }

        if (speaker == Entity.Null || !_world.IsAlive(speaker) || !_world.TryGet(speaker, out DialogueParticipant participant))
        {
            return string.Empty;
        }

        return DisplayNames.Leaf(participant.Speaker);
    }
}
