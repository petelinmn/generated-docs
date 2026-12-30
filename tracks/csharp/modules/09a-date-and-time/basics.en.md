---
title: "Date and time: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Date and time: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [types and variables](../02-types-and-variables/basics.en.md), [strings and text](../02a-strings-and-text/basics.en.md) · **Time:** ~2 h

## What this module is about

Date and time look like a simple topic until a program reaches users in different countries. Then it turns out that "now" differs for everyone, that in March one hour vanishes and in October it repeats, that some read the date `03/04/2026` as March 4 and others as April 3, and that a birthday somehow shifts by a day. .NET has a set of types for this, each responsible for its own task. The module explains which type to choose, how to compute with dates and how to write them as text so that data is not distorted.

The module answers these questions:

1. **Which type to choose**: a moment, a calendar date, a time of day or a duration.
2. **How `DateTimeOffset` differs from `DateTime`** and why `DateTime` is easy to get wrong.
3. **How to compute**: the difference of moments, parts versus the total duration, shifting by a month.
4. **How to write and read dates as text** for machines and for people.
5. **How to get the current time** so that the code can be checked by a test.

After the module you can choose a type for any date in data, avoid losing information on saving and write testable code that depends on time. Time zones and daylight saving are covered in [advanced](advanced.en.md).

## Preparation

A .NET SDK is needed ([module 01](../01-dotnet-platform/basics.en.md)). Create a console project (`dotnet new console -o DateDemo`) and add three files from [code/Examples/](code/Examples/) to it: `Ex01_Types.cs`, `Ex02_Formatting.cs` and `Ex04_TimeProvider.cs`. The module's tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The code below is shown as files; `Program.cs` collects the calls, and the output is given after each part. If the machine has other regional settings, the lines of `dotnet run` with localized output (the last example of the "Text" section) may differ; the rest does not, since the format is set explicitly wherever it matters.

## Four questions about any date

An analogy: an answer to the question "when". The phrase "a meeting at 15:00" without a day and a city defines nothing. "A meeting on March 1 at 15:00 Moscow time" defines a moment. "A meeting every day at 9:00" is a schedule, not a moment. "Five hours" is a duration. .NET has its own type for each of the four questions, and they cannot be substituted for one another without loss.

```mermaid
flowchart TD
    Q["What must be stored?"] --> A{"Is it a moment<br/>on the world timeline?"}
    A -- yes --> M["DateTimeOffset<br/>(or DateTime with Kind=Utc)"]
    A -- no --> B{"A date<br/>without time?"}
    B -- yes --> D["DateOnly"]
    B -- no --> C{"A time of day<br/>without a date?"}
    C -- yes --> T["TimeOnly"]
    C -- no --> L{"A duration?"}
    L -- yes --> S["TimeSpan"]
```

| What is needed | Type | Example |
|---|---|---|
| a moment in time (when it happened) | `DateTimeOffset` | the creation time of an order |
| a calendar date without time | `DateOnly` | a birthday, a contract deadline |
| a time of day without a date | `TimeOnly` | "we open at 9:00" |
| a duration | `TimeSpan` | a timeout, a running time |
| a time zone | `TimeZoneInfo` | the user's zone |
| date and time without a zone, old APIs | `DateTime` | values from old libraries |

`DateTimeOffset` stores local date and time **and the offset from UTC**, so it defines a moment unambiguously. An offset is not a time zone: `+01:00` does not say whether it will be `+02:00` in summer (zones are covered in [advanced](advanced.en.md)). The file `Ex01_Types.cs`:

```csharp
// Example: which type to use for a moment, a date, a time of day and a duration.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Types"
namespace Examples;

#region types
public static class Moments
{
    // The same instant written with two offsets compares as equal.
    public static bool SameInstant(DateTimeOffset a, DateTimeOffset b) => a == b;

    public static int AgeInYears(DateOnly birth, DateOnly today)
    {
        var age = today.Year - birth.Year;
        return birth.AddYears(age) > today ? age - 1 : age;
    }

    // TimeOnly ranges may cross midnight.
    public static bool IsNightShift(TimeOnly now) => now.IsBetween(new TimeOnly(22, 0), new TimeOnly(6, 0));
}
#endregion
```

A part of `Program.cs`:

