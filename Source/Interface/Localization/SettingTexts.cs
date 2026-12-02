using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface.Localization;

/// <summary>
/// The settings page's texts: its sections, parts and groups, each row's name and what the card beside the rows says of it (what it
/// does, what it costs, what it needs, the game without it), the options' names, the card's labels, the keys' hints and the question
/// that keeps a new display. Texts with {0} are formats.
/// </summary>
public static class SettingTexts
{
    public static LocalizedText System { get; } = new("Setting.Section.System", "SYSTEM", "A section of the settings: graphics, sound and language; in capitals.");

    public static LocalizedText Gameplay { get; } = new("Setting.Section.Gameplay", "GAMEPLAY", "A section of the settings: how the game helps and shows the world; in capitals.");

    public static LocalizedText Control { get; } = new("Setting.Section.Control", "CONTROL", "A section of the settings: keys, camera and assists; in capitals.");

    public static LocalizedText Graphics { get; } = new("Setting.Part.Graphics", "GRAPHICS", "A part of the settings' system section; in capitals.");

    public static LocalizedText Sound { get; } = new("Setting.Part.Sound", "SOUND", "A part of the settings' system section: the volumes; in capitals.");

    public static LocalizedText Language { get; } = new("Setting.Part.Language", "LANGUAGE", "A part of the settings' system section; in capitals.");

    public static LocalizedText KeyBindings { get; } = new("Setting.Part.KeyBindings", "KEY BINDINGS", "A part of the settings' control section: which keys do what; in capitals.");

    public static LocalizedText Camera { get; } = new("Setting.Part.Camera", "CAMERA", "A part of the settings' control section; in capitals.");

    public static LocalizedText Assist { get; } = new("Setting.Part.Assist", "ASSIST", "A part of the settings' control section: help for the player; in capitals.");

    public static LocalizedText Display { get; } = new("Setting.Group.Display", "DISPLAY", "A group of graphics settings: the window, its size, v-sync; in capitals.");

    public static LocalizedText Light { get; } = new("Setting.Group.Light", "LIGHT", "A group of graphics settings: ray tracing and bounce light; in capitals.");

    public static LocalizedText Image { get; } = new("Setting.Group.Image", "IMAGE", "A group of graphics settings: upscaling and the interface's size; in capitals.");

    public static LocalizedText Volume { get; } = new("Setting.Group.Volume", "VOLUME", "A group of sound settings: the volume of everything; in capitals.");

    public static LocalizedText Score { get; } = new("Setting.Group.Score", "MUSIC", "A group of sound settings: music and ambience; in capitals.");

    public static LocalizedText Voices { get; } = new("Setting.Group.Voices", "WORLD", "A group of sound settings: the world's sounds, voices and the interface; in capitals.");

    public static LocalizedText Text { get; } = new("Setting.Group.Text", "TEXT", "A group of language settings; in capitals.");

    public static LocalizedText Setting { get; } = new("Setting.Card.Setting", "SETTING", "Over the card that explains the setting in focus; in capitals.");

    public static LocalizedText Cost { get; } = new("Setting.Card.Cost", "COST", "A row of the setting's card: what it costs the computer; in capitals.");

    public static LocalizedText Needs { get; } = new("Setting.Card.Needs", "NEEDS", "A row of the setting's card: what it needs to work; in capitals.");

    public static LocalizedText Without { get; } = new("Setting.Card.Without", "WITHOUT IT", "A row of the setting's card: what the game is like with it off; in capitals.");

    public static LocalizedText Row { get; } = new("Setting.Hint.Row", "ROW", "A key hint: these keys move between the settings' rows; shown in capitals.");

    public static LocalizedText Change { get; } = new("Setting.Hint.Change", "CHANGE", "A key hint: these keys change the setting in focus; shown in capitals.");

    public static LocalizedText Default { get; } = new("Setting.Hint.Default", "DEFAULT", "A key hint: this key puts the setting in focus back as it was made; shown in capitals.");

    public static LocalizedText Percent { get; } = new("Setting.Percent", "{0}%", "An amount beside a slider, {0} in percent, such as 95%.");

    public static LocalizedText Off { get; } = new("Setting.Off", "OFF", "One half of an on or off switch; in capitals.");

    public static LocalizedText On { get; } = new("Setting.On", "ON", "One half of an on or off switch; in capitals.");

    public static LocalizedText Window { get; } = new("Setting.Window.Name", "Window", "A graphics setting: how the game's window shows.");

    public static LocalizedText WindowLine { get; } = new("Setting.Window.Description", "How the game shows: in a window, borderless over the whole display, or alone on the display at the resolution.", "What the Window setting does.");

    public static LocalizedText Windowed { get; } = new("Setting.Window.Windowed", "Windowed", "A choice of the Window setting: in a window with a frame.");

    public static LocalizedText Borderless { get; } = new("Setting.Window.Borderless", "Borderless", "A choice of the Window setting: a window without a frame over the whole display.");

