---
title: "Dates, time and time zones: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Dates, time and time zones: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Arithmetic across a daylight saving change

On 29 March 2026 Berlin clocks jump from 02:00 to 03:00.

```python
berlin = ZoneInfo("Europe/Berlin")
before = datetime(2026, 3, 28, 12, 0, tzinfo=berlin)
after = before + timedelta(days=1)
print(after.isoformat())
print(after - before, after.astimezone(timezone.utc) - before.astimezone(timezone.utc))
```

```text
2026-03-29T12:00:00+02:00
1 day, 0:00:00 23:00:00
```

Arithmetic within one zone is "by the clock face": you get the same hour of the next day although 23 hours passed. If you need a real 24 hours, compute in UTC.

## Non-existent and doubled time

```python
gap = datetime(2026, 3, 29, 2, 30, tzinfo=berlin)
print(gap.isoformat(), "->", gap.astimezone(timezone.utc).astimezone(berlin).isoformat())
first = datetime(2026, 10, 25, 2, 30, tzinfo=berlin)
print(first.isoformat(), first.replace(fold=1).isoformat(), first == first.replace(fold=1))
```

```text
2026-03-29T02:30:00+01:00 -> 2026-03-29T03:30:00+02:00
2026-10-25T02:30:00+02:00 2026-10-25T02:30:00+01:00 True
```

Python does not forbid 02:30 on the spring-forward day: the value is normalized only after a round trip through UTC. In autumn 02:30 happens twice, `fold` chooses which; yet a comparison within one zone treats them as equal.

## What to store

| Case | Store |
|---|---|
| a past event | UTC |
| a future meeting "at 10:00 Berlin" | local time **and** the zone name |
| a date without time | `date` |

For future events UTC is risky: zone rules change, and an instant computed in advance may diverge from what the person meant.

## Testability

Do not call `now` inside calculations — pass the instant as an argument:

```python
def is_expired(expires_at: datetime, now: datetime) -> bool:
    return now >= expires_at
```

## Best practices

- Aware values everywhere inside the application.
- ISO 8601 with an offset in APIs and logs.
- Update `tzdata` together with dependencies.

## Common mistakes

- ❌ `replace(tzinfo=…)` to convert time → ✅ `astimezone`: `replace` only sticks a zone on.
- ❌ A fixed `timedelta(hours=1)` instead of a zone.
- ❌ A "month" as `timedelta(days=30)`.

## Comparison with other tracks

[C#](../../../csharp/modules/09a-date-and-time/overview.en.md) has a separate type `DateTimeOffset` for an instant; in Python the difference is whether one type has `tzinfo`.

## Related materials

- [Testing](../12-testing-pytest/advanced.en.md)

## Sources

- [datetime: aware and naive](https://docs.python.org/3/library/datetime.html#aware-and-naive-objects)
- [PEP 495: fold](https://peps.python.org/pep-0495/)
