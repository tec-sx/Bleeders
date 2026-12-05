using FlickerVoid.Engine.Abilities.Activation;
using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Debug;
using FlickerVoid.Engine.Dialogue.Conversations;
using FlickerVoid.Engine.Graphics.Textures;
using FlickerVoid.Engine.Hosting;
using FlickerVoid.Engine.Rendering;
using FlickerVoid.Engine.Rendering.Pipeline;
using FlickerVoid.Engine.Story.Knowledge;
using FlickerVoid.Engine.Story.Quests;
using FlickerVoid.Engine.Ui.Stages;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Gameplay;
using Bleeders.Interface;
using Bleeders.Interface.MainMenu.Flow;
using Bleeders.Launcher;

using Microsoft.Extensions.Logging;

// Runs the game in a window on its title, with its interface over it; Escape closes the hub, else opens the pause menu, F5 saves to the quick slot and F9 loads it. "--scene <file>" runs another scene (the editor's Play does),
// "--mood <file>" lights it with a lighting mood, "--frames <count>" closes it after that many frames, "--saves <folder>" keeps save slots there,
// "--validation" checks Vulkan calls and "--debug" starts with the debug interface shown (F1 toggles it; its Game menu has the Story, Rules and
// Interface panels). A debug build reads the interface's XAML from Source/Interface and remakes a view as its file is saved.
HostOptions options;
try
{
    options = HostOptions.Parse(args, GameFlow.TitleScene);
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

using ILoggerFactory loggerFactory = LoggerFactory.Create(static logging => logging.AddSimpleConsole());
using SceneHost host = new(options, loggerFactory, "Bleeders");
GameplayModule gameplay = new();
gameplay.Add(host.Game);
InterfaceModule ui = new();
ui.Add(host.Game);
host.UseInputMap("Input/Controls.fvdata");
_ = new QuickSaves(host.Game, host.Saves);
SceneRenderSystem renderer = host.Start(CreateOverlays);
renderer.CloseOnEscape = false;
host.Run();
return 0;

// The game's interface, with the debug interface over it; clicks on either never reach the world, nor keys typed into a text box of either.
FrameOverlays CreateOverlays(PixelFormat format, SceneRenderer renderer)
{
    InterfaceViews.Start(loggerFactory.CreateLogger("Interface"));
    StageSystem stages = host.Game.AddStages(host.Device, host.Content);
    GameInterface gameInterface = new(host.Game);
    host.Game.FrameSystems.Add(gameInterface);
    GameUi gameUi = new(host.Device, host.Window, format, gameInterface.View) { Stages = stages };
    gameUi.View.LayoutSize = GameInterface.LayoutSize;
    gameUi.View.Navigation = gameInterface.Navigation;
    UiSettings uiSettings = host.Game.Services.GetService<UiSettings>()!;
    uiSettings.Apply(gameUi.View);
    uiSettings.Changed += () => uiSettings.Apply(gameUi.View);
    DebugUi debugUi = CreateDebugUi(format, renderer, gameUi);
    host.Input.PointerCaptures.Add(gameUi);
    host.Input.PointerCaptures.Add(debugUi);
    host.Input.KeyboardCaptures.Add(gameUi);
    host.Input.KeyboardCaptures.Add(debugUi);
    return new FrameOverlays([gameUi, debugUi]);
}

DebugUi CreateDebugUi(PixelFormat format, SceneRenderer renderer, GameUi gameUi)
{
    string settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FlickerVoid", "Bleeders");
    DebugUi ui = new(host.Device, host.Window, format, settings);
    ui.AddEngineWindows(host.Game, host.Device);
    RenderingSettings renderingSettings = host.Game.Services.GetService<RenderingSettings>()!;
    ui.AddRenderingWindows(renderer, host.Game.World, renderingSettings);
    ui.AddAnimationWindow(host.Game, renderer);
    ui.AddInteractionWindow(host.Game);
    DialogueSystem dialogue = host.Game.Services.GetService<DialogueSystem>()!;
    QuestSystem quests = host.Game.Services.GetService<QuestSystem>()!;
    KnowledgeSystem knowledge = host.Game.Services.GetService<KnowledgeSystem>()!;
    StoryWindow story = new(dialogue, quests, knowledge, host.Data, host.Game.World) { IsOpen = true };
    ui.Windows.Add(story);
    AttributeSystem attributes = host.Game.Services.GetService<AttributeSystem>()!;
    AbilitySystem abilities = host.Game.Services.GetService<AbilitySystem>()!;
    RulesWindow rules = new(attributes, abilities, quests, host.Game.Events) { IsOpen = true };
    ui.Windows.Add(rules);
    ui.Windows.Add(new InterfaceWindow(gameUi, renderer));
    ui.LoadLayout();
    ui.Visible = options.Debug;
    return ui;
}
