---
title: "Date and time"
lang: en
track: csharp
kind: module
doc: overview
slug: 09a-date-and-time
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [date-time,time-zone,datetimeoffset,time-provider,formatting]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-01
---

# Date and time

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Moments, dates, times of day, zones and durations are different things, and .NET has a type for each.

## Key ideas

- A moment is `DateTimeOffset`; a date `DateOnly`; a time of day `TimeOnly`.
- An offset is not a time zone.
- Local time can be non-existent or ambiguous.
- Machine text: format `O` and `InvariantCulture`.
- Testable code gets time from `TimeProvider`.

## Minimal example

```csharp
DateTimeOffset now = DateTimeOffset.UtcNow;
DateOnly today = DateOnly.FromDateTime(now.UtcDateTime);
TimeSpan left = now.AddDays(30) - now;
```

## When to use and when not

- ✅ Built-in types suffice for most applications.
- ❌ For complex calendar logic look at NodaTime.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | choosing a type, arithmetic, formats |
| [2. Advanced](advanced.en.md) | zones, daylight saving, what to store, `TimeProvider` |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Types.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- [Globalization and localization](../09b-globalization-and-localization/overview.en.md)
- Prerequisites: [types and variables](../02-types-and-variables/overview.en.md)
- Alongside: [testing](../16-testing-unit/overview.en.md), [background jobs](../../recipes/background-jobs/overview.en.md)
- Strings and text: [02a · Strings and text in .NET](../02a-strings-and-text/overview.en.md) — comparison, cultures, Unicode, encodings, formatting, regular expressions
- Async: [10a · .NET async catalog](../10a-async-catalog/overview.en.md)
