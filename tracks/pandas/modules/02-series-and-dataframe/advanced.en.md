---
title: "02 · Series and DataFrame: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series and DataFrame: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Index alignment

Operations between `Series` and `DataFrame`s match elements with the same labels. This protects against mixed-up rows but surprises when labels differ.

```python
import pandas as pd

monday = pd.Series({"Sencha": 3, "Assam": 5})
tuesday = pd.Series({"Assam": 1, "Gyokuro": 2})

print(monday + tuesday)
print(monday.add(tuesday, fill_value=0).astype(int))

left = pd.Series([1, 2], index=[0, 1])
right = pd.Series([10, 20], index=[1, 2])
print((left + right).tolist(), (left + right.to_numpy()).tolist())
```

```text
Assam      6.0
Gyokuro    NaN
Sencha     NaN
dtype: float64
Assam      6
Gyokuro    2
Sencha     3
dtype: int64
[nan, 12.0, nan] [11, 22]
```

- Labels missing on one side gave `NaN`, and the type became float.
- `fill_value=0` treats a missing one as zero.
- `to_numpy()` drops the labels: the addition becomes positional.

## Column types

```python
import pandas as pd

df = pd.DataFrame({
    "name": ["Sencha", "Assam"],
    "price": [500, None],
    "stock": pd.array([10, None], dtype="Int64"),
    "added": pd.to_datetime(["2026-01-05", "2026-02-01"]),
    "kind": pd.Categorical(["green", "black"]),
})
print(df.dtypes)
print(df)
print(df["name"].str.upper().tolist(), df["added"].dt.month.tolist())
mixed = pd.Series([1, "2", 3.0])
print(mixed.dtype, pd.to_numeric(mixed).dtype)
```

```text
name                str
price           float64
stock             Int64
added    datetime64[us]
kind           category
dtype: object
     name  price  stock      added   kind
0  Sencha  500.0     10 2026-01-05  green
1   Assam    NaN   <NA> 2026-02-01  black
['SENCHA', 'ASSAM'] [1, 2]
object float64
```

| dtype | Values | Missing |
|---|---|---|
| `int64`, `float64`, `bool` | NumPy numbers | none for `int64` and `bool` |
| `Int64`, `boolean`, `Float64` | extension types | `<NA>` |
| `str` | strings (the default since pandas 3.0) | `NaN` |
| `datetime64` | dates and times | `NaT` |
| `category` | repeating values | `NaN` |
| `object` | arbitrary Python objects | any |

An integer column with a missing value becomes `float64` by default. An `object` column is a frequent sign of dirty data.

## Chains of transformations

```python
import pandas as pd

sales = pd.DataFrame({"product": ["Sencha", "Assam"], "price": [500, 400], "qty": [3, 5]})
report = (
    sales
    .assign(revenue=lambda df: df.price * df.qty,
            share=lambda df: (df.revenue / df.revenue.sum()).round(2))
    .rename(columns={"qty": "units"})
    .set_index("product")
)
print(report)
print(list(sales.columns))  # the original is unchanged
print(sales.apply(lambda row: f"{row['product']}:{row.qty}", axis=1).tolist())
print(sales["price"].map({500: "mid", 400: "low"}).tolist())
```

```text
         price  units  revenue  share
product                              
Sencha     500      3     1500   0.43
Assam      400      5     2000   0.57
['product', 'price', 'qty']
['Sencha:3', 'Assam:5']
['mid', 'low']
```

- `assign` with a `lambda` sees columns created earlier in the same call.
- `map` replaces `Series` values by a dictionary or a function.
- `apply(axis=1)` is a Python loop over rows: convenient but slow.

## Typical mistakes

- `apply` where a vector operation exists.
- Adding two columns from different tables with different indexes.
- `inplace=True` in the hope of saving memory: there is usually no gain.

## Related materials

- [01 · NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [Data alignment and arithmetic](https://pandas.pydata.org/docs/user_guide/dsintro.html#data-alignment-and-arithmetic)
- [dtypes](https://pandas.pydata.org/docs/user_guide/basics.html#dtypes)
- [Working with text data](https://pandas.pydata.org/docs/user_guide/text.html)
