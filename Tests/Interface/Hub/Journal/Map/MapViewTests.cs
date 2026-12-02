using System.Numerics;

using FlickerVoid.Engine.Maps.Markers;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Journal.Map;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Hub.Journal.Map;

public sealed class MapViewTests : IDisposable
{
    private readonly MapViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheStoreysTheLegendAndThePlacesNamed()
    {
        HubViewModel hub = _builder.Build();
        MapViewModelTestsBuilder.Open(hub);

        XamlView view = _builder.ShowView(hub);

        Noesis.TextBlock ground = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "GROUND");
        Noesis.TextBlock places = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "PLACES");
        Noesis.TextBlock shack = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "The shack");
        ground.IsVisible.Should().BeTrue();
        places.IsVisible.Should().BeTrue();
        shack.IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ShowsEachMarkerBySignOfItsKind()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        XamlView view = _builder.ShowView(hub);

        Noesis.RadioButton shack = MapViewModelTestsBuilder.Button(view, MapViewModelTestsBuilder.Marker(map, "The shack"));
        Noesis.RadioButton innkeeper = MapViewModelTestsBuilder.Button(view, MapViewModelTestsBuilder.Marker(map, "Innkeeper"));
        MapViewModelTestsBuilder.Part(shack, "Pin").IsVisible.Should().BeTrue();
        MapViewModelTestsBuilder.Part(shack, "Dot").IsVisible.Should().BeFalse();
        MapViewModelTestsBuilder.Part(innkeeper, "Person").IsVisible.Should().BeTrue();
        MapViewModelTestsBuilder.Part(innkeeper, "Name").IsVisible.Should().BeFalse("only places are named on the plan");
    }

    [Fact]
    public void AClickOnAMarkerTracksItAndShowsItsCard()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        Noesis.RadioButton innkeeper = MapViewModelTestsBuilder.Button(view, MapViewModelTestsBuilder.Marker(map, "Innkeeper"));

        _builder.Click(innkeeper, hub);

        map.Chosen!.Name.Should().Be("Innkeeper");
        _builder.Maps.Tracked.Should().Be(map.Chosen.Handle);
        Noesis.TextBlock title = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "INNKEEPER");
        Noesis.TextBlock tracked = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "TRACKED");
        title.IsVisible.Should().BeTrue();
        tracked.IsVisible.Should().BeTrue();
        MapViewModelTestsBuilder.Part(innkeeper, "Tracked").IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void EnterOnTheMarkerInFocusTracksIt()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        MapViewModelTestsBuilder.Button(view, MapViewModelTestsBuilder.Marker(map, "The shack")).Focus();

        _builder.Press(Key.Enter, hub);

        map.Chosen!.Name.Should().Be("The shack");
        _builder.Maps.Tracked.Should().Be(map.Chosen.Handle);
    }

    [Fact]
    public void TheCardsButtonSetsTheWaypoint()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        _builder.Click(MapViewModelTestsBuilder.Button(view, MapViewModelTestsBuilder.Marker(map, "Innkeeper")), hub);
        Noesis.Button waypoint = Views.Find<Noesis.Button>(view.Content, button => button.Command == map.WaypointCommand);

        _builder.Click(waypoint, hub);

        _builder.Maps.Waypoint.Should().NotBe(MarkerHandle.None);
        map.Markers.Should().Contain(marker => marker.Kind == MarkerKind.Waypoint);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickOnAStoreyShowsIt()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        Noesis.TextBlock cellar = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "CELLAR");

        _builder.Click(cellar, hub);

        map.Storey!.Name.Should().Be("CELLAR");
        Noesis.TextBlock wineCellar = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "The wine cellar");
        wineCellar.IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickOnALegendRowHidesItsKind()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        Noesis.TextBlock places = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "PLACES");

        _builder.Click(places, hub);

        map.Kinds[2].IsShown.Should().BeFalse();
        map.Markers.Should().OnlyContain(marker => marker.Kind != MarkerKind.Place);
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ThePlusButtonZoomsThePlan()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        Noesis.Button zoomIn = Views.Find<Noesis.Button>(view.Content, button => button.Command == map.ZoomInCommand);

        _builder.Click(zoomIn, hub);

        PanZoom plan = Views.Find<PanZoom>(view.Content, _ => true);
        map.Zoom.Should().BeApproximately(1.25f, 0.001f);
        plan.Zoom.Should().BeApproximately(1.25f, 0.001f);
        map.ScaleText.Should().Be("5 M");
    }

    [Fact]
    public void OpensWithThePlayerInTheMiddleAndDraggingMovesThePlan()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        XamlView view = _builder.ShowView(hub);
        PanZoom plan = Views.Find<PanZoom>(view.Content, _ => true);
        Noesis.Point middle = Views.CentreOf(plan);
        Noesis.Point opened = plan.Center;

        _builder.Drag(new Vector2(middle.X, middle.Y + 200), new Vector2(middle.X + 100, middle.Y + 250), hub);

        opened.Should().Be(new Noesis.Point(770, 440));
        map.Center.X.Should().BeApproximately(670, 0.5f);
        map.Center.Y.Should().BeApproximately(390, 0.5f);
        Views.Problems.Should().BeEmpty();
    }
}
