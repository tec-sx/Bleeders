using Bleeders.Interface.Hub;
using Bleeders.Interface.Hub.Character.Abilities;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

public sealed class AbilitiesTests : IDisposable
{
    private readonly AbilitiesTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void TheCharactersAbilitiesAreItsSkillsPerksAndKinks()
    {
        HubViewModel hub = _builder.Build();

        AbilitiesTestsBuilder.Open(hub, 0);

        MenuNode abilities = hub.Pages[1].Children[1];
        abilities.IsEnabled.Should().BeTrue();
        abilities.Children.Select(part => part.Title).Should().Equal("SKILLS", "PERKS", "KINKS");
        hub.Skills.IsShown.Should().BeTrue();
        hub.Path.Should().Be("BLEEDERS  /  CHARACTER  /  ABILITIES  /  SKILLS");
    }

    [Fact]
    public void ShowsACardForEachSkillWithItsLevelAndTheWayToTheNext()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Experience.Perception", 310);

        AbilitiesTestsBuilder.Open(hub, 0);

        SkillCardViewModel perception = hub.Skills.Cards[0];
        hub.Skills.Cards.Select(card => card.Name).Should().Equal("PERCEPTION", "STEALTH", "CHARISMA");
        perception.Picture.Should().Be("Awareness");
        perception.Description.Should().Be("Noticing details.");
        perception.Level.Should().Be("3");
        perception.ToLevel.Should().Be("TO LEVEL 4");
        perception.Experience.Should().Be("310 / 400");
        perception.Progress.Should().BeApproximately(0.775, 0.001);
        perception.Check.Should().Be("2d6 + 3");
        perception.GrowsBy.Should().Be("Scanning, picking locks, spotting what is hidden");
    }

    [Fact]
    public void CountsThePerksTakenAndThePointsLeft()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Perk.KeenEye", 1);
        _builder.SetFact("Perk.CloseLook", 1);

        AbilitiesTestsBuilder.Open(hub, 0);

        SkillCardViewModel perception = hub.Skills.Cards[0];
        perception.Pips.Select(pip => pip.IsOn).Should().Equal(true, true, false, false, false, false);
        perception.Points.Should().Be("1 POINT TO SPEND");
        hub.Skills.Cards[1].Points.Should().Be("4 POINTS TO SPEND");
        _builder.SetFact("Perk.ReadTheRoom", 1);
        perception.Points.Should().BeEmpty("the card follows the facts while it shows");
    }

    [Fact]
    public void TellsWhenTheNextTierOpens()
    {
        HubViewModel hub = _builder.Build();
        _builder.Attributes.SetBaseValue(_builder.Fox, AbilitiesTestsBuilder.Perception, 7);

        AbilitiesTestsBuilder.Open(hub, 0);

        hub.Skills.Cards[0].NextTier.Should().Be("Every tier is open");
        hub.Skills.Cards[1].NextTier.Should().Be("Tier III opens at level 7");
        hub.Skills.Cards[2].NextTier.Should().Be("Tier II opens at level 4");
    }

    [Fact]
    public void ItsPerksShowsTheSkillsTreeWithItsFirstPerkWithinReachChosen()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Perk.SoftStep", 1);
        AbilitiesTestsBuilder.Open(hub, 0);

        hub.Skills.Cards[1].ShowPerksCommand.Execute(null);

        hub.Perks.IsShown.Should().BeTrue();
        hub.Perks.Chosen!.Perk.Id.Name.Should().Be("Perk.Faceless");
        hub.Perks.Chosen.IsChosen.Should().BeTrue();
    }

    [Fact]
    public void SkillsHintChoosingAndTheirPerks()
    {
        HubViewModel hub = _builder.Build();

        AbilitiesTestsBuilder.Open(hub, 0);

        hub.Hints.Select(hint => hint.Label).Should().StartWith(["CHOOSE", "ITS PERKS"]);
    }

    [Fact]
    public void LaysOutATreeForEachSkill()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Perk.SoftStep", 1);

        AbilitiesTestsBuilder.Open(hub, 1);

        PerksViewModel perks = hub.Perks;
        perks.Trees.Select(tree => tree.Name).Should().Equal("PERCEPTION", "STEALTH", "CHARISMA");
        perks.Tiers.Select(tier => tier.Name).Should().Equal("TIER I", "TIER II", "TIER III");
        perks.Tiers.Select(tier => tier.Level).Should().Equal("LEVEL 1", "LEVEL 4", "LEVEL 7");
        PerkTreeViewModel stealth = perks.Trees[1];
        stealth.Picture.Should().Be("Hood");
        stealth.Level.Should().Be("LEVEL 4");
        stealth.Points.Should().Be("3 POINTS");
        stealth.Nodes.Select(node => node.State).Should().Equal(
            PerkState.Taken, PerkState.Available, PerkState.Available, PerkState.Locked, PerkState.Locked, PerkState.Locked);
        stealth.Nodes[1].Left.Should().Be(54);
        stealth.Nodes[1].Top.Should().Be(190);
        stealth.Nodes[1].Look.Should().Be("Available");
        stealth.OpenLinks.Should().Be("M 154,92 V 136 H 100 V 180 M 154,92 V 136 H 208 V 180");
        perks.Trees[0].Nodes[1].State.Should().Be(PerkState.Locked, "Perception 3 has tier II shut");
    }

    [Fact]
    public void ChoosingAPerkShowsItsCard()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 1);
        PerksViewModel perks = hub.Perks;

        perks.Choose(perks.Trees[0].Nodes[2]);

        perks.Chosen.Should().BeSameAs(perks.Trees[0].Nodes[2]);
        perks.Trees[0].Nodes[0].IsChosen.Should().BeFalse();
        perks.CardPicture.Should().Be("Vision");
        perks.CardName.Should().Be("READ THE ROOM");
        perks.CardPath.Should().Be("PERCEPTION  /  TIER II");
        perks.CardDescription.Should().Be("Before anyone notices you, you already know who is watching whom.");
        perks.CardGives.Should().Equal("+1 to Perception checks on people", "Scan mode shows where people look");
        perks.CardNeeds.Select(need => need.Text).Should().Equal("Perception 4", "Keen eye");
        perks.CardNeeds.Select(need => need.IsMet).Should().Equal(false, false);
        perks.CardCost.Should().Be("1 POINT");
        perks.CardPoints.Should().Be("of 3");
        perks.CanTake.Should().BeFalse();
        perks.TakeLabel.Should().Be("TAKE");
    }

    [Fact]
    public void TakingAPerkAsksFirstThenTakesItForItsPoints()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 1);
        PerksViewModel perks = hub.Perks;
        PerkNodeViewModel keenEye = perks.Trees[0].Nodes[0];
        perks.Choose(keenEye);

        keenEye.TakeCommand.Execute(null);
        string? question = hub.Question?.Question;
        hub.Question!.AcceptCommand.Execute(null);
        _builder.Game.Events.Dispatch();

        question.Should().Be("TAKE KEEN EYE?");
        _builder.Game.Facts.GetFact(new("Perk.KeenEye")).Should().Be(1);
        keenEye.State.Should().Be(PerkState.Taken);
        perks.Trees[0].Points.Should().Be("2 POINTS");
        perks.CardPoints.Should().Be("of 2");
        perks.CanTake.Should().BeFalse("it is taken");
        perks.TakeLabel.Should().Be("TAKEN");
        perks.Trees[0].Nodes[1].State.Should().Be(PerkState.Locked, "tier II waits for level 4");
    }

    [Fact]
    public void APerkOutOfReachAsksNothing()
    {
        HubViewModel hub = _builder.Build();
        AbilitiesTestsBuilder.Open(hub, 1);
        PerksViewModel perks = hub.Perks;
        PerkNodeViewModel locked = perks.Trees[0].Nodes[3];

        locked.TakeCommand.Execute(null);

        hub.Question.Should().BeNull();
        perks.Chosen.Should().BeSameAs(locked, "taking a perk chooses it first");
    }

    [Fact]
    public void PerksHintChoosingAndTaking()
    {
        HubViewModel hub = _builder.Build();

        AbilitiesTestsBuilder.Open(hub, 1);

        hub.Hints.Select(hint => hint.Label).Should().StartWith(["CHOOSE", "TAKE"]);
        hub.Perks.Chosen.Should().BeSameAs(hub.Perks.Trees[0].Nodes[0], "the first perk within reach is chosen at first");
    }

    [Fact]
    public void ShowsThreeEmptyPlacesBeforeAnyKink()
    {
        HubViewModel hub = _builder.Build();

        AbilitiesTestsBuilder.Open(hub, 2);

        KinksViewModel kinks = hub.Kinks;
        kinks.Slots.Should().HaveCount(3);
        kinks.Slots.Should().OnlyContain(slot => slot.IsEmpty);
        kinks.Held.Should().Be("0 OF 3");
        kinks.Forming.Should().BeEmpty();
    }

    [Fact]
    public void ShowsAKinkAtItsStageWithItsGainPriceAndWhatDeepensIt()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Kink.Barfly", 2);
        _builder.SetFact("Kink.Barfly.Progress", 1);

        AbilitiesTestsBuilder.Open(hub, 2);

        KinkSlotViewModel barfly = hub.Kinks.Slots[0];
        barfly.IsEmpty.Should().BeFalse();
        barfly.Picture.Should().Be("Stein");
        barfly.Name.Should().Be("BARFLY");
        barfly.Description.Should().Be("You think better with a glass in your hand. Without one, less so.");
        barfly.Stage.Should().Be("STAGE II");
        barfly.Pips.Select(pip => pip.IsOn).Should().Equal(true, true, false);
        barfly.Gain.Should().Be("+1 Charisma while drunk");
        barfly.Price.Should().Be("-1 Perception while sober");
        barfly.DeepensBy.Should().Be("Drinking in two more places");
        barfly.Progress.Should().BeApproximately(1 / 3.0, 0.001);
        barfly.ProgressText.Should().Be("1 / 3");
        hub.Kinks.Held.Should().Be("1 OF 3");
        hub.Kinks.Slots[1].IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void AKinkAtItsDeepestStageDeepensNoMore()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Kink.Gambler", 3);

        AbilitiesTestsBuilder.Open(hub, 2);

        KinkSlotViewModel gambler = hub.Kinks.Slots[0];
        gambler.Stage.Should().Be("STAGE III");
        gambler.IsDeepest.Should().BeTrue();
        gambler.DeepensBy.Should().Be("AS DEEP AS IT GOES");
    }

    [Fact]
    public void ListsTheHabitsTakingHoldAndFollowsThem()
    {
        HubViewModel hub = _builder.Build();
        _builder.SetFact("Kink.LightFingers.Progress", 2);
        AbilitiesTestsBuilder.Open(hub, 2);

        KinkFormingViewModel forming = hub.Kinks.Forming.Single();
        _builder.SetFact("Kink.Gambler.Progress", 2);

        forming.Picture.Should().Be("Snatch");
        forming.Name.Should().Be("LIGHT FINGERS");
        forming.Habit.Should().Be("Taking what you do not need");
        forming.ProgressText.Should().Be("2 / 5");
        forming.Progress.Should().BeApproximately(0.4, 0.001);
        hub.Kinks.Forming.Select(habit => habit.Name).Should().Equal("LIGHT FINGERS", "GAMBLER");
    }
}
