using Bleeders.Interface.Hub.Character.Abilities;

namespace Bleeders.Interface.Tests.Hub.Character.Abilities;

public sealed class TreeLayoutTests
{
    private readonly TreeLayoutTestsBuilder _builder = new();

    [Fact]
    public void PlacesEachTiersPerksSideBySideCentredInTheTree()
    {
        TreeShape shape = _builder.Build();

        shape.Places[TreeLayoutTestsBuilder.Root].Should().Be(new TreePlace(108, 0));
        shape.Places[TreeLayoutTestsBuilder.Left].Should().Be(new TreePlace(54, 190));
        shape.Places[TreeLayoutTestsBuilder.Right].Should().Be(new TreePlace(162, 190));
        shape.Places[TreeLayoutTestsBuilder.FarLeft].Should().Be(new TreePlace(0, 380));
        shape.Places[TreeLayoutTestsBuilder.Middle].Should().Be(new TreePlace(108, 380));
        shape.Places[TreeLayoutTestsBuilder.FarRight].Should().Be(new TreePlace(216, 380));
        TreeLayout.Width.Should().Be(308);
        TreeLayout.Height.Should().Be(472);
    }

    [Fact]
    public void LinksAPerkDownAcrossAndDownToEachThatHangsFromIt()
    {
        TreeShape shape = _builder.Build();

        shape.Taken.Should().BeEmpty();
        shape.Open.Should().BeEmpty();
        shape.Locked.Should().Be(
            "M 154,92 V 136 H 100 V 180 M 154,92 V 136 H 208 V 180 M 100,282 V 326 H 46 V 370 M 100,282 V 326 H 154 V 370 "
            + "M 208,282 V 326 H 154 V 370 M 208,282 V 326 H 262 V 370");
    }

    [Fact]
    public void ShapesALinkByWhereItsPerksStand()
    {
        TreeShape shape = _builder
            .With(TreeLayoutTestsBuilder.Root, PerkState.Taken)
            .With(TreeLayoutTestsBuilder.Left, PerkState.Taken)
            .With(TreeLayoutTestsBuilder.Right, PerkState.Available)
            .With(TreeLayoutTestsBuilder.FarLeft, PerkState.Available)
            .Build();

        shape.Taken.Should().Be("M 154,92 V 136 H 100 V 180");
        shape.Open.Should().Be("M 154,92 V 136 H 208 V 180 M 100,282 V 326 H 46 V 370");
        shape.Locked.Should().Be(
            "M 100,282 V 326 H 154 V 370 M 208,282 V 326 H 154 V 370 M 208,282 V 326 H 262 V 370",
            "a link to a perk out of reach, or from one not taken, is locked");
    }
}
