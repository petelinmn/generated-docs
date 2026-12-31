---
title: "06 · Grouping: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Grouping: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## `transform`, accumulation, group filtering

```python
from data import sales

total = sales.groupby("city")["revenue"].transform("sum")
print(total.tolist())
sales["share"] = (sales["revenue"] / total).round(2)
print(sales[["city", "revenue", "share"]].head(3))

sales["running"] = sales.groupby("city")["revenue"].cumsum()
sales["previous"] = sales.groupby("city")["revenue"].shift()
print(sales[["city", "revenue", "running", "previous"]])

big = sales.groupby("product").filter(lambda g: g["quantity"].sum() > 10)
print(big["product"].unique().tolist())
best = sales.loc[sales.groupby("city")["revenue"].idxmax(), ["city", "product", "revenue"]]
print(best)
```

```bash
python transform.py
```

```text
[6600, 2100, 6600, 6600, 2100, 2100]
     city  revenue  share
0  Moscow     2250   0.34
1   Kazan      900   0.43
2  Moscow     1200   0.18
     city  revenue  running  previous
0  Moscow     2250     2250       NaN
1   Kazan      900      900       NaN
2  Moscow     1200     3450    2250.0
3  Moscow     3150     6600    1200.0
4   Kazan      900     1800     900.0
5   Kazan      300     2100     900.0
['sencha']
     city product  revenue
1   Kazan  sencha      900
3  Moscow  sencha     3150
```

- `transform("sum")` repeats the group total in each of its rows: handy for shares and deviations.
- `cumsum` and `shift` compute within a group in row order, so sort by time first.
- `filter` keeps or drops whole groups.
- `idxmax` gives the label of the row with the largest value in each group.

## Grouping keys

```python
import pandas as pd

frame = pd.DataFrame({"kind": ["green", None, "green"], "n": [1, 2, 3]})
print(frame.groupby("kind")["n"].sum().to_dict())
print(frame.groupby("kind", dropna=False)["n"].sum().to_dict())

frame["kind"] = pd.Categorical(frame["kind"], categories=["black", "green"])
print(frame.groupby("kind")["n"].sum().to_dict())
print(frame.groupby("kind", observed=False)["n"].sum().to_dict())

numbers = pd.DataFrame({"k": ["b", "a", "b"], "n": [1, 2, 3]})
print(numbers.groupby("k")["n"].sum().index.tolist(), numbers.groupby("k", sort=False)["n"].sum().index.tolist())
print(numbers.groupby("k").size().to_dict(), numbers.groupby("k")["n"].count().to_dict())
```

```bash
python keys.py
```

```text
{'green': 4}
{'green': 4, nan: 2}
{'green': 4}
{'black': 0, 'green': 4}
['a', 'b'] ['b', 'a']
{'a': 1, 'b': 2} {'a': 1, 'b': 2}
```

- Rows with a gap in the key are dropped by default: the sums stop matching the total.
- For a categorical key, groups with no rows are not shown (`observed=True` by default in pandas 3).
- Keys are sorted; `sort=False` keeps the order of appearance.

## Related materials

- [Data cleaning](../05-cleaning/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Window functions](../../../sql/modules/08-window-functions/overview.en.md)

## Sources

- [Transformation](https://pandas.pydata.org/docs/user_guide/groupby.html#transformation)
- [Filtration](https://pandas.pydata.org/docs/user_guide/groupby.html#filtration)
- [NA group handling](https://pandas.pydata.org/docs/user_guide/groupby.html#groupby-dropna)
