using FlickerVoid.Engine.Gameplay.Tags;

namespace Bleeders.Interface.Menus;

/// <summary>
/// The input actions and contexts of the menus, from the game's input map (<c>Input/Controls.fvdata</c>). Navigate and Accept move the
/// focus and take what has it, through the engine's navigation; the menus read the rest.
/// </summary>
public static class MenuInput
{
    /// <summary>Moves the focus through a menu's controls: W A S D and the arrows.</summary>
    public static readonly Tag Navigate = new("Input.Navigate");

    /// <summary>Takes the control with the focus: presses a button, checks a tab, flips a switch.</summary>
    public static readonly Tag Accept = new("Input.Accept");

    /// <summary>Goes back: answers a question no, leaves a page for the first, closes a menu; in the world it opens the pause menu.</summary>
    public static readonly Tag Back = new("Input.Back");

    public static readonly Tag NextPage = new("Input.NextPage");

    public static readonly Tag PreviousPage = new("Input.PreviousPage");

    /// <summary>The first, second and third section of a page, or choice of a conversation.</summary>
    public static readonly Tag First = new("Input.First");

    public static readonly Tag Second = new("Input.Second");

    public static readonly Tag Third = new("Input.Third");

    /// <summary>Puts the row with the focus back as it was by default, in the settings.</summary>
    public static readonly Tag Reset = new("Input.Reset");

    /// <summary>Deletes the save chosen, on the saves page.</summary>
    public static readonly Tag Delete = new("Input.Delete");

    /// <summary>Opens and closes the hub.</summary>
    public static readonly Tag Hub = new("Input.Hub");

    /// <summary>The context the game's menu holds while open, on the title and paused.</summary>
    public static readonly Tag MenuContext = new("Input.Context.Menu");

    /// <summary>The context the hub holds while open.</summary>
    public static readonly Tag HubContext = new("Input.Context.Hub");

    /// <summary>The context held while the protagonist talks, where the first to third take the choices, Accept moves on and Back leaves.</summary>
    public static readonly Tag ConversationContext = new("Input.Context.Conversation");

    /// <summary>The sections' actions in order.</summary>
    public static IReadOnlyList<Tag> Sections { get; } = [First, Second, Third];

    /// <summary>The contexts in which Navigate and Accept move the focus through the interface: the menus' (a conversation reads its keys itself).</summary>
    public static IReadOnlyList<Tag> NavigatedContexts { get; } = [MenuContext, HubContext];
}
