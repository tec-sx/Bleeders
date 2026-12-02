using System.Globalization;

using FlickerVoid.Engine.Audio.Sounds;
using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Graphics.Upscaling;
using FlickerVoid.Engine.Platform.Input;
using FlickerVoid.Engine.Platform.Windowing;
using FlickerVoid.Engine.Rendering.Pipeline;
using FlickerVoid.Engine.Runtime.Debugging;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Loop;
using FlickerVoid.Engine.Ui.Xaml;
using Bleeders.Interface.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.MainMenu.Settings;

/// <summary>
/// Builds the main menu's SETTINGS page: SYSTEM (GRAPHICS, SOUND, LANGUAGE) over the engine's settings, GAMEPLAY over stand-in rows
/// (<see cref="Samples"/>) until the game has their rules, and CONTROL: KEY BINDINGS over the player's bindings, and CAMERA and ASSIST
/// over stand-ins too. Rows whose settings the game lacks, such as the window's in a game without one, are left out, and a part left
/// with none can't be opened.
/// </summary>
public static class SettingsMenu
{
    private static readonly SettingInfo WindowInfo = new(SettingTexts.Window, SettingTexts.WindowLine);

    private static readonly SettingInfo ResolutionInfo = new(SettingTexts.Resolution, SettingTexts.ResolutionLine)
    {
        Cost = 2,
        CostLine = SettingTexts.ResolutionCost,
    };

    private static readonly SettingInfo VSyncInfo = new(SettingTexts.VSync, SettingTexts.VSyncLine) { Without = SettingTexts.VSyncWithout };

    private static readonly SettingInfo RayTracingInfo = new(SettingTexts.RayTracing, SettingTexts.RayTracingLine)
    {
        Cost = 3,
        CostLine = SettingTexts.RayTracingCost,
        Needs = SettingTexts.RayTracingNeeds,
        Without = SettingTexts.RayTracingWithout,
    };

    private static readonly SettingInfo BounceLightInfo = new(SettingTexts.BounceLight, SettingTexts.BounceLightLine)
    {
        Cost = 2,
        CostLine = SettingTexts.BounceLightCost,
        Needs = SettingTexts.BounceLightNeeds,
        Without = SettingTexts.BounceLightWithout,
    };

    private static readonly SettingInfo UpscalingInfo = new(SettingTexts.Upscaling, SettingTexts.UpscalingLine)
    {
        CostLine = SettingTexts.UpscalingCost,
        Needs = SettingTexts.UpscalingNeeds,
        Without = SettingTexts.UpscalingWithout,
    };

    private static readonly SettingInfo RayReconstructionInfo = new(SettingTexts.RayReconstruction, SettingTexts.RayReconstructionLine)
    {
        Cost = 1,
        CostLine = SettingTexts.RayReconstructionCost,
        Needs = SettingTexts.RayReconstructionNeeds,
        Without = SettingTexts.RayReconstructionWithout,
    };

    private static readonly SettingInfo InterfaceSizeInfo = new(SettingTexts.InterfaceSize, SettingTexts.InterfaceSizeLine);

    public static MenuNode Build(Game game)
    {
        TextLocalizer localizer = game.Localization;
        MenuNode graphics = Part(game, SettingTexts.Graphics, BuildGraphics(game));
        MenuNode sound = Part(game, SettingTexts.Sound, BuildSound(game));
        MenuNode language = Part(game, SettingTexts.Language, BuildLanguage(localizer));
        MenuNode system = new(SettingTexts.System, localizer, null, graphics, sound, language);
        MenuNode gameplay = Part(game, SettingTexts.Gameplay, BuildGameplaySamples(localizer));
        MenuNode keys = BuildKeyBindings(game);
        MenuNode camera = Part(game, SettingTexts.Camera, BuildCameraSamples(localizer));
        MenuNode assist = Part(game, SettingTexts.Assist, BuildAssistSamples(localizer));
        MenuNode control = new(SettingTexts.Control, localizer, null, keys, camera, assist);
        return new MenuNode(MenuTexts.SettingsPage, localizer, null, system, gameplay, control);
    }

