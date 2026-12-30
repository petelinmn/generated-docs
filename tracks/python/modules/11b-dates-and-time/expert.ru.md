---
title: "Даты, время и часовые пояса: экспертная теория"
lang: ru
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

# Даты, время и часовые пояса: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

`datetime` хранит поля календаря и ссылку на объект `tzinfo`; смещение вычисляется по запросу вызовом `utcoffset()`. `ZoneInfo` читает файлы TZif из системы или из пакета `tzdata` и кэширует экземпляры по ключу.

## Справочник

| Тип или функция | Назначение |
|---|---|
| `date`, `time`, `datetime` | календарь и часы |
| `timedelta` | дни, секунды, микросекунды |
| `timezone.utc`, `datetime.UTC` | UTC (второе имя с 3.11) |
| `timezone(timedelta(hours=4))` | фиксированное смещение |
| `ZoneInfo(key)`, `available_timezones()` | пояса IANA |
| `timestamp()`, `fromtimestamp(ts, tz)` | POSIX-время |
| `isoformat`, `fromisoformat` | ISO 8601 |
| `strftime`, `strptime` | свой формат |
| `combine`, `replace`, `weekday`, `isocalendar` | сборка и поля |

## Подвохи

### `.seconds` — не длительность

```python
print(timedelta(seconds=-1), timedelta(seconds=-1).seconds, timedelta(seconds=-1).total_seconds())
print(timedelta(days=1, seconds=5).seconds)
```

```text
-1 day, 23:59:59 86399 -1.0
5
```

`.seconds` — одно из трёх внутренних полей. Для длительности есть `total_seconds()`.

### Конец месяца

```python
date(2026, 1, 31).replace(month=2)  # ValueError: day is out of range for month
```

### `replace` против `astimezone`

`replace(tzinfo=tz)` оставляет те же цифры и меняет миг; `astimezone` сохраняет миг.

### Наивный `timestamp()`

Наивное значение считается местным временем машины: на сервере и ноутбуке результат разный.

## Пример code review

```python
def delivery_date(created: str) -> str:
    return str(datetime.strptime(created, "%Y-%m-%d %H:%M") + timedelta(days=3))
```

Замечания: наивное время; свой формат вместо ISO; строка на выходе; «три дня» — это календарные дни покупателя.

```python
def delivery_date(created: datetime, zone: ZoneInfo) -> date:
    return created.astimezone(zone).date() + timedelta(days=3)
```

## Чек-лист code review

- [ ] Нет наивных `now()` и `utcnow()`.
- [ ] Пояс задан именем, а не смещением.
- [ ] Длительности — `total_seconds()` или monotonic.
- [ ] Расчёты получают «сейчас» аргументом.
- [ ] Будущие события хранят пояс.
- [ ] Учтён `tzdata` на Windows и в минимальных образах.

## Компромиссы и альтернативы

Стандартная библиотека допускает смешение наивных и aware. Сторонние `whenever` и `pendulum` вводят более строгие типы, `python-dateutil` даёт разбор вольных строк и правила повторения.

## Вопросы с собеседований

**1. Чем aware отличается от naive?**

<details><summary>Ответ</summary>

Наличием сведений о поясе.

</details>

**2. Почему UTC?**

<details><summary>Ответ</summary>

Нет переходов, моменты сравнимы.

</details>

**3. Когда UTC недостаточно?**

<details><summary>Ответ</summary>

Будущие местные события.

</details>

**4. Что такое `fold`?**

<details><summary>Ответ</summary>

Выбор одного из двух повторяющихся часов.

</details>

**5. Смещение и пояс — одно и то же?**

<details><summary>Ответ</summary>

Нет: пояс — правила, дающие смещение для даты.

</details>

**6. Чем мерить длительность?**

<details><summary>Ответ</summary>

Монотонными часами.

</details>

**7. Что не так с `utcnow()`?**

<details><summary>Ответ</summary>

Возвращает наивное значение.

</details>

**8. Зачем `tzdata`?**

<details><summary>Ответ</summary>

База поясов там, где системной нет.

</details>

**9. Что такое `timedelta.seconds`?**

<details><summary>Ответ</summary>

Остаток секунд внутри суток.

</details>

**10. Как прибавить месяц?**

<details><summary>Ответ</summary>

Явным правилом или `dateutil.relativedelta`.

</details>

## Шпаргалка

- `now(timezone.utc)`.
- `astimezone`, не `replace`.
- `total_seconds()`.

## Связанные материалы

- [Базы данных](../20-databases/expert.ru.md)

## Источники

- [datetime reference](https://docs.python.org/3/library/datetime.html)
- [IANA Time Zone Database](https://www.iana.org/time-zones)
