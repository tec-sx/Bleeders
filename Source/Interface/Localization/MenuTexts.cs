using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>
/// The menus' texts: the shell's (the path's first words and the key hints, in capitals), the main menu's pages, choices, questions
/// and what is going on now, and the times the menus write. Texts with {0} are formats, filled in order.
/// </summary>
public static class MenuTexts
{
    public static LocalizedText PageOf { get; } = new("Menu.PageOf", "{0}  /  {1}", "Between the arrows under a list shown a page at a time: {0} is the page shown, {1} how many there are.");

    public static LocalizedText Bleeders { get; } = new("Menu.Bleeders", "BLEEDERS", "The game's name, first on the path at the left of a menu's bottom bar; shown in capitals.");

    public static LocalizedText Paused { get; } = new("Menu.Paused", "PAUSED", "At the left of the pause menu's bar and on its path; shown in capitals.");

    public static LocalizedText Choose { get; } = new("Menu.Hint.Choose", "CHOOSE", "A key hint: these keys move between the choices; shown in capitals.");

    public static LocalizedText Select { get; } = new("Menu.Hint.Select", "SELECT", "A key hint: this key takes the choice in focus; shown in capitals.");

    public static LocalizedText Section { get; } = new("Menu.Hint.Section", "SECTION", "A key hint: the number keys open a page's sections; shown in capitals.");

    public static LocalizedText Page { get; } = new("Menu.Hint.Page", "PAGE", "A key hint: these keys change the menu's page; shown in capitals.");

    public static LocalizedText Back { get; } = new("Menu.Hint.Back", "BACK", "A key hint: this key goes back to the menu's first page; shown in capitals.");

    public static LocalizedText Close { get; } = new("Menu.Hint.Close", "CLOSE", "A key hint: this key closes the menu; shown in capitals.");

    public static LocalizedText Resume { get; } = new("Menu.Hint.Resume", "RESUME", "A key hint: this key closes the pause menu and plays on; shown in capitals.");

    public static LocalizedText GamePage { get; } = new("Menu.Page.Game", "GAME", "The main menu's first page: continue, start or leave a game; on its bar, in capitals.");

    public static LocalizedText SettingsPage { get; } = new("Menu.Page.Settings", "SETTINGS", "The main menu's page of settings; on its bar, in capitals.");

    public static LocalizedText SavesPage { get; } = new("Menu.Page.Saves", "SAVES", "The main menu's page of save slots; on its bar, in capitals.");

    public static LocalizedText Continue { get; } = new("Menu.Continue", "CONTINUE", "A big choice on the title: loads the newest save; in capitals.");

    public static LocalizedText NothingSaved { get; } = new("Menu.Continue.Nothing", "No game saved yet", "Under CONTINUE on the title when there is no save to load.");

    public static LocalizedText NewGame { get; } = new("Menu.NewGame", "NEW GAME", "A big choice on the title: starts the story from its beginning; in capitals.");

    public static LocalizedText NewGameLine { get; } = new("Menu.NewGame.Line", "Start the story from its first night", "Under NEW GAME on the title.");

    public static LocalizedText Exit { get; } = new("Menu.Exit", "EXIT", "A big choice on the title and the pause menu: closes the game; in capitals.");

    public static LocalizedText ExitLine { get; } = new("Menu.Exit.Line", "Close the game", "Under EXIT.");

    public static LocalizedText ResumeGame { get; } = new("Menu.Resume", "RESUME", "A big choice on the pause menu: closes it and plays on; in capitals.");

    public static LocalizedText ResumeLine { get; } = new("Menu.Resume.Line", "Back to the game", "Under RESUME on the pause menu.");

    public static LocalizedText MainMenu { get; } = new("Menu.MainMenu", "MAIN MENU", "A big choice on the pause menu: leaves the game for the title; in capitals.");

    public static LocalizedText MainMenuLine { get; } = new("Menu.MainMenu.Line", "Leave this game for the title", "Under MAIN MENU on the pause menu.");

    public static LocalizedText LeaveQuestion { get; } = new("Menu.Question.Leave", "LEAVE THIS GAME?", "Asked before leaving a game for the title; in capitals.");

    public static LocalizedText ExitQuestion { get; } = new("Menu.Question.Exit", "EXIT THE GAME?", "Asked before closing the game from a game; in capitals.");

    public static LocalizedText LostSince { get; } = new("Menu.Question.LostSince", "{0} of play since the last save will be lost.", "Under a question about leaving a game; {0} is the time played since the last save, such as 3 min.");

