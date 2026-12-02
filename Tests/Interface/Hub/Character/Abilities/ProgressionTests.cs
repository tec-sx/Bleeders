using Bleeders.Interface.Hub.Character.Abilities;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

public sealed class ProgressionTests : IDisposable
{
    private readonly ProgressionTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ASkillsLevelIsItsAttributesBase()
    {
        Progression progression = _builder.Build(perception: 3);

        int level = progression.GetLevel(_builder.Fox, progression.Skills[0]);

        level.Should().Be(3);
    }

    [Fact]
    public void EachLevelGivesAPointForTheSkillsPerks()
    {
        Progression progression = _builder.Build(perception: 3);
        PerkSample eye = progression.FindPerk(ProgressionTestsBuilder.Eye)!;

        int before = progression.GetPointsLeft(_builder.Fox, progression.Skills[0]);
        progression.Take(_builder.Fox, eye);

        before.Should().Be(3);
        progression.GetPointsLeft(_builder.Fox, progression.Skills[0]).Should().Be(2);
        progression.CountTaken(progression.Skills[0]).Should().Be(1);
    }

    [Fact]
    public void TiersOpenAtLevelsOneFourAndSeven()
    {
        Progression progression = _builder.Build(perception: 3);
        PerkSample eye = progression.FindPerk(ProgressionTestsBuilder.Eye)!;
        PerkSample look = progression.FindPerk(ProgressionTestsBuilder.Look)!;
        progression.Take(_builder.Fox, eye);

        PerkState atThree = progression.GetState(_builder.Fox, look);
        _builder.Attributes.SetBaseValue(_builder.Fox, ProgressionTestsBuilder.Perception, 4);

        Progression.TierLevels.Should().Equal(1, 4, 7);
        atThree.Should().Be(PerkState.Locked, "tier II opens at level 4");
        progression.GetState(_builder.Fox, look).Should().Be(PerkState.Available);
        Progression.GetNextTier(3).Should().Be(2);
        Progression.GetNextTier(7).Should().Be(0, "every tier is open");
    }

    [Fact]
    public void APerkNeedsEveryPerkItHangsFrom()
    {
        Progression progression = _builder.Build(perception: 9);
        PerkSample eye = progression.FindPerk(ProgressionTestsBuilder.Eye)!;
        PerkSample look = progression.FindPerk(ProgressionTestsBuilder.Look)!;
        PerkSample room = progression.FindPerk(ProgressionTestsBuilder.Room)!;
        PerkSample sight = progression.FindPerk(ProgressionTestsBuilder.Sight)!;

        PerkState first = progression.GetState(_builder.Fox, eye);
        PerkState beforeEye = progression.GetState(_builder.Fox, look);
        progression.Take(_builder.Fox, eye);
        progression.Take(_builder.Fox, look);
        PerkState withLook = progression.GetState(_builder.Fox, sight);
        progression.Take(_builder.Fox, room);

        first.Should().Be(PerkState.Available, "a first tier's perk hangs from nothing");
        beforeEye.Should().Be(PerkState.Locked);
        withLook.Should().Be(PerkState.Locked, "Sight hangs from Room too");
        progression.GetState(_builder.Fox, sight).Should().Be(PerkState.Available);
        progression.GetState(_builder.Fox, look).Should().Be(PerkState.Taken);
    }

    [Fact]
    public void TakingAPerkSetsItsFact()
    {
        Progression progression = _builder.Build(perception: 3);
        PerkSample eye = progression.FindPerk(ProgressionTestsBuilder.Eye)!;

        bool taken = progression.Take(_builder.Fox, eye);

        taken.Should().BeTrue();
        _builder.Game.Facts.GetFact(ProgressionTestsBuilder.Eye).Should().Be(1);
        progression.IsTaken(eye).Should().BeTrue();
    }

    [Fact]
    public void APerkIsNotTakenTwiceNorWithoutThePointsItCosts()
    {
        Progression progression = _builder.Build(perception: 7);
        PerkSample eye = progression.FindPerk(ProgressionTestsBuilder.Eye)!;
        PerkSample look = progression.FindPerk(ProgressionTestsBuilder.Look)!;
        PerkSample room = progression.FindPerk(ProgressionTestsBuilder.Room)!;
        PerkSample sense = progression.FindPerk(ProgressionTestsBuilder.Sense)!;
        PerkSample sight = progression.FindPerk(ProgressionTestsBuilder.Sight)!;
        progression.Take(_builder.Fox, eye);
        progression.Take(_builder.Fox, look);
        progression.Take(_builder.Fox, room);
        progression.Take(_builder.Fox, sense);

        bool again = progression.Take(_builder.Fox, eye);
        bool canTakeSight = progression.CanTake(_builder.Fox, sight);
        _builder.Attributes.SetBaseValue(_builder.Fox, ProgressionTestsBuilder.Perception, 8);

        again.Should().BeFalse();
        canTakeSight.Should().BeFalse("Sight costs four, and four perks left three of seven points");
        progression.CanTake(_builder.Fox, sight).Should().BeTrue();
    }

    [Fact]
    public void ExperienceTowardTheNextLevelIsAFact()
    {
        Progression progression = _builder.Build(perception: 3);
        _builder.Game.Facts.SetFact(ProgressionTestsBuilder.Experience, 310);

        int experience = progression.GetExperience(progression.Skills[0]);

        experience.Should().Be(310);
        Progression.GetExperienceNeeded(3).Should().Be(400);
    }
}
