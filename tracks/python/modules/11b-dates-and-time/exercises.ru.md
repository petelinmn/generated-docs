---
title: "Упражнения: Даты, время и часовые пояса"
lang: ru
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

# Упражнения: Даты, время и часовые пояса

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Дней до события

**Задача:** число дней между двумя датами в ISO.

**Ожидаемый результат:** `7`.

<details><summary>Подсказка</summary>

`date.fromisoformat`, `.days`.

</details>

<details><summary>Решение</summary>

```python
from datetime import date


def days_between(start: str, end: str) -> int:
    return (date.fromisoformat(end) - date.fromisoformat(start)).days


print(days_between("2026-12-29", "2027-01-05"))  # 7
```

</details>

## 2. 🟡 Дата доставки

**Задача:** по моменту заказа и поясу покупателя вернуть дату через три дня.

**Ожидаемый результат:** заказ `2026-12-29T22:30Z` в Тбилиси → `2027-01-02`.

<details><summary>Подсказка</summary>

Сначала перевести в пояс.

</details>

<details><summary>Решение</summary>

```python
from datetime import date, datetime, timedelta
from zoneinfo import ZoneInfo


def delivery_date(created: datetime, zone: str) -> date:
    return created.astimezone(ZoneInfo(zone)).date() + timedelta(days=3)


print(delivery_date(datetime.fromisoformat("2026-12-29T22:30:00Z"), "Asia/Tbilisi"))  # 2027-01-02
```

В Тбилиси это уже 30 декабря.

</details>

## 3. 🔴 Следующее открытие

**Задача:** ближайший момент открытия магазина в 09:00 местного времени, в UTC.

**Ожидаемый результат:** для `2026-03-28T12:00Z` и Берлина — `2026-03-29 07:00:00+00:00`.

<details><summary>Подсказка</summary>

Соберите местное время через `datetime.combine`.

</details>

<details><summary>Решение</summary>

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

Следующий день берётся по календарю, поэтому переход на летнее время учтён.

</details>
