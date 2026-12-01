using System.Numerics;

using FlickerVoid.Engine.Maps.Markers;
using FlickerVoid.Engine.Maps.Navigation;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Journal.Map;

namespace Bleeders.Interface.Tests.Hub.Journal.Map;

public sealed class MapViewModelTests : IDisposable
{
    private readonly MapViewModelTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void OpensOnTheStoreyThePlayerStandsOnWithThePlayerInTheMiddle()
    {
        HubViewModel hub = _builder.Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.HasMap.Should().BeTrue();
        map.Note.Should().BeEmpty();
        map.Storeys.Select(storey => storey.Name).Should().Equal("UPPER", "GROUND", "CELLAR");
        map.Storeys.Select(storey => storey.Number).Should().Equal("2", "1", "0");
        map.Storey.Should().BeSameAs(MapViewModelTestsBuilder.Storey(map, "GROUND"));
        map.Storey!.IsHere.Should().BeTrue();
        map.Storey.IsChosen.Should().BeTrue();
        map.Width.Should().BeApproximately(1408, 0.01);
        map.Height.Should().BeApproximately(880, 0.01);
        map.IsPlayerShown.Should().BeTrue();
        map.PlayerX.Should().BeApproximately(770, 0.01);
        map.PlayerY.Should().BeApproximately(440, 0.01);
        map.Center.Should().Be(new Noesis.Point(770, 440));
    }

    [Fact]
    public void OpensOnTheCellarWhenThePlayerIsInIt()
    {
        HubViewModel hub = _builder.WithPlayerAt(new Vector3(-14, -3, 0)).Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.Storey!.Name.Should().Be("CELLAR");
        map.Storey.IsHere.Should().BeTrue();
        MapViewModelTestsBuilder.Storey(map, "GROUND").IsHere.Should().BeFalse();
        map.IsPlayerShown.Should().BeTrue();
        map.Center.Should().Be(new Noesis.Point(396, 440));
    }

    [Fact]
    public void AwayFromEveryMapShowsTheGroundOfTheFirstWithoutThePlayer()
    {
        HubViewModel hub = _builder.WithPlayerAt(new Vector3(100, 0, 0)).Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.Storey!.Name.Should().Be("GROUND");
        map.Storey.IsHere.Should().BeFalse();
        map.IsPlayerShown.Should().BeFalse();
        map.Center.Should().Be(new Noesis.Point(704, 440), "the plan's middle stands for the player");
    }

    [Fact]
    public void TellsThereIsNoMapWhenThereIsNone()
    {
        HubViewModel hub = _builder.WithoutAMap().Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.HasMap.Should().BeFalse();
        map.Note.Should().Be("There is no map of this place.");
        map.Storeys.Should().BeEmpty();
        map.Markers.Should().BeEmpty();
        map.Chosen.Should().BeNull();
    }

    [Fact]
    public void PlacesTheMarkersOnThePlanWithThePlacesNamed()
    {
        HubViewModel hub = _builder.Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.Markers.Select(marker => marker.Name).Should().BeEquivalentTo("The shack", "Innkeeper", "The wine cellar");
        MapMarkerViewModel shack = MapViewModelTestsBuilder.Marker(map, "The shack");
        MapMarkerViewModel innkeeper = MapViewModelTestsBuilder.Marker(map, "Innkeeper");
        shack.Kind.Should().Be(MarkerKind.Place);
        shack.X.Should().BeApproximately(396, 0.01);
        shack.Y.Should().BeApproximately(440, 0.01);
        shack.ShowsName.Should().BeTrue();
        innkeeper.Kind.Should().Be(MarkerKind.Person);
        innkeeper.X.Should().BeApproximately(704, 0.01);
        innkeeper.ShowsName.Should().BeFalse();
        innkeeper.Distance.Should().BeApproximately(3, 0.01f);
    }

    [Fact]
    public void TheLegendCountsTheMarkersOfEachKindOnTheStorey()
    {
        HubViewModel hub = _builder.Build();

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.Kinds.Select(kind => kind.Name).Should().Equal("OBJECTIVES", "PEOPLE", "PLACES");
        map.Kinds.Select(kind => kind.Count).Should().Equal(0, 1, 2);
        map.Kinds.Should().OnlyContain(kind => kind.IsShown);
    }

    [Fact]
    public void AStoreyWithHeightsShowsOnlyWhatIsOnItKeepingThePlanWhereItIs()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        map.Center = new Noesis.Point(500, 300);

        MapViewModelTestsBuilder.Storey(map, "CELLAR").IsChosen = true;

