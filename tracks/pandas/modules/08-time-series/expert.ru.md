---
title: "08 · Временные ряды: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Временные ряды: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Границы и точность

```python
import pandas as pd

calls = pd.Series(1, index=pd.to_datetime(["2026-01-01 10:00", "2026-01-01 10:14", "2026-01-01 10:15", "2026-01-01 10:29"]))
print(calls.resample("15min").sum())
print("the end of the month as a label:", calls.resample("ME").sum().index[0].date())
period = pd.Period("2026-02", freq="M")
print(period.start_time.date(), period.end_time, period + 1)
print("resolution:", pd.to_datetime("2026-01-01").unit, pd.date_range("2026", periods=1).dtype)
```

```bash
python edges.py
```

```text
2026-01-01 10:00:00    2
2026-01-01 10:15:00    2
Freq: 15min, dtype: int64
the end of the month as a label: 2026-01-31
2026-02-01 2026-02-28 23:59:59.999999 2026-03
resolution: us datetime64[us]
```

- Кусок включает левую границу: `10:15` попало во второй. Для `ME`, `QE`, `YE`, `W` включается правая. Меняют параметрами `closed` и `label`.
- `Period` — промежуток целиком, `Timestamp` — точка.
- Точность в pandas 3 — микросекунды, раньше были наносекунды. Код, который переводит даты в целые и делит на 10⁹, даст неверный результат.

## Справочник частот

| Код | Период | Подпись |
|---|---|---|
| `D`, `B` | день, рабочий день | начало |
| `h`, `min`, `s`, `ms` | час, минута, секунда, миллисекунда | начало |
| `W`, `W-MON` | неделя с концом в воскресенье, в понедельник | конец |
| `MS`, `ME` | месяц | начало, конец |
| `QS`, `QE` | квартал | начало, конец |
| `YS`, `YE` | год | начало, конец |

## Справочник методов

| Метод | Зачем |
|---|---|
| `resample().ohlc()` | открытие, максимум, минимум, закрытие |
| `resample().ffill()`, `.interpolate()` | повысить частоту |
| `expanding()` | окно от начала |
| `ewm(span=7)` | сглаживание с убывающими весами |
| `rolling(center=True)` | окно вокруг точки |
| `dt.floor("h")`, `.ceil`, `.round` | округление |
| `dt.total_seconds()` | промежуток числом |
| `Timestamp.now("UTC")` | текущее время с поясом |

## Подвохи

- `rolling(center=True)` заглядывает в будущее: для прогноза такой признак — утечка.
- Коды `M`, `H`, `T` убраны: теперь `ME`, `h`, `min`.
- Время с поясом и без пояса не сравниваются: `TypeError`.
- `strftime("%Y-%W")` и неделя ISO расходятся в начале года: берите `isocalendar()`.
- Excel хранит даты числами: загрузка через CSV превращает `1.10` в дату.
- Несортированный индекс делает срезы по датам ошибочными: сначала `sort_index()`.

## Вопросы с собеседований

<details>
<summary>Чем `resample` отличается от `rolling`?</summary>


Первый сворачивает периоды, второй считает для каждой строки.


</details>

<details>
<summary>Чем `tz_localize` отличается от `tz_convert`?</summary>


Первый назначает пояс, второй переводит.


</details>

<details>
<summary>Что такое `NaT`?</summary>


Пропуск для дат.


</details>

<details>
<summary>Чем `rolling(7)` отличается от `rolling("7D")`?</summary>


Семь строк против семи суток.


</details>

<details>
<summary>Как посчитать рост к прошлому году?</summary>


`shift(freq=pd.DateOffset(years=1))` или соединение по дате.


</details>

<details>
<summary>Почему хранят UTC?</summary>


Нет повторяющихся и пропущенных часов.


</details>

<details>
<summary>Как найти пропущенные даты?</summary>


Разность полного `date_range` и индекса.


</details>

<details>
<summary>Чем `Timedelta` отличается от `DateOffset`?</summary>


Точное время против календарного.


</details>

<details>
<summary>Что такое утечка будущего?</summary>


Признак, посчитанный по данным, которых на тот момент не было.


</details>

<details>
<summary>Чем `Period` полезен?</summary>


Месяц или квартал как целое: арифметика и границы без ошибок.


</details>

## Чек-лист code review

- Формат дат задан.
- Пропуски и повторы дат проверены.
- Пояс известен, дни считаются в местном времени.
- Неполные периоды не сравниваются с полными.
- Окна не заглядывают вперёд.

## Связанные материалы

- [Группировки](../06-groupby/overview.ru.md)
- [Даты и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)
- [Рекомендации и временные ряды](../../../machine-learning/modules/11-recommendations-and-time-series/overview.ru.md)

## Источники

- [Period aliases and offsets](https://pandas.pydata.org/docs/user_guide/timeseries.html#offset-aliases)
- [DataFrame.resample](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.resample.html)