    /// <summary>KEY BINDINGS, where the game reads input actions with the player's bindings over its map; it can't be opened elsewhere.</summary>
    private static MenuNode BuildKeyBindings(Game game)
    {
        InputActions? actions = game.Services.GetService<InputActions>();
        UserBindings? bindings = game.Services.GetService<UserBindings>();
        if (actions is null || bindings is null)
        {
            return new MenuNode(SettingTexts.KeyBindings, game.Localization) { IsEnabled = false };
        }

        KeyBindingsViewModel content = new(game, actions, bindings);
        return new MenuNode(SettingTexts.KeyBindings, game.Localization, content) { IsEnabled = content.Rows.Count > 0 };
    }

    private static MenuNode Part(Game game, LocalizedText title, List<SettingGroupViewModel> groups)
    {
        SettingsViewModel content = new(game, groups);
        return new MenuNode(title, game.Localization, content) { IsEnabled = content.Rows.Count > 0 };
    }

    /// <summary>Adds a group of the rows there are, unless there are none.</summary>
    private static void AddGroup(List<SettingGroupViewModel> groups, LocalizedText title, TextLocalizer localizer, params SettingViewModel?[] rows)
    {
        SettingViewModel[] present = [.. rows.OfType<SettingViewModel>()];
        if (present.Length > 0)
        {
            groups.Add(new SettingGroupViewModel(title, localizer, present));
        }
    }

    private static List<SettingGroupViewModel> BuildGraphics(Game game)
    {
        TextLocalizer localizer = game.Localization;
        List<SettingGroupViewModel> groups = [];
        WindowSettings? windowSettings = game.Services.GetService<WindowSettings>();
        IGameWindow? window = game.Services.GetService<IGameWindow>();
        SettingViewModel? mode = null;
        SettingViewModel? resolution = null;
        if (windowSettings is not null && window is not null)
        {
            mode = BuildWindowMode(windowSettings, localizer);
            resolution = BuildResolution(windowSettings, window, localizer);
        }

        RenderingSettings? rendering = game.Services.GetService<RenderingSettings>();
        UiSettings? ui = game.Services.GetService<UiSettings>();
        SettingViewModel? size = null;
        if (ui is not null)
        {
            size = new AmountSettingViewModel(ui.Size, InterfaceSizeInfo, localizer, UiSettings.SmallestSize, UiSettings.LargestSize);
        }

        if (rendering is null)
        {
            AddGroup(groups, SettingTexts.Display, localizer, mode, resolution);
            AddGroup(groups, SettingTexts.Image, localizer, size);
            return groups;
        }

        SwitchSettingViewModel vsync = new(rendering.VSync, VSyncInfo, localizer);
        SwitchSettingViewModel rayTracing = new(rendering.RayTracing, RayTracingInfo, localizer);
        SwitchSettingViewModel bounceLight = new(rendering.LiveProbes, BounceLightInfo, localizer, () => rendering.RayTracing.Value);
        ChoiceSettingViewModel upscaling = BuildUpscaling(rendering, localizer);
        SwitchSettingViewModel rayReconstruction = new(
            rendering.RayReconstruction, RayReconstructionInfo, localizer, () => rendering.RayTracing.Value && rendering.Upscaling.Value != UpscaleMode.Off);
        AddGroup(groups, SettingTexts.Display, localizer, mode, resolution, vsync);
        AddGroup(groups, SettingTexts.Light, localizer, rayTracing, bounceLight);
        AddGroup(groups, SettingTexts.Image, localizer, upscaling, rayReconstruction, size);
        return groups;
    }

