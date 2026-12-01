using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The SAVES page's texts: its sections, the cards of saves and slots, its buttons and key hints, and its questions. Texts with {0} are formats, filled in order.</summary>
public static class SaveTexts
{
    public static LocalizedText LoadSection { get; } = new("Menu.Saves.Load", "LOAD", "The SAVES page's first section: the saves there are to load; on its strip, in capitals.");

    public static LocalizedText SaveSection { get; } = new("Menu.Saves.Save", "SAVE", "The SAVES page's second section: the slots to save the game in; on its strip, in capitals.");

    public static LocalizedText Quick { get; } = new("Menu.Saves.Chip.Quick", "QUICK SAVE", "On a save's card: the save the quick save key wrote; in capitals.");

    public static LocalizedText Automatic { get; } = new("Menu.Saves.Chip.Automatic", "AUTOSAVE", "On a save's card: the save the game wrote by itself on arriving somewhere; in capitals.");

    public static LocalizedText Numbered { get; } = new("Menu.Saves.Chip.Numbered", "SAVE {0}", "On a save's card: a slot the player saves in by hand; {0} is its number, such as 02; in capitals.");

    public static LocalizedText Empty { get; } = new("Menu.Saves.Empty", "EMPTY SLOT", "The title on the card of a slot nothing is saved in yet; in capitals.");

    public static LocalizedText EmptyLine { get; } = new("Menu.Saves.Empty.Line", "Save the game here", "Under EMPTY SLOT on a card.");

    public static LocalizedText Untitled { get; } = new("Menu.Saves.Untitled", "A SAVED GAME", "The title on the card of a save that tells nothing of itself; in capitals.");

    public static LocalizedText PageOf { get; } = new("Menu.Saves.PageOf", "{0}  /  {1}", "Between the arrows under the cards: {0} is the page of cards shown, {1} how many there are.");

    public static LocalizedText Load { get; } = new("Menu.Saves.Action.Load", "LOAD", "A button, an answer and a key hint: loads the save chosen; in capitals.");

    public static LocalizedText Save { get; } = new("Menu.Saves.Action.Save", "SAVE", "A button, an answer and a key hint: saves the game in the slot chosen; in capitals.");

    public static LocalizedText Delete { get; } = new("Menu.Saves.Action.Delete", "DELETE", "A button, an answer and a key hint: deletes the save chosen; in capitals.");

    public static LocalizedText Blocked { get; } = new("Menu.Saves.Blocked", "The game can't be saved right now.", "Under the cards of the SAVE section while something, such as a conversation, holds saving off.");

    public static LocalizedText LoadQuestion { get; } = new("Menu.Saves.Question.Load", "LOAD THIS SAVE?", "Asked before loading a save from a game; in capitals.");

    public static LocalizedText DeleteQuestion { get; } = new("Menu.Saves.Question.Delete", "DELETE THIS SAVE?", "Asked before deleting a save; in capitals.");

    public static LocalizedText DeleteLine { get; } = new("Menu.Saves.Question.Delete.Line", "{0}, {1}, will be gone for good.", "Under the question before deleting a save: {0} is its slot, such as SAVE 02, {1} its title.");

    public static LocalizedText OverwriteQuestion { get; } = new("Menu.Saves.Question.Overwrite", "WRITE OVER THIS SAVE?", "Asked before saving in a slot already used; in capitals.");

    public static LocalizedText OverwriteLine { get; } = new("Menu.Saves.Question.Overwrite.Line", "{0}, {1}, saved {2}, will be replaced.", "Under the question before saving over a save: {0} is its slot, such as SAVE 02, {1} its title, {2} when it was saved, such as today, 14:32.");

    public static LocalizedText Keep { get; } = new("Menu.Answer.Keep", "KEEP", "An answer: keep the save as it is; on a button, in capitals.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        LoadSection, SaveSection, Quick, Automatic, Numbered, Empty, EmptyLine, Untitled, PageOf, Load, Save, Delete, Blocked, LoadQuestion,
        DeleteQuestion, DeleteLine, OverwriteQuestion, OverwriteLine, Keep,
    ];
}
