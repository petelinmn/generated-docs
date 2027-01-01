---
title: "07 · Joins and reshaping: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Joins and reshaping: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [grouping](../06-groupby/basics.en.md) · **Time:** ~1 h

## What this module is about

Orders are in one file, prices in another, and the yearly report was sent as a table where every month is a column. By the end of the module the reader can:

- attach a reference table without losing rows;
- notice that there are more rows than before;
- change the shape of a table for the task.

## Model: two piles of cards

A **join** (`merge`) is taking an order card and finding a card with the same tea name in the pile of prices. Three troubles are possible: there is no pair; there are two pairs; the keys are written differently. **Stacking** (`concat`) is simpler: one pile is put on another.

```mermaid
flowchart LR
  O[orders: 4 rows] --> M{merge on tea}
  T[teas: 3 rows] --> M
  M -->|inner| I[3 rows: only pairs]
  M -->|left| L[4 rows: every order]
```

## Setup

`python -m pip install pandas`. The file `data.py`:

```python
import pandas as pd

orders = pd.DataFrame(
    {"order": [1, 2, 3, 4], "customer": ["anna", "boris", "anna", "zoe"], "tea": ["sencha", "assam", "oolong", "sencha"],
     "packs": [2, 1, 3, 1]}
)
teas = pd.DataFrame({"tea": ["sencha", "assam", "matcha"], "price": [450, 300, 900]})
```

## A join

```python
from data import orders, teas

print(orders.merge(teas, on="tea"))
print()
full = orders.merge(teas, on="tea", how="left", validate="many_to_one", indicator=True)
full["total"] = full["packs"] * full["price"]
print(full)
print()
print("orders with an unknown tea:", full.loc[full["_merge"] == "left_only", "order"].tolist())
```

```bash
python merge.py
```

```text
   order customer     tea  packs  price
0      1     anna  sencha      2    450
1      2    boris   assam      1    300
2      4      zoe  sencha      1    450

   order customer     tea  packs  price     _merge  total
0      1     anna  sencha      2  450.0       both  900.0
1      2    boris   assam      1  300.0       both  300.0
2      3     anna  oolong      3    NaN  left_only    NaN
3      4      zoe  sencha      1  450.0       both  450.0

orders with an unknown tea: [3]
```

Walkthrough:

- The default is `how="inner"`: order 3 disappeared silently, because there is no oolong in the price list.
- `how="left"` kept all orders. There is no price, hence `NaN`, and the column became fractional.
- `_merge` shows rows without a pair: their list is the first thing worth looking at.

| `how` | What stays |
|---|---|
| `inner` | only pairs |
| `left` | everything on the left |
| `right` | everything on the right |
| `outer` | everything |
| `cross` | each with each, without a key |

## Extra rows

```python
import pandas as pd

from data import orders, teas

prices = pd.concat([teas, pd.DataFrame({"tea": ["sencha"], "price": [470]})])  # sencha is there twice
print("rows before:", len(orders), "after:", len(orders.merge(prices, on="tea", how="left")))
try:
    orders.merge(prices, on="tea", how="left", validate="many_to_one")
except pd.errors.MergeError as error:
    print("MergeError:", str(error).splitlines()[0])
```

```bash
python dup.py
```

```text
rows before: 4 after: 6
MergeError: Merge keys are not unique in right dataset; not a many-to-one merge
```

Sencha is written in the price list twice, so every order of it doubled, and the revenue is inflated. pandas gives no error: such a join is legal. `validate="many_to_one"` demands unique keys on the right.

## Stacking

```python
import pandas as pd

january = pd.DataFrame({"tea": ["sencha", "assam"], "packs": [5, 2]})
february = pd.DataFrame({"tea": ["sencha", "oolong"], "packs": [7, 1], "discount": [10, 0]})
year = pd.concat({"jan": january, "feb": february}, names=["month"]).reset_index(level="month")
print(year)
print(year.index.tolist(), "→ ignore_index:", pd.concat([january, february], ignore_index=True).index.tolist())
```

```bash
python concat.py
```

```text
  month     tea  packs  discount
0   jan  sencha      5       NaN
1   jan   assam      2       NaN
0   feb  sencha      7      10.0
1   feb  oolong      1       0.0
[0, 1, 0, 1] → ignore_index: [0, 1, 2, 3]
```

- There was no `discount` column in January, hence `NaN` there.
- The keys of the dictionary became the column `month`: it is visible where a row came from.
- Row numbers repeat; if they are not needed, use `ignore_index=True`.

## The long and wide form

```python
import pandas as pd

wide = pd.DataFrame({"tea": ["sencha", "assam"], "jan": [5, 2], "feb": [7, 3]})
long = wide.melt(id_vars="tea", var_name="month", value_name="packs")
print(long)
print()
print(long.pivot(index="tea", columns="month", values="packs"))
print()
again = pd.concat([long, pd.DataFrame({"tea": ["assam"], "month": ["jan"], "packs": [4]})])
try:
    again.pivot(index="tea", columns="month", values="packs")
except ValueError as error:
    print("pivot:", error)
print(again.pivot_table(index="tea", columns="month", values="packs", aggfunc="sum"))
```

```bash
python shape.py
```

```text
      tea month  packs
0  sencha   jan      5
1   assam   jan      2
2  sencha   feb      7
3   assam   feb      3

month   feb  jan
tea             
assam     3    2
sencha    7    5

pivot: Index contains duplicate entries, cannot reshape
month   feb  jan
tea             
assam     3    6
sencha    7    5
```

- `melt` turned the month columns into values: now it is possible to group and filter by month.
- `pivot` returned the previous look; the months are in alphabetical order.
- Two records for assam in January: `pivot` refused, `pivot_table` added them up.

## When to use

| Criterion | `merge` | `map` with a Series | SQL `JOIN` |
|---|---|---|---|
| several columns | yes | one at a time | yes |
| a check of duplicates | `validate` | an error on a duplicate | a `UNIQUE` constraint |
| data larger than memory | no | no | yes |

## Try it yourself

<details>
<summary>Replace `how="left"` with `how="outer"` in the first example.</summary>


A row of matcha without an order appears: five rows, its `order` and `packs` are empty.


</details>

<details>
<summary>Write `"Sencha "` instead of `"sencha"` in an order.</summary>


There is no pair: keys are compared exactly. First `str.strip().str.lower()`.


</details>

## Beginner mistakes

- ❌ Not counting rows before and after → ✅ `validate` and comparing `len`.
- ❌ The default `inner` for a reference table → ✅ `left` and a check of `_merge`.
- ❌ Joining files one by one in a loop → ✅ a list and one `concat`.

## Summary

- The kind of join decides the fate of rows without a pair.
- The uniqueness of a key must be checked.
- Calculate in the long form, show in the wide one.

**Next:** data with dates: weeks, months, time zones: [module 08](../08-time-series/overview.en.md).

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Cleaning data](../05-cleaning/overview.en.md)
- [Joins in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)

## Sources

- [Merge, join, concatenate and compare](https://pandas.pydata.org/docs/user_guide/merging.html)
- [Reshaping and pivot tables](https://pandas.pydata.org/docs/user_guide/reshaping.html)
