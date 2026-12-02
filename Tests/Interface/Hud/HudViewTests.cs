using System.Numerics;

using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hud;
using Bleeders.Interface.Hud.Conversations;

using MouseButton = Silk.NET.Input.MouseButton;

namespace Bleeders.Interface.Tests.Hud;

public sealed class HudViewTests : IDisposable
{
    private const int Width = 1280;
    private const int Height = 720;

    private readonly HudViewModelTestsBuilder _builder = new();
    private readonly InputState _input = new();
    private XamlView? _view;

    public void Dispose()
    {
        _view?.Dispose();
        _builder.Dispose();
    }

    [Fact]
    public void TheDialogueBoxTakesClicksAndTheRestOfTheHudLeavesThemToTheWorld()
    {
        XamlView view = Show();
        _builder.StartQuest("Quest.Cellar");
        _builder.Talk();

        Point(Width / 2, Height - 60, view);
        bool overDialogue = view.CapturesPointer;
        Point(100, 50, view);
        bool overCharacter = view.CapturesPointer;

        overDialogue.Should().BeTrue();
        overCharacter.Should().BeFalse("the character panel only shows");
    }

    [Fact]
    public void ClickingAChoicePicksIt()
    {
        XamlView view = Show();
        _builder.Talk();
        HudViewModel hud = (HudViewModel)view.Content.DataContext;
        hud.Actions.Dialogue.AdvanceCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        view.Update(_input, 0);

        Noesis.Button first = Views.Find<Noesis.Button>(view.Content, button => button.DataContext is DialogueChoiceViewModel);
        Noesis.Point centre = Views.CentreOf(first);
        Point(centre.X, centre.Y, view);
        _input.PressButton(MouseButton.Left);
        view.Update(_input, 0);
        _input.EndFrame();
        _input.ReleaseButton(MouseButton.Left);
        view.Update(_input, 0);
        _builder.Game.Events.Dispatch();

        hud.Actions.Dialogue.Line.Should().Be("Find my key.");
    }

    [Fact]
    public void ShowsQuestsTheMinimapAndTheDialogueWithoutAProblem()
    {
        XamlView view = Show();
        _builder.StartQuest("Quest.Cellar");
        _builder.Talk();
        view.Update(_input, 0);

        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsTheCharacterTheTrackedQuestTheNotesAndWhatThePointerIsOver()
    {
        XamlView view = Show();
        HudViewModel hud = (HudViewModel)view.Content.DataContext;
        _builder.StartQuest("Quest.Cellar");
        _builder.Give("Items/CellarKey.fvdata");
        _builder.Apply("Drunk");

        hud.Update(0, _builder.Innkeeper);
        view.Update(_input, 0);

        string[] shown = ["HEALTH", "80", "DRUNK", "THE CELLAR KEY", "Find the cellar key", "Cellar key", "TAKEN", "INNKEEPER", "PERSON", "TALK", "MOUSE LEFT", "HUB"];
        foreach (string text in shown)
        {
            Views.Find<Noesis.TextBlock>(view.Content, block => block.Text == text).IsVisible.Should().BeTrue(text + " shows");
        }

        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsTheConversationsChoicesWithTheirKeysAndWhatALockedOneNeeds()
    {
        XamlView view = Show();
        HudViewModel hud = (HudViewModel)view.Content.DataContext;
        _builder.Talk();
        hud.Actions.Dialogue.AdvanceCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        view.Update(_input, 0);

        string[] shown = ["INNKEEPER", "Goodbye.", "3", "I found your key.", "THE KEY", "ESC", "LEAVE"];
        foreach (string text in shown)
        {
            Views.Find<Noesis.TextBlock>(view.Content, block => block.Text == text).IsVisible.Should().BeTrue(text + " shows");
        }

        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsTheScanCardWithoutAProblem()
    {
        _builder.WithWindow();
        XamlView view = Show();
        HudViewModel hud = (HudViewModel)view.Content.DataContext;
        view.Update(_input, 0);

        hud.Actions.Scan.Should().NotBeNull();
        Views.Problems.Should().BeEmpty();
    }

    private XamlView Show()
    {
        Views.Start();
        HudViewModel hud = _builder.Build();
        Noesis.FrameworkElement content = InterfaceViews.Load("Hud/HudView.xaml", hud);
        _view = new XamlView(content, Width, Height);
        return _view;
    }

    private void Point(float x, float y, XamlView view)
    {
        _input.MoveMouse(new Vector2(x, y));
        view.Update(_input, 0);
        _input.EndFrame();
    }
}
