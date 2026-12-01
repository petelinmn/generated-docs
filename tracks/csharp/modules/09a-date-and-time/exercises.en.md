---
title: "Exercises: date and time"
lang: en
track: csharp
kind: module
doc: exercises
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Exercises: date and time

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Working days

**Task:** count Monday to Friday days in `[from, to)`.

<details><summary>Hint</summary>

Walk the dates with `AddDays(1)` and check `DayOfWeek`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 1: count Monday-Friday days in [from, to).
public static class WorkCalendar
{
    public static int Workdays(DateOnly from, DateOnly to)
    {
        var count = 0;
        for (var day = from; day < to; day = day.AddDays(1))
            if (day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) count++;
        return count;
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 2. 🔴 The next run

**Task:** find the next instant of a daily run at a given local time, handling clock changes.

<details><summary>Hint</summary>

Walk the dates in the zone and check `IsInvalidTime` and `IsAmbiguousTime`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 2: the next daily run at a local time of day, as an instant.
public static class Schedule
{
    public static DateTimeOffset Next(DateTimeOffset now, TimeOnly at, TimeZoneInfo zone)
    {
        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        while (true)
        {
            var local = date.ToDateTime(at);
            if (zone.IsInvalidTime(local)) local = local.AddHours(1);
            var offset = zone.IsAmbiguousTime(local)
                ? zone.GetAmbiguousTimeOffsets(local).Max()
                : zone.GetUtcOffset(local);
            var run = new DateTimeOffset(local, offset);
            if (run > now) return run;
            date = date.AddDays(1);
        }
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 3. 🟡 A value with a lifetime

**Task:** a single-value cache with TTL, testable without waiting.

<details><summary>Hint</summary>

Keep the expiry instant and take "now" from `TimeProvider`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: a value that expires, testable through TimeProvider.
public sealed class Expiring<T>(TimeProvider clock, TimeSpan ttl, Func<T> load)
{
    private T? _value;
    private DateTimeOffset _until = DateTimeOffset.MinValue;

    public T Value
    {
        get
        {
            var now = clock.GetUtcNow();
            if (now >= _until) (_value, _until) = (load(), now + ttl);
            return _value!;
        }
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

The example is not thread-safe.

</details>
