using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>The texts the interface writes in code: its headings, buttons and labels, which <see cref="InterfaceModule"/> declares to the localizer.</summary>
public static class InterfaceTexts
{
    public static LocalizedText Next { get; } = new("Hud.Dialogue.Next", "NEXT", "A key hint in the HUD's conversation: moves on to the next line; shown in capitals.");

    public static LocalizedText Leave { get; } = new("Hud.Dialogue.Leave", "LEAVE", "A key hint in the HUD's conversation: ends it; shown in capitals.");

    public static LocalizedText Scan { get; } = new("Hud.Scan.Heading", "SCAN", "A key hint at the HUD's bottom: turns scan mode on, or scans what is focused in it; and what the bottom shows in scan mode; shown in capitals.");

    public static LocalizedText ScanMode { get; } = new("Hud.Scan.Mode", "Scan mode", "What the HUD's bottom names in scan mode while nothing is focused.");

    public static LocalizedText HubHint { get; } = new("Hud.Hint.Hub", "HUB", "A key hint at the HUD's bottom right: opens the hub; shown in capitals.");

    public static LocalizedText Taken { get; } = new("Hud.Note.Taken", "TAKEN", "Beside an item's name in a note of the HUD: the fox took it; shown in capitals.");

    public static LocalizedText TakenCount { get; } = new("Hud.Note.TakenCount", "{0}  x{1}", "A note's text for an item taken more than once: {0} is its name, {1} how many.");

    public static LocalizedText Started { get; } = new("Hud.Note.Started", "NEW", "Beside a quest's name in a note of the HUD: it has just begun; shown in capitals.");

    public static LocalizedText Updated { get; } = new("Hud.Note.Updated", "UPDATED", "Beside a quest's name in a note of the HUD: one of its objectives is done; shown in capitals.");

    public static LocalizedText Done { get; } = new("Hud.Note.Done", "DONE", "Beside a quest's name in a note of the HUD: it is completed; shown in capitals.");

    public static LocalizedText Lost { get; } = new("Hud.Note.Lost", "FAILED", "Beside a quest's name in a note of the HUD: it failed; shown in capitals.");

    public static LocalizedText Saved { get; } = new("Hud.Note.Saved", "SAVED", "Beside what a save is about in a note of the HUD: the game was saved; shown in capitals.");

    public static LocalizedText SavedGame { get; } = new("Hud.Note.SavedGame", "The game", "A note's text for a save that tells nothing of itself, beside SAVED.");

    public static LocalizedText Inventory { get; } = new("Hub.Inventory", "Inventory", "The hub's page of carried and worn things.");

    public static LocalizedText Character { get; } = new("Hub.Character", "Character", "The hub's page of attributes, effects and abilities.");

    public static LocalizedText Journal { get; } = new("Hub.Journal", "Journal", "The hub's page of quests and knowledge.");

    public static LocalizedText Items { get; } = new("Hub.Inventory.Section.Items", "ITEMS", "The inventory's section of carried things; shown in capitals.");

    public static LocalizedText Crafting { get; } = new("Hub.Inventory.Section.Crafting", "CRAFTING", "The inventory's section of things to make; shown in capitals.");

    public static LocalizedText Gear { get; } = new("Hub.Inventory.Section.Gear", "GEAR", "The inventory's section of worn things; shown in capitals.");

    public static LocalizedText Identity { get; } = new("Hub.Character.Section.Identity", "IDENTITY", "The character page's section of who the fox is and how it is; shown in capitals.");

    public static LocalizedText AbilitiesSection { get; } = new("Hub.Character.Section.Abilities", "ABILITIES", "The character page's section of skills, perks and kinks; shown in capitals.");

    public static LocalizedText Memory { get; } = new("Hub.Character.Section.Memory", "MEMORY", "The character page's section of what the fox knows; shown in capitals.");

    public static LocalizedText Skills { get; } = new("Hub.Character.Abilities.Skills", "SKILLS", "A part of the abilities section; shown in capitals.");

