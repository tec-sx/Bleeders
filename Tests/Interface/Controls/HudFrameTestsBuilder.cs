using Bleeders.Interface.Controls;

using FlickerVoid.Engine.Ui.Xaml;

using Noesis;

namespace Bleeders.Interface.Tests.Controls;

/// <summary>
/// Builds a 200 by 100 frame with no fill, standing 20 pixels in from the top left of a 320 by 200 view, holding a box, and beside it a
/// frame that sizes to a box 50 by 30.
/// </summary>
internal sealed class HudFrameTestsBuilder : IDisposable
{
    public const int Left = 20;
    public const int Top = 20;
    public const int Width = 200;
    public const int Height = 100;

    private XamlView? _view;

    public Border Content { get; private set; } = null!;

    public HudFrame Frame { get; private set; } = null!;

    public HudFrame Sized { get; private set; } = null!;

    public XamlView Build()
    {
        Views.Start();
        Content = new Border { Background = Brushes.Red };
        Frame = new HudFrame
        {
            Width = Width,
            Height = Height,
            Margin = new Thickness(Left, Top, 0, 0),
            Padding = new Thickness(16, 12, 16, 12),
            Stroke = Brushes.Lime,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Child = Content,
        };
        Sized = new HudFrame
        {
            Padding = new Thickness(16, 12, 16, 12),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
            Child = new Border { Width = 50, Height = 30 },
        };
        Grid root = new();
        root.Children.Add(Frame);
        root.Children.Add(Sized);
        _view = new XamlView(root, 320, 200);
        return _view;
    }

    public void Dispose()
    {
        _view?.Dispose();
    }
}