```csharp
using Examples;

var moscow = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(3));
var utc = new DateTimeOffset(2026, 3, 1, 9, 0, 0, TimeSpan.Zero);
Console.WriteLine($"same instant: {Moments.SameInstant(moscow, utc)}, same offset: {moscow.Offset == utc.Offset}");
Console.WriteLine($"age before birthday: {Moments.AgeInYears(new DateOnly(1990, 6, 15), new DateOnly(2026, 6, 14))}");
Console.WriteLine($"age on birthday: {Moments.AgeInYears(new DateOnly(1990, 6, 15), new DateOnly(2026, 6, 15))}");
Console.WriteLine($"night shift: 23:30 {Moments.IsNightShift(new TimeOnly(23, 30))}, 03:00 {Moments.IsNightShift(new TimeOnly(3, 0))}, 12:00 {Moments.IsNightShift(new TimeOnly(12, 0))}");
```

```text
same instant: True, same offset: False
age before birthday: 35
age on birthday: 36
night shift: 23:30 True, 03:00 True, 12:00 False
```

Walk-through:

- `same instant: True, same offset: False`: 12:00 with the offset `+03:00` and 09:00 with `+00:00` are written differently but are the same moment, and `==` recognizes it. `DateTimeOffset` compares moments, not records.
- The age is computed through `DateOnly`: the birthday is June 15, so on June 14 the person is still 35 and on June 15 already 36. If a birthday is stored as a `DateTime` with a time, conversion to another time zone can shift the date by a day; `DateOnly` has no time and no zone, so there is nothing to shift.
- The interval `TimeOnly.IsBetween` can cross midnight: a shift from 22:00 to 06:00 includes both 23:30 and 03:00 and excludes noon.

## DateTime and its Kind field

`DateTime` is the oldest type, and a trap is hidden in it: it stores a number and a flag `Kind` (`Utc`, `Local` or `Unspecified`) that is easy to lose. Values with different `Kind` are compared as plain numbers:

```csharp
var asLocal = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Local);
var asUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
Console.WriteLine($"kinds: {asLocal.Kind}, {asUtc.Kind}; equal: {asLocal == asUtc}");
```

```text
kinds: Local, Utc; equal: True
```

Two values that may in fact differ by several hours turned out "equal": the comparison ignores `Kind`. `DateTimeOffset` keeps the offset next to the value and protects from such a mistake. So take `DateTimeOffset` for moments and leave `DateTime` for APIs that require it.

## Arithmetic

- All types are immutable: `date.AddDays(1)` returns a new value and the original stays as it was.
- The difference of two moments is a `TimeSpan`.
- A `TimeSpan` has parts (`Days`, `Hours`) and a total duration (`TotalDays`, `TotalHours`). These are different things.
- `AddMonths` clips to the end of the month.

```csharp
var length = TimeSpan.FromHours(36);
Console.WriteLine($"Days {length.Days}, Hours {length.Hours}, TotalDays {length.TotalDays}, TotalHours {length.TotalHours}");
var d = new DateOnly(2026, 1, 31);
Console.WriteLine($"{d.AddMonths(1):yyyy-MM-dd}, back: {d.AddMonths(1).AddMonths(-1):yyyy-MM-dd}");
var from = new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero);
var to = new DateTimeOffset(2026, 3, 2, 22, 0, 0, TimeSpan.Zero);
Console.WriteLine(to - from);
```

```text
Days 1, Hours 12, TotalDays 1.5, TotalHours 36
2026-02-28, back: 2026-01-28
1.12:00:00
```

Walk-through:

- 36 hours is `1` day and `12` hours (parts), but `TotalDays` is `1.5` and `TotalHours` is `36` (the whole duration). For "how many hours in total" take `Total...`; `Hours` returns only the remainder after the days.
- January 31 plus a month is February 28 (the month is shorter), and minus a month returns January 28. Shifting by a month is irreversible: the operation does not remember that the original was the 31st.
- The difference of moments `to - from` is a `TimeSpan` `1.12:00:00` (the format `days.hours:minutes:seconds`).

## Text: for machines and for people

A date in text plays two roles, and they need different rules.

- **For machines** (APIs, files, logs, databases) use the format `O` (round-trip, ISO 8601) and `CultureInfo.InvariantCulture`: it is unambiguous and independent of the computer's settings.
- **For people** use the user's culture: "воскресенье, 1 марта 2026 г." or "Sunday, March 1, 2026".

