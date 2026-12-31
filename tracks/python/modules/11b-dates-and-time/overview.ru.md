---
title: "Даты, время и часовые пояса"
lang: ru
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

# Даты, время и часовые пояса

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модуль `datetime` описывает даты, моменты и промежутки времени, `zoneinfo` — часовые пояса из базы IANA. Большинство ошибок возникает из-за смешения двух разных вещей: «момента», одинакового во всём мире, и «показаний часов» в конкретном месте.

## Ключевые идеи

- `date`, `time`, `datetime`, `timedelta` — разные типы.
- Наивный `datetime` не знает пояса, aware — знает.
- Моменты хранят в UTC, пояс применяют при показе.
- Часовой пояс — это правила, а не смещение.
- Переходы на летнее время создают пропущенные и повторяющиеся часы.
- Для обмена — ISO 8601.

## Минимальный пример

```python
from datetime import datetime, timezone
from zoneinfo import ZoneInfo

created = datetime(2026, 12, 29, 18, 30, tzinfo=timezone.utc)
print(created.astimezone(ZoneInfo("Europe/Berlin")))  # 2026-12-29 19:30:00+01:00
```

## Когда применять, а когда нет

- ✅ Стандартная библиотека покрывает большинство задач приложения.
- ✅ `time.monotonic` — для измерения длительности.
- ❌ Свои таблицы смещений вместо `zoneinfo`.
- ❌ `datetime.now()` без пояса для записи событий.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `date`, `datetime`, `timedelta`, форматирование |
| [2. Продвинутая теория](advanced.ru.md) | часовые пояса, переходы времени, хранение |
| [3. Экспертная теория](expert.ru.md) | справочник и подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn python 11b-dates-and-time level 5` |
| 6. Тесты | ещё не создан — `/learn python 11b-dates-and-time level 6` |

## Связанные материалы

- Пререквизиты: [02 · Типы и структуры данных](../02-types-and-data-structures/overview.ru.md)
- В других треках: [C#: даты и время](../../../csharp/modules/09a-date-and-time/overview.ru.md), [JavaScript: даты](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md)
- [08 · Временные ряды (pandas)](../../../pandas/modules/08-time-series/overview.ru.md)
