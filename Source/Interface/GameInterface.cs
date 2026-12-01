using Arch.Core;
using Arch.System;

using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Physics;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Gameplay.Protagonist.Control;
using Bleeders.Interface.Hub;
using Bleeders.Interface.Hud;

namespace Bleeders.Interface;

/// <summary>
/// Bleeders' interface over a game: the HUD, and the hub over it while open, with a frame system that opens and closes the hub
/// (Hub toggles it, Next and Previous Page switch pages, Back closes it and otherwise the game's window), shows the prompt for what
/// the pointer is over and turns the minimap. Start <see cref="InterfaceViews"/> first, and draw <see cref="View"/> with the engine's <c>GameUi</c>.
/// </summary>
public sealed class GameInterface : ISystem<GameTime>
{
    public static readonly Tag HubInput = new("Input.Hub");
    public static readonly Tag NextPageInput = new("Input.NextPage");
    public static readonly Tag PreviousPageInput = new("Input.PreviousPage");
    public static readonly Tag BackInput = new("Input.Back");

    private readonly PointerPicker? _picker;
    private readonly InputActions? _actions;
    private readonly IGameWindow? _window;
    private readonly Noesis.FrameworkElement _hudView;

    public GameInterface(Game game)
    {
        _picker = game.Services.GetService<PointerPicker>();
        _actions = game.Services.GetService<InputActions>();
        _window = game.Services.GetService<IGameWindow>();

        Hud = new HudViewModel(game);
        Hub = new HubViewModel(game);
        _hudView = InterfaceViews.Load("Hud/HudView.xaml", Hud);
        Noesis.FrameworkElement hubView = InterfaceViews.Load("Hub/HubView.xaml", Hub);
        Noesis.Grid view = new();
        view.Children.Add(_hudView);
        view.Children.Add(hubView);
        View = view;
    }

    public HudViewModel Hud { get; }

    public HubViewModel Hub { get; }

    public Noesis.FrameworkElement View { get; }

    public void Initialize()
    {
    }

    public void BeforeUpdate(in GameTime t)
    {
    }

    public void Update(in GameTime t)
    {
        ReadInput();
        Noesis.Visibility hudVisibility = Hub.IsOpen ? Noesis.Visibility.Collapsed : Noesis.Visibility.Visible;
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

        if (_actions.WasPressed(BackInput))
        {
            GoBack();
        }
        else if (_actions.WasPressed(HubInput))
        {
            Hub.Toggle();
        }
        else if (Hub.IsOpen && _actions.WasPressed(NextPageInput))
        {
            Hub.NextPageCommand.Execute(null);
        }
        else if (Hub.IsOpen && _actions.WasPressed(PreviousPageInput))
        {
            Hub.PreviousPageCommand.Execute(null);
        }
    }

    /// <summary>Closes the hub when it is open, and otherwise the game's window, as there is no menu to go back to yet.</summary>
    private void GoBack()
    {
        if (Hub.IsOpen)
        {
            Hub.Close();
        }
        else
        {
            _window?.Close();
        }
    }

    public void AfterUpdate(in GameTime t)
    {
    }

    public void Dispose()
    {
    }
}
