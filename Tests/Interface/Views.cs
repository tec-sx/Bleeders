using Noesis;

namespace Bleeders.Interface.Tests;

/// <summary>Starts the interface's views for tests, keeping Noesis's warnings and errors, and finds controls in them.</summary>
internal static class Views
{
    private static readonly ProblemLog Log = new();

    /// <summary>The warnings and errors Noesis has logged since the test started the views.</summary>
    public static IReadOnlyList<string> Problems => Log.Problems;

    public static void Start()
    {
        InterfaceViews.Start(Log);
        Log.Clear();
    }

    /// <summary>The first element under a root, depth first, that matches.</summary>
    public static T Find<T>(Visual root, Func<T, bool> matches)
        where T : FrameworkElement
    {
        Stack<Visual> open = new();
        open.Push(root);
        while (open.Count > 0)
        {
            Visual visual = open.Pop();
            if (visual is T element && matches(element))
            {
                return element;
            }

            int count = VisualTreeHelper.GetChildrenCount(visual);
            for (int i = count - 1; i >= 0; i--)
            {
                if (VisualTreeHelper.GetChild(visual, i) is Visual child)
                {
                    open.Push(child);
                }
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} matches.");
    }

    /// <summary>An element's centre in the view's pixels.</summary>
    public static Point CentreOf(FrameworkElement element)
    {
        Point centre = new(element.ActualWidth / 2, element.ActualHeight / 2);
        return element.PointToScreen(centre);
    }
}

