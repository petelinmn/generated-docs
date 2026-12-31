---
title: "Exercises: 08 · Time series"
lang: en
track: pandas
kind: module
doc: exercises
slug: 08-time-series
part: 2
tags: [pandas, time-series, timezones, rolling-window, resampling]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Time series

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The data is `data.py`.

## 1. Missing days

**Task:** three days disappeared from the series. Find them.

<details>
<summary>Hint</summary>


Build a full calendar and subtract the index.


</details>

<details>
<summary>Solution</summary>


```python
import pandas as pd

from data import sales

broken = sales.drop(pd.to_datetime(["2026-02-10", "2026-02-11", "2026-03-01"]))
calendar = pd.date_range(broken.index.min(), broken.index.max())
print("missing days:", [str(d.date()) for d in calendar.difference(broken.index)])
work = sales[sales.index.day_of_week < 5].resample("MS")["packs"].agg(["mean", "max"]).round(1)
print(work)
```

```bash
python ex.py
```

```text
missing days: ['2026-02-10', '2026-02-11', '2026-03-01']
            mean  max
date                 
2026-01-01  20.3   23
2026-02-01  20.2   23
2026-03-01  20.3   23
```


</details>

## 2. Working days

**Task:** the mean and the largest number of packs on working days by months.

<details>
<summary>Solution</summary>


The table `work` in the solution above: first a filter by the day of the week, then `resample`.


</details>

## 3. Customer sessions

**Task:** there are views `customer`, `time`. A new session starts after half an hour of silence. Number the sessions.

<details>
<summary>Hint</summary>


`diff` inside a customer, then a cumulative sum of the sign "the pause is longer than half an hour".


</details>

<details>
<summary>Solution</summary>


```python
views = views.sort_values(["customer", "time"])
pause = views.groupby("customer")["time"].diff() > pd.Timedelta(minutes=30)
views["session"] = pause.groupby(views["customer"]).cumsum() + 1
```


</details>
