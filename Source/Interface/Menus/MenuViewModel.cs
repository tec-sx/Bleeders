using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using FlickerVoid.Engine.Gameplay.Facts;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Menus;

/// <summary>
/// A menu over the game in up to three levels: pages on its bar, sections on a page's strip and parts on a section's rail, each
/// showing its content (<see cref="MenuNode"/>). Its bottom bar shows where the player is as a path and what the keys do as hints.
/// It asks questions over itself, and Back answers a question no, then lets the content shown take it, then steps the menu back.
/// <c>Menus/MenuView.xaml</c> draws it; the game's interface hands it the menu actions while it is open (<see cref="Read"/>).
/// </summary>
public abstract partial class MenuViewModel : ObservableObject
{
    private const string PathSeparator = "  /  ";

    private readonly KeyHints _keys;
    private readonly IFactDatabase _facts;
    private Tag _screenShown;

    protected MenuViewModel(Game game, LocalizedText title, params IReadOnlyList<MenuNode> pages)
    {
        Localizer = game.Localization;
        _facts = game.Facts;
        _keys = new KeyHints(game.Services.GetService<InputActions>(), Localizer);
        Root = new MenuNode(title, Localizer, null, pages);
        foreach (MenuContent content in Contents(Root))
        {
            content.Ask = Ask;
            content.HintsChanged += Describe;
        }

        Root.SelectionChanged += Describe;
        Localizer.Changed += Describe;
        _keys.Changed += Describe;
    }

    /// <summary>The menu itself, whose children are its pages.</summary>
    public MenuNode Root { get; }

    public IReadOnlyList<MenuNode> Pages => Root.Children;

    [ObservableProperty]
    public partial bool IsOpen { get; private set; }

    /// <summary>The question asked over the menu, waiting for an answer; none most of the time.</summary>
    [ObservableProperty]
    public partial QuestionViewModel? Question { get; private set; }

    /// <summary>Where the player is, at the left of the bottom bar: BLEEDERS  /  INVENTORY  /  ITEMS.</summary>
    [ObservableProperty]
    public partial string Path { get; private set; } = string.Empty;

    /// <summary>What the keys do here, at the right of the bottom bar.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<KeyHintViewModel> Hints { get; private set; } = [];

    /// <summary>Whether the content shown takes every key now, such as while it listens for one to bind; a cover then takes the clicks.</summary>
    [ObservableProperty]
    public partial bool TakesKeys { get; private set; }

    /// <summary>Whether the player can close it, with Close or Back: the title's menu can't be.</summary>
    public virtual bool CanClose => true;

    /// <summary>A word at the left of the bar, such as PAUSED; none by default.</summary>
    public virtual string? BarLabel => null;

    /// <summary>Whether the title's picture shows behind the menu instead of the dark void over the game.</summary>
    public virtual bool ShowsSplash => false;

    /// <summary>The context the menu holds while open, so only its actions are read.</summary>
    public abstract Tag InputContext { get; }

    protected TextLocalizer Localizer { get; }

    /// <summary>The screen it is, held as an app fact while it is open, such as <c>Screen.Hub</c> as <c>App.Screen.Hub</c>.</summary>
    protected abstract Tag Screen { get; }

    /// <summary>What Back does where the menu is, as its hint says; none leaves the hint out.</summary>
    protected virtual LocalizedText? BackLabel => MenuTexts.Close;

