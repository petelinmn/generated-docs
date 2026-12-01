using System.Globalization;
using Examples;
using Solutions;

namespace Tests;

file sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    private DateTimeOffset _now = start;
    public void Advance(TimeSpan by) => _now += by;
    public override DateTimeOffset GetUtcNow() => _now;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => _now.UtcTicks;
}

file static class D
{
    public static TimeZoneInfo Berlin => TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
    public static DateTimeOffset Utc(int month, int day, int hour) => new(2026, month, day, hour, 0, 0, TimeSpan.Zero);
}

public class TypesTests
{
    [Fact]
    public void Same_instant_with_different_offsets()
    {
        var utc = D.Utc(3, 1, 12);
        var plus3 = utc.ToOffset(TimeSpan.FromHours(3));

        Assert.True(Moments.SameInstant(utc, plus3));
        Assert.False(utc.EqualsExact(plus3));
        Assert.Equal(15, plus3.Hour);
    }

    [Theory]
    [InlineData(2, 27, 25)]
    [InlineData(2, 28, 26)]   // AddYears moves 29 February to 28 February in a common year
    public void Age_around_a_leap_day_birthday(int month, int day, int expected) =>
        Assert.Equal(expected, Moments.AgeInYears(new DateOnly(2000, 2, 29), new DateOnly(2026, month, day)));

    [Fact]
    public void Night_shift_crosses_midnight()
    {
        Assert.True(Moments.IsNightShift(new TimeOnly(23, 0)));
        Assert.True(Moments.IsNightShift(new TimeOnly(5, 59)));
        Assert.False(Moments.IsNightShift(new TimeOnly(6, 0)));
    }

    [Fact]
    public void Month_arithmetic_is_not_reversible() =>
        Assert.Equal(new DateOnly(2026, 1, 28), new DateOnly(2026, 1, 31).AddMonths(1).AddMonths(-1));

    [Fact]
    public void Days_and_TotalDays_differ()
    {
        var span = TimeSpan.FromHours(36);
        Assert.Equal(1, span.Days);
        Assert.Equal(1.5, span.TotalDays);
        Assert.Equal(12, span.Hours);
    }

    [Fact]
    public void DateTime_equality_ignores_Kind()
    {
        var utc = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var local = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Local);
        Assert.True(utc == local);
    }

    [Fact]
    public void Unix_time_round_trips() =>
        Assert.Equal(D.Utc(3, 1, 12), DateTimeOffset.FromUnixTimeSeconds(D.Utc(3, 1, 12).ToUnixTimeSeconds()));
}

public class FormatTests
{
    [Fact]
    public void Round_trip_keeps_the_offset()
    {
        var value = new DateTimeOffset(2026, 3, 1, 15, 30, 0, TimeSpan.FromHours(3));
        var text = Iso.Write(value);

        Assert.Equal("2026-03-01T15:30:00.0000000+03:00", text);
        Assert.True(Iso.TryRead(text, out var back));
        Assert.True(value.EqualsExact(back));
        Assert.False(Iso.TryRead("01.03.2026", out _));
    }

    [Fact]
    public void Slash_in_a_custom_format_depends_on_the_culture()
    {
        var date = new DateOnly(2026, 3, 1);
        Assert.Equal("01.03.2026", date.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("de-DE")));
        Assert.Equal("01/03/2026", date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture));
    }
}

public class ZoneTests
{
    [Fact]
    public void Zone_offset_changes_with_the_season()
    {
        Assert.Equal(13, Zones.ToZone(D.Utc(1, 15, 12), "Europe/Berlin").Hour);
        Assert.Equal(14, Zones.ToZone(D.Utc(7, 15, 12), "Europe/Berlin").Hour);
    }

    [Fact]
    public void Zone_gap_is_invalid_and_overlap_is_ambiguous()
    {
        var gap = new DateTime(2026, 3, 29, 2, 30, 0);
        var overlap = new DateTime(2026, 10, 25, 2, 30, 0);

        Assert.True(D.Berlin.IsInvalidTime(gap));
        Assert.True(D.Berlin.IsAmbiguousTime(overlap));
        Assert.Equal(D.Utc(3, 29, 1).AddMinutes(30), Zones.FromLocal(gap, D.Berlin));
        Assert.Equal(TimeSpan.FromHours(2), Zones.FromLocal(overlap, D.Berlin).Offset);
    }

    [Fact]
    public void Zone_day_is_not_always_24_hours()
    {
        var start = Zones.FromLocal(new DateTime(2026, 3, 29), D.Berlin);
        var end = Zones.FromLocal(new DateTime(2026, 3, 30), D.Berlin);
        Assert.Equal(TimeSpan.FromHours(23), end - start);
    }
}

public class ClockTests
{
    [Fact]
    public void Clock_controls_expiry()
    {
        var clock = new ManualClock(D.Utc(1, 1, 0));
        var subscription = new Subscription(clock, TimeSpan.FromDays(30));

        Assert.True(subscription.IsActive);
        clock.Advance(TimeSpan.FromDays(30));
        Assert.False(subscription.IsActive);
    }

    [Fact]
    public void Clock_measures_elapsed_time()
    {
        var clock = new ManualClock(D.Utc(1, 1, 0));
        Assert.Equal(TimeSpan.FromSeconds(5), Elapsed.Measure(clock, () => clock.Advance(TimeSpan.FromSeconds(5))));
    }
}

