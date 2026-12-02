using CommunityToolkit.Mvvm.Input;

namespace Bleeders.Interface.Hud.Conversations;

/// <summary>A choice the conversation offers: its text, the keys that take it (1 for the first), and, locked, what it needs.</summary>
public sealed class DialogueChoiceViewModel(string text, IReadOnlyList<string> keys, bool available, string lockedReason, Action choose)
{
    public string Text { get; } = text;

    public IReadOnlyList<string> Keys { get; } = keys;

    public bool IsAvailable { get; } = available;

    public string LockedReason { get; } = lockedReason;

    public bool IsLocked => LockedReason.Length > 0;

    public IRelayCommand ChooseCommand { get; } = new RelayCommand(choose, () => available);
}
