---
title: "08 · Time series"
lang: en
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

# 08 · Time series

🌐 [Русский](overview.ru.md) · **English**

> If the index of a table contains dates, pandas understands "February", "every week" and "seven days ago".

## In short

The module works with the stall's daily sales: months, a moving average, a comparison with the previous week, missing days and the change to summer time.

## Key ideas

- Dates are parsed with an explicit format.
- `resample` is grouping by time, `rolling` a moving window.
- `shift` and `diff` compare with the past.
- A window by rows and a window by time differ when there are gaps.
- Store in UTC, show in local time.

## Minimal example

The data is described in [the basics](basics.en.md):

```python
from data import sales

print(sales.head(3))
print("a month by its name:", sales.loc["2026-02"].shape, "| a slice includes its end:", len(sales.loc["2026-01-30":"2026-02-02"]))
print(sales.resample("MS").sum())
print(sales.groupby(sales.index.day_name())["packs"].mean().round(1).sort_values().tail(3))
```

## When to use it and when not

| Task | Tool |
|---|---|
| a sum by months | `resample("MS").sum()` |
| smoothing noise | `rolling(7).mean()` |
| growth against the previous week | `shift(7)` |
| different shops | `groupby` with `pd.Grouper` |
| a forecast | statsmodels, see [machine learning](../../../machine-learning/modules/11-recommendations-and-time-series/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | dates, `resample`, `rolling`, `shift` |
| [2. Advanced](advanced.en.md) | missing days, time zones, groups |
| [3. Expert](expert.en.md) | borders, frequencies, precision, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 08-time-series level 5` |
| 6. Tests | not created yet — `/learn pandas 08-time-series level 6` |

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Dates and time in Python](../../../python/modules/11b-dates-and-time/overview.en.md)
- [Recommendations and time series](../../../machine-learning/modules/11-recommendations-and-time-series/overview.en.md)
