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
status: draft
updated: 2026-12-01
---

# Date and time: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`DateTime` is a tick count (1 tick = 100 ns) plus two `Kind` bits in one 64-bit value. `DateTimeOffset` is a date-time plus an offset; comparison and equality use the UTC instant, while `EqualsExact` also checks the offset. `DateOnly` is a day number, `TimeOnly` and `TimeSpan` are ticks.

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

Zone ids: since .NET 6 `FindSystemTimeZoneById` understands IANA names on Windows too when running with ICU.

## Gotchas

### DateTime equality ignores Kind

12:00 `Utc` and 12:00 `Local` are equal with `==` (there is a test).

### DateTimeOffset equality ignores the offset

`12:00+00:00 == 15:00+03:00` is `true`, `EqualsExact` is `false`.

### Leap day

`new DateOnly(2000, 2, 29).AddYears(26)` gives 28 February: decide when such a person has a birthday.

### Separators in a format

`ToString("dd/MM/yyyy")` with culture `de-DE` gives `01.03.2026`.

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

With monotonic timestamps: `Stopwatch`.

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
