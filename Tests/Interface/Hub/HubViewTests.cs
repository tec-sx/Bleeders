using System.Numerics;

using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Inventory;
using Bleeders.Interface.Menus;

using MouseButton = Silk.NET.Input.MouseButton;

namespace Bleeders.Interface.Tests.Hub;

public sealed class HubViewTests : IDisposable
{
    private const int Width = 1920;
    private const int Height = 1080;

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

        Point(960, 600, view);
        bool closed = view.CapturesPointer;
        hub.Open();
        Point(960, 601, view);
        bool open = view.CapturesPointer;

        closed.Should().BeFalse();
        open.Should().BeTrue();
    }

    [Fact]
    public void ClickingAPageTabShowsItsPage()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);

        Noesis.RadioButton journal = Views.Find<Noesis.RadioButton>(view.Content, tab => tab.DataContext == hub.Pages[2]);
        Click(journal, view);

        hub.Root.Selected.Should().BeSameAs(hub.Pages[2]);
    }

    [Fact]
    public void ClickingASectionTabShowsItsSection()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);
        MenuNode gear = hub.Pages[0].Children[2];

        Noesis.RadioButton tab = Views.Find<Noesis.RadioButton>(view.Content, radio => radio.DataContext == gear);
        Click(tab, view);

        hub.Pages[0].Selected.Should().BeSameAs(gear);
        hub.Gear.IsShown.Should().BeTrue();
    }

    [Fact]
    public void ShowsEverySectionWithoutAProblem()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);

        foreach (MenuNode page in hub.Pages)
        {
            hub.Root.Select(page);
            Tick(view, 1);
            foreach (MenuNode section in page.Children)
            {
                page.Select(section);
                Tick(view, 1);
            }
        }

        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void SlidesToTheNextPageAndSettlesOnIt()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);
        PageSlider pages = Views.Find<PageSlider>(view.Content, slider => slider.Name == "Pages");

        hub.NextPage();
        Tick(view, 0);
        bool sliding = pages.IsSliding;
        Tick(view, 0.1f);
        Tick(view, 1);

        sliding.Should().BeTrue();
        pages.IsSliding.Should().BeFalse();
        pages.FindView(hub.Pages[1])!.IsVisible.Should().BeTrue();
        pages.FindView(hub.Pages[0])!.IsVisible.Should().BeFalse();
    }

    [Fact]
    public void TheItemsShownTakeTheFocusWhenTheHubOpens()
    {
        XamlView view = Show(out HubViewModel hub);

        hub.Open();
        Tick(view, 0);
        Tick(view, 0);

        Noesis.UIElement? focused = view.Content.Keyboard?.FocusedElement;
        Noesis.FrameworkElement? element = focused as Noesis.FrameworkElement;
        element.Should().NotBeNull();
        element!.DataContext.Should().BeOfType<InventoryCellViewModel>();
    }

    [Fact]
    public void TheStripsAreDrawnWholeInsideTheirLane()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);

        Noesis.Grid lane = Views.Find<Noesis.Grid>(view.Content, grid => grid.Name == "Strips");
        Noesis.Path strips = Views.Find<Noesis.Path>(lane, _ => true);
        Noesis.Rect drawn = strips.Data.Bounds;
        Noesis.Point drawnFrom = strips.PointToScreen(new Noesis.Point(drawn.X, drawn.Y));
        Noesis.Point drawnTo = strips.PointToScreen(new Noesis.Point(drawn.X + drawn.Width, drawn.Y + drawn.Height));
        Noesis.Point laneFrom = lane.PointToScreen(new Noesis.Point(0, 0));
        Noesis.Point laneTo = lane.PointToScreen(new Noesis.Point(lane.ActualWidth, lane.ActualHeight));

        strips.ActualWidth.Should().BeGreaterThanOrEqualTo(drawn.X + drawn.Width);
        strips.ActualHeight.Should().BeGreaterThanOrEqualTo(drawn.Y + drawn.Height);
        drawnFrom.X.Should().BeGreaterThanOrEqualTo(laneFrom.X);
        drawnFrom.Y.Should().BeGreaterThanOrEqualTo(laneFrom.Y);
        drawnTo.X.Should().BeLessThanOrEqualTo(laneTo.X);
        drawnTo.Y.Should().BeLessThanOrEqualTo(laneTo.Y + 0.01f);
    }

    [Fact]
    public void ShowsWhoTheFoxIsWhatAffectsItAndWhatItCanDo()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        hub.Items.Cells[0].IsSelected = true;
        hub.Items.UseCommand.Execute(null);
        _builder.Game.Events.Dispatch();
        Tick(view, 0);

        hub.NextPage();
        Tick(view, 0);
        Tick(view, 1);

        Shows(view, "FOX").Should().BeTrue();
        Shows(view, "HEALTH").Should().BeTrue();
        Shows(view, "30 / 100").Should().BeTrue();
        Shows(view, "DRUNK").Should().BeTrue();
        Shows(view, "Stealth -2").Should().BeTrue();
        Shows(view, "PICK LOCK").Should().BeTrue();
        Shows(view, "I need a lockpick.").Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheDiarysArrowsTurnItsPages()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);
        hub.PreviousPage();
        Tick(view, 0);
        Tick(view, 1);
        bool firstShown = Shows(view, "1  /  2");
        Noesis.RepeatButton next = Views.Find<Noesis.RepeatButton>(view.Content, button => button.Command == hub.Diary.Pages.NextCommand);

        Click(next, view);

        firstShown.Should().BeTrue();
        hub.Diary.Pages.Page.Should().Be(1);
        Shows(view, "2  /  2").Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void SettlesOnAPageAndItsSectionChangedTogetherBeforeASlowFrame()
    {
        XamlView view = Show(out HubViewModel hub);
        hub.Open();
        Tick(view, 0);

        hub.Root.Select(hub.Pages[1]);
        hub.SelectSection(1);
        Tick(view, 0.5f);
        Tick(view, 0.5f);

        PageSlider sections = Views.Find<PageSlider>(view.Content, slider => slider.SelectedItem == hub.Pages[1].Children[1]);
        sections.IsSliding.Should().BeFalse("a frame longer than the slide passes it whole");
        sections.FindView(hub.Pages[1].Children[0])!.IsVisible.Should().BeFalse();
        sections.FindView(hub.Pages[1].Children[1])!.IsVisible.Should().BeTrue();
    }

    /// <summary>Whether a text shows: some text block holding it is visible.</summary>
    private static bool Shows(XamlView view, string text)
    {
        try
        {
            Noesis.TextBlock block = Views.Find<Noesis.TextBlock>(view.Content, candidate => candidate.Text == text && candidate.IsVisible);
            return block.IsVisible;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private XamlView Show(out HubViewModel hub)
    {
        Views.Start();
        hub = _builder.Build();
        Noesis.FrameworkElement content = InterfaceViews.Load("Menus/MenuView.xaml", hub);
        _view = new XamlView(content, Width, Height);
        return _view;
    }

    /// <summary>Lets time go by for the view, which starts what was asked of it on this tick and moves it on the next.</summary>
    private void Tick(XamlView view, float seconds)
    {
        view.Update(_input, seconds);
        _input.EndFrame();
    }

    private void Point(float x, float y, XamlView view)
    {
        _input.MoveMouse(new Vector2(x, y));
        view.Update(_input, 0);
        _input.EndFrame();
    }

    private void Click(Noesis.FrameworkElement element, XamlView view)
    {
        Noesis.Point centre = Views.CentreOf(element);
        Point(centre.X, centre.Y, view);
        _input.PressButton(MouseButton.Left);
        view.Update(_input, 0);
        _input.EndFrame();
        _input.ReleaseButton(MouseButton.Left);
        view.Update(_input, 0);
        _input.EndFrame();
    }
}
