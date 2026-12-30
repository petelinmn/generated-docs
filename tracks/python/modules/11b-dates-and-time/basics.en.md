---
title: "Dates, time and time zones: basics"
lang: en
track: python
kind: module
doc: basics
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Dates, time and time zones: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [functions and modules](../03-control-flow-and-functions/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The store records the time of an order and promises delivery "in three days". Customers live in different zones. By the end you can create dates, compute intervals, parse and format strings and convert time between zones.

## Preparation

The standard library. Windows has no system time zone database, so a package is needed: `pip install tzdata`. Without it `ZoneInfo("Europe/Berlin")` ends with an error:

```text
zoneinfo._common.ZoneInfoNotFoundError: 'No time zone found with key Europe/Berlin'
```

## The model: an instant and a clock face

A call started at one instant for everyone, while clocks in Berlin and Tbilisi show different things. An aware `datetime` is an instant (with a note of which clock face to read it on). A naive one is only the position of the hands, without a city.

```mermaid
flowchart LR
  U["instant in UTC"] --> B["Europe/Berlin 19:30"]
  U --> T["Asia/Tbilisi 22:30"]
  U --> N["America/New_York 13:30"]
```

## Dates and intervals

```python
from datetime import date, datetime, timedelta, timezone

order = datetime(2026, 12, 29, 18, 30, tzinfo=timezone.utc)
print(order.isoformat())
print(datetime.fromisoformat("2026-12-29T18:30:00Z"))
print(order + timedelta(days=3))
print(date(2027, 1, 5) - date(2026, 12, 29))
print(order.strftime("%d.%m.%Y %H:%M"), datetime.strptime("29.12.2026", "%d.%m.%Y").date())
```

```text
2026-12-29T18:30:00+00:00
2026-12-29 18:30:00+00:00
2027-01-01 18:30:00+00:00
7 days, 0:00:00
29.12.2026 18:30 2026-12-29
```

Walkthrough: the difference of dates is a `timedelta`; `fromisoformat` understands the `Z` suffix (since Python 3.11); `strftime` formats and `strptime` parses with the same set of codes.

## Zones

```python
from zoneinfo import ZoneInfo

utc = datetime(2026, 12, 29, 18, 30, tzinfo=timezone.utc)
for zone in ("Europe/Berlin", "Asia/Tbilisi", "America/New_York"):
    local = utc.astimezone(ZoneInfo(zone))
    print(f"{zone}: {local:%H:%M %Z %z}")
```

```text
Europe/Berlin: 19:30 CET +0100
Asia/Tbilisi: 22:30 +04 +0400
America/New_York: 13:30 EST -0500
```

`astimezone` does not change the instant, only its representation.

## Naive and aware

```python
naive = datetime(2026, 12, 29, 18, 30)
try:
    print(order - naive)
except TypeError as error:
    print("TypeError:", error)
print(naive == order)
```

```text
TypeError: can't subtract offset-naive and offset-aware datetimes
False
```

Subtraction is forbidden, while an equality comparison silently gives `False`.

## When to use

| What | Type |
|---|---|
| birthday, expiry date | `date` |
| when an event happened | aware `datetime` in UTC |
| "the store opens at 9:00" | `time` + zone name |
| how long an operation took | `time.monotonic()` / `perf_counter()` |

## Try it yourself

<details>
<summary>Add one day to <code>date(2026, 12, 31)</code>.</summary>

`2027-01-01`: arithmetic follows the calendar.

</details>

<details>
<summary>Print the Berlin zone for a date in July.</summary>

`CEST +0200`: the offset depends on the date.

</details>

## Beginner mistakes

- ❌ `datetime.utcnow()` → ✅ `datetime.now(timezone.utc)`: the first returns a naive value and is deprecated.
- ❌ Storing "19:30" without a zone.
- ❌ Confusing `%m` and `%M`: month and minutes.

## Summary

- Distinguish an instant from local time.
- UTC inside, zones at the edges.
- Install `tzdata` on Windows.

**Next:** skipped and doubled hours — in [advanced theory](advanced.en.md).

## Related materials

- [Files and I/O](../11-files-and-io/basics.en.md)

## Sources

- [datetime](https://docs.python.org/3/library/datetime.html)
- [zoneinfo](https://docs.python.org/3/library/zoneinfo.html)
