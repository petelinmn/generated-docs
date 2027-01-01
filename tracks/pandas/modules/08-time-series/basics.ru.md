---
title: "08 · Временные ряды: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Временные ряды: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [группировки](../06-groupby/basics.ru.md), [выбор строк](../04-selecting-and-filtering/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Продажи лавки записаны по дням, а вопросы звучат иначе: сколько за месяц, растём ли, в какие дни больше покупателей. К концу модуля читатель умеет:

- превращать текст в даты без ошибок;
- считать по месяцам и дням недели;
- сглаживать ряд и сравнивать с прошлой неделей.

## Модель: лента кассы

Представьте длинную кассовую ленту с отметками времени. **`resample`** разрезает её на куски — месяцы, недели — и подводит итог под каждым. **`rolling`** двигает вдоль ленты рамку и считает то, что в ней видно. **`shift`** кладёт рядом копию ленты, сдвинутую на несколько делений: так сравнивают сегодня с прошлой неделей.

```mermaid
flowchart LR
  D[daily sales: 90 rows] -->|resample MS| M[3 rows, one per month]
  D -->|rolling 7| R[90 rows, a smoothed value on each]
  D -->|shift 7| S[90 rows, the value a week ago]
```

## Подготовка

`python -m pip install pandas numpy`. Файл `data.py` строит три месяца продаж; по выходным их больше:

```python
import numpy as np
import pandas as pd

days = pd.date_range("2026-01-01", "2026-03-31", freq="D", name="date")
rng = np.random.default_rng(7)
packs = 20 + 10 * (days.day_of_week >= 5) + rng.integers(-3, 4, len(days))  # more on weekends
sales = pd.DataFrame({"packs": packs}, index=days)
```

## Даты в индексе

```python
from data import sales

print(sales.head(3))
print("a month by its name:", sales.loc["2026-02"].shape, "| a slice includes its end:", len(sales.loc["2026-01-30":"2026-02-02"]))
print(sales.resample("MS").sum())
print(sales.groupby(sales.index.day_name())["packs"].mean().round(1).sort_values().tail(3))
```

```bash
python first.py
```

```text
            packs
date             
2026-01-01     23
2026-01-02     21
2026-01-03     31
a month by its name: (28, 1) | a slice includes its end: 4
            packs
date             
2026-01-01    718
2026-02-01    652
2026-03-01    714
date
Tuesday     21.1
Saturday    30.0
Sunday      30.5
Name: packs, dtype: float64
```

Разбор:

- `"2026-02"` — весь февраль, 28 строк. Срез по датам включает оба конца.
- `MS` — начало месяца (month start): им подписан каждый кусок.
- Среднее по дню недели — обычный `groupby`. Выходные заметно выше.

## Разбор текста

```python
import pandas as pd

raw = pd.Series(["03/04/2026", "15/04/2026", "soon"])
print(pd.to_datetime(raw, format="%d/%m/%Y", errors="coerce"))
print(pd.to_datetime("03/04/2026"), "← without a format: the month goes first")
dates = pd.to_datetime(pd.Series(["2026-04-03", "2026-04-15"]))
print(dates.dt.day_name().tolist(), dates.dt.isocalendar().week.tolist())
print("days between:", (dates[1] - dates[0]).days, "| 30 days later:", (dates[0] + pd.Timedelta(days=30)).date())
print("a month later:", (pd.Timestamp("2026-01-31") + pd.DateOffset(months=1)).date())
```

```bash
python parse.py
```

```text
0   2026-04-03
1   2026-04-15
2          NaT
dtype: datetime64[us]
2026-03-04 00:00:00 ← without a format: the month goes first
['Friday', 'Wednesday'] [14, 16]
days between: 12 | 30 days later: 2026-05-03
a month later: 2026-02-28
```

- С `format` третье апреля разобрано верно. Без формата та же строка стала четвёртым марта: ошибка, которую не видно.
- `errors="coerce"` превращает неразобранное в `NaT` — пропуск для дат. Пересчитайте пропуски после разбора.
- `Timedelta` — точный промежуток, `DateOffset` — календарный: месяц после 31 января — 28 февраля.

## Окна и сравнение

```python
from data import sales

week = sales.assign(
    average=sales["packs"].rolling(7).mean().round(1),
    total=sales["packs"].cumsum(),
    week_ago=sales["packs"].shift(7),
)
week["change_%"] = (100 * (week["packs"] / week["week_ago"] - 1)).round()
print(week.iloc[5:10])
```

```bash
python window.py
```

```text
            packs  average  total  week_ago  change_%
date                                                 
2026-01-06     22      NaN    151       NaN       NaN
2026-01-07     22     24.7    173       NaN       NaN
2026-01-08     18     24.0    191      23.0     -22.0
2026-01-09     17     23.4    208      21.0     -19.0
2026-01-10     29     23.1    237      31.0      -6.0
```

- Первые шесть средних пусты: в окне ещё нет семи дней.
- Среднее за семь дней не зависит от дня недели и показывает тенденцию.
- `week_ago` сравнивает четверг с четвергом, а не с выходным.

## Когда использовать

| Критерий | `resample` | `rolling` | `groupby` по месяцу |
|---|---|---|---|
| строк в результате | по одной на период | столько же | по одной на значение |
| пустые периоды | есть, с нулём или `NaN` | — | пропадают |
| нужны даты | в индексе или `on=` | для окон по времени | нет |

## Попробуйте сами

<details>
<summary>Замените `"MS"` на `"W"`.</summary>


Появятся недели, подписанные воскресеньем. Первая и последняя неполные, их суммы меньше.


</details>

<details>
<summary>Напишите `rolling(7, min_periods=1)`.</summary>


Пропусков не будет, но первые значения посчитаны по меньшему числу дней.


</details>

## Ошибки новичка

- ❌ `to_datetime` без формата для `03/04/2026` → ✅ `format="%d/%m/%Y"`.
- ❌ Даты текстом: `"9.10" > "10.10"` → ✅ настоящий тип даты.
- ❌ Сравнивать понедельник с воскресеньем → ✅ `shift(7)`.

## Итоги

- Дата в индексе открывает срезы, `resample` и окна.
- Формат указывается явно.
- Сравнивают одинаковые дни недели.

**Дальше:** тенденцию легче увидеть, чем прочитать в таблице, — [модуль 09](../09-visualization/overview.ru.md).

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Даты и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)
- [Рекомендации и временные ряды](../../../machine-learning/modules/11-recommendations-and-time-series/overview.ru.md)

## Источники

- [Time series functionality](https://pandas.pydata.org/docs/user_guide/timeseries.html)
- [Windowing operations](https://pandas.pydata.org/docs/user_guide/window.html)
