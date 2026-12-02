namespace Bleeders.Interface.Hud.Notifications;

/// <summary>A note of the notification area: what it is about (its kind, and an item's picture), its text, and what happened, in capitals.</summary>
public sealed class NoteViewModel(NoteKind kind, string picture, string text, string verb)
{
    public NoteKind Kind { get; } = kind;

    /// <summary>The name of an item's picture; empty for a quest, a save or an item without one, which show their kind's line icon.</summary>
    public string Picture { get; } = picture;

    public string Text { get; } = text;

    public string Verb { get; } = verb;

    /// <summary>The seconds of the HUD showing before the note leaves.</summary>
    internal float Remaining { get; set; }
}
