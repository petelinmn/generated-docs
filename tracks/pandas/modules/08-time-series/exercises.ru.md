---
title: "Упражнения: 08 · Временные ряды"
lang: ru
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

# Упражнения: 08 · Временные ряды

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Данные — `data.py`.

## 1. Пропущенные дни

**Задача:** из ряда пропали три дня. Найдите их.

<details>
<summary>Подсказка</summary>


Постройте полный календарь и вычтите индекс.


</details>

<details>
<summary>Решение</summary>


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

## 2. Рабочие дни

**Задача:** среднее и наибольшее число пачек в рабочие дни по месяцам.

<details>
<summary>Решение</summary>


Таблица `work` в решении выше: сначала фильтр по дню недели, затем `resample`.


</details>

## 3. Сеансы покупателей

**Задача:** есть просмотры `customer`, `time`. Новый сеанс начинается после получаса тишины. Пронумеруйте сеансы.

<details>
<summary>Подсказка</summary>


`diff` внутри покупателя, затем накопленная сумма признака «пауза больше получаса».


</details>

<details>
<summary>Решение</summary>


```python
views = views.sort_values(["customer", "time"])
pause = views.groupby("customer")["time"].diff() > pd.Timedelta(minutes=30)
views["session"] = pause.groupby(views["customer"]).cumsum() + 1
```


</details>