    public void Open()
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        _screenShown = Screen;
        AppFacts.Hold(_facts, _screenShown, held: true);
        Opened();
        Root.Show();
        Describe();
    }

    /// <summary>Closes it if the player can.</summary>
    [RelayCommand]
    public void Close()
    {
        if (CanClose)
        {
            Shut();
        }
    }

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    [RelayCommand]
    public void NextPage() => Root.Step(1);

    [RelayCommand]
    public void PreviousPage() => Root.Step(-1);

    /// <summary>Opens a section of the page shown, by its place on the strip.</summary>
    public void SelectSection(int index) => Root.Selected?.Select(index);

    /// <summary>Answers the question no, else lets the content shown go back, else steps the menu back.</summary>
    public void Back()
    {
        if (Question is { } question)
        {
            question.Decline();
            return;
        }

        MenuContent? content = Root.Leaf.Content;
        if (content is not null && content.Back())
        {
            return;
        }

        GoBack();
    }

    /// <summary>Asks a question over the menu, in place of one waiting.</summary>
    public void Ask(QuestionViewModel question)
    {
        Question?.Decline();
        Question = question;
        question.Answered += () =>
        {
            if (Question == question)
            {
                Question = null;
                Describe();
            }
        };
        Describe();
    }

    /// <summary>Moves the question's countdown and the content shown on, while open.</summary>
    public void Update(float deltaSeconds)
    {
        if (!IsOpen)
        {
            return;
        }

        Question?.Update(deltaSeconds);
        Root.Leaf.Content?.Update(deltaSeconds);
    }

    /// <summary>Reads the menu's actions while it is open: Back, the pages, the sections and what the content shown takes.</summary>
    public virtual void Read(InputActions actions)
    {
        if (actions.WasPressed(MenuInput.Back))
        {
            Back();
            return;
        }

        if (Question is not null)
        {
            return;
        }

        if (actions.WasPressed(MenuInput.NextPage))
        {
            NextPage();
        }
        else if (actions.WasPressed(MenuInput.PreviousPage))
        {
            PreviousPage();
        }

        for (int index = 0; index < MenuInput.Sections.Count; index++)
        {
            if (actions.WasPressed(MenuInput.Sections[index]))
            {
                SelectSection(index);
            }
        }

        Root.Leaf.Content?.Read(actions);
    }

    /// <summary>Closes it whether or not the player can, such as the title's menu when a game starts.</summary>
    protected void Shut()
    {
        if (!IsOpen)
        {
            return;
        }

        Question?.Decline();
        Root.Hide();
        IsOpen = false;
        AppFacts.Hold(_facts, _screenShown, held: false);
        Closed();
    }

    /// <summary>The first content of a type in the menu, such as a page's view model.</summary>
    protected T Find<T>()
        where T : MenuContent
    {
        foreach (MenuContent content in Contents(Root))
        {
            if (content is T found)
            {
                return found;
            }
        }

        throw new InvalidOperationException($"The menu has no {typeof(T).Name}.");
    }

    /// <summary>Called as it opens, before its pages show: pause the game, hold its context.</summary>
    protected virtual void Opened()
    {
    }

    /// <summary>Called once it has closed.</summary>
    protected virtual void Closed()
    {
    }

    /// <summary>What Back does when no question or content takes it: closes the menu by default.</summary>
    protected virtual void GoBack() => Close();

    /// <summary>The words of the path, from the menu's title down to the part shown.</summary>
    protected virtual IEnumerable<string> GetPath()
    {
        yield return Root.Title;
        for (MenuNode? node = Root.Selected; node is not null; node = node.Selected)
        {
            yield return node.Title;
        }
    }

    /// <summary>Shows the path and the hints again, such as after the selection or the language changed.</summary>
    protected void Describe()
    {
        IEnumerable<string> words = GetPath();
        string path = string.Join(PathSeparator, words);
        Path = path.ToUpperInvariant();
        IEnumerable<KeyHintViewModel?> hints = GetHints();
        Hints = [.. hints.OfType<KeyHintViewModel>()];
        TakesKeys = Root.Leaf.Content is { TakesKeys: true };
    }

    private static IEnumerable<MenuContent> Contents(MenuNode node)
    {
        if (node.Content is not null)
        {
            yield return node.Content;
        }

        foreach (MenuNode child in node.Children)
        {
            foreach (MenuContent content in Contents(child))
            {
                yield return content;
            }
        }
    }

    private IEnumerable<KeyHintViewModel?> GetHints()
    {
        if (Question is { } question)
        {
            yield return _keys.Of(question.Yes.ToUpperInvariant(), MenuInput.Accept);
            yield return _keys.Of(question.No.ToUpperInvariant(), MenuInput.Back);
            yield break;
        }

        if (Root.Leaf.Content is { } content)
        {
            foreach (KeyHintViewModel? hint in content.GetHints(_keys))
            {
                yield return hint;
            }

            if (content.TakesKeys)
            {
                yield break;
            }
        }

        MenuNode? page = Root.Selected;
        if (page is not null && page.Children.Count > 1)
        {
            Tag[] sections = [.. MenuInput.Sections.Take(page.Children.Count)];
            yield return _keys.Of(MenuTexts.Section, sections);
        }

        if (Root.Children.Count > 1)
        {
            yield return _keys.Of(MenuTexts.Page, MenuInput.PreviousPage, MenuInput.NextPage);
        }

        if (BackLabel is { } back)
        {
            yield return _keys.Of(back, MenuInput.Back);
        }
    }
}
