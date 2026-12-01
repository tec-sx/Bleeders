using System.Globalization;

using CommunityToolkit.Mvvm.ComponentModel;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;

namespace Bleeders.Interface.Menus;

/// <summary>
/// A place in a menu's tree: the menu itself, a page on its bar, a section on a page's strip or a part on a section's rail. It holds
/// up to three children, one of them selected, or the content it shows; selecting a child shows it (and the children it has selected)
/// while the node shows, and hides the one before.
/// </summary>
public sealed partial class MenuNode : ObservableObject
{
    private readonly LocalizedText _title;
    private readonly TextLocalizer _localizer;

    public MenuNode(LocalizedText title, TextLocalizer localizer, MenuContent? content = null, params IReadOnlyList<MenuNode> children)
    {
        _title = title;
        _localizer = localizer;
        Content = content;
        Children = children;
        for (int index = 0; index < children.Count; index++)
        {
            MenuNode child = children[index];
            child.Parent = this;
            child.Number = (index + 1).ToString("00", CultureInfo.InvariantCulture);
        }

        if (children.Count > 0)
        {
            MenuNode first = children.FirstOrDefault(child => child.IsEnabled) ?? children[0];
            Selected = first;
            first.IsSelected = true;
        }

        localizer.Changed += () => OnPropertyChanged(nameof(Title));
    }

    /// <summary>Raised when a node at or under this one selects another child.</summary>
    public event Action? SelectionChanged;

    public string Title => _localizer.Get(_title);

    /// <summary>Its place among its parent's children, as the strip shows it: 01, 02 or 03.</summary>
    public string Number { get; private set; } = "01";

    public MenuNode? Parent { get; private set; }

    public IReadOnlyList<MenuNode> Children { get; }

    public bool HasChildren => Children.Count > 0;

    /// <summary>What it shows when it has no children: a view model with a view of its own.</summary>
    public MenuContent? Content { get; }

    [ObservableProperty]
    public partial MenuNode? Selected { get; private set; }

    /// <summary>Whether it is the child its parent shows; setting it selects it there, as a tab taken by a click or a key does.</summary>
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>Whether it can be selected, such as a section the game has no rules for yet; one selected steps aside when it can't.</summary>
    [ObservableProperty]
    public partial bool IsEnabled { get; set; } = true;

    /// <summary>Whether it shows now: selected under a parent that shows, in a menu that is open.</summary>
    [ObservableProperty]
    public partial bool IsShown { get; private set; }

    /// <summary>The node shown deepest under this one: itself when it has no children.</summary>
    public MenuNode Leaf => Selected is null ? this : Selected.Leaf;

    /// <summary>
    /// Selects a child, showing it in place of the one before when this node shows; it is filled before it becomes the one selected,
    /// so its view arrives filled.
    /// </summary>
    public void Select(MenuNode child)
    {
        if (!child.IsEnabled || child.Parent != this)
        {
            return;
        }

        MenuNode? before = Selected;
        if (before == child)
        {
            child.IsSelected = true;
            return;
        }

        before?.Hide();
        if (IsShown)
        {
            child.Show();
        }

        Selected = child;
        if (before is not null)
        {
            before.IsSelected = false;
        }

        child.IsSelected = true;
        NotifySelectionChanged();
    }

    /// <summary>Selects the child at an index, if there is one.</summary>
    public void Select(int index)
    {
        if (index >= 0 && index < Children.Count)
        {
            Select(Children[index]);
        }
    }

    /// <summary>Selects the next or the previous child, round the ring, skipping those that can't be selected.</summary>
    public void Step(int direction)
    {
        if (Selected is null)
        {
            return;
        }

        int count = Children.Count;
        int index = IndexOf(Selected);
        for (int tried = 1; tried < count; tried++)
        {
            MenuNode next = Children[(((index + (direction * tried)) % count) + count) % count];
            if (next.IsEnabled)
            {
                Select(next);
                return;
            }
        }
    }

    /// <summary>Shows it, its content and the children it has selected, deepest last.</summary>
    public void Show()
    {
        IsShown = true;
        Content?.Show();
        Selected?.Show();
    }

    /// <summary>Hides the children it shows, deepest first, then its content and itself.</summary>
    public void Hide()
    {
        if (!IsShown)
        {
            return;
        }

        Selected?.Hide();
        Content?.Hide();
        IsShown = false;
    }

    partial void OnIsEnabledChanged(bool value)
    {
        if (!value && Parent?.Selected == this)
        {
            Parent.Step(1);
        }
    }

    partial void OnIsSelectedChanged(bool value)
    {
        if (value && Parent is not null && Parent.Selected != this)
        {
            Parent.Select(this);
        }
        else if (!value && Parent?.Selected == this)
        {
            // A selected tab stays selected: only choosing another changes it.
            IsSelected = true;
        }
    }

    private int IndexOf(MenuNode child)
    {
        for (int index = 0; index < Children.Count; index++)
        {
            if (Children[index] == child)
            {
                return index;
            }
        }

        return -1;
    }

    private void NotifySelectionChanged()
    {
        SelectionChanged?.Invoke();
        Parent?.NotifySelectionChanged();
    }
}
