---
title: "08 · Временные ряды: продвинутая теория"
lang: ru
track: pandas
kind: module
doc: advanced
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Временные ряды: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Пропущенные дни

```python
import pandas as pd

visits = pd.Series([4, 6, 5], index=pd.to_datetime(["2026-01-01", "2026-01-02", "2026-01-05"]))
print("rolling(2) by rows:   ", visits.rolling(2).sum().tolist())
print("rolling('2D') by time:", visits.rolling("2D").sum().tolist())
print("asfreq:", visits.asfreq("D").tolist(), "| resample().sum():", visits.resample("D").sum().tolist())
```

```bash
python gaps.py
```

```text
rolling(2) by rows:    [nan, 10.0, 11.0]
rolling('2D') by time: [4.0, 10.0, 5.0]
asfreq: [4.0, 6.0, nan, nan, 5.0] | resample().sum(): [4, 6, 0, 0, 5]
```

- `rolling(2)` сложил 2 и 5 января, хотя между ними два дня. `rolling("2D")` смотрит на время и такого не делает.
- `asfreq` вставляет пропуски, `resample().sum()` — нули. Ноль значит «продаж не было», `NaN` — «не знаем». Выбор зависит от данных.

## Часовые пояса

```python
import pandas as pd

log = pd.Series(pd.to_datetime(["2026-03-28 22:30", "2026-03-29 00:30", "2026-03-29 01:30"]))
utc = log.dt.tz_localize("UTC")
riga = utc.dt.tz_convert("Europe/Riga")
print(pd.DataFrame({"utc": utc, "riga": riga, "day in riga": riga.dt.date}).to_string())
try:
    pd.Series(pd.to_datetime(["2026-03-29 03:30"])).dt.tz_localize("Europe/Riga")
except ValueError as error:
    print("no such time:", type(error).__name__)
midnight = pd.Timestamp("2026-03-29", tz="Europe/Riga")
print("24 hours later:", midnight + pd.Timedelta(hours=24), "| a day later:", midnight + pd.DateOffset(days=1))
```

```bash
python tz.py
```

```text
                        utc                      riga day in riga
0 2026-03-28 22:30:00+00:00 2026-03-29 00:30:00+02:00  2026-03-29
1 2026-03-29 00:30:00+00:00 2026-03-29 02:30:00+02:00  2026-03-29
2 2026-03-29 01:30:00+00:00 2026-03-29 04:30:00+03:00  2026-03-29
no such time: ValueError
24 hours later: 2026-03-30 01:00:00+03:00 | a day later: 2026-03-30 00:00:00+03:00
```

- `tz_localize` говорит, в каком поясе записано время, `tz_convert` переводит в другой.
- 28 марта в UTC — это уже 29-е в Риге: продажи по дням считают после перевода.
- В ночь перехода на летнее время часа с 03:00 до 04:00 нет, и время `03:30` не принимается.
- Сутки тогда длились 23 часа: `Timedelta(hours=24)` и `DateOffset(days=1)` дали разное.

## Несколько магазинов

```python
import pandas as pd

shops = pd.DataFrame({
    "shop": ["Riga", "Riga", "Porto", "Porto", "Porto"],
    "date": pd.to_datetime(["2026-01-05", "2026-02-10", "2026-01-07", "2026-01-20", "2026-02-02"]),
    "packs": [5, 7, 2, 3, 9],
})
print(shops.groupby(["shop", pd.Grouper(key="date", freq="MS")])["packs"].sum().unstack())
shops = shops.sort_values(["shop", "date"])
shops["days since the last"] = shops.groupby("shop")["date"].diff().dt.days
print(shops)
```

```bash
python groupts.py
```

```text
date   2026-01-01  2026-02-01
shop                         
Porto           5           9
Riga            5           7
    shop       date  packs  days since the last
2  Porto 2026-01-07      2                  NaN
3  Porto 2026-01-20      3                 13.0
4  Porto 2026-02-02      9                 13.0
0   Riga 2026-01-05      5                  NaN
1   Riga 2026-02-10      7                 36.0
```

`pd.Grouper` добавляет время к обычному ключу. `diff` внутри `groupby` не сравнивает Ригу с Порту; строки сначала сортируют.

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Даты и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)
- [Рекомендации и временные ряды](../../../machine-learning/modules/11-recommendations-and-time-series/overview.ru.md)

## Источники

- [Time zone handling](https://pandas.pydata.org/docs/user_guide/timeseries.html#time-zone-handling)
- [Grouper](https://pandas.pydata.org/docs/reference/api/pandas.Grouper.html)