    public static LocalizedText Fullscreen { get; } = new("Setting.Window.Fullscreen", "Fullscreen", "A choice of the Window setting: the game alone on the display, which changes to the resolution.");

    public static LocalizedText Resolution { get; } = new("Setting.Resolution.Name", "Resolution", "A graphics setting: the window's size in pixels.");

    public static LocalizedText ResolutionLine { get; } = new("Setting.Resolution.Description", "The size the game shows at in a window or fullscreen; a borderless window takes the display's.", "What the Resolution setting does.");

    public static LocalizedText ResolutionCost { get; } = new("Setting.Resolution.Cost", "Grows with the pixels drawn", "What a larger resolution costs.");

    public static LocalizedText Size { get; } = new("Setting.Resolution.Size", "{0} × {1}", "A resolution: {0} pixels wide, {1} high.");

    public static LocalizedText VSync { get; } = new("Setting.VSync.Name", "V-sync", "A graphics setting: waiting for the display's refresh.");

    public static LocalizedText VSyncLine { get; } = new("Setting.VSync.Description", "Waits for the display before showing each frame, so no frame tears; the frame rate stops at the display's.", "What the V-sync setting does.");

    public static LocalizedText VSyncWithout { get; } = new("Setting.VSync.Without", "More frames, some torn", "The game with v-sync off.");

    public static LocalizedText RayTracing { get; } = new("Setting.RayTracing.Name", "Ray tracing", "A graphics setting: traced shadows and light.");

    public static LocalizedText RayTracingLine { get; } = new("Setting.RayTracing.Description", "Traces shadows, the dark where surfaces meet and the light that bounces between rooms. The game is lit for it.", "What the Ray tracing setting does.");

    public static LocalizedText RayTracingCost { get; } = new("Setting.RayTracing.Cost", "High, on the graphics card", "What ray tracing costs.");

    public static LocalizedText RayTracingNeeds { get; } = new("Setting.RayTracing.Needs", "A card that traces rays", "What ray tracing needs.");

    public static LocalizedText RayTracingWithout { get; } = new("Setting.RayTracing.Without", "Shadow maps and baked light", "The game with ray tracing off.");

    public static LocalizedText BounceLight { get; } = new("Setting.BounceLight.Name", "Live bounce light", "A graphics setting: light bounced between surfaces as the scene changes.");

    public static LocalizedText BounceLightLine { get; } = new("Setting.BounceLight.Description", "Traces the light that bounces between surfaces every frame, so it follows doors, lamps and the time of day.", "What the Live bounce light setting does.");

    public static LocalizedText BounceLightCost { get; } = new("Setting.BounceLight.Cost", "Medium, on the graphics card", "What live bounce light costs.");

    public static LocalizedText BounceLightNeeds { get; } = new("Setting.BounceLight.Needs", "Ray tracing on", "What live bounce light needs.");

    public static LocalizedText BounceLightWithout { get; } = new("Setting.BounceLight.Without", "The bounce light baked with the scene", "The game with live bounce light off.");

    public static LocalizedText Upscaling { get; } = new("Setting.Upscaling.Name", "Upscaling", "A graphics setting: DLSS.");

    public static LocalizedText UpscalingLine { get; } = new("Setting.Upscaling.Description", "Draws fewer pixels and lets DLSS fill in the rest, or smooths the edges at full size with DLAA.", "What the Upscaling setting does.");

    public static LocalizedText UpscalingCost { get; } = new("Setting.Upscaling.Cost", "Lowers the cost of every frame", "What DLSS upscaling costs: it saves.");

    public static LocalizedText UpscalingNeeds { get; } = new("Setting.Upscaling.Needs", "An NVIDIA RTX card", "What DLSS needs.");

    public static LocalizedText UpscalingWithout { get; } = new("Setting.Upscaling.Without", "Every pixel drawn", "The game with upscaling off.");

    public static LocalizedText UpscalingOff { get; } = new("Setting.Upscaling.Off", "Off", "A choice of the Upscaling setting: none.");

    public static LocalizedText DlssQuality { get; } = new("Setting.Upscaling.Quality", "DLSS Quality", "A choice of the Upscaling setting; a product name.");

    public static LocalizedText Dlaa { get; } = new("Setting.Upscaling.Dlaa", "DLAA", "A choice of the Upscaling setting; a product name.");

    public static LocalizedText RayReconstruction { get; } = new("Setting.RayReconstruction.Name", "Ray reconstruction", "A graphics setting: DLSS Ray Reconstruction.");

    public static LocalizedText RayReconstructionLine { get; } = new("Setting.RayReconstruction.Description", "Cleans traced shadows and light with DLSS while it upscales.", "What the Ray reconstruction setting does.");

    public static LocalizedText RayReconstructionCost { get; } = new("Setting.RayReconstruction.Cost", "Low, on the graphics card", "What ray reconstruction costs.");

