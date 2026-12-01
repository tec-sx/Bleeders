using System.Globalization;

using FlickerVoid.Engine.Gameplay.Localization;
using FlickerVoid.Engine.Runtime.Localization;
using FlickerVoid.Engine.Runtime.Saves;
using Bleeders.Interface.Localization;

namespace Bleeders.Interface.Menus;

/// <summary>
/// Times as the menus write them, in the chosen language: a play time, the play a step back would lose, how long ago, when by the
/// calendar, and the world clock's time.
/// </summary>
public static class MenuTimes
{
    /// <summary>How long a game has been played: 2 h 14 min, or 14 min under an hour.</summary>
    public static string Played(TimeSpan played, TextLocalizer localizer)
    {
        int hours = (int)played.TotalHours;
        if (hours == 0)
        {
            return Format(localizer, MenuTexts.Minutes, played.Minutes);
        }

        return Format(localizer, MenuTexts.HoursMinutes, hours, played.Minutes);
    }

    /// <summary>How much play a step back would lose: since the last save, or all of it in a game never saved.</summary>
    public static string Lost(TimeSpan played, SaveMetadata? lastSaved, TextLocalizer localizer)
    {
        if (lastSaved is null)
        {
            string all = Played(played, localizer);
            return Format(localizer, MenuTexts.AllLost, all);
        }

        TimeSpan unsaved = played - lastSaved.PlayTime;
        if (unsaved < TimeSpan.Zero)
        {
            unsaved = TimeSpan.Zero;
        }

        string since = Played(unsaved, localizer);
        return Format(localizer, MenuTexts.LostSince, since);
    }

    /// <summary>How long before <paramref name="now"/> something was: just now, 3 min ago, 2 h ago or 3 days ago.</summary>
    public static string Ago(DateTimeOffset then, DateTimeOffset now, TextLocalizer localizer)
    {
        TimeSpan since = now - then;
        if (since < TimeSpan.FromMinutes(1))
        {
            return localizer.Get(MenuTexts.JustNow);
        }

        if (since < TimeSpan.FromHours(1))
        {
            return Format(localizer, MenuTexts.MinutesAgo, (int)since.TotalMinutes);
        }

        if (since < TimeSpan.FromDays(1))
        {
            return Format(localizer, MenuTexts.HoursAgo, (int)since.TotalHours);
        }

        return Format(localizer, MenuTexts.DaysAgo, (int)since.TotalDays);
    }

    /// <summary>When something was by the calendar of <paramref name="now"/>, in its offset: today, 14:32; yesterday, 09:10; or 3 Nov, 18:05.</summary>
    public static string When(DateTimeOffset then, DateTimeOffset now, TextLocalizer localizer)
    {
        CultureInfo culture = CultureOf(localizer);
        DateTimeOffset local = then.ToOffset(now.Offset);
        string time = local.ToString("HH:mm", culture);
        if (local.Date == now.Date)
        {
            return Format(localizer, MenuTexts.Today, time);
        }

        if (local.Date == now.Date.AddDays(-1))
        {
            return Format(localizer, MenuTexts.Yesterday, time);
        }

        return local.ToString("d MMM, HH:mm", culture);
    }

    /// <summary>The world clock's time, its day counted from 1: Day 1, 18:00, dusk.</summary>
    public static string Clock(int day, double hour, TextLocalizer localizer)
    {
        int wholeHour = (int)hour;
        int minute = (int)((hour - wholeHour) * 60);
        string time = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", wholeHour, minute);
        LocalizedText part = PartOf(hour);
        string partName = localizer.Get(part);
        return Format(localizer, MenuTexts.Clock, day + 1, time, partName);
    }

    /// <summary>The culture of the chosen language, whose numbers and month names the menus write; invariant when none is chosen.</summary>
    public static CultureInfo CultureOf(TextLocalizer localizer)
    {
        string name = localizer.Culture.Value;
        if (name.Length == 0)
        {
            return CultureInfo.InvariantCulture;
        }

        try
        {
            return CultureInfo.GetCultureInfo(name);
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.InvariantCulture;
        }
    }

    /// <summary>A text with {0} and the like filled in, in the chosen language and its culture.</summary>
    public static string Format(TextLocalizer localizer, LocalizedText text, params object[] values)
    {
        CultureInfo culture = CultureOf(localizer);
        string format = localizer.Get(text);
        return string.Format(culture, format, values);
    }

    private static LocalizedText PartOf(double hour)
    {
        return hour switch
        {
            < 5 => MenuTexts.Night,
            < 12 => MenuTexts.Morning,
            < 17 => MenuTexts.Afternoon,
            < 21 => MenuTexts.Dusk,
            _ => MenuTexts.Night,
        };
    }
}
