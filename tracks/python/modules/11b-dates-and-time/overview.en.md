---
title: "Dates, time and time zones"
lang: en
track: python
kind: module
doc: overview
slug: 11b-dates-and-time
part: 1
levels: [1, 2, 3, 4]
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Dates, time and time zones

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The `datetime` module describes dates, moments and intervals of time, `zoneinfo` the time zones of the IANA database. Most bugs come from mixing two different things: an "instant", the same all over the world, and a "clock reading" at a particular place.

## Key ideas

- `date`, `time`, `datetime`, `timedelta` are different types.
- A naive `datetime` does not know its zone, an aware one does.
- Instants are stored in UTC, the zone is applied for display.
- A time zone is a set of rules, not an offset.
- Daylight saving changes create skipped and repeated hours.
- For exchange use ISO 8601.

## Minimal example

```python
from datetime import datetime, timezone
from zoneinfo import ZoneInfo

created = datetime(2026, 12, 29, 18, 30, tzinfo=timezone.utc)
print(created.astimezone(ZoneInfo("Europe/Berlin")))  # 2026-12-29 19:30:00+01:00
```

## When to use and when not

- ✅ The standard library covers most application tasks.
- ✅ `time.monotonic` for measuring duration.
- ❌ Your own offset tables instead of `zoneinfo`.
- ❌ `datetime.now()` without a zone for recording events.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `date`, `datetime`, `timedelta`, formatting |
| [2. Advanced](advanced.en.md) | time zones, clock changes, storage |
| [3. Expert](expert.en.md) | reference and gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn python 11b-dates-and-time level 5` |
| 6. Tests | not generated yet — `/learn python 11b-dates-and-time level 6` |

## Related materials

- Prerequisites: [02 · Types and data structures](../02-types-and-data-structures/overview.en.md)
- In other tracks: [C#: date and time](../../../csharp/modules/09a-date-and-time/overview.en.md), [JavaScript: dates](../../../javascript/modules/08-strings-numbers-dates-regex/overview.en.md)
- [08 · Time series (pandas)](../../../pandas/modules/08-time-series/overview.en.md)
