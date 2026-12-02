using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Runtime.Saves;
using FlickerVoid.Engine.Runtime.Scenes;

namespace Bleeders.Interface.MainMenu.Flow;

/// <summary>
/// The way through the game: it starts on the title scene, New game starts the story's first scene anew, Continue loads the newest
/// save, Main menu leaves the game for the title and Exit closes the window. A step that travels runs before the next tick, one at a time.
/// </summary>
public sealed class GameFlow
{
    /// <summary>The scene the game starts on, which shows the title's menu.</summary>
    public const string TitleScene = "Scenes/Title.fvscene";

    /// <summary>The scene the story starts in.</summary>
    public const string FirstScene = "Scenes/Main.fvscene";

    private readonly Game _game;
    private readonly SaveSystem? _saves;
    private readonly SceneTravel? _travel;
    private readonly IGameWindow? _window;
    private bool _stepping;

    public GameFlow(Game game)
    {
        _game = game;
        _saves = game.Services.GetService<SaveSystem>();
        _travel = game.Services.GetService<SceneTravel>();
        _window = game.Services.GetService<IGameWindow>();
        if (_travel is not null)
        {
            _travel.Arrived += scene => Arrived?.Invoke(scene);
        }
    }

    /// <summary>Raised with the scene the game arrived in, after any travel: a new game, a load or Main menu among them.</summary>
    public event Action<string>? Arrived;

    public bool IsOnTitle => _travel?.Current == TitleScene;

    /// <summary>How long this game has been played, over its loads.</summary>
    public TimeSpan PlayTime => _saves?.PlayTime ?? TimeSpan.Zero;

    /// <summary>The save this game was last written to or loaded from; null for a game never saved.</summary>
    public SaveMetadata? LastSaved => _saves?.LastSaved;

    /// <summary>The newest save, which Continue loads; null when there is none.</summary>
    public SaveMetadata? FindNewest()
    {
        if (_saves is null)
        {
            return null;
        }

        IReadOnlyList<SaveMetadata> slots = _saves.GetSlots();
        return slots.Count > 0 ? slots[0] : null;
    }

    public void NewGame() => Start(FirstScene);

    /// <summary>Leaves the game for the title, forgetting it as a new game would.</summary>
    public void MainMenu() => Start(TitleScene);

    /// <summary>Loads the newest save, if there is one.</summary>
    public void Continue()
    {
        if (FindNewest() is { } newest)
        {
            Load(newest.Slot);
        }
    }

    /// <summary>Loads the slot before the next tick.</summary>
    public void Load(string slot)
    {
        if (_saves is { } saves)
        {
            Step(() => saves.Load(slot));
        }
    }

    public void Exit() => _window?.Close();

    private void Start(string scene)
    {
        if (_saves is { } saves)
        {
            Step(() => saves.StartNew(scene));
        }
        else if (_travel is { } travel)
        {
            Step(() => travel.Travel(scene));
        }
    }

    /// <summary>Runs a step that travels before the next tick, unless one is waiting to run already.</summary>
    private void Step(Action step)
    {
        if (_stepping)
        {
            return;
        }

        _stepping = true;
        _game.Defer(() =>
        {
            _stepping = false;
            step();
        });
    }
}