    public static LocalizedText Perks { get; } = new("Hub.Character.Abilities.Perks", "PERKS", "A part of the abilities section: what a skill's points buy; shown in capitals.");

    public static LocalizedText Kinks { get; } = new("Hub.Character.Abilities.Kinks", "KINKS", "A part of the abilities section: quirks taken from habits; shown in capitals.");

    public static LocalizedText Diary { get; } = new("Hub.Journal.Section.Diary", "DIARY", "The journal's section of what happened, day by day; shown in capitals.");

    public static LocalizedText Map { get; } = new("Hub.Journal.Section.Map", "MAP", "The journal's section with the map; shown in capitals.");

    public static LocalizedText QuestsSection { get; } = new("Hub.Journal.Section.Quests", "QUESTS", "The journal's section of quests; shown in capitals.");

    public static LocalizedText Weight { get; } = new("Hub.Inventory.Weight", "WEIGHT", "The carried weight's label; shown in capitals.");

    public static LocalizedText Money { get; } = new("Hub.Inventory.Money", "MONEY", "The money's label; shown in capitals.");

    public static LocalizedText Use { get; } = new("Hub.Inventory.Use", "USE", "The button and key hint that use the chosen item, for items without a word of their own (such as Drink); in capitals.");

    public static LocalizedText Wear { get; } = new("Hub.Inventory.Wear", "WEAR", "The button that puts the chosen clothing on; in capitals.");

    public static LocalizedText TakeOff { get; } = new("Hub.Inventory.TakeOff", "TAKE OFF", "The button that takes the chosen clothing off; in capitals.");

    public static LocalizedText Drop { get; } = new("Hub.Inventory.Drop", "DROP", "The button that puts the chosen item down; in capitals.");

    public static LocalizedText Chosen { get; } = new("Hub.Inventory.Chosen", "CHOSEN", "Over the card of the item chosen; in capitals.");

    public static LocalizedText ItemWeight { get; } = new("Hub.Inventory.Item.Weight", "WEIGHT", "On an item's card, before what it weighs; in capitals.");

    public static LocalizedText Worth { get; } = new("Hub.Inventory.Item.Worth", "WORTH", "On an item's card, before what it is worth; in capitals.");

    public static LocalizedText Does { get; } = new("Hub.Inventory.Item.Does", "DOES", "On an item's card, before what using it does; in capitals.");

    public static LocalizedText WeightOf { get; } = new("Hub.Inventory.Item.WeightOf", "{0:0.##} kg", "What one item weighs, {0} in kilograms.");

    public static LocalizedText WeightEach { get; } = new("Hub.Inventory.Item.WeightEach", "{0:0.##} kg each, {1:0.##} kg", "What a stack of items weighs: {0} kilograms each, {1} kilograms in all.");

    public static LocalizedText WorthEach { get; } = new("Hub.Inventory.Item.WorthEach", "{0} each", "What a stack of items is worth: {0} coins each.");

    public static LocalizedText Head { get; } = new("Hub.Inventory.Slot.Head", "Head", "An outfit slot, for hats.");

    public static LocalizedText UpperBody { get; } = new("Hub.Inventory.Slot.UpperBody", "Upper Body", "An outfit slot, for shirts.");

    public static LocalizedText Coat { get; } = new("Hub.Inventory.Slot.Coat", "Coat", "An outfit slot, for coats and jackets.");

    public static LocalizedText LowerBody { get; } = new("Hub.Inventory.Slot.LowerBody", "Lower Body", "An outfit slot, for trousers.");

    public static LocalizedText Shoes { get; } = new("Hub.Inventory.Slot.Shoes", "Shoes", "An outfit slot.");

    public static LocalizedText Storage { get; } = new("Hub.Inventory.Slot.Storage", "Storage", "An outfit slot, for bags.");

    public static LocalizedText Body { get; } = new("Hub.Character.Body", "BODY", "A heading of the identity section, over the body's meters such as health and intoxication; shown in capitals.");