    public static LocalizedText RayReconstructionNeeds { get; } = new("Setting.RayReconstruction.Needs", "DLSS upscaling and ray tracing", "What ray reconstruction needs.");

    public static LocalizedText RayReconstructionWithout { get; } = new("Setting.RayReconstruction.Without", "The game's own denoiser", "The game with ray reconstruction off.");

    public static LocalizedText InterfaceSize { get; } = new("Setting.InterfaceSize.Name", "Interface size", "A graphics setting: how large the menus and the HUD are.");

    public static LocalizedText InterfaceSizeLine { get; } = new("Setting.InterfaceSize.Description", "The size of the menus and the HUD over the game.", "What the Interface size setting does.");

    public static LocalizedText Master { get; } = new("Setting.Master.Name", "Everything", "A sound setting: the volume of every sound.");

    public static LocalizedText MasterLine { get; } = new("Setting.Master.Description", "The volume of every sound in the game.", "What the Everything volume does.");

    public static LocalizedText Music { get; } = new("Setting.Music.Name", "Music", "A sound setting: the music's volume.");

    public static LocalizedText MusicLine { get; } = new("Setting.Music.Description", "The volume of the music.", "What the Music volume does.");

    public static LocalizedText Ambience { get; } = new("Setting.Ambience.Name", "Ambience", "A sound setting: the ambience's volume.");

    public static LocalizedText AmbienceLine { get; } = new("Setting.Ambience.Description", "The volume of the places' own sounds: the street, the rain, the far dogs.", "What the Ambience volume does.");

    public static LocalizedText Effects { get; } = new("Setting.Effects.Name", "World", "A sound setting: the volume of the world's sounds.");

    public static LocalizedText EffectsLine { get; } = new("Setting.Effects.Description", "The volume of steps, doors and everything else in the world.", "What the World volume does.");

    public static LocalizedText Dialogue { get; } = new("Setting.Dialogue.Name", "Voices", "A sound setting: the volume of voices.");

    public static LocalizedText DialogueLine { get; } = new("Setting.Dialogue.Description", "The volume of the characters' voices.", "What the Voices volume does.");

    public static LocalizedText InterfaceSound { get; } = new("Setting.InterfaceSound.Name", "Interface", "A sound setting: the volume of the menus' sounds.");

    public static LocalizedText InterfaceSoundLine { get; } = new("Setting.InterfaceSound.Description", "The volume of the menus' and the HUD's sounds.", "What the Interface volume does.");

    public static LocalizedText TextLanguage { get; } = new("Setting.Language.Name", "Language", "A language setting: the language of the texts.");

    public static LocalizedText TextLanguageLine { get; } = new("Setting.Language.Description", "The language of every text in the game.", "What the Language setting does.");

    public static LocalizedText AsWritten { get; } = new("Setting.Language.AsWritten", "English", "The language the game's texts are written in, as a choice of the Language setting.");

    public static LocalizedText KeepQuestion { get; } = new("Setting.Question.Keep", "KEEP THIS DISPLAY?", "Asked after the window or its resolution changed; in capitals.");

    public static LocalizedText KeepLine { get; } = new("Setting.Question.KeepLine", "The display goes back to how it was unless it is kept.", "Under the question about keeping a new display; the seconds left show under it.");

    public static LocalizedText Keep { get; } = new("Setting.Answer.Keep", "KEEP", "An answer: keep the new display; on a button, in capitals.");

    public static LocalizedText GoBack { get; } = new("Setting.Answer.GoBack", "GO BACK", "An answer: put the display back as it was; on a button, in capitals.");

    /// <summary>Every text above, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All { get; } =
    [
        System, Gameplay, Control, Graphics, Sound, Language, KeyBindings, Camera, Assist, Display, Light, Image, Volume, Score, Voices,
        Text, Setting, Cost, Needs, Without, Row, Change, Default, Percent, Off, On, Window, WindowLine, Windowed, Borderless, Fullscreen,
        Resolution, ResolutionLine, ResolutionCost, Size, VSync, VSyncLine, VSyncWithout, RayTracing, RayTracingLine, RayTracingCost,
        RayTracingNeeds, RayTracingWithout, BounceLight, BounceLightLine, BounceLightCost, BounceLightNeeds, BounceLightWithout, Upscaling,
        UpscalingLine, UpscalingCost, UpscalingNeeds, UpscalingWithout, UpscalingOff, DlssQuality, Dlaa, RayReconstruction,
        RayReconstructionLine, RayReconstructionCost, RayReconstructionNeeds, RayReconstructionWithout, InterfaceSize, InterfaceSizeLine,
        Master, MasterLine, Music, MusicLine, Ambience, AmbienceLine, Effects, EffectsLine, Dialogue, DialogueLine, InterfaceSound,
        InterfaceSoundLine, TextLanguage, TextLanguageLine, AsWritten, KeepQuestion, KeepLine, Keep, GoBack,
    ];
}
