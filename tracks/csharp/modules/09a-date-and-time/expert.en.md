---
title: "Date and time: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Date and time: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`DateTime` is a tick count (1 tick = 100 ns) plus a `Kind` flag. `DateTimeOffset` is a date-time plus an offset; comparison and equality use the UTC instant, while `EqualsExact` also checks the offset. `DateOnly` is a day number, `TimeOnly` and `TimeSpan` are ticks.

## Reference

| Operation | API |
|---|---|
| now | `DateTimeOffset.UtcNow`, `TimeProvider.GetUtcNow()` |
| Unix time | `ToUnixTimeSeconds`, `ToUnixTimeMilliseconds`, `FromUnixTimeSeconds` |
| another offset | `ToOffset`, `ToUniversalTime` |
| another zone | `TimeZoneInfo.ConvertTime`, `FindSystemTimeZoneById` |
| transition checks | `IsInvalidTime`, `IsAmbiguousTime`, `GetAmbiguousTimeOffsets`, `IsDaylightSavingTime` |
| date + time | `DateOnly.ToDateTime(TimeOnly)`, `DateOnly.FromDateTime` |
| range within a day | `TimeOnly.IsBetween` (start inclusive, end exclusive; may cross midnight) |
| measuring | `Stopwatch.GetTimestamp`, `Stopwatch.GetElapsedTime`, `TimeProvider.GetElapsedTime` |

| Format | Result |
|---|---|
| `O` | round-trip, 7 fraction digits, offset |
| `R` | RFC1123; a `DateTime` value is not converted to UTC for you |
| `s` | sortable, no zone |
| `d`, `D`, `t`, `T`, `g`, `G` | short and long culture forms |

Zone ids: since .NET 6 `FindSystemTimeZoneById` understands IANA names on Windows too, unless NLS mode or globalization invariant mode is enabled. `TimeZoneInfo.TryConvertIanaIdToWindowsId` translates an id.

| Specifier | Meaning |
|---|---|
| `yyyy`, `MM`, `dd` | year, month, day |
| `HH` / `hh` + `tt` | hours 0–23 / 1–12 with AM/PM |
| `mm`, `ss`, `fff` | minutes, seconds, fraction |
| `zzz`, `K` | offset; `K` follows `Kind` |
| `ddd`, `MMMM` | culture-specific names |

| More API | Purpose |
|---|---|
| `DateTimeStyles.AssumeUniversal` | treat text without an offset as UTC |
| `DateOnly.DayNumber` | difference of dates in days |
| `ISOWeek.GetWeekOfYear`, `GetYear` | ISO 8601 week number and week year |
| `TimeZoneInfo.ConvertTimeToUtc` | local time to UTC |
| `TimeProvider.CreateTimer`, `Task.Delay`, `Task.WaitAsync`, `CancellationTokenSource`, `PeriodicTimer` | timers and waits with controllable time |

## Gotchas

### DateTime equality ignores Kind

12:00 `Utc` and 12:00 `Local` are equal with `==` (there is a test).

### DateTimeOffset equality ignores the offset

`12:00+00:00 == 15:00+03:00` is `true`, `EqualsExact` is `false`.

### Leap day

`new DateOnly(2000, 2, 29).AddYears(26)` gives 28 February: decide when such a person has a birthday.

### Separators in a format

`ToString("dd/MM/yyyy")` with culture `de-DE` gives `01.03.2026`.

### Exceptions, wrapping and weeks

```csharp
new DateTimeOffset(DateTime.UtcNow, TimeSpan.FromHours(1));      // ArgumentException
new DateTimeOffset(DateTime.MinValue, TimeSpan.FromHours(1));    // ArgumentOutOfRangeException

var span = TimeSpan.FromMinutes(-90);                            // Hours = -1, Minutes = -30
new TimeOnly(23, 0).AddHours(2);                                 // 01:00, wraps silently
var diff = new TimeOnly(1, 0) - new TimeOnly(23, 0);             // 02:00:00, never negative

ISOWeek.GetWeekOfYear(new DateTime(2027, 1, 1));                 // 53 (of ISO year 2026)
```

The offset must agree with `Kind`, and the UTC instant must fit the range. `ConvertTimeToUtc` also throws `ArgumentException` for a non-existent local time. Verified by [ReferenceFactsTests](code/Tests/Tests.cs).

### The R format

`R` on a `DateTimeOffset` converts to UTC, while on a `DateTime` it prints the same digits labelled `GMT` even if the time is local. `DateOnly.ToString("hh")` throws `FormatException`.

## Zone catalogue and custom zones

