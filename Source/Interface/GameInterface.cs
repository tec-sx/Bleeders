using System.Numerics;

using Arch.Core;
using Arch.System;

using FlickerVoid.Engine.Physics;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hud;
using Bleeders.Interface.MainMenu;
using Bleeders.Interface.MainMenu.Saves;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface;

/// <summary>
/// Bleeders' interface over a game: the HUD, the hub over it and the main menu over both (the title's, or the pause menu), with a
/// frame system that hands the open menu its actions (<see cref="MenuViewModel.Read"/>) and otherwise opens the pause menu with Back
/// or the hub with Hub, hides the HUD while a menu is open, shows the prompt for what the pointer is over, turns the minimap and
/// writes the automatic save (<see cref="SaveKeeper"/>).
/// Start <see cref="InterfaceViews"/> first, and draw <see cref="View"/> with the engine's <c>GameUi</c>.
/// </summary>
public sealed class GameInterface : ISystem<GameTime>
{
    private readonly PointerPicker? _picker;
    private readonly InputActions? _actions;
    private readonly Noesis.FrameworkElement _hudView;

    /// <summary>The size the views are laid out for; the engine's view scales them to fit the window.</summary>
    public static readonly Vector2 LayoutSize = new(1920, 1080);

    public GameInterface(Game game)
    {
        _picker = game.Services.GetService<PointerPicker>();
        _actions = game.Services.GetService<InputActions>();
        if (_actions is not null)
        {
            Navigation = new XamlNavigation(_actions, MenuInput.Navigate, MenuInput.Accept);
            Navigation.Contexts.AddRange(MenuInput.NavigatedContexts);
        }

        Hud = new HudViewModel(game);
        Hub = new HubViewModel(game, Hud.Tracker);
        MainMenu = new MainMenuViewModel(game, Hud.Tracker);
        Saves = new SaveKeeper(game, Hud.Tracker);
        _hudView = InterfaceViews.Load("Hud/HudView.xaml", Hud);
        Noesis.FrameworkElement hubView = InterfaceViews.Load("Menus/MenuView.xaml", Hub);
        Noesis.FrameworkElement mainMenuView = InterfaceViews.Load("Menus/MenuView.xaml", MainMenu);
        Noesis.Grid view = new();
        view.Children.Add(_hudView);
        view.Children.Add(hubView);
        view.Children.Add(mainMenuView);
        View = view;
    }

    public HudViewModel Hud { get; }

    public HubViewModel Hub { get; }

    /// <summary>The title's menu, or the pause menu in a game.</summary>
    public MainMenuViewModel MainMenu { get; }

    /// <summary>Tells each save what it is about and writes the automatic save on arriving in a scene.</summary>
    public SaveKeeper Saves { get; }

    public Noesis.FrameworkElement View { get; }

    /// <summary>Moves the focus through the menus and the dialogue's choices with Navigate and Accept; none in a game without input.</summary>
    public XamlNavigation? Navigation { get; }

    public void Initialize()
    {
    }

    public void BeforeUpdate(in GameTime t)
    {
    }

    public void Update(in GameTime t)
    {
        ReadInput();
        float seconds = (float)t.Elapsed.TotalSeconds;
        Hub.Update(seconds);
        MainMenu.Update(seconds);
        Saves.Update();
        bool menuOpen = Hub.IsOpen || MainMenu.IsOpen;
        Noesis.Visibility hudVisibility = menuOpen ? Noesis.Visibility.Collapsed : Noesis.Visibility.Visible;
        if (_hudView.Visibility != hudVisibility)
        {
            _hudView.Visibility = hudVisibility;
        }

        Entity hovered = Entity.Null;
        if (_picker is not null && _picker.TryPick(out RayHit hit))
        {
            hovered = hit.Entity;
        }

        Hud.Scan?.Update();
        if (Hud.Scan is { IsVisible: true })
        {
            hovered = Entity.Null;
        }

        Hud.Prompt.Update(hovered);
        Hud.Minimap.Update();
    }

    private void ReadInput()
    {
        if (_actions is null)
        {
            return;
        }

        if (MainMenu.IsOpen)
        {
            MainMenu.Read(_actions);
        }
        else if (Hub.IsOpen)
        {
            Hub.Read(_actions);
        }
        else if (_actions.WasPressed(MenuInput.Back))
        {
            MainMenu.Pause();
        }
        else if (_actions.WasPressed(MenuInput.Hub))
        {
            Hub.Open();
        }
    }

    public void AfterUpdate(in GameTime t)
    {
    }

    public void Dispose()
    {
    }
}
