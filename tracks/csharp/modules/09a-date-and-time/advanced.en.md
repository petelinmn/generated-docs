---
title: "Date and time: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Date and time: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Time zones and daylight saving

A wall-clock time may be **non-existent** (clocks moved forward) or **ambiguous** (moved back). In `Europe/Berlin` in 2026, 02:30 on 29 March does not exist and 02:30 on 25 October happens twice.

```csharp
public static class Zones
{
    public static DateTimeOffset ToZone(DateTimeOffset instant, string zoneId) =>
        TimeZoneInfo.ConvertTime(instant, TimeZoneInfo.FindSystemTimeZoneById(zoneId));

    public static DateTimeOffset FromLocal(DateTime wallClock, TimeZoneInfo zone)
    {
        var local = DateTime.SpecifyKind(wallClock, DateTimeKind.Unspecified);

        // Skipped hour (spring forward): move past the gap.
        if (zone.IsInvalidTime(local)) local = local.AddHours(1);

        // Repeated hour (fall back): take the earlier instant, which has the larger offset.
        var offset = zone.IsAmbiguousTime(local)
            ? zone.GetAmbiguousTimeOffsets(local).Max()
            : zone.GetUtcOffset(local);

        return new DateTimeOffset(local, offset);
    }
}
```

[Ex03_TimeZones.cs](code/Examples/Ex03_TimeZones.cs)

What to do in those cases is a domain decision; the example moves forward and takes the earlier instant. Because of the changes a day is not always 24 hours: 29 March in Berlin has 23.

## What to store

| Event | What to save |
|---|---|
| already happened (a payment, a log) | the instant in UTC |
| scheduled by local clocks (a meeting at 9:00 in Berlin) | local date and time **and the zone id** |
| a date without time | `DateOnly` |

Zone rules change. A future meeting saved only in UTC ends up at the wrong hour after a rule change.

## TimeProvider

Code calling `DateTime.UtcNow` cannot be tested without waiting. Depending on `TimeProvider` solves it: the application passes `TimeProvider.System`, tests pass their own subclass (or `FakeTimeProvider` from the `Microsoft.Extensions.TimeProvider.Testing` package).

```csharp
public sealed class Subscription(TimeProvider clock, TimeSpan length)
{
    private readonly DateTimeOffset _expires = clock.GetUtcNow() + length;

    public bool IsActive => clock.GetUtcNow() < _expires;
}

public static class Elapsed
{
    // Timestamps measure intervals; unlike subtracting UtcNow they do not read the wall clock.
    public static TimeSpan Measure(TimeProvider clock, Action action)
    {
        var start = clock.GetTimestamp();
        action();
        return clock.GetElapsedTime(start);
    }
}
```

[Ex04_TimeProvider.cs](code/Examples/Ex04_TimeProvider.cs)

`TimeProvider` also provides timers (`CreateTimer`), and `Task.Delay` overloads and a `PeriodicTimer` constructor accept it.

## Measuring durations

The difference of two `UtcNow` values breaks when the system clock is adjusted. Use `Stopwatch` or `GetTimestamp` + `GetElapsedTime`.

## Best practices

- UTC inside the system, convert to a zone at the edge, for display.
- Store the zone id as a string (`Europe/Berlin`), not an offset.
- Do not compare `DateTime` values of different `Kind`: equality looks at ticks only.

## Common mistakes

- ❌ "Add a day" with `AddHours(24)` when you need the same local time tomorrow.
- ❌ `/` and `:` in a custom format without a culture: they are culture separators, not literals.

## Related materials

- [Background jobs](../../recipes/background-jobs/overview.en.md)

## Sources

- [TimeZoneInfo](https://learn.microsoft.com/dotnet/api/system.timezoneinfo)
- [What is TimeProvider](https://learn.microsoft.com/dotnet/standard/datetime/timeprovider-overview)
