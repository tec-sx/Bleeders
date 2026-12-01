using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Menus;

/// <summary>Builds menu nodes: a page of three sections (A, B and C) each showing a stand-in content, and a menu over pages.</summary>
internal sealed class MenuNodeTestsBuilder
{
    private readonly TextLocalizer _localizer = new();

    /// <summary>The stand-in contents of the last page built, in order.</summary>
    public List<StandInContent> Contents { get; } = [];

    public MenuNode Page(bool firstEnabled = true)
    {
        Contents.Clear();
        List<MenuNode> sections = [];
        foreach (string name in new[] { "A", "B", "C" })
        {
            StandInContent content = new();
            Contents.Add(content);
            sections.Add(new MenuNode(new LocalizedText("Test." + name, name), _localizer, content));
        }

        sections[0].IsEnabled = firstEnabled;
        return new MenuNode(new LocalizedText("Test.Page", "Page"), _localizer, null, sections);
    }

    public MenuNode Menu(params IReadOnlyList<MenuNode> pages) => new(new LocalizedText("Test.Menu", "Menu"), _localizer, null, pages);
}
