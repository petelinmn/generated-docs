---
title: "Dates, time and time zones: expert"
lang: en
track: python
kind: module
doc: expert
slug: 11b-dates-and-time
part: 1
tags: [python, datetime, timezones, zoneinfo]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Dates, time and time zones: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A `datetime` stores calendar fields and a reference to a `tzinfo` object; the offset is computed on demand by calling `utcoffset()`. `ZoneInfo` reads TZif files from the system or from the `tzdata` package and caches instances by key.

## Reference

| Type or function | Purpose |
|---|---|
| `date`, `time`, `datetime` | calendar and clock |
| `timedelta` | days, seconds, microseconds |
| `timezone.utc`, `datetime.UTC` | UTC (the second name since 3.11) |
| `timezone(timedelta(hours=4))` | a fixed offset |
| `ZoneInfo(key)`, `available_timezones()` | IANA zones |
| `timestamp()`, `fromtimestamp(ts, tz)` | POSIX time |
| `isoformat`, `fromisoformat` | ISO 8601 |
| `strftime`, `strptime` | a custom format |
| `combine`, `replace`, `weekday`, `isocalendar` | assembly and fields |

## Gotchas

### `.seconds` is not the duration

```python
print(timedelta(seconds=-1), timedelta(seconds=-1).seconds, timedelta(seconds=-1).total_seconds())
print(timedelta(days=1, seconds=5).seconds)
```

```text
-1 day, 23:59:59 86399 -1.0
5
```

`.seconds` is one of three internal fields. For a duration there is `total_seconds()`.

### End of month

```python
date(2026, 1, 31).replace(month=2)  # ValueError: day is out of range for month
```

### `replace` versus `astimezone`

`replace(tzinfo=tz)` keeps the same digits and changes the instant; `astimezone` keeps the instant.

### A naive `timestamp()`

A naive value is treated as the machine's local time: the result differs between a server and a laptop.

## Code review example

```python
def delivery_date(created: str) -> str:
    return str(datetime.strptime(created, "%Y-%m-%d %H:%M") + timedelta(days=3))
```

Comments: naive time; a custom format instead of ISO; a string as the result; "three days" means the customer's calendar days.

```python
def delivery_date(created: datetime, zone: ZoneInfo) -> date:
    return created.astimezone(zone).date() + timedelta(days=3)
```

## Code review checklist

- [ ] No naive `now()` and `utcnow()`.
- [ ] The zone is given by name, not by offset.
- [ ] Durations use `total_seconds()` or a monotonic clock.
- [ ] Calculations receive "now" as an argument.
- [ ] Future events store the zone.
- [ ] `tzdata` is accounted for on Windows and in minimal images.

## Trade-offs and alternatives

The standard library allows mixing naive and aware values. The third-party `whenever` and `pendulum` introduce stricter types, `python-dateutil` gives lenient parsing and recurrence rules.

## Interview questions

**1. How does aware differ from naive?**

<details><summary>Answer</summary>

By having zone information.

</details>

**2. Why UTC?**

<details><summary>Answer</summary>

No clock changes, instants are comparable.

</details>

**3. When is UTC not enough?**

<details><summary>Answer</summary>

Future local events.

</details>

**4. What is `fold`?**

<details><summary>Answer</summary>

The choice of one of two repeated hours.

</details>

**5. Are an offset and a zone the same?**

<details><summary>Answer</summary>

No: a zone is rules that give the offset for a date.

</details>

**6. What do you measure duration with?**

<details><summary>Answer</summary>

A monotonic clock.

</details>

**7. What is wrong with `utcnow()`?**

<details><summary>Answer</summary>

It returns a naive value.

</details>

**8. Why `tzdata`?**

<details><summary>Answer</summary>

The zone database where the system has none.

</details>

**9. What is `timedelta.seconds`?**

<details><summary>Answer</summary>

The remaining seconds within a day.

</details>

**10. How do you add a month?**

<details><summary>Answer</summary>

With an explicit rule or `dateutil.relativedelta`.

</details>

## Cheat sheet

- `now(timezone.utc)`.
- `astimezone`, not `replace`.
- `total_seconds()`.

## Related materials

- [Databases](../20-databases/expert.en.md)

## Sources

- [datetime reference](https://docs.python.org/3/library/datetime.html)
- [IANA Time Zone Database](https://www.iana.org/time-zones)
