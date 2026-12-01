using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

using Bleeders.Interface.Controls;

using FlickerVoid.Engine.Ui.Surfaces;

namespace Bleeders.Interface.Tests.Controls;

/// <summary>Builds a 200 by 100 frame drawn in lime with no fill, standing 20 pixels in from the top left of a 320 by 200 surface, holding a box.</summary>
internal sealed class HudFrameTestsBuilder : IDisposable
{
    public const int Left = 20;
    public const int Top = 20;
    public const int Width = 200;
    public const int Height = 100;

    private UiSurface? _surface;

    public Border Content { get; } = new() { Background = Brushes.Red };

    public HudFrame Frame { get; private set; } = null!;

    public UiSurface Build()
    {
        UiPlatform.Start<InterfaceApplication>();
        Frame = new HudFrame
        {
            Width = Width,
            Height = Height,
            Margin = new Thickness(Left, Top, 0, 0),
            Padding = new Thickness(16, 12),
            Stroke = Brushes.Lime,
            Fill = null,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Child = Content,
        };
        Grid root = new() { Children = { Frame } };
        _surface = new UiSurface(root, 320, 200);
        _surface.Draw();
        return _surface;
    }

    /// <summary>The green of the surface's pixel at a point.</summary>
    public static byte GreenAt(UiSurface surface, int x, int y)
    {
        ReadOnlySpan<byte> pixels = surface.Pixels;
        int offset = ((y * surface.Width) + x) * 4;
        return pixels[offset + 1];
    }

    public void Dispose()
    {
        _surface?.Dispose();
    }
}
