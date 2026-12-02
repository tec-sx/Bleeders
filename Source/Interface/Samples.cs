using FlickerVoid.Engine.Gameplay.Localization;

namespace Bleeders.Interface;

/// <summary>Stand-ins the screens show where the game has no rule yet, so a screen can be judged before it; each goes when its rule comes.</summary>
public static partial class Samples
{
    public static LocalizedText PlaceName { get; } = new("Sample.Place.Name", "THE GILDED FOX", "A stand-in for the place the player is in, on the pause menu's card, until places are named; in capitals.");

    public static LocalizedText PlaceLine { get; } = new("Sample.Place.Line", "Hall, ground floor", "A stand-in for where in the place the player is, under its name on the pause menu's card.");

    public static LocalizedText SavePlace { get; } = new("Sample.Save.Place", "The Gilded Fox, hall", "A stand-in for where a save was written, under its title on its card, until places are named.");

    public static LocalizedText Subtitles { get; } = new("Sample.Setting.Subtitles.Group", "SUBTITLES", "A stand-in group of gameplay settings; in capitals.");

    public static LocalizedText ShowSubtitles { get; } = new("Sample.Setting.Subtitles.Name", "Subtitles", "A stand-in gameplay setting.");

    public static LocalizedText ShowSubtitlesLine { get; } = new("Sample.Setting.Subtitles.Description", "Shows what is said under the scene.", "What the stand-in Subtitles setting does.");

    public static LocalizedText SpeakerNames { get; } = new("Sample.Setting.SpeakerNames.Name", "Speaker's name", "A stand-in gameplay setting.");

    public static LocalizedText SpeakerNamesLine { get; } = new("Sample.Setting.SpeakerNames.Description", "Shows who speaks before their line.", "What the stand-in Speaker's name setting does.");

    public static LocalizedText Help { get; } = new("Sample.Setting.Help.Group", "HELP", "A stand-in group of gameplay settings; in capitals.");

    public static LocalizedText Highlights { get; } = new("Sample.Setting.Highlights.Name", "Highlights", "A stand-in gameplay setting.");

    public static LocalizedText HighlightsLine { get; } = new("Sample.Setting.Highlights.Description", "Outlines what the fox can use nearby.", "What the stand-in Highlights setting does.");

    public static LocalizedText CheckOdds { get; } = new("Sample.Setting.CheckOdds.Name", "Odds of a check", "A stand-in gameplay setting.");

    public static LocalizedText CheckOddsLine { get; } = new("Sample.Setting.CheckOdds.Description", "Shows the chance of a check before a choice that rolls one.", "What the stand-in Odds of a check setting does.");

    public static LocalizedText CameraGroup { get; } = new("Sample.Setting.Camera.Group", "CAMERA", "A stand-in group of camera settings; in capitals.");

    public static LocalizedText Shake { get; } = new("Sample.Setting.Shake.Name", "Shake", "A stand-in camera setting.");

    public static LocalizedText ShakeLine { get; } = new("Sample.Setting.Shake.Description", "How much the camera shakes with hits, falls and blasts.", "What the stand-in Shake setting does.");

    public static LocalizedText ZoomPunch { get; } = new("Sample.Setting.ZoomPunch.Name", "Zoom punch", "A stand-in camera setting.");

    public static LocalizedText ZoomPunchLine { get; } = new("Sample.Setting.ZoomPunch.Description", "Lets the camera push in on a moment.", "What the stand-in Zoom punch setting does.");

    public static LocalizedText AssistGroup { get; } = new("Sample.Setting.Assist.Group", "ASSIST", "A stand-in group of assist settings; in capitals.");

    public static LocalizedText WalkWithKeys { get; } = new("Sample.Setting.WalkWithKeys.Name", "Walk with keys", "A stand-in assist setting.");

    public static LocalizedText WalkWithKeysLine { get; } = new("Sample.Setting.WalkWithKeys.Description", "Walks the fox with the movement keys as well as by clicking.", "What the stand-in Walk with keys setting does.");

    public static LocalizedText HoldToScan { get; } = new("Sample.Setting.HoldToScan.Name", "Hold to scan", "A stand-in assist setting.");

    public static LocalizedText HoldToScanLine { get; } = new("Sample.Setting.HoldToScan.Description", "Scans while the button is held; off, a press starts a scan and another stops it.", "What the stand-in Hold to scan setting does.");

    /// <summary>Every sample's text, as the module declares them.</summary>
    public static IReadOnlyList<LocalizedText> All => [.. Texts, .. AbilitySampleTexts(), .. DiarySampleTexts()];

    private static IReadOnlyList<LocalizedText> Texts { get; } =
    [
        PlaceName, PlaceLine, SavePlace, Subtitles, ShowSubtitles, ShowSubtitlesLine, SpeakerNames, SpeakerNamesLine, Help, Highlights, HighlightsLine,
        CheckOdds, CheckOddsLine, CameraGroup, Shake, ShakeLine, ZoomPunch, ZoomPunchLine, AssistGroup, WalkWithKeys, WalkWithKeysLine,
        HoldToScan, HoldToScanLine,
    ];
}
