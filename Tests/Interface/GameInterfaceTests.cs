using System.Numerics;

using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Story.Knowledge;
using FlickerVoid.Engine.Ui.Xaml;

using Bleeders.Interface.Hud.Conversations;
using Bleeders.Interface.Menus;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests;

public sealed class GameInterfaceTests : IDisposable
{
    private static readonly Tag Move = new("Input.Move");

    private readonly GameInterfaceTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void TheHubPausesTheGameAndOnlyItsActionsAreReadWhileItIsOpen()
    {
        GameInterface gameInterface = _builder.Build();

        _builder.Press(Key.Tab);
        bool paused = _builder.Game.IsPaused;
        _builder.Hold(Key.W);
        Vector2 moveInHub = _builder.Actions.GetValue(Move);
        _builder.Press(Key.E);
        MenuNode pageAfterNext = gameInterface.Hub.Root.Selected!;
        _builder.Press(Key.Tab);
        _builder.Hold(Key.W);

        paused.Should().BeTrue();
        moveInHub.Should().Be(Vector2.Zero);
        pageAfterNext.Should().BeSameAs(gameInterface.Hub.Pages[1]);
        gameInterface.Hub.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeFalse();
        _builder.Actions.GetValue(Move).Should().Be(new Vector2(0, 1));
    }

    [Fact]
    public void TheMenuKeysMoveTheFocusThroughTheHubAndLeaveItAloneInTheWorld()
    {
        GameInterface gameInterface = _builder.Build();
        XamlView view = _builder.ShowView(gameInterface);

        _builder.Press(Key.D);
        Noesis.UIElement? inWorld = view.Content.Keyboard?.FocusedElement;
        _builder.Press(Key.Tab);
        object? opened = Focused(view);
        _builder.Press(Key.D);
        object? moved = Focused(view);
        _builder.Press(Key.Enter);

        inWorld.Should().BeNull();
        opened.Should().BeSameAs(gameInterface.Hub.Items.Cells[0]);
        moved.Should().BeSameAs(gameInterface.Hub.Items.Cells[1]);
        gameInterface.Hub.Items.Selected.Should().BeSameAs(gameInterface.Hub.Items.Cells[1]);
    }

    [Fact]
    public void BackClosesTheHubWhenItIsOpenAndOtherwiseOpensAndClosesThePauseMenu()
    {
        GameInterface gameInterface = _builder.Build();
        _builder.Press(Key.Tab);

        _builder.Press(Key.Escape);
        bool hubOpen = gameInterface.Hub.IsOpen;
        bool pausedWithTheHub = gameInterface.MainMenu.IsOpen;
        _builder.Press(Key.Escape);
        bool pauseMenuOpen = gameInterface.MainMenu.IsOpen;
        _builder.Press(Key.Escape);

        hubOpen.Should().BeFalse();
        pausedWithTheHub.Should().BeFalse();
        pauseMenuOpen.Should().BeTrue();
        gameInterface.MainMenu.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeFalse();
        _builder.WindowClosed.Should().BeFalse();
    }

    [Fact]
    public void ThePauseMenuTakesTheKeysWhileOpenSoTheHubStaysShut()
    {
        GameInterface gameInterface = _builder.Build();
        _builder.Press(Key.Escape);

        _builder.Press(Key.Tab);

        gameInterface.MainMenu.IsOpen.Should().BeTrue();
        gameInterface.Hub.IsOpen.Should().BeFalse();
        _builder.Game.IsPaused.Should().BeTrue();
    }

    [Fact]
    public void ThePauseMenuOpensOnResumeAndTheKeysTakeTheChoiceInFocus()
    {
        GameInterface gameInterface = _builder.Build();
        XamlView view = _builder.ShowView(gameInterface);

        _builder.Press(Key.Escape);
        object? opened = Focused(view);
        _builder.Press(Key.S);
        object? moved = Focused(view);
        _builder.Press(Key.Enter);

        opened.Should().BeSameAs(gameInterface.MainMenu.Flow.Actions[0]);
        moved.Should().BeSameAs(gameInterface.MainMenu.Flow.Actions[1]);
        gameInterface.MainMenu.Question.Should().NotBeNull("leaving the game asks first");
    }

    [Fact]
    public void TheHubDoesntOpenDuringAConversation()
    {
        GameInterface gameInterface = _builder.Build();
        _builder.Talk();

        _builder.Press(Key.Tab);

        gameInterface.Hub.IsOpen.Should().BeFalse();
        _builder.Actions.Context.Should().Be(new Tag("Input.Context.Conversation"));
    }

    [Fact]
    public void TheNumberKeysTakeTheChoicesAndBackLeavesAConversationWithoutPausing()
    {
        GameInterface gameInterface = _builder.Build();
        _builder.Talk();
        DialogueBoxViewModel dialogue = gameInterface.Hud.Actions.Dialogue;
        KnowledgeSystem knowledge = _builder.Game.Services.GetService<KnowledgeSystem>()!;

        _builder.Press(Key.Enter);
        string[] offered = [.. dialogue.Choices.Select(choice => choice.Text)];
        _builder.Press(Key.Number2);
        bool asked = knowledge.Knows(new Tag("Knowledge.Topic.Cellar"));
        _builder.Press(Key.Escape);

        offered.Should().Equal("Anything I can do for you?", "What's down in the cellar?");
        asked.Should().BeTrue("2 takes the second choice, which asks about the cellar");
        dialogue.IsOpen.Should().BeFalse();
        gameInterface.MainMenu.IsOpen.Should().BeFalse("Back leaves the conversation rather than pausing");
        _builder.Actions.Context.Should().NotBe(new Tag("Input.Context.Conversation"));
    }

    private static object? Focused(XamlView view)
    {
        Noesis.FrameworkElement? focused = view.Content.Keyboard?.FocusedElement as Noesis.FrameworkElement;
        return focused?.DataContext;
    }
}
