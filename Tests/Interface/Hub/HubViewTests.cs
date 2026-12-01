using System.Numerics;

using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Journal;

using MouseButton = Silk.NET.Input.MouseButton;

namespace Bleeders.Interface.Tests.Hub;

public sealed class HubViewTests : IDisposable
{
    private const int Width = 1280;
    private const int Height = 720;

    private readonly HubViewModelTestsBuilder _builder = new();
    private readonly InputState _input = new();
    private XamlView? _view;

    public void Dispose()
    {
        _view?.Dispose();
        _builder.Dispose();
    }

    [Fact]
    public void TakesEveryClickOnlyWhileOpen()
    {
        XamlView view = Show(out HubViewModel hub);

        Point(640, 400, view);
        bool closed = view.CapturesPointer;
        hub.Toggle();
        Point(640, 401, view);
        bool open = view.CapturesPointer;

        closed.Should().BeFalse();
        open.Should().BeTrue();
    }

    [Fact]
    public void ClickingATabShowsItsPage()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Toggle();
        view.Update(_input, 0);

        Noesis.Button journal = Views.Find<Noesis.Button>(view.Content, button => button.DataContext is JournalPageViewModel);
        Noesis.Point centre = Views.CentreOf(journal);
        Point(centre.X, centre.Y, view);
        _input.PressButton(MouseButton.Left);
        view.Update(_input, 0);
        _input.EndFrame();
        _input.ReleaseButton(MouseButton.Left);
        view.Update(_input, 0);

        hub.SelectedPage.Should().BeSameAs(hub.Journal);
    }

    [Fact]
    public void ShowsEveryPageWithoutAProblem()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Toggle();
        view.Update(_input, 0);
        hub.NextPageCommand.Execute(null);
        view.Update(_input, 0);
        hub.NextPageCommand.Execute(null);
        view.Update(_input, 0);

        Views.Problems.Should().BeEmpty();
    }

    private XamlView Show(out HubViewModel hub)
    {
        Views.Start();
        hub = _builder.Build();
        Noesis.FrameworkElement content = InterfaceViews.Load("Hub/HubView.xaml", hub);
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
