---
title: "08 · Time series: basics"
lang: en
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

# 08 · Time series: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [grouping](../06-groupby/basics.en.md), [selecting rows](../04-selecting-and-filtering/basics.en.md) · **Time:** ~1 h

## What this module is about

The stall's sales are recorded by days, and the questions sound different: how much per month, are we growing, on which days there are more customers. By the end of the module the reader can:

- turn text into dates without errors;
- calculate by months and days of the week;
- smooth a series and compare with the previous week.

## Model: a till roll

Imagine a long till roll with time marks. **`resample`** cuts it into pieces, months or weeks, and puts a total under each. **`rolling`** moves a frame along the roll and calculates what is visible in it. **`shift`** puts a copy of the roll next to it, moved by several marks: this is how today is compared with the previous week.

```mermaid
flowchart LR
  D[daily sales: 90 rows] -->|resample MS| M[3 rows, one per month]
  D -->|rolling 7| R[90 rows, a smoothed value on each]
  D -->|shift 7| S[90 rows, the value a week ago]
```

## Setup

`python -m pip install pandas numpy`. The file `data.py` builds three months of sales; there are more on weekends:

```python
import numpy as np
import pandas as pd

days = pd.date_range("2026-01-01", "2026-03-31", freq="D", name="date")
rng = np.random.default_rng(7)
packs = 20 + 10 * (days.day_of_week >= 5) + rng.integers(-3, 4, len(days))  # more on weekends
sales = pd.DataFrame({"packs": packs}, index=days)
```

## Dates in the index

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

Walkthrough:

- `"2026-02"` is the whole of February, 28 rows. A slice by dates includes both ends.
- `MS` is a month start: every piece is labelled with it.
- The mean by the day of the week is an ordinary `groupby`. Weekends are noticeably higher.

## Parsing text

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

- With a `format` the third of April is parsed correctly. Without a format the same string became the fourth of March: an error that is not visible.
- `errors="coerce"` turns what was not parsed into `NaT`, a missing value for dates. Count the missing values after parsing.
- `Timedelta` is an exact interval, `DateOffset` a calendar one: a month after 31 January is 28 February.

## Windows and comparison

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

- The first six averages are empty: there are not seven days in the window yet.
- A seven-day average does not depend on the day of the week and shows the trend.
- `week_ago` compares a Thursday with a Thursday and not with a weekend.

## When to use

| Criterion | `resample` | `rolling` | `groupby` by month |
|---|---|---|---|
| rows in the result | one per period | the same number | one per value |
| empty periods | present, with zero or `NaN` | — | disappear |
| dates are needed | in the index or `on=` | for windows by time | no |

## Try it yourself

<details>
<summary>Replace `"MS"` with `"W"`.</summary>


Weeks labelled with Sunday appear. The first and the last are incomplete, their sums are smaller.


</details>

<details>
<summary>Write `rolling(7, min_periods=1)`.</summary>


There are no gaps, but the first values are computed from fewer days.


</details>

## Beginner mistakes

- ❌ `to_datetime` without a format for `03/04/2026` → ✅ `format="%d/%m/%Y"`.
- ❌ Dates as text: `"9.10" > "10.10"` → ✅ a real date type.
- ❌ Comparing a Monday with a Sunday → ✅ `shift(7)`.

## Summary

- A date in the index opens slices, `resample` and windows.
- The format is given explicitly.
- Equal days of the week are compared.

**Next:** a trend is easier to see than to read in a table: [module 09](../09-visualization/overview.en.md).

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)
- [Recommendations and time series](../../../machine-learning/modules/11-recommendations-and-time-series/overview.en.md)

## Sources

- [Time series functionality](https://pandas.pydata.org/docs/user_guide/timeseries.html)
- [Windowing operations](https://pandas.pydata.org/docs/user_guide/window.html)
