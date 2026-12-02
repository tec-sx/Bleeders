using System.Numerics;

using FlickerVoid.Engine.Debug;
using FlickerVoid.Engine.Rendering;
using FlickerVoid.Engine.Rendering.Pipeline;
using FlickerVoid.Engine.Ui.Xaml;

using Hexa.NET.ImGui;

namespace Bleeders.Launcher;

/// <summary>
/// What the game's interface costs: how often it was drawn again over the last second, Noesis's counts of the last frame it drew and
/// its time on the CPU, and its pass on the GPU from the renderer's profile, against a budget of half a millisecond each.
/// </summary>
public sealed class InterfaceWindow : DebugWindow
{
    /// <summary>The time a frame that draws the interface again may take on the CPU and on the GPU.</summary>
    private const float BudgetMilliseconds = 0.5f;

    private static readonly Vector4 OverBudget = new(0.95f, 0.5f, 0.4f, 1);

    private readonly GameUi _ui;
    private readonly SceneRenderer _renderer;
    private readonly bool[] _redrew = new bool[RenderProfile.DefaultWindow];
    private int _frame;
    private Noesis.ViewStats _drawn;

    public InterfaceWindow(GameUi ui, SceneRenderer renderer)
        : base("Interface", "Game")
    {
        _ui = ui;
        _renderer = renderer;
    }

    public override Vector2 DefaultSize => new(380, 330);

    public override void Render()
    {
        _renderer.Profiling = true;
        bool redrew = _ui.Surface.Redrew;
        Noesis.ViewStats stats = _ui.View.Stats;
        if (redrew)
        {
            _drawn = stats;
        }

        _redrew[_frame % _redrew.Length] = redrew;
        _frame++;
        int redraws = _redrew.Count(drew => drew);

        ImGui.SeparatorText("Frames");
        Row("Drawn again", $"{redraws} of the last {_redrew.Length}");
        Row("This frame", redrew ? "drawn again" : "kept");
        ImGui.SeparatorText("Time");
        Timed("Update", stats.UpdateTime);
        Timed("Drawing on the CPU", _drawn.RenderTime);
        RenderGpuTime();
        ImGui.SeparatorText("Last frame drawn");
        Row("Triangles", $"{_drawn.Triangles}");
        Row("Draws, batches", $"{_drawn.Draws}, {_drawn.Batches}");
        Row("Tessellations", $"{_drawn.Tessellations}");
        Row("Flushes", $"{_drawn.Flushes}");
        Row("Geometry", $"{_drawn.GeometrySize / 1024f:0.#} KiB");
        Row("Masks, opacities", $"{_drawn.Masks}, {_drawn.Opacities}");
        Row("Target switches", $"{_drawn.RenderTargetSwitches}");
        Row("Glyphs, ramps", $"{_drawn.RasterizedGlyphs}, {_drawn.UploadedRamps}");
    }

    private static void Row(string name, string value)
    {
        ImGui.Text(name);
        ImGui.SameLine(170);
        ImGui.Text(value);
    }

    private static void Timed(string name, float milliseconds)
    {
        ImGui.Text(name);
        ImGui.SameLine(170);
        string value = $"{milliseconds:0.000} ms";
        if (milliseconds > BudgetMilliseconds)
        {
            ImGui.TextColored(OverBudget, value);
            return;
        }

        ImGui.Text(value);
    }

    /// <summary>The interface's pass on the GPU, averaged over the profile's last second; the renderer profiles while this shows.</summary>
    private void RenderGpuTime()
    {
        IReadOnlyList<PassTiming> passes = _renderer.Profile.Passes;
        foreach (PassTiming pass in passes)
        {
            if (pass.Name == "Interface")
            {
                Timed("GPU", (float)pass.GpuMilliseconds);
                return;
            }
        }

        Row("GPU", "measuring");
    }
}
