using System.Reflection;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Flow;

/// <summary>
/// The main menu's GAME page (the flow): three big choices, on the title Continue (the newest save), New game and Exit with the
/// game's version, and in a game Resume, Main menu and Exit, the last two asking first, beside what is going on now: the place, the
/// world's time, the quest followed, the play time and the last save.
/// </summary>
public sealed partial class FlowViewModel : MenuContent
{
    private readonly WorldClock _clock;
    private readonly QuestTrackerViewModel? _tracker;
    private readonly TimeProvider _time;

    public FlowViewModel(Game game, QuestTrackerViewModel? tracker)
    {
        Localizer = game.Localization;
        GameFlow = new GameFlow(game);
        _clock = game.Clock;
        _tracker = tracker;
        _time = game.Services.GetService<TimeProvider>() ?? TimeProvider.System;
        Labels = new MenuLabels(Localizer);
        Actions = [new BigActionViewModel("01"), new BigActionViewModel("02"), new BigActionViewModel("03")];
        Localizer.Changed += RefreshShown;
    }

    /// <summary>Raised when the player takes Resume, so the menu closes.</summary>
    public event Action? Resumed;

    public GameFlow GameFlow { get; }

    public MenuLabels Labels { get; }

    /// <summary>The three big choices, kept and filled in place.</summary>
    public IReadOnlyList<BigActionViewModel> Actions { get; }

    /// <summary>Whether it shows on the title, with the title's choices and nothing going on; set by the menu before it shows.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowsNow))]
    public partial bool IsTitle { get; set; }

    /// <summary>Whether the card of what is going on now shows: in a game.</summary>
    public bool ShowsNow => !IsTitle;

    [ObservableProperty]
    public partial string Place { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string PlaceLine { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Time { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Tracked { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string Played { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string LastSave { get; private set; } = string.Empty;

    /// <summary>The game's version, at the bottom right of the title.</summary>
    [ObservableProperty]
    public partial string Version { get; private set; } = string.Empty;

    private TextLocalizer Localizer { get; }

    public override IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys)
    {
        yield return keys.Vertical(MenuTexts.Choose, MenuInput.Navigate);
        yield return keys.Of(MenuTexts.Select, MenuInput.Accept);
    }

    protected override void Refresh()
    {
        if (IsTitle)
        {
            FillTitle();
        }
        else
        {
            FillGame();
        }
    }

    /// <summary>The game's version as its assembly carries it, without the commit it was built from.</summary>
    private static string GetGameVersion()
    {
        Assembly assembly = typeof(FlowViewModel).Assembly;
        string version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;
        int build = version.IndexOf('+', StringComparison.Ordinal);
        return build < 0 ? version : version[..build];
    }

    private void FillTitle()
    {
        SaveMetadata? newest = GameFlow.FindNewest();
        string continueLine = Localizer.Get(MenuTexts.NothingSaved);
        if (newest is not null)
        {
            DateTimeOffset now = _time.GetLocalNow();
            string played = MenuTimes.Played(newest.PlayTime, Localizer);
            string when = MenuTimes.When(newest.Timestamp, now, Localizer);
            continueLine = played + "  /  " + when;
        }

        string continueTitle = Localizer.Get(MenuTexts.Continue);
        Actions[0].Fill(continueTitle, continueLine, newest is not null, GameFlow.Continue);
        Fill(Actions[1], MenuTexts.NewGame, MenuTexts.NewGameLine, GameFlow.NewGame);
        Fill(Actions[2], MenuTexts.Exit, MenuTexts.ExitLine, GameFlow.Exit);
        string version = GetGameVersion();
        Version = MenuTimes.Format(Localizer, MenuTexts.Version, version);
    }

    private void FillGame()
    {
        Fill(Actions[0], MenuTexts.ResumeGame, MenuTexts.ResumeLine, () => Resumed?.Invoke());
        Fill(Actions[1], MenuTexts.MainMenu, MenuTexts.MainMenuLine, AskToLeave);
        Fill(Actions[2], MenuTexts.Exit, MenuTexts.ExitLine, AskToExit);
        Place = Localizer.Get(Samples.PlaceName);
        PlaceLine = Localizer.Get(Samples.PlaceLine);
        Time = MenuTimes.Clock(_clock.Day, _clock.Hour, Localizer);
        Tracked = DescribeTracked();
        Played = MenuTimes.Played(GameFlow.PlayTime, Localizer);
        LastSave = Localizer.Get(MenuTexts.NotSaved);
        if (GameFlow.LastSaved is { } last)
        {
            DateTimeOffset now = _time.GetLocalNow();
            LastSave = MenuTimes.Ago(last.Timestamp, now, Localizer);
        }
    }

    private void Fill(BigActionViewModel action, LocalizedText title, LocalizedText line, Action take)
    {
        string titleText = Localizer.Get(title);
        string lineText = Localizer.Get(line);
        action.Fill(titleText, lineText, true, take);
    }

    /// <summary>The quest the HUD tracks first, with what to do next.</summary>
    private string DescribeTracked()
    {
        if (_tracker is null || _tracker.Quests.Count == 0)
        {
            return Localizer.Get(MenuTexts.NothingTracked);
        }

        TrackedQuestViewModel quest = _tracker.Quests[0];
        if (quest.Objective.Length == 0)
        {
            return quest.Name;
        }

        return MenuTimes.Format(Localizer, MenuTexts.TrackedQuest, quest.Name, quest.Objective);
    }

    private void AskToLeave() => AskBeforeLosing(MenuTexts.LeaveQuestion, MenuTexts.Leave, GameFlow.MainMenu);

    private void AskToExit() => AskBeforeLosing(MenuTexts.ExitQuestion, MenuTexts.Exit, GameFlow.Exit);

    /// <summary>Asks before a step that loses the play since the last save, saying how much.</summary>
    private void AskBeforeLosing(LocalizedText asked, LocalizedText step, Action onYes)
    {
        string text = Localizer.Get(asked);
        string line = DescribeLoss();
        string yes = Localizer.Get(step);
        string no = Localizer.Get(MenuTexts.Stay);
        QuestionViewModel question = new(text, line, yes, no, onYes);
        Ask?.Invoke(question);
    }

    /// <summary>How much play leaving now would lose: since the last save, or all of it in a game never saved.</summary>
    private string DescribeLoss()
    {
        TimeSpan played = GameFlow.PlayTime;
        if (GameFlow.LastSaved is not { } last)
        {
            string all = MenuTimes.Played(played, Localizer);
            return MenuTimes.Format(Localizer, MenuTexts.AllLost, all);
        }

        TimeSpan unsaved = played - last.PlayTime;
        if (unsaved < TimeSpan.Zero)
        {
            unsaved = TimeSpan.Zero;
        }

        string since = MenuTimes.Played(unsaved, Localizer);
        return MenuTimes.Format(Localizer, MenuTexts.LostSince, since);
    }
}
