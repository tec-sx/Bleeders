using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Platform.Input;

namespace Bleeders.Interface.Menus;

/// <summary>
/// What a menu's page, section or part shows, as a view model with a view of its own (a data template for its type): filled from
/// the game when it shows, and kept up while it does.
/// </summary>
public abstract class MenuContent : ObservableObject
{
    /// <summary>Raised when what the keys do here changes, so the menu shows its hints again.</summary>
    public event Action? HintsChanged;

    /// <summary>Whether it shows now.</summary>
    public bool IsShown { get; private set; }

    /// <summary>Asks the menu showing it a question, such as before writing over a save; set by the menu.</summary>
    public Action<QuestionViewModel>? Ask { get; set; }

    /// <summary>Whether it takes every key for now, such as while it listens for one to bind; the menu then shows only its hints.</summary>
    public virtual bool TakesKeys => false;

    public void Show()
    {
        IsShown = true;
        Shown();
        Refresh();
    }

    public void Hide()
    {
        IsShown = false;
        Hidden();
    }

    /// <summary>What the keys do here, shown at the right of the bottom bar before the menu's own.</summary>
    public virtual IEnumerable<KeyHintViewModel?> GetHints(KeyHints keys) => [];

    /// <summary>Reads the actions only it takes while it shows, such as Reset in the settings.</summary>
    public virtual void Read(InputActions actions)
    {
    }

    /// <summary>Takes the menu's Back while it shows, such as to stop listening for a key; false lets the menu go back.</summary>
    public virtual bool Back() => false;

    /// <summary>Moves its time on while it shows, such as a countdown.</summary>
    public virtual void Update(float deltaSeconds)
    {
    }

    /// <summary>Fills it from the game, when it shows and when what it shows changes.</summary>
    protected abstract void Refresh();

    /// <summary>Called as it shows, before it is filled.</summary>
    protected virtual void Shown()
    {
    }

    protected virtual void Hidden()
    {
    }

    /// <summary>Refreshes it if it shows.</summary>
    protected void RefreshShown()
    {
        if (IsShown)
        {
            Refresh();
        }
    }

    protected void OnHintsChanged() => HintsChanged?.Invoke();
}