        map.Storey!.Name.Should().Be("CELLAR");
        MapViewModelTestsBuilder.Storey(map, "GROUND").IsChosen.Should().BeFalse();
        map.Markers.Select(marker => marker.Name).Should().Equal("The wine cellar");
        map.Kinds.Select(kind => kind.Count).Should().Equal(0, 0, 1);
        map.IsPlayerShown.Should().BeFalse("the player stands on the ground");
        map.Center.Should().Be(new Noesis.Point(500, 300));
    }

    [Fact]
    public void ChoosingAMarkerTellsOfItOnTheCard()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapMarkerViewModel innkeeper = MapViewModelTestsBuilder.Marker(map, "Innkeeper");

        innkeeper.IsChosen = true;

        map.Chosen.Should().BeSameAs(innkeeper);
        map.CardKind.Should().Be("PERSON");
        map.CardTitle.Should().Be("INNKEEPER");
        map.CardLine.Should().Be("The street, Ground");
        map.CardAway.Should().Be("3 m");
        map.CardQuest.Should().BeEmpty();
        map.IsChosenTracked.Should().BeFalse();
        map.TrackLabel.Should().Be("TRACK");
        map.WaypointLabel.Should().Be("SET WAYPOINT");
        map.TrackChosenCommand.CanExecute(null).Should().BeTrue();
        _builder.Maps.Tracked.Should().Be(MarkerHandle.None);
    }

    [Fact]
    public void ChoosingAnotherMarkerLetsTheFirstGo()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapMarkerViewModel innkeeper = MapViewModelTestsBuilder.Marker(map, "Innkeeper");
        innkeeper.IsChosen = true;

        MapViewModelTestsBuilder.Marker(map, "The shack").IsChosen = true;

        innkeeper.IsChosen.Should().BeFalse();
        map.CardTitle.Should().Be("THE SHACK");
        map.CardKind.Should().Be("PLACE");
    }

    [Fact]
    public void TakingAMarkerChoosesAndTracksIt()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        MapViewModelTestsBuilder.Marker(map, "Innkeeper").TrackCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        MapMarkerViewModel innkeeper = MapViewModelTestsBuilder.Marker(map, "Innkeeper");
        _builder.Maps.Tracked.Should().Be(innkeeper.Handle);
        map.Chosen.Should().BeSameAs(innkeeper);
        innkeeper.IsTracked.Should().BeTrue();
        map.IsChosenTracked.Should().BeTrue();
        map.TrackLabel.Should().Be("UNTRACK");
    }

    [Fact]
    public void TheCardsTrackButtonFollowsTheMarkerAndStopsFollowingIt()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapViewModelTestsBuilder.Marker(map, "The shack").IsChosen = true;

        map.TrackChosenCommand.Execute(null);
        MarkerHandle tracked = _builder.Maps.Tracked;
        string label = map.TrackLabel;
        map.TrackChosenCommand.Execute(null);

        tracked.Should().Be(MapViewModelTestsBuilder.Marker(map, "The shack").Handle);
        label.Should().Be("UNTRACK");
        _builder.Maps.Tracked.Should().Be(MarkerHandle.None);
        map.TrackLabel.Should().Be("TRACK");
        map.IsChosenTracked.Should().BeFalse();
    }

    [Fact]
    public void ShowsAMarkerTrackedElsewhere()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MarkerHandle shack = MapViewModelTestsBuilder.Marker(map, "The shack").Handle;

        _builder.Maps.SetTracked(shack);
        _builder.Game.Events.Dispatch();

        MapViewModelTestsBuilder.Marker(map, "The shack").IsTracked.Should().BeTrue();
    }

    [Fact]
    public void TheCardOfAnObjectiveNamesTheQuestFollowedAndWhatItAsksForNext()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        _builder.StartQuest("Quest.Cellar");

        MapMarkerViewModel door = MapViewModelTestsBuilder.Marker(map, "Cellar door");
        door.IsChosen = true;

        door.Kind.Should().Be(MarkerKind.Objective);
        door.X.Should().BeApproximately(770, 0.01);
        door.Y.Should().BeApproximately(352, 0.01);
        map.Kinds[0].Count.Should().Be(1);
        map.CardKind.Should().Be("OBJECTIVE");
        map.CardQuest.Should().Be("The cellar key");
        map.CardNext.Should().Be("Find the cellar key");
        map.CardAway.Should().Be("4 m");
    }

    [Fact]
    public void SetWaypointPutsTheWaypointAtTheMarkerAndFollowsIt()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapViewModelTestsBuilder.Marker(map, "Innkeeper").IsChosen = true;

        map.WaypointCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        MapMarkerViewModel waypoint = MapViewModelTestsBuilder.Marker(map, "Waypoint");
        waypoint.Kind.Should().Be(MarkerKind.Waypoint);
        waypoint.IsTracked.Should().BeTrue();
        waypoint.X.Should().BeApproximately(704, 0.01);
        _builder.Maps.Waypoint.Should().Be(waypoint.Handle);
        map.Chosen!.Name.Should().Be("Innkeeper");
    }

    [Fact]
    public void RemoveWaypointOnTheWaypointsCardTakesItAway()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        _builder.Maps.SetWaypoint(new Vector3(10, 0, 5));
        _builder.Game.Events.Dispatch();
        MapViewModelTestsBuilder.Marker(map, "Waypoint").IsChosen = true;
        string kind = map.CardKind;
        string label = map.WaypointLabel;

        map.WaypointCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        kind.Should().Be("WAYPOINT");
        label.Should().Be("REMOVE WAYPOINT");
        _builder.Maps.Waypoint.Should().Be(MarkerHandle.None);
        map.Markers.Should().NotContain(marker => marker.Kind == MarkerKind.Waypoint);
        map.Chosen.Should().BeNull();
        map.WaypointCommand.CanExecute(null).Should().BeFalse();
    }

    [Fact]
    public void HidingAKindLeavesItsMarkersOutButTheTrackedOneAndKeepsItsCount()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapViewModelTestsBuilder.Marker(map, "The shack").TrackCommand.Execute(null);
        MarkerKindViewModel places = map.Kinds[2];

        places.IsShown = false;

        map.Markers.Select(marker => marker.Name).Should().BeEquivalentTo("The shack", "Innkeeper");
        places.Count.Should().Be(2);
        places.IsShown.Should().BeFalse();
        Navigator navigator = _builder.Game.World.Get<Navigator>(_builder.Protagonist);
        navigator.HiddenCategories.Should().Equal(MapViewModel.Places);
    }

    [Fact]
    public void AKindHiddenBeforeShowsHidden()
    {
        HubViewModel hub = _builder.Build();
        _builder.Maps.SetCategoryHidden(MapViewModel.People, true);

        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.Kinds[1].IsShown.Should().BeFalse();
        map.Markers.Should().NotContain(marker => marker.Name == "Innkeeper");
    }

    [Fact]
    public void ZoomingKeepsTheMarkersSizeAndRoundsTheScale()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        string atOne = map.ScaleText;
        double widthAtOne = map.ScaleWidth;

        map.Zoom = 2;

        atOne.Should().Be("5 M");
        widthAtOne.Should().BeApproximately(110, 0.01);
        map.ScaleText.Should().Be("2 M");
        map.ScaleWidth.Should().BeApproximately(88, 0.01);
        map.MarkerScale.Should().BeApproximately(0.5, 0.001);
    }

    [Fact]
    public void TheZoomButtonsStepWithinTheLimits()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);

        map.ZoomInCommand.Execute(null);
        float once = map.Zoom;
        for (int step = 0; step < 10; step++)
        {
            map.ZoomInCommand.Execute(null);
        }

        float most = map.Zoom;
        for (int step = 0; step < 20; step++)
        {
            map.ZoomOutCommand.Execute(null);
        }

        once.Should().BeApproximately(1.25f, 0.001f);
        most.Should().Be(MapViewModel.MaxZoom);
        map.Zoom.Should().Be(MapViewModel.MinZoom);
    }

    [Fact]
    public void LocateShowsThePlayersStoreyWithThePlayerInTheMiddle()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapViewModelTestsBuilder.Storey(map, "CELLAR").IsChosen = true;
        map.Center = new Noesis.Point(10, 10);

        map.LocateCommand.Execute(null);

        map.Storey!.Name.Should().Be("GROUND");
        map.Center.Should().Be(new Noesis.Point(770, 440));
    }

    [Fact]
    public void OpensOnThePlayerAgainAfterBeingMovedAway()
    {
        HubViewModel hub = _builder.Build();
        MapViewModel map = MapViewModelTestsBuilder.Open(hub);
        MapViewModelTestsBuilder.Storey(map, "UPPER").IsChosen = true;
        map.Center = new Noesis.Point(10, 10);
        hub.Close();

        MapViewModelTestsBuilder.Open(hub);

        map.Storey!.Name.Should().Be("GROUND");
        map.Center.Should().Be(new Noesis.Point(770, 440));
    }

    [Fact]
    public void TheHintsTellHowToMoveZoomAndTrack()
    {
        HubViewModel hub = _builder.Build();

        MapViewModelTestsBuilder.Open(hub);

        hub.Hints.Select(hint => string.Join(" ", hint.Keys) + " " + hint.Label)
            .Should().StartWith(["DRAG MOVE", "WHEEL ZOOM", "ENTER TRACK"]);
    }
}