    public static LocalizedText OutOf { get; } = new("Hub.Character.OutOf", "{0} / {1}", "A meter's value out of its most, such as 30 / 100: {0} is the value, {1} the most.");

    public static LocalizedText Effects { get; } = new("Hub.Character.Effects", "EFFECTS", "A heading of the identity section, over what changes the fox now, such as being drunk; shown in capitals.");

    public static LocalizedText NoEffects { get; } = new("Hub.Character.NoEffects", "Nothing affects you.", "Shown under Effects when nothing changes the attributes.");

    public static LocalizedText CanDo { get; } = new("Hub.Character.CanDo", "CAN DO", "A heading of the identity section, over what the fox can do, such as pick a lock; shown in capitals.");

    public static LocalizedText NoAbilities { get; } = new("Hub.Character.NoAbilities", "Nothing yet.", "Shown under CAN DO when the fox can do nothing special.");

    public static LocalizedText Ready { get; } = new("Hub.Character.Ready", "READY", "On something the fox can do, in the identity section: it can be done now; shown in capitals.");

    public static LocalizedText NotNow { get; } = new("Hub.Character.NotNow", "Not now", "On something the fox can do, in the identity section: it can't be done now, for no reason it tells.");

    public static LocalizedText Quests { get; } = new("Hub.Journal.Quests", "QUESTS", "A heading of the journal, over the active quests; shown in capitals.");

    public static LocalizedText NoQuests { get; } = new("Hub.Journal.NoQuests", "No quests.", "Shown under Quests when none is active.");

    public static LocalizedText Finished { get; } = new("Hub.Journal.Finished", "FINISHED", "A heading of the journal, over the completed and failed quests; shown in capitals.");

    public static LocalizedText NothingFinished { get; } = new("Hub.Journal.NothingFinished", "Nothing finished yet.", "Shown under Finished when no quest has ended.");

    public static LocalizedText Completed { get; } = new("Hub.Journal.Completed", "Completed", "Under a finished quest's name: it was done.");

    public static LocalizedText Failed { get; } = new("Hub.Journal.Failed", "Failed", "Under a finished quest's name: it can't be done any more.");

    public static LocalizedText Tracked { get; } = new("Hub.Journal.Tracked", "TRACKED", "Over the quest followed, the one changed last: on its card in the journal and in the HUD's top right; shown in capitals.");

    public static LocalizedText Entries { get; } = new("Hub.Journal.Entries", "ENTRIES", "A heading of the diary, over its entries, the latest first; shown in capitals.");

    public static LocalizedText NothingWritten { get; } = new("Hub.Journal.NothingWritten", "Nothing written yet.", "Shown under the diary's ENTRIES when there are none.");

    public static LocalizedText DiaryWhen { get; } = new("Hub.Journal.DiaryWhen", "DAY {0}  ·  {1}", "When a diary entry was written: {0} is the day's number, {1} the time, such as 18:40; shown in capitals.");

    public static LocalizedText Knowledge { get; } = new("Hub.Journal.Knowledge", "KNOWLEDGE", "A heading of the journal, over what the fox has learned; shown in capitals.");

    public static LocalizedText NothingLearned { get; } = new("Hub.Journal.NothingLearned", "Nothing learned yet.", "Shown under Knowledge when nothing is known.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        Next, Leave, Scan, ScanMode, HubHint, Taken, TakenCount, Started, Updated, Done, Lost, Saved, SavedGame, Inventory, Character, Journal, Items, Crafting, Gear, Identity, AbilitiesSection,
        Memory, Skills, Perks, Kinks, Diary, Map, QuestsSection, Weight, Money, Use, Wear, TakeOff, Drop, Chosen, ItemWeight, Worth,
        Does, WeightOf, WeightEach, WorthEach, Head, UpperBody,
        Coat, LowerBody, Shoes, Storage, Body, OutOf, Effects, NoEffects, CanDo, NoAbilities, Ready, NotNow, Quests, NoQuests, Finished,
        NothingFinished, Completed, Failed, Tracked, Entries, NothingWritten, DiaryWhen, Knowledge, NothingLearned,
    ];
}