    private static ChoiceSettingViewModel BuildWindowMode(WindowSettings settings, TextLocalizer localizer)
    {
        SettingOption[] options =
        [
            new(nameof(WindowMode.Windowed), SettingTexts.Windowed),
            new(nameof(WindowMode.Borderless), SettingTexts.Borderless),
            new(nameof(WindowMode.Fullscreen), SettingTexts.Fullscreen),
        ];
        return new ChoiceSettingViewModel(settings.Mode, WindowInfo, options, localizer) { AsksToKeep = true };
    }

    /// <summary>The display's sizes and the window's own, largest first; a borderless window takes its display's, so then it is off.</summary>
    private static ChoiceSettingViewModel BuildResolution(WindowSettings settings, IGameWindow window, TextLocalizer localizer)
    {
        List<WindowSize> sizes = [.. window.DisplaySizes.Select(WindowSize.From)];
        WindowSize current = settings.Size.Value;
        if (!sizes.Contains(current))
        {
            sizes.Add(current);
        }

        IEnumerable<WindowSize> ordered = sizes.OrderByDescending(size => (long)size.Width * size.Height).ThenByDescending(size => size.Width);
        List<SettingOption> options = [];
        foreach (WindowSize size in ordered)
        {
            string value = size.ToString();
            options.Add(new SettingOption(value, SettingTexts.Size, size.Width, size.Height));
        }

        return new ChoiceSettingViewModel(settings.Size, ResolutionInfo, options, localizer, () => settings.Mode.Value != WindowMode.Borderless)
        {
            AsksToKeep = true,
        };
    }

    private static ChoiceSettingViewModel BuildUpscaling(RenderingSettings rendering, TextLocalizer localizer)
    {
        SettingOption[] options =
        [
            new(nameof(UpscaleMode.Off), SettingTexts.UpscalingOff),
            new(nameof(UpscaleMode.Quality), SettingTexts.DlssQuality),
            new(nameof(UpscaleMode.Dlaa), SettingTexts.Dlaa),
        ];
        return new ChoiceSettingViewModel(rendering.Upscaling, UpscalingInfo, options, localizer);
    }

    private static List<SettingGroupViewModel> BuildSound(Game game)
    {
        TextLocalizer localizer = game.Localization;
        List<SettingGroupViewModel> groups = [];
        AudioSystem? audio = game.Services.GetService<AudioSystem>();
        if (audio is null)
        {
            return groups;
        }

        AudioSettings settings = audio.Settings;
        AmountSettingViewModel master = Volume(settings.Master, SettingTexts.Master, SettingTexts.MasterLine, localizer);
        AddGroup(groups, SettingTexts.Volume, localizer, master);
        AmountSettingViewModel music = Volume(settings.Music, SettingTexts.Music, SettingTexts.MusicLine, localizer);
        AmountSettingViewModel ambience = Volume(settings.Ambience, SettingTexts.Ambience, SettingTexts.AmbienceLine, localizer);
        AddGroup(groups, SettingTexts.Score, localizer, music, ambience);
        AmountSettingViewModel effects = Volume(settings.Effects, SettingTexts.Effects, SettingTexts.EffectsLine, localizer);
        AmountSettingViewModel dialogue = Volume(settings.Dialogue, SettingTexts.Dialogue, SettingTexts.DialogueLine, localizer);
        AmountSettingViewModel ui = Volume(settings.Interface, SettingTexts.InterfaceSound, SettingTexts.InterfaceSoundLine, localizer);
        AddGroup(groups, SettingTexts.Voices, localizer, effects, dialogue, ui);
        return groups;
    }

    private static AmountSettingViewModel Volume(ConsoleVariable<float> variable, LocalizedText name, LocalizedText line, TextLocalizer localizer)
    {
        SettingInfo info = new(name, line);
        return new AmountSettingViewModel(variable, info, localizer);
    }

