using FlickerVoid.Engine.Ui.Xaml;

using Microsoft.Extensions.Logging;

namespace Bleeders.Interface;

/// <summary>
/// Starts Noesis for the game's interface, reading its views, fonts and images from this assembly with the game's look as the
/// application's resources, and loads its views by path (<c>Hud/HudView.xaml</c>).
/// </summary>
public static class InterfaceViews
{
    private static readonly Lock Gate = new();
    private static bool _started;

    public static void Start(ILogger logger)
    {
        lock (Gate)
        {
            NoesisRuntime.Start(logger);
            if (_started)
            {
                return;
            }

            AssemblyResources.Use(typeof(InterfaceViews).Assembly);
            Noesis.GUI.LoadApplicationResources("Themes/GameTheme.xaml");
            _started = true;
        }
    }

    /// <summary>Loads the view at a path, its data context the given view model.</summary>
    public static Noesis.FrameworkElement Load(string path, object dataContext)
    {
        Noesis.FrameworkElement view = (Noesis.FrameworkElement)Noesis.GUI.LoadXaml(path);
        view.DataContext = dataContext;
        return view;
    }
}
