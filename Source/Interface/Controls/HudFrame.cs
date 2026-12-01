using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Bleeders.Interface.Controls;

/// <summary>
/// A HUD panel's frame: a see-through fill inside a thin outline with two cut corners and short ticks at the others, drawn in one
/// stroke brush, white by default so the theme's tint colours every frame at once. The ticks stand just outside the outline, in a band
/// it keeps inside its bounds, as the interface draws each HUD part only inside its bounds; the padding is measured from the outline.
/// </summary>
public sealed class HudFrame : Decorator
{
    /// <summary>How far the ticks reach past the outline: their gap and half their width.</summary>
    public const double TickReach = TickGap + 1;

    private const double TickGap = 2;

    public static readonly StyledProperty<IBrush?> StrokeProperty = AvaloniaProperty.Register<HudFrame, IBrush?>(nameof(Stroke), Brushes.White);

    public static readonly StyledProperty<IBrush?> FillProperty = AvaloniaProperty.Register<HudFrame, IBrush?>(nameof(Fill));

    public static readonly StyledProperty<double> ChamferProperty = AvaloniaProperty.Register<HudFrame, double>(nameof(Chamfer), 10);

    static HudFrame()
    {
        AffectsRender<HudFrame>(StrokeProperty, FillProperty, ChamferProperty);
    }

    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public IBrush? Fill
    {
        get => GetValue(FillProperty);
        set => SetValue(FillProperty, value);
    }

    /// <summary>How far the cut corners (top left and bottom right) reach along each side.</summary>
    public double Chamfer
    {
        get => GetValue(ChamferProperty);
        set => SetValue(ChamferProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        Thickness band = new(TickReach);
        Size inside = availableSize.Deflate(band);
        Size measured = base.MeasureOverride(inside);
        return measured.Inflate(band);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Thickness band = new(TickReach);
        Rect outline = new Rect(finalSize).Deflate(band);
        Rect content = outline.Deflate(Padding);
        Child?.Arrange(content);
        return finalSize;
    }

    public override void Render(DrawingContext context)
    {
        Rect outlined = new Rect(Bounds.Size).Deflate(TickReach);
        double cut = Math.Min(Chamfer, Math.Min(outlined.Width, outlined.Height) / 2);
        double left = outlined.Left + 0.5;
        double top = outlined.Top + 0.5;
        double right = outlined.Right - 0.5;
        double bottom = outlined.Bottom - 0.5;
        StreamGeometry outline = new();
        using (StreamGeometryContext path = outline.Open())
        {
            path.BeginFigure(new Point(left + cut, top), true);
            path.LineTo(new Point(right, top));
            path.LineTo(new Point(right, bottom - cut));
            path.LineTo(new Point(right - cut, bottom));
            path.LineTo(new Point(left, bottom));
            path.LineTo(new Point(left, top + cut));
            path.EndFigure(true);
        }

        Pen edge = new(Stroke, 1, lineCap: PenLineCap.Square);
        context.DrawGeometry(Fill, edge, outline);

        // Ticks just outside the two square corners, a little heavier than the outline.
        Pen tick = new(Stroke, 2, lineCap: PenLineCap.Square);
        double along = cut;
        context.DrawLine(tick, new Point(right - along, top - TickGap), new Point(right + TickGap, top - TickGap));
        context.DrawLine(tick, new Point(right + TickGap, top - TickGap), new Point(right + TickGap, top + along));
        context.DrawLine(tick, new Point(left - TickGap, bottom - along), new Point(left - TickGap, bottom + TickGap));
        context.DrawLine(tick, new Point(left - TickGap, bottom + TickGap), new Point(left + along, bottom + TickGap));
    }
}
