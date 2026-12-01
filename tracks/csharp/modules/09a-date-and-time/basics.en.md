---
title: "Date and time: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 09a-date-and-time
part: 1
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Date and time: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [types and variables](../02-types-and-variables/basics.en.md) · **Time:** ~1.5 h

## Which type to take

| What you need | Type |
|---|---|
| a moment in time (when it happened) | `DateTimeOffset` |
| a calendar date without time (a birthday) | `DateOnly` |
| a time of day without date (we open at 9:00) | `TimeOnly` |
| a duration | `TimeSpan` |
| a time zone | `TimeZoneInfo` |
| date and time with no zone, older APIs | `DateTime` |

`DateTimeOffset` stores a local date and time **and the offset from UTC**, so it identifies a moment unambiguously. `DateTime` only carries a `Kind` flag (`Utc`, `Local`, `Unspecified`) that is easy to forget.

`DateTimeOffset` is not a time zone: `+01:00` does not say whether summer will be `+02:00`.

```csharp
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
```

[Ex01_Types.cs](code/Examples/Ex01_Types.cs)

## Arithmetic

- All these types are immutable: `date.AddDays(1)` returns a new value.
- The difference of two moments is a `TimeSpan`.
- `TimeSpan.Days`/`Hours` are **components** of the duration, `TotalDays`/`TotalHours` are the whole of it. For 36 hours `Days` is 1, `Hours` is 12 and `TotalDays` is 1.5.
- `AddMonths` clamps to the end of the month: 31 January + 1 month − 1 month gives 28 January.

## Text

For machines (APIs, files, logs) use format `O` with `CultureInfo.InvariantCulture`. For people use the user's culture.

```csharp
public static class Iso
{
    public static string Write(DateTimeOffset value) => value.ToString("O", CultureInfo.InvariantCulture);

    // ParseExact rejects anything that is not exactly the agreed format.
    public static bool TryRead(string text, out DateTimeOffset value) =>
        DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
}
```

[Ex02_Formatting.cs](code/Examples/Ex02_Formatting.cs)

## Beginner mistakes

- ❌ `DateTime.Now` for storage → ✅ `DateTimeOffset.UtcNow`.
- ❌ `Parse` without a culture: the result depends on machine settings.
- ❌ A birthday as `DateTime`: a zone change may shift the date.

## Related materials

- [Types and variables](../02-types-and-variables/overview.en.md)

## Sources

- [Choose between DateTime, DateOnly, DateTimeOffset, TimeSpan, TimeOnly, and TimeZoneInfo](https://learn.microsoft.com/dotnet/standard/datetime/choosing-between-datetime)
- [Standard date and time format strings](https://learn.microsoft.com/dotnet/standard/base-types/standard-date-and-time-format-strings)
