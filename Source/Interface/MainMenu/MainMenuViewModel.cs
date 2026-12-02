using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Interface.MainMenu.Saves;
using Bleeders.Interface.MainMenu.Settings;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu;

/// <summary>
/// The one menu of the title and of a game: GAME (the flow: continue, start or leave a game), SETTINGS and SAVES (load, and save
/// but on the title). On the title scene it opens by itself over the title's picture and can't be closed; in a game Back opens it as the pause menu over the game, which
/// it holds paused (the engine's Paused mix lowers the music meanwhile), and Back or Resume closes it. Arriving in a scene closes it,
/// or shows the title's.
/// </summary>
public sealed partial class MainMenuViewModel : MenuViewModel
{
    /// <summary>The reason the menu holds the game paused.</summary>
    public static readonly Tag PauseReason = new("Pause.Menu");

    /// <summary>The screen it is on the title, held as the app fact <c>App.Screen.Title</c>.</summary>
    public static readonly Tag TitleScreen = new("Screen.Title");

    /// <summary>The screen it is in a game, held as the app fact <c>App.Screen.Pause</c>.</summary>
    public static readonly Tag PauseScreen = new("Screen.Pause");

    private readonly Game _game;
    private readonly InputActions? _actions;
    private readonly MenuNode _saveSection;

    public MainMenuViewModel(Game game, QuestTrackerViewModel? tracker = null)
        : base(game, MenuTexts.Bleeders, BuildPages(game, tracker))
    {
        _game = game;
        _actions = game.Services.GetService<InputActions>();
        _saveSection = Pages[2].Children[1];
        Flow = Find<FlowViewModel>();
        Flow.Resumed += Close;
        Flow.GameFlow.Arrived += HandleArrived;
        Localizer.Changed += () => OnPropertyChanged(nameof(BarLabel));
        if (Flow.GameFlow.IsOnTitle)
        {
            ShowTitle();
        }
    }

    /// <summary>The GAME page.</summary>
    public FlowViewModel Flow { get; }

    /// <summary>Whether it is the title's menu rather than the pause menu.</summary>
    [ObservableProperty]
    public partial bool IsTitle { get; private set; }

    public override bool CanClose => !IsTitle;

    public override string? BarLabel => IsTitle ? null : Localizer.Get(MenuTexts.Paused);

    public override bool ShowsSplash => IsTitle;

    public override Tag InputContext => MenuInput.MenuContext;

    protected override Tag Screen => IsTitle ? TitleScreen : PauseScreen;

    protected override LocalizedText? BackLabel => IsTitle ? null : MenuTexts.Resume;

    /// <summary>Opens it over the game as the pause menu, on its GAME page, unless it is open.</summary>
    public void Pause()
    {
        if (IsOpen)
        {
            return;
        }

        IsTitle = false;
        Root.Select(Pages[0]);
        Open();
    }

    protected override void Opened()
    {
        _game.Pause(PauseReason);
        _actions?.Enter(InputContext);
    }

    protected override void Closed()
    {
        _game.Resume(PauseReason);
        _actions?.Leave(InputContext);
    }

    /// <summary>The path, with PAUSED after the game's name in a game.</summary>
    protected override IEnumerable<string> GetPath()
    {
        IEnumerable<string> path = base.GetPath();
        if (IsTitle)
        {
            return path;
        }

        string paused = Localizer.Get(MenuTexts.Paused);
        return path.Take(1).Append(paused).Concat(path.Skip(1));
    }

    partial void OnIsTitleChanged(bool value)
    {
        Flow.IsTitle = value;
        _saveSection.IsEnabled = !value;
        OnPropertyChanged(nameof(CanClose));
        OnPropertyChanged(nameof(BarLabel));
        OnPropertyChanged(nameof(ShowsSplash));
    }

    private static IReadOnlyList<MenuNode> BuildPages(Game game, QuestTrackerViewModel? tracker)
    {
        TextLocalizer localizer = game.Localization;
        GameFlow gameFlow = new(game);
        FlowViewModel page = new(game, gameFlow, tracker);
        MenuNode flow = new(MenuTexts.GamePage, localizer, page);
        MenuNode settings = SettingsMenu.Build(game);
        MenuNode saves = SavesMenu.Build(game, gameFlow);
        return [flow, settings, saves];
    }

    /// <summary>Shows the title's menu in place of the pause menu, or of none, on its GAME page.</summary>
    private void ShowTitle()
    {
        if (IsOpen && IsTitle)
        {
            return;
        }

        Shut();
        IsTitle = true;
        Root.Select(Pages[0]);
        Open();
    }

    private void HandleArrived(string scene)
    {
        if (scene == GameFlow.TitleScene)
        {
            ShowTitle();
            return;
        }

        Shut();
    }
}
