using FlickerVoid.Engine.Runtime.Localization;
using Bleeders.Interface.Menus;

namespace Bleeders.Interface.Tests.Menus;

public sealed class MenuTimesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 14, 32, 0, TimeSpan.FromHours(1));

    private readonly TextLocalizer _localizer = new();

    [Fact]
    public void WritesThePlayTimeInHoursAndMinutes()
    {
        string overAnHour = MenuTimes.Played(new TimeSpan(2, 14, 50), _localizer);
        string underAnHour = MenuTimes.Played(TimeSpan.FromMinutes(14.5), _localizer);
        string none = MenuTimes.Played(TimeSpan.Zero, _localizer);

        overAnHour.Should().Be("2 h 14 min");
        underAnHour.Should().Be("14 min");
        none.Should().Be("0 min");
    }

    [Fact]
    public void WritesHowLongAgoSomethingWas()
    {
        string seconds = MenuTimes.Ago(Now.AddSeconds(-20), Now, _localizer);
        string minutes = MenuTimes.Ago(Now.AddMinutes(-3.5), Now, _localizer);
        string hours = MenuTimes.Ago(Now.AddMinutes(-125), Now, _localizer);
        string days = MenuTimes.Ago(Now.AddDays(-3.2), Now, _localizer);

        seconds.Should().Be("just now");
        minutes.Should().Be("3 min ago");
        hours.Should().Be("2 h ago");
        days.Should().Be("3 days ago");
    }

    [Fact]
    public void WritesWhenSomethingWasByTheCalendarOfNow()
    {
        DateTimeOffset earlierToday = new(2026, 12, 1, 9, 5, 0, TimeSpan.Zero);
        DateTimeOffset yesterday = new(2026, 11, 30, 21, 40, 0, TimeSpan.FromHours(1));
        DateTimeOffset longAgo = new(2026, 11, 3, 18, 5, 0, TimeSpan.FromHours(1));

        string today = MenuTimes.When(earlierToday, Now, _localizer);
        string dayBefore = MenuTimes.When(yesterday, Now, _localizer);
        string date = MenuTimes.When(longAgo, Now, _localizer);

        today.Should().Be("today, 10:05", "the time is written in now's offset");
        dayBefore.Should().Be("yesterday, 21:40");
        date.Should().Be("3 Nov, 18:05");
    }

    [Fact]
    public void WritesTheWorldClocksTimeWithThePartOfTheDay()
    {
        string dusk = MenuTimes.Clock(0, 18, _localizer);
        string morning = MenuTimes.Clock(2, 7.5, _localizer);
        string night = MenuTimes.Clock(0, 23.25, _localizer);

        dusk.Should().Be("Day 1, 18:00, dusk");
        morning.Should().Be("Day 3, 07:30, morning");
        night.Should().Be("Day 1, 23:15, night");
    }
}
