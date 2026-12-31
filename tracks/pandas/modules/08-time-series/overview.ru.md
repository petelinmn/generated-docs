---
title: "08 · Временные ряды"
lang: ru
track: pandas
kind: module
doc: overview
slug: 08-time-series
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Временные ряды

🌐 **Русский** · [English](overview.en.md)

> Если в индексе таблицы даты, pandas понимает «февраль», «каждую неделю» и «семь дней назад».

## Коротко

Модуль ведёт дневные продажи лавки: месяцы, скользящее среднее, сравнение с прошлой неделей, пропущенные дни и переход на летнее время.

## Ключевые идеи

- Даты разбирают с явным форматом.
- `resample` — группировка по времени, `rolling` — движущееся окно.
- `shift` и `diff` сравнивают с прошлым.
- Окно по строкам и окно по времени — разное, когда есть пропуски.
- Хранят в UTC, показывают в местном времени.

## Минимальный пример

Данные описаны в [базовой теории](basics.ru.md):

```python
from data import sales

print(sales.head(3))
print("a month by its name:", sales.loc["2026-02"].shape, "| a slice includes its end:", len(sales.loc["2026-01-30":"2026-02-02"]))
print(sales.resample("MS").sum())
print(sales.groupby(sales.index.day_name())["packs"].mean().round(1).sort_values().tail(3))
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| сумма по месяцам | `resample("MS").sum()` |
| сгладить шум | `rolling(7).mean()` |
| рост к прошлой неделе | `shift(7)` |
| разные магазины | `groupby` с `pd.Grouper` |
| прогноз | statsmodels, см. [машинное обучение](../../../machine-learning/modules/11-recommendations-and-time-series/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | даты, `resample`, `rolling`, `shift` |
| [2. Продвинутая теория](advanced.ru.md) | пропущенные дни, часовые пояса, группы |
| [3. Экспертная теория](expert.ru.md) | границы, частоты, точность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 08-time-series level 5` |
| 6. Тесты | пока не создан — `/learn pandas 08-time-series level 6` |

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Даты и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)
- [Рекомендации и временные ряды](../../../machine-learning/modules/11-recommendations-and-time-series/overview.ru.md)
