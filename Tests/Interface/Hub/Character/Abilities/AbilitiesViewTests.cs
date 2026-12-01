using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Character.Abilities;

using Silk.NET.Input;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

public sealed class AbilitiesViewTests : IDisposable
{
    private readonly AbilitiesTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ShowsTheSkillsCardsWithTheirPictures()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 0);

        XamlView view = _builder.ShowView(hub);

        SkillCardViewModel perception = hub.Skills.Cards[0];
        Noesis.TextBlock name = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "PERCEPTION");
        Noesis.TextBlock check = Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "2d6 + 3");
        Noesis.ContentControl picture = Views.Find<Noesis.ContentControl>(
            view.Content, control => control.DataContext == perception && control.Width == 84);
        name.IsVisible.Should().BeTrue();
        check.IsVisible.Should().BeTrue();
        picture.Content.Should().BeAssignableTo<Noesis.Geometry>("the card draws the skill's picture by its name");
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void ItsPerksShowsTheTreeWithItsPerkInFocus()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 0);
        XamlView view = _builder.ShowView(hub);
        Noesis.Button itsPerks = Views.Find<Noesis.Button>(view.Content, button => button.DataContext == hub.Skills.Cards[1]);

        _builder.Click(itsPerks, hub);
        _builder.Frame(hub, 1);
        _builder.Frame(hub);

        PerkNodeViewModel softStep = hub.Perks.Trees[1].Nodes[0];
        hub.Perks.IsShown.Should().BeTrue();
        hub.Perks.Chosen.Should().BeSameAs(softStep);
        Node(view, softStep).IsKeyboardFocused.Should().BeTrue("the perk chosen takes the focus as its tree arrives");
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void PlacesEachPerkWhereItsTreeLaysItAndDrawsItsLinks()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Perk.SoftStep", 1);
        AbilitiesTestsBuilder.Open(hub, 1);

        XamlView view = _builder.ShowView(hub);

        PerkTreeViewModel perception = hub.Perks.Trees[0];
        Noesis.Point keenEye = Views.CentreOf(Node(view, perception.Nodes[0]));
        Noesis.Point closeLook = Views.CentreOf(Node(view, perception.Nodes[1]));
        Noesis.Point softStep = Views.CentreOf(Node(view, hub.Perks.Trees[1].Nodes[0]));
        Noesis.Path open = Views.Find<Noesis.Path>(view.Content, path => path.DataContext == hub.Perks.Trees[1] && path.StrokeThickness == 2);
        (closeLook.X - keenEye.X).Should().BeApproximately(-54, 0.5f);
        (closeLook.Y - keenEye.Y).Should().BeApproximately(190, 0.5f);
        (softStep.X - keenEye.X).Should().BeApproximately(346, 0.5f, "the trees stand 38 apart");
        open.Data.Should().NotBeNull();
        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "TIER III").IsVisible.Should().BeTrue();
        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "KEEN EYE").IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void AClickOnAPerkChoosesItAndAsksToTakeIt()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Perk.SoftStep", 1);
        AbilitiesTestsBuilder.Open(hub, 1);
        XamlView view = _builder.ShowView(hub);
        PerkNodeViewModel lightTouch = hub.Perks.Trees[1].Nodes[2];

        _builder.Click(Node(view, lightTouch), hub);

        hub.Perks.Chosen.Should().BeSameAs(lightTouch);
        hub.Question!.Question.Should().Be("TAKE LIGHT TOUCH?");
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKeysMoveAlongTheTreesAndThePerkInFocusIsChosen()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 1);
        XamlView view = _builder.ShowView(hub);
        PerksViewModel perks = hub.Perks;
        Node(view, perks.Trees[0].Nodes[0]).Focus();

        _builder.Press(Key.D, hub);
        PerkNodeViewModel? right = perks.Chosen;
        Node(view, perks.Trees[1].Nodes[1]).Focus();
        _builder.Frame(hub);
        PerkNodeViewModel? focused = perks.Chosen;
        _builder.Press(Key.W, hub);

        right.Should().BeSameAs(perks.Trees[1].Nodes[0], "the next tree's first perk is to the right");
        focused.Should().BeSameAs(perks.Trees[1].Nodes[1]);
        perks.Chosen.Should().BeSameAs(perks.Trees[1].Nodes[0], "above a tier II perk is the perk it grows from");
    }

    [Fact]
    public void ShowsTheKinksHeldTheEmptyPlacesAndTheHabitsTakingHold()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Kink.Barfly", 2);
        _builder.SetFact("Kink.Gambler.Progress", 2);
        AbilitiesTestsBuilder.Open(hub, 2);

        XamlView view = _builder.ShowView(hub);

        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "BARFLY").IsVisible.Should().BeTrue();
        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "NO KINK" && text.DataContext == hub.Kinks.Slots[1])
            .IsVisible.Should().BeTrue();
        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "TAKING HOLD").IsVisible.Should().BeTrue();
        Views.Find<Noesis.TextBlock>(view.Content, text => text.Text == "GAMBLER").IsVisible.Should().BeTrue();
        Views.Problems.Should().BeEmpty();
    }

    [Fact]
    public void TheKinksHeldTakeTheFocusInTurn()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Kink.Barfly", 2);
        _builder.SetFact("Kink.NightOwl", 1);
        AbilitiesTestsBuilder.Open(hub, 2);
        XamlView view = _builder.ShowView(hub);
        Noesis.ContentControl barfly = Card(view, hub.Kinks.Slots[0]);
        Noesis.ContentControl nightOwl = Card(view, hub.Kinks.Slots[1]);
        bool first = barfly.IsKeyboardFocused;

        _builder.Press(Key.D, hub);

        first.Should().BeTrue("the first kink held takes the focus as the part arrives");
        nightOwl.IsKeyboardFocused.Should().BeTrue();
    }

    private static Noesis.RadioButton Node(XamlView view, PerkNodeViewModel node) =>
        Views.Find<Noesis.RadioButton>(view.Content, button => button.DataContext == node);

    private static Noesis.ContentControl Card(XamlView view, KinkSlotViewModel slot) =>
        Views.Find<Noesis.ContentControl>(view.Content, control => control.DataContext == slot && control.Focusable);
}