`TimeZoneInfo.Local` is the machine zone, `Utc` is UTC, `GetSystemTimeZones` lists those the system knows. `CreateCustomTimeZone` builds your own:

```csharp
public static class CustomZones
{
    // A fixed zone without daylight saving: independent of the machine's zone database.
    public static TimeZoneInfo Fixed(string id, int hours) =>
        TimeZoneInfo.CreateCustomTimeZone(id, TimeSpan.FromHours(hours), id, id);

    public static IReadOnlyList<string> IdsWithOffset(TimeSpan baseOffset) =>
        [.. TimeZoneInfo.GetSystemTimeZones().Where(z => z.BaseUtcOffset == baseOffset).Select(z => z.Id)];
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

The set of system zones depends on the machine, so do not rely on a particular list. A zone from this overload has no daylight saving and is handy in tests. On a server `Local` is the server's zone, not the user's.

## Strict parsing and DateTimeStyles

`ParseExact` accepts a list of allowed formats:

```csharp
public static class Parsing
{
    // Several accepted formats; text without an offset is treated as UTC.
    public static DateTimeOffset ParseUtc(string text) => DateTimeOffset.ParseExact(
        text,
        ["yyyy-MM-dd'T'HH:mm:ssK", "dd.MM.yyyy HH:mm"],
        CultureInfo.InvariantCulture,
        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);

    public static DateTime RoundTrip(string text) =>
        DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    // Relabels the value; the clock reading does not change.
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

`AssumeUniversal` applies to text without an offset, `AdjustToUniversal` converts the result to UTC, `RoundtripKind` preserves `Kind`. `SpecifyKind` only relabels and does not convert: use it when you know which zone the value was written in.

## Calendar calculations

End of month and days left in the year:

```csharp
public static class CalendarFacts
{
    public static DateOnly EndOfMonth(DateOnly date) =>
        new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

    public static int DaysLeftInYear(DateOnly date) =>
        (DateTime.IsLeapYear(date.Year) ? 366 : 365) - date.DayOfYear;
}
```

[Ex05_Other.cs](code/Examples/Ex05_Other.cs)

Do not hard-code 28 or 365: `DaysInMonth` and `IsLeapYear` handle leap years.

## Trade-offs and alternatives

The NodaTime library has distinct types for instant, local time and zone, so mixing them does not compile. The price is a dependency and conversions at the edges. For most applications `DateTimeOffset`, `DateOnly` and `TimeZoneInfo` are enough.

## Interview questions

**1. `DateTime` or `DateTimeOffset`?**

<details><summary>Answer</summary>

For a moment, `DateTimeOffset`: it is unambiguous.

</details>

**2. Trick: does `DateTimeOffset` store a time zone?**

<details><summary>Answer</summary>

No, only an offset.

</details>

**3. How do you store a future meeting?**

<details><summary>Answer</summary>

Local date-time and the zone id.

</details>

**4. Does a day always have 24 hours?**

<details><summary>Answer</summary>

No: transitions change its length.

</details>

**5. `Days` versus `TotalDays`?**

<details><summary>Answer</summary>

A component versus the whole duration.

</details>

**6. How do you test time-dependent code?**

<details><summary>Answer</summary>

Inject `TimeProvider`.

</details>

**7. How do you measure a duration?**

<details><summary>Answer</summary>

With timer timestamps: `Stopwatch`, not a difference of system time.

</details>

**8. When is `a.AddMonths(1).AddMonths(-1) != a`?**

<details><summary>Answer</summary>

When the result is clamped to the end of a shorter month.

</details>

**9. What about a non-existent local time?**

<details><summary>Answer</summary>

Define a domain rule: shift it or reject it.

</details>

**10. Why `InvariantCulture`?**

<details><summary>Answer</summary>

So the text does not depend on machine settings.

</details>

## Cheat sheet

- Moment: `DateTimeOffset`; date: `DateOnly`; time of day: `TimeOnly`.
- Machine text: `O` + invariant.
- The future by local clocks: with the zone.
- Time in code: through `TimeProvider`.

## Related materials

- [Testing](../16-testing-unit/overview.en.md)

## Sources

- [DateTimeOffset](https://learn.microsoft.com/dotnet/api/system.datetimeoffset)
- [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)
- [Custom date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings)
- [TimeZoneInfo.CreateCustomTimeZone](https://learn.microsoft.com/dotnet/api/system.timezoneinfo.createcustomtimezone)
- [DateTimeStyles](https://learn.microsoft.com/dotnet/api/system.globalization.datetimestyles)
