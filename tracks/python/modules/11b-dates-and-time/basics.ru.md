---
title: "Даты, время и часовые пояса: базовая теория"
lang: ru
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

# Даты, время и часовые пояса: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [функции и модули](../03-control-flow-and-functions/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Магазин фиксирует время заказа и обещает доставку «через три дня». Покупатели живут в разных поясах. К концу модуля читатель умеет создавать даты, считать промежутки, разбирать и форматировать строки и переводить время между поясами.

## Подготовка

Стандартная библиотека. В Windows системной базы поясов нет, поэтому нужен пакет: `pip install tzdata`. Без него `ZoneInfo("Europe/Berlin")` заканчивается ошибкой:

```text
zoneinfo._common.ZoneInfoNotFoundError: 'No time zone found with key Europe/Berlin'
```

## Модель: миг и циферблат

Звонок начался в один миг для всех, а часы в Берлине и Тбилиси показывают разное. Aware-`datetime` — миг (с указанием, по какому циферблату его читать). Наивный — только положение стрелок, без города.

```mermaid
flowchart LR
  U["instant in UTC"] --> B["Europe/Berlin 19:30"]
  U --> T["Asia/Tbilisi 22:30"]
  U --> N["America/New_York 13:30"]
```

## Даты и промежутки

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

Разбор: разность дат — `timedelta`; `fromisoformat` понимает суффикс `Z` (с Python 3.11); `strftime` форматирует, `strptime` разбирает по тому же набору кодов.

## Пояса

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

`astimezone` не меняет миг — только его представление.

## Наивные и aware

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

Вычитание запрещено, а сравнение на равенство молча даёт `False`.

## Когда использовать

| Что | Тип |
|---|---|
| день рождения, срок годности | `date` |
| когда произошло событие | aware `datetime` в UTC |
| «магазин открывается в 9:00» | `time` + имя пояса |
| сколько длилась операция | `time.monotonic()` / `perf_counter()` |

## Попробуйте сами

<details>
<summary>Прибавьте к <code>date(2026, 12, 31)</code> один день.</summary>

`2027-01-01`: арифметика учитывает календарь.

</details>

<details>
<summary>Выведите пояс Берлина для даты в июле.</summary>

`CEST +0200`: смещение зависит от даты.

</details>

## Ошибки новичка

- ❌ `datetime.utcnow()` → ✅ `datetime.now(timezone.utc)`: первый возвращает наивное значение и объявлен устаревшим.
- ❌ Хранить «19:30» без пояса.
- ❌ `%m` и `%M` перепутаны: месяц и минуты.

## Итоги

- Различайте миг и местное время.
- UTC внутри, пояс на краях.
- В Windows ставьте `tzdata`.

**Дальше:** пропущенные и двойные часы — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Файлы и ввод-вывод](../11-files-and-io/basics.ru.md)

## Источники

- [datetime](https://docs.python.org/3/library/datetime.html)
- [zoneinfo](https://docs.python.org/3/library/zoneinfo.html)
