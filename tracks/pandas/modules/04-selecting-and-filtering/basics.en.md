---
title: "04 · Selecting and filtering: basics"
lang: en
track: pandas
kind: module
doc: basics
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Selecting and filtering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-series-and-dataframe/basics.en.md), [module 03](../03-loading-data/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" sales table is loaded. Questions start at once: which green teas are cheaper than 500, raise their prices by 50, drop extra columns. All of it is selecting a part of a table. By the end of the module the reader can:

- select columns and rows by names, positions and conditions;
- change the selected values;
- tell when a change touches the source table.

## Model: the address of a cell

A `DataFrame` row has two "addresses": a **label** from the index and a **position** counted from zero. It is like a flat number and the ordinal number of the door from the entrance.

```mermaid
flowchart LR
  D[DataFrame] --> C["df[column]<br/>columns by name"]
  D --> L["df.loc[rows, columns]<br/>by label or mask"]
  D --> I["df.iloc[rows, columns]<br/>by position"]
```

## Setup

The `shop.py` file:

```python
import pandas as pd

sales = pd.DataFrame(
    {
        "product": ["sencha", "assam", "puer", "longjing", "gunpowder"],
        "kind": ["green", "black", "dark", "green", "green"],
        "price": [450, 300, 900, 650, 250],
        "sold": [12, 30, 4, 7, 19],
    },
    index=["p1", "p2", "p3", "p4", "p5"],
)
```

## Columns and rows

```python
from shop import sales

print(type(sales["price"]).__name__, type(sales[["price"]]).__name__)
print(sales[["product", "price"]].head(2))
print(sales.loc["p2", "product"], sales.iloc[1, 0])
print(sales.loc["p2":"p4", ["product", "sold"]])
print(sales.iloc[1:3, [0, 3]])
```

```bash
python columns.py
```

```text
Series DataFrame
   product  price
p1  sencha    450
p2   assam    300
assam assam
     product  sold
p2     assam    30
p3      puer     4
p4  longjing     7
   product  sold
p2   assam    30
p3    puer     4
```

Walkthrough:

- One column by name is a `Series`; a list of names gives a `DataFrame`, even with one name.
- `loc["p2", "product"]` and `iloc[1, 0]` point at one cell.
- The `loc["p2":"p4"]` slice **includes** `p4`: labels are not numbers, there may be no "next after the end".
- The `iloc[1:3]` slice **excludes** position 3, as with lists.

## Masks

Comparing a column with a value gives a `Series` of `True` and `False` — a **mask**. Passed to `loc`, it keeps the rows with `True`.

```python
from shop import sales

mask = sales["price"] < 500
print(mask.tolist())
print(sales.loc[mask, "product"].tolist())
both = sales[(sales["kind"] == "green") & (sales["price"] < 500)]
print(both["product"].tolist())
print(sales.loc[~sales["kind"].isin(["green", "black"]), "product"].tolist())
try:
    sales[sales["price"] > 300 and sales["sold"] > 5]
except ValueError as error:
    print(str(error).split(".")[0])
```

```bash
python mask.py
```

```text
[True, True, False, False, True]
['sencha', 'assam', 'gunpowder']
['sencha', 'gunpowder']
['puer']
The truth value of a Series is ambiguous
```

- `&` is "and", `|` "or", `~` "not". Parentheses are required: `&` binds tighter than `<` and `==`.
- `and` and `or` do not work: they need one true or false value, and here there are five.
- `isin` replaces a chain of comparisons.

## Changing values

```python
from shop import sales

sales.loc[sales["kind"] == "green", "price"] += 50
print(sales["price"].tolist())

cheap = sales[sales["price"] < 500]
cheap.loc[:, "sold"] = 0
print(cheap["sold"].tolist(), sales["sold"].tolist())

sales["revenue"] = sales["price"] * sales["sold"]
print(sales.loc["p1", "revenue"])
```

```bash
python assign.py
```

```text
[500, 300, 900, 700, 300]
[0, 0] [12, 30, 4, 7, 19]
6000
```

- `loc[mask, column]` changed the needed rows of the source table.
- `cheap` was obtained by a selection and behaves as a separate table: zeroing did not touch `sales`. This is the **copy-on-write** rule: changing the result of any selection does not change the source.
- Assigning to a new name adds a column; the computation runs over the whole column with no loop.

## When to use

| Need | Way |
|---|---|
| rows by condition | `df[mask]` or `df.loc[mask]` |
| a condition and some columns | `df.loc[mask, ["a", "b"]]` |
| the first N | `head`, `nlargest` |
| change a part of a table | `df.loc[mask, column] = value` |

Iterating rows with `for` is appropriate only for side effects (sending a letter): for computations it is slower and longer.

## Try it yourself

<details>
<summary>What does `sales.loc["p2":"p2"]` print, and `sales.iloc[1:1]`?</summary>


The first one row (the end is included), the second an empty table.


</details>

<details>
<summary>Remove the parentheses: `sales["kind"] == "green" & sales["price"] < 500`. What happens?</summary>


An error: `"green" & sales["price"]` is computed first.


</details>

## Beginner mistakes

- ❌ `df[mask]["a"] = 1` → ✅ `df.loc[mask, "a"] = 1`.
- ❌ `and`, `or`, `not` → ✅ `&`, `|`, `~`.
- ❌ Confusing the label `loc[0]` with the position `iloc[0]` → ✅ after filtering the index no longer starts at zero.
- ❌ A loop over rows for a computation → ✅ operations on columns.

## Summary

- `loc` is labels and masks, `iloc` positions.
- A mask is a column of boolean values.
- Change with a single `loc` access.
- A selection behaves as a copy.

**Next:** real data has gaps, repeats and numbers written as strings: [module 05](../05-cleaning/overview.en.md).

## Related materials

- [Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Data cleaning](../05-cleaning/overview.en.md)
- [SELECT in SQL](../../../sql/modules/02-select/overview.en.md)

## Sources

- [Indexing and selecting data](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [Boolean indexing](https://pandas.pydata.org/docs/user_guide/indexing.html#boolean-indexing)
- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