    /// <summary>The texts as written, then each language the string tables translate them into, by its own name.</summary>
    private static List<SettingGroupViewModel> BuildLanguage(TextLocalizer localizer)
    {
        List<SettingOption> options = [new(string.Empty, SettingTexts.AsWritten)];
        foreach (string culture in localizer.Cultures)
        {
            string name = NameOf(culture);
            options.Add(new SettingOption(culture, name));
        }

        SettingInfo info = new(SettingTexts.TextLanguage, SettingTexts.TextLanguageLine);
        ChoiceSettingViewModel language = new(localizer.Culture, info, options, localizer);
        List<SettingGroupViewModel> groups = [];
        AddGroup(groups, SettingTexts.Text, localizer, language);
        return groups;
    }

    /// <summary>A language's name in itself, capitalised (Polski), or its culture's name where the machine doesn't know it.</summary>
    private static string NameOf(string culture)
    {
        try
        {
            CultureInfo info = CultureInfo.GetCultureInfo(culture);
            string name = info.NativeName;
            if (name.Length == 0)
            {
                return culture;
            }

            string first = name[..1].ToUpper(info);
            return first + name[1..];
        }
        catch (CultureNotFoundException)
        {
            return culture;
        }
    }

    private static List<SettingGroupViewModel> BuildGameplaySamples(TextLocalizer localizer)
    {
        List<SettingGroupViewModel> groups = [];
        SwitchSettingViewModel subtitles = Sample("sample.Subtitles", true, Samples.ShowSubtitles, Samples.ShowSubtitlesLine, localizer);
        SwitchSettingViewModel speakers = Sample("sample.SpeakerNames", true, Samples.SpeakerNames, Samples.SpeakerNamesLine, localizer);
        AddGroup(groups, Samples.Subtitles, localizer, subtitles, speakers);
        SwitchSettingViewModel highlights = Sample("sample.Highlights", true, Samples.Highlights, Samples.HighlightsLine, localizer);
        SwitchSettingViewModel odds = Sample("sample.CheckOdds", false, Samples.CheckOdds, Samples.CheckOddsLine, localizer);
        AddGroup(groups, Samples.Help, localizer, highlights, odds);
        return groups;
    }

    private static List<SettingGroupViewModel> BuildCameraSamples(TextLocalizer localizer)
    {
        List<SettingGroupViewModel> groups = [];
        ConsoleVariable<float> shakeVariable = ConsoleVariable.Create("sample.Shake", "A stand-in setting.", 1f, saved: false);
        SettingInfo shakeInfo = new(Samples.Shake, Samples.ShakeLine);
        AmountSettingViewModel shake = new(shakeVariable, shakeInfo, localizer);
        SwitchSettingViewModel punch = Sample("sample.ZoomPunch", true, Samples.ZoomPunch, Samples.ZoomPunchLine, localizer);
        AddGroup(groups, Samples.CameraGroup, localizer, shake, punch);
        return groups;
    }

    private static List<SettingGroupViewModel> BuildAssistSamples(TextLocalizer localizer)
    {
        List<SettingGroupViewModel> groups = [];
        SwitchSettingViewModel walk = Sample("sample.WalkWithKeys", true, Samples.WalkWithKeys, Samples.WalkWithKeysLine, localizer);
        SwitchSettingViewModel scan = Sample("sample.HoldToScan", true, Samples.HoldToScan, Samples.HoldToScanLine, localizer);
        AddGroup(groups, Samples.AssistGroup, localizer, walk, scan);
        return groups;
    }

    /// <summary>A stand-in switch over a variable of its own, which the console doesn't know and settings files don't keep.</summary>
    private static SwitchSettingViewModel Sample(string name, bool value, LocalizedText title, LocalizedText line, TextLocalizer localizer)
    {
        ConsoleVariable<bool> variable = ConsoleVariable.Create(name, "A stand-in setting.", value, saved: false);
        SettingInfo info = new(title, line);
        return new SwitchSettingViewModel(variable, info, localizer);
    }
}