The file `Ex02_Formatting.cs`:

```csharp
// Example: machine-readable text is round-trip format plus invariant culture.
// Module: csharp/09a-date-and-time (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Format"
using System.Globalization;

namespace Examples;

#region format
public static class Iso
{
    public static string Write(DateTimeOffset value) => value.ToString("O", CultureInfo.InvariantCulture);

    // ParseExact rejects anything that is not exactly the agreed format.
    public static bool TryRead(string text, out DateTimeOffset value) =>
        DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
}
#endregion
```

```csharp
using System.Globalization;
using Examples;

var moscow = new DateTimeOffset(2026, 3, 1, 12, 0, 0, TimeSpan.FromHours(3));
Console.WriteLine(Iso.Write(moscow));
Console.WriteLine(Iso.TryRead("2026-03-01T12:00:00.0000000+03:00", out var parsed) + " " + parsed.ToString("O", CultureInfo.InvariantCulture));
Console.WriteLine(Iso.TryRead("01.03.2026 12:00", out _));
Console.WriteLine(DateTime.Parse("03/04/2026", new CultureInfo("en-US")).ToString("yyyy-MM-dd"));
Console.WriteLine(DateTime.Parse("03/04/2026", new CultureInfo("ru-RU")).ToString("yyyy-MM-dd"));
Console.WriteLine(new DateTime(2026, 3, 1).ToString("D", new CultureInfo("ru-RU")));
Console.WriteLine(new DateTime(2026, 3, 1).ToString("D", new CultureInfo("en-US")));
```

```text
2026-03-01T12:00:00.0000000+03:00
True 2026-03-01T12:00:00.0000000+03:00
False
2026-03-04
2026-04-03
воскресенье, 1 марта 2026 г.
Sunday, March 1, 2026
```

Walk-through:

- `Iso.Write` gives `2026-03-01T12:00:00.0000000+03:00`: date, time and offset in one unambiguous string. `Iso.TryRead` reads it back and gets the same moment.
- `ParseExact` rejects everything that does not match the agreed format: `01.03.2026 12:00` gave `False`. The strictness is needed: accepting "roughly fitting" text is more dangerous than rejecting it.
- The same string `03/04/2026` is read with the culture `en-US` as March 4 (`2026-03-04`) and with `ru-RU` as April 3 (`2026-04-03`). `Parse` without an explicit culture uses the machine's settings, and data on different servers is read differently. For machine data always set the culture explicitly.
- Output for a person (`D`, the long date) depends on the culture: in Russian the day and month names are Russian, in English they are English.

## The current time and TimeProvider

How to get "now": `DateTimeOffset.UtcNow` returns the current moment in UTC (offset `00:00:00`). A direct call in code complicates tests: the result depends on when the test runs. Since .NET 8 there is the abstraction `TimeProvider`: a class receives the clock through its constructor; in production code this is `TimeProvider.System`, in a test a controllable clock. The file `Ex04_TimeProvider.cs`:

```csharp
// Example: depend on TimeProvider so that time can be controlled in tests.
// Module: csharp/09a-date-and-time (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Clock"
namespace Examples;

#region provider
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
#endregion
```

```csharp
using Examples;

var clock = new ManualClock(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
var sub = new Subscription(clock, TimeSpan.FromDays(30));
Console.WriteLine($"day 0: {sub.IsActive}");
clock.Now = clock.Now.AddDays(31);
Console.WriteLine($"day 31: {sub.IsActive}");
Console.WriteLine($"UtcNow offset: {DateTimeOffset.UtcNow.Offset}");

sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
```

```text
day 0: True
day 31: False
UtcNow offset: 00:00:00
```

A 30-day subscription is active on the first day and inactive on the 31st: the test controls the time without waiting and without replacing the system clock. The class `ManualClock` is a successor of `TimeProvider` with an overridden `GetUtcNow`. To measure intervals the method `Elapsed.Measure` takes timestamps (`GetTimestamp`/`GetElapsedTime`): they do not depend on clock changes, unlike subtracting two `UtcNow` values. A ready-made controllable clock for tests exists in the package `Microsoft.Extensions.TimeProvider.Testing` (`FakeTimeProvider`).

## When to use

