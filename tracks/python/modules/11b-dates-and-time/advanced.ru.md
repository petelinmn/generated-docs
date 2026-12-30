---
title: "Даты, время и часовые пояса: продвинутая теория"
lang: ru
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

# Даты, время и часовые пояса: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Арифметика через переход на летнее время

29 марта 2026 года в Берлине часы переводят с 02:00 на 03:00.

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

Арифметика внутри одного пояса — «по циферблату»: получился тот же час следующего дня, хотя прошло 23 часа. Нужны настоящие 24 часа — считайте в UTC.

## Несуществующее и двойное время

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

Python не запрещает 02:30 в день перевода вперёд: значение нормализуется только после круга через UTC. Осенью 02:30 бывает дважды, `fold` выбирает, какое из двух; при этом сравнение внутри одного пояса считает их равными.

## Что хранить

| Случай | Хранить |
|---|---|
| прошедшее событие | UTC |
| будущая встреча «в 10:00 по Берлину» | местное время **и** имя пояса |
| дата без времени | `date` |

Для будущих событий UTC опасен: правила поясов меняются, и заранее вычисленный момент может разойтись с тем, что имел в виду человек.

## Тестируемость

Не вызывайте `now` внутри расчётов — передавайте момент аргументом:

```python
def is_expired(expires_at: datetime, now: datetime) -> bool:
    return now >= expires_at
```

## Лучшие практики

- Aware-значения везде внутри приложения.
- ISO 8601 со смещением в API и логах.
- Обновлять `tzdata` вместе с зависимостями.

## Частые ошибки

- ❌ `replace(tzinfo=…)` для перевода времени → ✅ `astimezone`: `replace` только приклеивает пояс.
- ❌ Фиксированное `timedelta(hours=1)` вместо пояса.
- ❌ «Месяц» как `timedelta(days=30)`.

## Сравнение с другими треками

В [C#](../../../csharp/modules/09a-date-and-time/overview.ru.md) для мига есть отдельный тип `DateTimeOffset`; в Python различие — в наличии `tzinfo` у одного типа.

## Связанные материалы

- [Тестирование](../12-testing-pytest/advanced.ru.md)

## Источники

- [datetime: aware and naive](https://docs.python.org/3/library/datetime.html#aware-and-naive-objects)
- [PEP 495: fold](https://peps.python.org/pep-0495/)
