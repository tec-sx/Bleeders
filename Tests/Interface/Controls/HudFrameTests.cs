using Avalonia;

using Bleeders.Interface.Controls;

using FlickerVoid.Engine.Ui.Surfaces;

namespace Bleeders.Interface.Tests.Controls;

public sealed class HudFrameTests : IDisposable
{
    private readonly HudFrameTestsBuilder _builder = new();

    public void Dispose() => _builder.Dispose();

    [Fact]
    public void ItsCornerTicksAreDrawnInsideItsBounds()
    {
        UiSurface surface = _builder.Build();

        int right = HudFrameTestsBuilder.Left + HudFrameTestsBuilder.Width - 2;
        int bottom = HudFrameTestsBuilder.Top + HudFrameTestsBuilder.Height - 2;
        byte topRight = HudFrameTestsBuilder.GreenAt(surface, right, HudFrameTestsBuilder.Top + 5);
        byte bottomLeft = HudFrameTestsBuilder.GreenAt(surface, HudFrameTestsBuilder.Left + 1, bottom - 3);

        topRight.Should().BeGreaterThan(200, "the top right tick stands at the frame's right edge, where the interface still draws it");
        bottomLeft.Should().BeGreaterThan(200, "the bottom left tick stands at the frame's left edge");
    }

    [Fact]
    public void ItsContentKeepsItsPaddingFromTheOutline()
    {
        _builder.Build();

        Point? corner = _builder.Content.TranslatePoint(default, _builder.Frame);

        double reach = HudFrame.TickReach;
        corner.Should().Be(new Point(16 + reach, 12 + reach));
        _builder.Content.Bounds.Width.Should().Be(HudFrameTestsBuilder.Width - (2 * (16 + reach)));
    }
}