| Scenario | What to take |
|---|---|
| The creation time of a record, an event in a log | `DateTimeOffset.UtcNow` through `TimeProvider` |
| A birthday, a contract date, a "until date" deadline | `DateOnly` |
| A working schedule ("from 9:00 to 18:00") | `TimeOnly` |
| A timeout, the duration of an operation | `TimeSpan` |
| Exchange between systems (JSON, a database, an API) | format `O` + `InvariantCulture` |
| Showing to a user | formatting by their culture |
| An old API requires `DateTime` | `DateTime` with an explicit `Kind` (preferably `Utc`) |

| Criterion | `DateTimeOffset` | `DateTime` | `DateOnly` / `TimeOnly` |
|---|---|---|---|
| Defines a moment | yes (offset inside) | no, depends on `Kind` | no, calendar values |
| Protects from zone mix-ups | yes | weakly | not needed |
| Stores a date without time | no | no (a time is always there) | yes |
| Comparing different zones | by moment | ignores `Kind` | not applicable |
| What for | events, timestamps | old APIs | birthdays, schedules |

Analogues in other languages: in [Python](../../../python/overview.en.md) `datetime` is "naive" (no zone) or "aware", the same fork as `DateTime` and `DateTimeOffset`; in Java the `java.time` package separates `Instant`, `LocalDate`, `LocalTime` and `Duration` almost like .NET does.

## Try it yourself

<details>
<summary>1. What does <code>Moments.AgeInYears</code> return for a birth on February 29, 2000 and a "today" of February 28, 2026?</summary>

`26`. `birth.AddYears(26)` for February 29 in the non-leap year 2026 gives February 28, which is not later than "today", so the age is not decreased (a run result). This is how people born on February 29 "grow up" on February 28.

</details>

<details>
<summary>2. What does <code>Iso.TryRead("2026-03-01T12:00:00", ...)</code> return for a string without an offset, and what for a record ending with <code>Z</code>?</summary>

`False` for the string without an offset: the format `O` requires an offset, and `ParseExact` is strict. The record `2026-03-01T12:00:00.0000000Z` is read (`True`) with the offset `00:00:00`: the letter `Z` means UTC.

</details>

<details>
<summary>3. What happens if the clock is not moved in the subscription test?</summary>

`IsActive` stays `True`: `ManualClock` returns exactly the time set in it. Time "passes" only when the test moves it.

</details>

## Common beginner mistakes

- ❌ `DateTime.Now` for storage → ✅ `DateTimeOffset.UtcNow`: local time is ambiguous.
- ❌ `Parse` without a culture → ✅ `ParseExact` with `InvariantCulture` for machine data.
- ❌ A birthday as `DateTime` → ✅ `DateOnly`: a zone shift does not change the date.
- ❌ `Hours` instead of `TotalHours` for a duration → ✅ parts are a remainder after the days.
- ❌ A direct `UtcNow` in business logic → ✅ `TimeProvider` through the constructor.
- ❌ Compare `DateTime` values of different `Kind` → ✅ convert to one moment type.

## Summary

- Each "when" question has its own type: a moment is `DateTimeOffset`, a date `DateOnly`, a time of day `TimeOnly`, a duration `TimeSpan`.
- `DateTimeOffset` stores the offset and defines a moment unambiguously; `DateTime` depends on `Kind`, which is easy to lose.
- Types are immutable; `AddMonths` clips to the end of the month; the parts of a `TimeSpan` are a remainder, the whole duration is `Total...`.
- Machine text is format `O` and `InvariantCulture`; for people, the user's culture.
- `TimeProvider` makes code that depends on time testable.

**Next:** the offset `+03:00` is not yet a time zone. How to convert time between zones and what happens at the daylight saving change is in [advanced](advanced.en.md); after it the roadmap continues with [10 · Async/await](../10-async-await/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): time zones, daylight saving, `TimeProvider`
- Before: [02 · Types and variables](../02-types-and-variables/basics.en.md), [02a · Strings and text](../02a-strings-and-text/basics.en.md)
- Next module: [10 · Async/await](../10-async-await/basics.en.md)
- [Python](../../../python/overview.en.md)

## Sources

- [Choose between DateTime, DateOnly, DateTimeOffset, TimeSpan, TimeOnly, and TimeZoneInfo](https://learn.microsoft.com/dotnet/standard/datetime/choosing-between-datetime)
- [Standard date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-date-and-time-format-strings)
- [TimeProvider](https://learn.microsoft.com/dotnet/api/system.timeprovider)
