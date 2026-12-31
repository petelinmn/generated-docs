---
title: "07 · Joins and reshaping: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 07 · Joins and reshaping: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Gotchas with output

```python
import pandas as pd

left = pd.DataFrame({"code": [1, 2, None], "a": ["x", "y", "z"]})
right = pd.DataFrame({"code": [1, None, None], "b": ["p", "q", "r"]})
print("NaN keys match each other:", len(left.merge(right, on="code")), "rows")

numbers = pd.DataFrame({"code": [1, 2]})
strings = pd.DataFrame({"code": ["1", "2"]})
try:
    numbers.merge(strings, on="code")
except ValueError as error:
    print("ValueError:", str(error).split(".")[0])

counts = pd.DataFrame({"code": [1, 2], "packs": [5, 6]})
joined = pd.DataFrame({"code": [1, 3]}).merge(counts, on="code", how="left")
print("int became", joined["packs"].dtype)

same = pd.DataFrame({"code": [1], "name": ["old"]}).merge(pd.DataFrame({"code": [1], "name": ["new"]}), on="code")
print("same names:", same.columns.tolist())
```

```bash
python traps.py
```

```text
NaN keys match each other: 3 rows
ValueError: You are trying to merge on int64 and str columns for key 'code'
int became float64
same names: ['code', 'name_x', 'name_y']
```

- Empty keys in pandas **match** each other, in SQL they do not. Remove them before a join.
- Keys of different types: a number and a string are an error; convert the types explicitly.
- Whole numbers became fractional because of `NaN`; the `Int64` type stores missing values without this.
- Equal columns got `_x` and `_y`; set `suffixes` or remove the extra column in advance.

## Reference

| Function | What it does |
|---|---|
| `merge(left_on=, right_on=)` | keys with different names |
| `merge(how="left_anti")` | rows on the left without a pair |
| `merge(validate=)` | `one_to_one`, `one_to_many`, `many_to_one` |
| `join` | a join by the index |
| `merge_ordered` | with sorting and filling gaps |
| `merge_asof` | the nearest record in order |
| `concat(axis=1)` | side by side, aligned by the index |
| `melt`, `pivot`, `pivot_table` | the shape |
| `stack`, `unstack` | an index level ↔ columns |
| `wide_to_long` | names like `packs2025` |
| `crosstab` | a table of frequencies |
| `combine_first`, `update` | fill gaps from another table |

## More gotchas

- `concat(axis=1)` joins by the index and not by the order: after a filter rows do not match.
- `pivot_table` computes the **mean** by default and not the sum.
- `pivot_table` silently drops rows with an empty key (`dropna=True`).
- A many-to-many join grows as a product: 10,000 equal keys on both sides are 100 million rows.
- Keys of the `category` type with different categories lose the type.

## Interview questions

<details>
<summary>How does `merge` differ from `concat`?</summary>


The first looks for pairs by a key, the second stacks tables.


</details>

<details>
<summary>Why are there more rows after a join?</summary>


The key on the right repeats.


</details>

<details>
<summary>How do you prevent it?</summary>


`validate="many_to_one"` and comparing the number of rows.


</details>

<details>
<summary>How do you find rows without a pair?</summary>


`indicator=True` or `how="left_anti"`.


</details>

<details>
<summary>Do `NaN`s in keys match?</summary>


In pandas yes, unlike SQL.


</details>

<details>
<summary>How does `pivot` differ from `pivot_table`?</summary>


The first only changes the shape, the second also aggregates.


</details>

<details>
<summary>What is the long form?</summary>


One row is one observation, the names of measurements became values.


</details>

<details>
<summary>How do you attach a currency rate for a date?</summary>


`merge_asof`.


</details>

<details>
<summary>What does `stack` do?</summary>


Moves a level of columns into the row index.


</details>

<details>
<summary>When do you join in the database?</summary>


When the tables are already there and a small part of the result is needed.


</details>

## Code review checklist

- Every `merge` has `how` and `validate`.
- Rows without a pair are counted and explained.
- The types and the case of keys are normalized.
- `pivot_table` has an explicit `aggfunc`.
- There are no joins in a loop.

## Related materials

- [Grouping](../06-groupby/overview.en.md)
- [Cleaning data](../05-cleaning/overview.en.md)
- [Joins in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)

## Sources

- [DataFrame.merge](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.merge.html)
- [DataFrame.pivot_table](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.pivot_table.html)
