using Bleeders.Interface.Controls;

using FlickerVoid.Engine.Ui.Xaml;

using Noesis;

namespace Bleeders.Interface.Tests.Controls;

public sealed class HudFrameTests : IDisposable
{
    private readonly HudFrameTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ItsContentKeepsItsPaddingFromTheOutline()
    {
        _builder.Build();

        Point corner = _builder.Content.TranslatePoint(default, _builder.Frame);

        float reach = HudFrame.TickReach;
        corner.X.Should().BeApproximately(16 + reach, 0.01f);
        corner.Y.Should().BeApproximately(12 + reach, 0.01f);
        _builder.Content.ActualWidth.Should().Be(HudFrameTestsBuilder.Width - (2 * (16 + reach)));
    }

    [Fact]
    public void ItSizesToItsContentWithThePaddingAndTheTicks()
    {
        _builder.Build();

        Size size = _builder.Sized.DesiredSize;

        float reach = HudFrame.TickReach;
        size.Should().Be(new Size(50 + (2 * (16 + reach)), 30 + (2 * (12 + reach))));
    }
}
