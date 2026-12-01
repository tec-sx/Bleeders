using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.MainMenu;

namespace Bleeders.Interface.Tests.MainMenu;

public sealed class MainMenuViewTests : IDisposable
{
    private const int Width = 1920;
    private const int Height = 1080;

    private readonly MainMenuViewModelTestsBuilder _builder = new();
    private readonly InputState _input = new();
    private XamlView? _view;

    public void Dispose()
    {
        _view?.Dispose();
        _builder.Dispose();
    }

    [Fact]
    public void ShowsTheTitleOverItsPictureWithNewGameInFocusWhileNothingIsSaved()
    {
        MainMenuViewModel menu = _builder.BuildOnTheTitle();

        XamlView view = Show(menu);

        Noesis.Image splash = Views.Find<Noesis.Image>(view.Content, _ => true);
        Noesis.TextBlock version = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == menu.Flow.Version);
        Noesis.TextBlock now = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == menu.Flow.Labels.Now);
        splash.IsVisible.Should().BeTrue();
        version.IsVisible.Should().BeTrue();
        now.IsVisible.Should().BeFalse("nothing is going on on the title");
        Focused(view).Should().BeSameAs(menu.Flow.Actions[1], "there is nothing to continue");
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsThePauseMenuWithWhatIsGoingOnNowAndResumeInFocus()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        XamlView view = Show(menu);

        menu.Pause();
        Tick(view);
        Tick(view);

        Noesis.TextBlock paused = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == menu.BarLabel);
        Noesis.TextBlock time = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == menu.Flow.Time);
        paused.IsVisible.Should().BeTrue();
        time.IsVisible.Should().BeTrue();
        Focused(view).Should().BeSameAs(menu.Flow.Actions[0]);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AsksOverThePauseMenuWithTheAnswersInFocus()
    {
        MainMenuViewModel menu = _builder.BuildInTheGame();
        XamlView view = Show(menu);
        menu.Pause();
        Tick(view);

        menu.Flow.Actions[1].TakeCommand.Execute(null);
        Tick(view);
        Tick(view);

        Noesis.TextBlock question = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == menu.Question!.Question);
        question.IsVisible.Should().BeTrue();
        Focused(view).Should().BeSameAs(menu.Question);
        Views.Problems.Should().BeEmpty();
    }

    private static object? Focused(XamlView view)
    {
        Noesis.FrameworkElement? focused = view.Content.Keyboard?.FocusedElement as Noesis.FrameworkElement;
        return focused?.DataContext;
    }

    /// <summary>Starts the views and shows the menu's view, laid out and settled.</summary>
    private XamlView Show(MainMenuViewModel menu)
    {
        Views.Start();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", menu);
        _view = new XamlView(content, Width, Height);
        Tick(_view);
        Tick(_view);
        return _view;
    }

    private void Tick(XamlView view)
    {
        view.Update(_input, 0);
        _input.EndFrame();
    }
}
