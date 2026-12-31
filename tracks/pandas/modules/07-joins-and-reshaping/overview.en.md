---
title: "07 · Joins and reshaping"
lang: en
track: pandas
kind: module
doc: overview
slug: 07-joins-and-reshaping
part: 2
levels: [1, 2, 3, 4]
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Joins and reshaping

🌐 [Русский](overview.ru.md) · **English**

> `merge` joins tables by a key, `concat` stacks them, `melt` and `pivot` change the shape: the long one is convenient for calculations, the wide one for people.

## In short

The module joins the stall's orders with a price list, finds orders without a price and extra rows, turns a report by months into a long table and back.

## Key ideas

- The kind of join decides what happens to rows without a pair.
- A repeated key on the right multiplies rows: `validate` catches it.
- `indicator=True` shows where a row came from.
- The long form: one row is one observation.
- `pivot` demands unique pairs, `pivot_table` folds them.

## Minimal example

The data is described in [the basics](basics.en.md):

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

## When to use it and when not

| Task | Tool |
|---|---|
| add columns from a reference table | `merge(how="left", validate="many_to_one")` |
| put monthly files together | `concat` |
| turn month columns into rows | `melt` |
| a report to read | `pivot_table` |
| tables in one database | `JOIN` in SQL |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `merge`, `concat`, `melt`, `pivot` |
| [2. Advanced](advanced.en.md) | `stack`, `merge_asof`, nested data |
| [3. Expert](expert.en.md) | a reference, empty keys, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn pandas 07-joins-and-reshaping level 5` |
| 6. Tests | not created yet — `/learn pandas 07-joins-and-reshaping level 6` |

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Cleaning data](../05-cleaning/overview.en.md)
- [Joins in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
