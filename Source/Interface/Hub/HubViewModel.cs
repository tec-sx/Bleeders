using FlickerVoid.Engine.Attributes.Values;
using FlickerVoid.Engine.Audio.Mixing;
using FlickerVoid.Engine.Audio.Music;
using FlickerVoid.Engine.Audio.Sounds;
using FlickerVoid.Engine.Gameplay.Tags;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using Bleeders.Interface.Hub.Character;
using Bleeders.Interface.Hub.Character.Abilities;
using Bleeders.Interface.Hub.Inventory;
using Bleeders.Interface.Hub.Journal;
using Bleeders.Interface.Hub.Journal.Map;
using Bleeders.Interface.Hud.Quests;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Hub;

/// <summary>
/// The hub menu over the game, of the protagonist: Inventory (Items, Crafting, Gear), Character (Identity, Abilities, Memory) and
/// Journal (Diary, Map, Quests), reopened where it was left. While open it holds the game paused and its own input context, so only
/// its actions are read (Hub closes it), and its song plays over the level's music, which continues where it stopped when it closes.
/// </summary>
public sealed class HubViewModel : MenuViewModel
{
    /// <summary>The reason the hub holds the game paused.</summary>
    public static readonly Tag PauseReason = new("Pause.Hub");

    /// <summary>The screen it is, held as the app fact <c>App.Screen.Hub</c> while it is open.</summary>
    public static readonly Tag HubScreen = new("Screen.Hub");

    /// <summary>The cue pushed over the level's music while the hub is open.</summary>
    public const string Music = "Music/Hub.fvmusic";

    private readonly Game _game;
    private readonly InputActions? _actions;
    private readonly IMusicPlayer? _music;
    private readonly AudioSystem? _audio;

    /// <summary>Makes the hub; the quest tracker, when given, names the quest an objective on the map belongs to.</summary>
    public HubViewModel(Game game, QuestTrackerViewModel? tracker = null)
        : base(game, MenuTexts.Bleeders, BuildPages(game, tracker))
    {
        _game = game;
        _actions = game.Services.GetService<InputActions>();
        _music = game.Services.GetService<IMusicPlayer>();
        _audio = game.Services.GetService<AudioSystem>();
        Items = Find<ItemsViewModel>();
        Gear = Find<GearViewModel>();
        Identity = Find<IdentityViewModel>();
        Skills = Find<SkillsViewModel>();
        Perks = Find<PerksViewModel>();
        Kinks = Find<KinksViewModel>();
        Memory = Find<MemoryViewModel>();
        Diary = Find<DiaryViewModel>();
        Quests = Find<QuestsViewModel>();
        Map = Find<MapViewModel>();
    }

    public override Tag InputContext => MenuInput.HubContext;

    protected override Tag Screen => HubScreen;

    public ItemsViewModel Items { get; }

    public GearViewModel Gear { get; }

    public IdentityViewModel Identity { get; }

    public SkillsViewModel Skills { get; }

    public PerksViewModel Perks { get; }

    public KinksViewModel Kinks { get; }

    public MemoryViewModel Memory { get; }

    public DiaryViewModel Diary { get; }

    public QuestsViewModel Quests { get; }

    public MapViewModel Map { get; }

    /// <summary>Reads the hub's actions while it is open: Hub closes it, as Back does.</summary>
    public override void Read(InputActions actions)
    {
        if (Question is null && actions.WasPressed(MenuInput.Hub))
        {
            Close();
            return;
        }

        base.Read(actions);
    }

    protected override void Opened()
    {
        _music?.Push(Music);
        _audio?.SetMixState(MixSet.HubOpen, true);
        _game.Pause(PauseReason);
        _actions?.Enter(InputContext);
    }

    protected override void Closed()
    {
        _music?.Pop();
        _audio?.SetMixState(MixSet.HubOpen, false);
        _game.Resume(PauseReason);
        _actions?.Leave(InputContext);
    }

    private static IReadOnlyList<MenuNode> BuildPages(Game game, QuestTrackerViewModel? tracker)
    {
        TextLocalizer localizer = game.Localization;
        AttributeSystem attributes = game.Services.GetService<AttributeSystem>()!;
        Progression progression = new(game.Facts, attributes, Samples.Skills, Samples.Perks);
        MenuNode inventory = new(
            InterfaceTexts.Inventory,
            localizer,
            null,
            new MenuNode(InterfaceTexts.Items, localizer, new ItemsViewModel(game)),
            new MenuNode(InterfaceTexts.Crafting, localizer) { IsEnabled = false },
            new MenuNode(InterfaceTexts.Gear, localizer, new GearViewModel(game)));
        MenuNode character = new(
            InterfaceTexts.Character,
            localizer,
            null,
            new MenuNode(InterfaceTexts.Identity, localizer, new IdentityViewModel(game, progression)),
            BuildAbilities(game, progression),
            new MenuNode(InterfaceTexts.Memory, localizer, new MemoryViewModel(game)));
        MenuNode journal = new(
            InterfaceTexts.Journal,
            localizer,
            null,
            new MenuNode(InterfaceTexts.Diary, localizer, new DiaryViewModel(game, Samples.Diary)),
            new MenuNode(InterfaceTexts.Map, localizer, new MapViewModel(game, tracker)),
            new MenuNode(InterfaceTexts.QuestsSection, localizer, new QuestsViewModel(game, tracker)));
        return [inventory, character, journal];
    }

    /// <summary>The character's abilities over the stand-in progression: Skills, Perks and Kinks, where a skill's Its perks shows its tree.</summary>
    private static MenuNode BuildAbilities(Game game, Progression progression)
    {
        TextLocalizer localizer = game.Localization;
        SkillsViewModel skills = new(game, progression);
        PerksViewModel perks = new(game, progression);
        MenuNode perksPart = new(InterfaceTexts.Perks, localizer, perks);
        MenuNode abilities = new(
            InterfaceTexts.AbilitiesSection,
            localizer,
            null,
            new MenuNode(InterfaceTexts.Skills, localizer, skills),
            perksPart,
            new MenuNode(InterfaceTexts.Kinks, localizer, new KinksViewModel(game, Samples.Kinks)));
        skills.ShowPerks = skill =>
        {
            perks.ChooseTree(skill);
            abilities.Select(perksPart);
        };
        return abilities;
    }
}
