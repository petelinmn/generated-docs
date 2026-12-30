---
title: "Exercises: Dates, time and time zones"
lang: en
track: python
kind: module
doc: exercises
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Exercises: Dates, time and time zones

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Days until an event

**Task:** the number of days between two ISO dates.

**Expected result:** `7`.

<details><summary>Hint</summary>

`date.fromisoformat`, `.days`.

</details>

<details><summary>Solution</summary>

```python
from datetime import date


def days_between(start: str, end: str) -> int:
    return (date.fromisoformat(end) - date.fromisoformat(start)).days


print(days_between("2026-12-29", "2027-01-05"))  # 7
```

</details>

## 2. 🟡 Delivery date

**Task:** from the order instant and the customer's zone return the date three days later.

**Expected result:** an order at `2026-12-29T22:30Z` in Tbilisi → `2027-01-02`.

<details><summary>Hint</summary>

Convert to the zone first.

</details>

<details><summary>Solution</summary>

```python
from datetime import date, datetime, timedelta
from zoneinfo import ZoneInfo


def delivery_date(created: datetime, zone: str) -> date:
    return created.astimezone(ZoneInfo(zone)).date() + timedelta(days=3)


print(delivery_date(datetime.fromisoformat("2026-12-29T22:30:00Z"), "Asia/Tbilisi"))  # 2027-01-02
```

In Tbilisi it is already 30 December.

</details>

## 3. 🔴 Next opening

**Task:** the next moment the store opens at 09:00 local time, in UTC.

**Expected result:** `2026-03-29 07:00:00+00:00` for `2026-03-28T12:00Z` and Berlin.

<details><summary>Hint</summary>

Build the local time with `datetime.combine`.

</details>

<details><summary>Solution</summary>

```python
from datetime import datetime, time, timedelta, timezone
from zoneinfo import ZoneInfo


def next_opening(now: datetime, zone: str) -> datetime:
    local = now.astimezone(ZoneInfo(zone))
    opening = datetime.combine(local.date(), time(9), local.tzinfo)
    if opening <= local:
        opening = datetime.combine(local.date() + timedelta(days=1), time(9), local.tzinfo)
    return opening.astimezone(timezone.utc)


print(next_opening(datetime.fromisoformat("2026-03-28T12:00:00Z"), "Europe/Berlin"))
```

The next day is taken by the calendar, so the daylight saving change is accounted for.

</details>
