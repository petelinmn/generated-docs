---
title: "08 · Time series: expert"
lang: en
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

# 08 · Time series: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Borders and precision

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

- A piece includes its left border: `10:15` got into the second one. For `ME`, `QE`, `YE`, `W` the right one is included. The parameters `closed` and `label` change this.
- `Period` is an interval as a whole, `Timestamp` a point.
- The precision in pandas 3 is microseconds, it used to be nanoseconds. Code that converts dates to integers and divides by 10⁹ gives a wrong result.

## A reference of frequencies

| Code | Period | Label |
|---|---|---|
| `D`, `B` | a day, a business day | start |
| `h`, `min`, `s`, `ms` | an hour, a minute, a second, a millisecond | start |
| `W`, `W-MON` | a week ending on Sunday, on Monday | end |
| `MS`, `ME` | a month | start, end |
| `QS`, `QE` | a quarter | start, end |
| `YS`, `YE` | a year | start, end |

## A reference of methods

| Method | What for |
|---|---|
| `resample().ohlc()` | open, high, low, close |
| `resample().ffill()`, `.interpolate()` | raise the frequency |
| `expanding()` | a window from the beginning |
| `ewm(span=7)` | smoothing with decreasing weights |
| `rolling(center=True)` | a window around a point |
| `dt.floor("h")`, `.ceil`, `.round` | rounding |
| `dt.total_seconds()` | an interval as a number |
| `Timestamp.now("UTC")` | the current time with a zone |

## Gotchas

- `rolling(center=True)` looks into the future: for a forecast such a feature is a leak.
- The codes `M`, `H`, `T` are removed: now `ME`, `h`, `min`.
- Time with a zone and without one cannot be compared: `TypeError`.
- `strftime("%Y-%W")` and the ISO week differ at the start of a year: use `isocalendar()`.
- Excel stores dates as numbers: loading through CSV turns `1.10` into a date.
- An unsorted index makes slices by dates wrong: first `sort_index()`.

## Interview questions

<details>
<summary>How does `resample` differ from `rolling`?</summary>


The first folds periods, the second calculates for every row.


</details>

<details>
<summary>How does `tz_localize` differ from `tz_convert`?</summary>


The first assigns a zone, the second converts.


</details>

<details>
<summary>What is `NaT`?</summary>


A missing value for dates.


</details>

<details>
<summary>How does `rolling(7)` differ from `rolling("7D")`?</summary>


Seven rows against seven days.


</details>

<details>
<summary>How do you calculate growth against the previous year?</summary>


`shift(freq=pd.DateOffset(years=1))` or a join by date.


</details>

<details>
<summary>Why is UTC stored?</summary>


There are no repeated and missing hours.


</details>

<details>
<summary>How do you find missing dates?</summary>


The difference of a full `date_range` and the index.


</details>

<details>
<summary>How does `Timedelta` differ from `DateOffset`?</summary>


Exact time against calendar time.


</details>

<details>
<summary>What is a leak of the future?</summary>


A feature computed from data that did not exist at that moment.


</details>

<details>
<summary>What is `Period` useful for?</summary>


A month or a quarter as a whole: arithmetic and borders without errors.


</details>

## Code review checklist

- The date format is given.
- Missing and repeated dates are checked.
- The zone is known, days are counted in local time.
- Incomplete periods are not compared with complete ones.
- Windows do not look ahead.

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)
- [Recommendations and time series](../../../machine-learning/modules/11-recommendations-and-time-series/overview.en.md)

## Sources

- [Period aliases and offsets](https://pandas.pydata.org/docs/user_guide/timeseries.html#offset-aliases)
- [DataFrame.resample](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.resample.html)
