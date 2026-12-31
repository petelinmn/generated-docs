---
title: "05 · Data cleaning: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Data cleaning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## How missing values behave

```python
import numpy as np
import pandas as pd

prices = pd.Series([450, None, 900])
print(prices.dtype, prices.tolist())
print(prices.sum(), prices.mean(), prices.count(), len(prices))
print(prices.sum(min_count=3))
print(np.nan == np.nan, pd.isna(np.nan))

whole = pd.Series([450, None, 900], dtype="Int64")
print(whole.dtype, whole.tolist())
print((whole > 500).tolist())

print(prices.fillna(prices.median()).tolist())
print(prices.ffill().tolist())
print(prices.interpolate().tolist())
```

```bash
python missing.py
```

```text
float64 [450.0, nan, 900.0]
1350.0 675.0 2 3
nan
False True
Int64 [450, <NA>, 900]
[False, <NA>, True]
[450.0, 675.0, 900.0]
[450.0, 450.0, 900.0]
[450.0, 675.0, 900.0]
```

- `sum` and `mean` skip gaps; `count` counts only filled ones. `min_count` requires a minimum of values.
- `NaN` is not equal to itself, so check with `isna`.
- `Int64` with a capital letter is an integer type with gaps (`pd.NA`); a comparison with it gives `<NA>` too.
- `ffill` repeats the previous value, `interpolate` computes an intermediate one — meaningful for time series.

## Types, categories, dates

```python
import pandas as pd

text = pd.Series(["1", "2", "x"])
try:
    text.astype(int)
except ValueError as error:
    print("ValueError:", error)
print(pd.to_numeric(text, errors="coerce").tolist())

kinds = pd.Series(["green", "black", "green"] * 10_000)
category = kinds.astype("category")
print(kinds.dtype, category.dtype, category.cat.categories.tolist())
print(category.memory_usage(deep=True) < kinds.memory_usage(deep=True) / 5)

size = pd.Categorical(["large", "small"], categories=["small", "large"], ordered=True)
print(pd.Series(size).sort_values().tolist())

dates = pd.to_datetime(pd.Series(["05.01.2026", "31.01.2026"]), format="%d.%m.%Y")
print(dates.dt.month.tolist(), dates.dt.day_name().tolist())
```

```bash
python types_demo.py
```

```text
ValueError: invalid literal for int() with base 10: 'x'
[1.0, 2.0, nan]
str category ['black', 'green']
True
['small', 'large']
[1, 1] ['Monday', 'Saturday']
```

- `category` stores each value once plus codes: saves memory on repeats and sets an order.
- The date format is given explicitly: otherwise `05.01` can be read two ways.

## Duplicates by key

```python
from raw import raw

print(raw.duplicated(subset=["order_id"], keep=False).sum())
print(raw.drop_duplicates(subset=["product"], keep="last")["order_id"].tolist())
normal = raw["product"].str.strip().str.lower()
print(raw.assign(product=normal).drop_duplicates(subset=["product"])["product"].tolist())
print(normal.value_counts().to_dict())
```

```bash
python keys.py
```

```text
2
[1, 2, 3, 4, 5]
['sencha', 'assam', 'puer']
{'sencha': 2, 'assam': 2, 'puer': 2}
```

`subset` sets what counts as a repeat, `keep` which row stays.

## Related materials

- [Selecting and filtering](../04-selecting-and-filtering/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [Nullable integer data type](https://pandas.pydata.org/docs/user_guide/integer_na.html)
- [Categorical data](https://pandas.pydata.org/docs/user_guide/categorical.html)
- [to_datetime](https://pandas.pydata.org/docs/reference/api/pandas.to_datetime.html)