public class SolutionTests
{
    [Fact]
    public void Workdays_skip_weekends() =>
        Assert.Equal(5, WorkCalendar.Workdays(new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 9)));

    [Fact]
    public void Next_run_follows_local_time_across_the_clock_change()
    {
        var at = new TimeOnly(9, 0);
        var before = Schedule.Next(D.Utc(3, 28, 0), at, D.Berlin);
        var after = Schedule.Next(before, at, D.Berlin);

        Assert.Equal(D.Utc(3, 28, 8), before);
        Assert.Equal(D.Utc(3, 29, 7), after);
    }

    [Fact]
    public void Expiring_value_reloads_after_ttl()
    {
        var clock = new ManualClock(D.Utc(1, 1, 0));
        var loads = 0;
        var cached = new Expiring<int>(clock, TimeSpan.FromMinutes(1), () => ++loads);

        Assert.Equal(1, cached.Value);
        Assert.Equal(1, cached.Value);
        clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Equal(2, cached.Value);
    }
}

// Facts quoted in the "gotchas" section of the expert level.
public class ReferenceFactsTests
{
    [Fact]
    public void Invalid_offsets_and_local_times_throw()
    {
        Assert.Throws<ArgumentException>(() => new DateTimeOffset(DateTime.UtcNow, TimeSpan.FromHours(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new DateTimeOffset(DateTime.MinValue, TimeSpan.FromHours(1)));
        Assert.Throws<ArgumentException>(() => TimeZoneInfo.ConvertTimeToUtc(new DateTime(2026, 3, 29, 2, 30, 0), D.Berlin));
    }

    [Fact]
    public void R_format_converts_only_DateTimeOffset_to_utc()
    {
        Assert.Equal("Sun, 01 Mar 2026 12:00:00 GMT", new DateTimeOffset(2026, 3, 1, 15, 0, 0, TimeSpan.FromHours(3)).ToString("R"));
        Assert.Equal("Sun, 01 Mar 2026 15:00:00 GMT", new DateTime(2026, 3, 1, 15, 0, 0).ToString("R"));
    }

    [Fact]
    public void Negative_spans_and_time_of_day_wrap()
    {
        var span = TimeSpan.FromMinutes(-90);
        Assert.Equal((-1, -30), (span.Hours, span.Minutes));
        Assert.Equal(new TimeOnly(1, 0), new TimeOnly(23, 0).AddHours(2));
        Assert.Equal(TimeSpan.FromHours(2), new TimeOnly(1, 0) - new TimeOnly(23, 0));
    }

    [Fact]
    public void Iso_week_year_differs_from_calendar_year()
    {
        Assert.Equal(53, ISOWeek.GetWeekOfYear(new DateTime(2027, 1, 1)));
        Assert.Equal(2026, ISOWeek.GetYear(new DateTime(2027, 1, 1)));
    }

    [Fact]
    public void DateOnly_rejects_time_specifiers() =>
        Assert.Throws<FormatException>(() => new DateOnly(2026, 3, 1).ToString("hh", CultureInfo.InvariantCulture));

    [Fact]
    public void PeriodicTimer_accepts_a_TimeProvider()
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1), TimeProvider.System);
        Assert.Equal(TimeSpan.FromSeconds(1), timer.Period);
    }
}

public class OtherTests
{
    [Fact]
    public void Custom_zone_has_a_fixed_offset()
    {
        var zone = CustomZones.Fixed("Test+5", 5);

        Assert.False(zone.SupportsDaylightSavingTime);
        Assert.Equal(17, TimeZoneInfo.ConvertTime(D.Utc(7, 1, 12), zone).Hour);
    }

    [Fact]
    public void Local_and_utc_zones_are_available()
    {
        Assert.Equal(TimeSpan.Zero, TimeZoneInfo.Utc.BaseUtcOffset);
        Assert.NotEmpty(TimeZoneInfo.Local.Id);
        Assert.NotEmpty(CustomZones.IdsWithOffset(TimeSpan.Zero));
    }

    [Theory]
    [InlineData("2026-03-01T15:00:00+03:00", 12)]
    [InlineData("2026-03-01T15:00:00Z", 15)]
    [InlineData("01.03.2026 15:00", 15)]
    public void Parsing_normalises_to_utc(string text, int hour)
    {
        var value = Parsing.ParseUtc(text);

        Assert.Equal((hour, TimeSpan.Zero), (value.Hour, value.Offset));
    }

    [Fact]
    public void Kind_is_preserved_or_relabelled()
    {
        Assert.Equal(DateTimeKind.Utc, Parsing.RoundTrip("2026-03-01T15:00:00.0000000Z").Kind);

        var plain = new DateTime(2026, 3, 1, 15, 0, 0);
        var utc = Parsing.AsUtc(plain);
        Assert.Equal((DateTimeKind.Utc, plain.Ticks), (utc.Kind, utc.Ticks));
    }

    [Fact]
    public void Calendar_helpers_know_leap_years()
    {
        Assert.Equal(new DateOnly(2028, 2, 29), CalendarFacts.EndOfMonth(new DateOnly(2028, 2, 3)));
        Assert.Equal(365, CalendarFacts.DaysLeftInYear(new DateOnly(2028, 1, 1)));
        Assert.Equal(0, CalendarFacts.DaysLeftInYear(new DateOnly(2026, 12, 31)));
    }
}
