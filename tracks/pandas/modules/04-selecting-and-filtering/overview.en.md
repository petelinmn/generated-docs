---
title: "04 · Selecting and filtering"
lang: en
track: pandas
kind: module
doc: overview
slug: 04-selecting-and-filtering
part: 1
levels: [1, 2, 3, 4]
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Selecting and filtering

🌐 [Русский](overview.ru.md) · **English**

> Columns are taken by name, rows by label (`loc`), position (`iloc`) or condition.

## In short

The module covers selecting rows and columns, boolean masks, assignment and the copy-on-write rule.

## Key ideas

- `df["a"]` is a `Series`, `df[["a"]]` a `DataFrame`.
- `loc` selects by labels and includes the end of a slice; `iloc` by positions and excludes it.
- A condition gives a mask of `True` and `False`.
- Conditions are combined with `&`, `|`, `~` and parenthesised.
- A table is changed with one access: `df.loc[mask, column] = value`.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| by labels and condition | `loc` |
| by row number | `iloc` |
| a single value in a loop | `at`, `iat` (better without a loop) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `[]`, `loc`, `iloc`, masks, assignment |
| [2. Advanced](advanced.en.md) | copy-on-write, `query`, `isin`, `between`, sorting |
| [3. Expert](expert.en.md) | index alignment, `at`, `where`, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 04-selecting-and-filtering level 5` |
| 6. Tests | not created yet — `/learn pandas 04-selecting-and-filtering level 6` |

## Related materials

- [Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Data cleaning](../05-cleaning/overview.en.md)
- [SELECT in SQL](../../../sql/modules/02-select/overview.en.md)
- [11 · Polars (pandas)](../11-polars/overview.en.md)