    public static LocalizedText AllLost { get; } = new("Menu.Question.AllLost", "This game has never been saved: all {0} of play will be lost.", "Under a question about leaving a game never saved; {0} is the time played, such as 2 h 14 min.");

    public static LocalizedText Leave { get; } = new("Menu.Answer.Leave", "LEAVE", "An answer: leave the game; on a button, in capitals.");

    public static LocalizedText Stay { get; } = new("Menu.Answer.Stay", "STAY", "An answer: stay in the game; on a button, in capitals.");

    public static LocalizedText Now { get; } = new("Menu.Now", "NOW", "Over the pause menu's card of what is going on now; in capitals.");

    public static LocalizedText Time { get; } = new("Menu.Now.Time", "TIME", "A row of the pause menu's card: the time in the game; in capitals.");

    public static LocalizedText Tracked { get; } = new("Menu.Now.Tracked", "TRACKED", "A row of the pause menu's card: the quest followed; in capitals.");

    public static LocalizedText Played { get; } = new("Menu.Now.Played", "PLAYED", "A row of the pause menu's card: how long the game has been played; in capitals.");

    public static LocalizedText LastSave { get; } = new("Menu.Now.LastSave", "LAST SAVE", "A row of the pause menu's card: when the game was last saved; in capitals.");

    public static LocalizedText TrackedQuest { get; } = new("Menu.Now.TrackedQuest", "{0}: {1}", "The quest followed, on the pause menu's card: {0} is the quest's name, {1} what to do next.");

    public static LocalizedText NothingTracked { get; } = new("Menu.Now.NothingTracked", "Nothing to follow", "On the pause menu's card when no quest is active.");

    public static LocalizedText NotSaved { get; } = new("Menu.Now.NotSaved", "Not saved yet", "On the pause menu's card when the game has no save.");

    public static LocalizedText Version { get; } = new("Menu.Version", "VERSION {0}", "At the bottom right of the title; {0} is the game's version, such as 0.1.0.");

    public static LocalizedText HoursMinutes { get; } = new("Menu.Time.HoursMinutes", "{0} h {1} min", "A play time of an hour or more: {0} hours, {1} minutes.");

    public static LocalizedText Minutes { get; } = new("Menu.Time.Minutes", "{0} min", "A play time under an hour: {0} minutes.");

    public static LocalizedText JustNow { get; } = new("Menu.Time.JustNow", "just now", "When something happened under a minute ago.");

    public static LocalizedText MinutesAgo { get; } = new("Menu.Time.MinutesAgo", "{0} min ago", "When something happened {0} minutes ago.");

    public static LocalizedText HoursAgo { get; } = new("Menu.Time.HoursAgo", "{0} h ago", "When something happened {0} hours ago.");

    public static LocalizedText DaysAgo { get; } = new("Menu.Time.DaysAgo", "{0} days ago", "When something happened {0} days ago.");

    public static LocalizedText Today { get; } = new("Menu.Time.Today", "today, {0}", "When something happened today; {0} is the time, such as 14:32.");

    public static LocalizedText Yesterday { get; } = new("Menu.Time.Yesterday", "yesterday, {0}", "When something happened yesterday; {0} is the time, such as 09:10.");

    public static LocalizedText Clock { get; } = new("Menu.Time.Clock", "Day {0}, {1}, {2}", "The time in the game: {0} the day's number, {1} the hour such as 18:00, {2} the part of the day such as dusk.");

    public static LocalizedText Night { get; } = new("Menu.Time.Night", "night", "The part of the day from 21:00 to 5:00.");

    public static LocalizedText Morning { get; } = new("Menu.Time.Morning", "morning", "The part of the day from 5:00 to 12:00.");

    public static LocalizedText Afternoon { get; } = new("Menu.Time.Afternoon", "afternoon", "The part of the day from 12:00 to 17:00.");

    public static LocalizedText Dusk { get; } = new("Menu.Time.Dusk", "dusk", "The part of the day from 17:00 to 21:00.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        PageOf, Bleeders, Paused, Choose, Select, Section, Page, Back, Close, Resume, GamePage, SettingsPage, SavesPage, Continue, NothingSaved,
        NewGame, NewGameLine, Exit, ExitLine, ResumeGame, ResumeLine, MainMenu, MainMenuLine, LeaveQuestion, ExitQuestion, LostSince,
        AllLost, Leave, Stay, Now, Time, Tracked, Played, LastSave, TrackedQuest, NothingTracked, NotSaved, Version, HoursMinutes,
        Minutes, JustNow, MinutesAgo, HoursAgo, DaysAgo, Today, Yesterday, Clock, Night, Morning, Afternoon, Dusk,
    ];
}
