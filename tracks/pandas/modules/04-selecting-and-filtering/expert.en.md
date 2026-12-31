---
title: "04 · Selecting and filtering: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Selecting and filtering: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Alignment and missing labels

```python
import pandas as pd

from shop import sales

bonus = pd.Series({"p3": 1, "p1": 2, "p9": 3})
sales["bonus"] = bonus
print(sales["bonus"].tolist())
print(sales["price"].where(sales["price"] < 500, 500).tolist())
print(sales["price"].mask(sales["price"] < 500).isna().sum())
print(sales.at["p3", "price"], sales.iat[2, 2])
try:
    sales.loc["p9"]
except KeyError as error:
    print("KeyError", error)
print(sales.reindex(["p1", "p9"])["product"].tolist())
```

```bash
python align.py
```

```text
[2.0, nan, 1.0, nan, nan]
[450, 300, 500, 500, 250]
3
900 900
KeyError 'p9'
['sencha', nan]
```

- Assigning a `Series` goes **by labels**, not by order: `p9` was dropped, the other rows got a gap.
- `where` keeps values where the condition is true, `mask` the opposite.
- `loc` with a missing label is a `KeyError`; `reindex` creates a row with gaps.

## Reference

| Tool | Takes | Specifics |
|---|---|---|
| `[]` | a name, a list of names, a mask, a row slice | the meaning depends on the argument |
| `loc` | labels, a mask, a callable | the slice end is included |
| `iloc` | positions, a boolean array | the end is excluded |
| `at`, `iat` | one cell | faster for a scalar |
| `xs` | a `MultiIndex` level | selection by one level |

A callable is handy in chains: `df.loc[lambda d: d["price"] < 500]`.

## Gotchas

- An index with integer labels: `s[0]` is a label, not a position; write `loc` or `iloc` explicitly.
- Repeated labels: `loc` returns several rows instead of one.
- A label slice of an unsorted index with a missing bound is a `KeyError`.
- A mask with another index is aligned by labels and may not match in length.
- `inplace=True` does not save memory and breaks chains.

## Interview questions

<details>
<summary>`loc` and `iloc`?</summary>


Labels and positions.


</details>

<details>
<summary>Why does a `loc` slice include the end?</summary>


Labels need not be ordered numbers.


</details>

<details>
<summary>Why does `and` not work?</summary>


A `Series` has no single truth value.


</details>

<details>
<summary>What is a boolean mask?</summary>


A `Series` of `True`/`False` for picking rows.


</details>

<details>
<summary>What is copy-on-write?</summary>


A selection is copied when changed; the source stays.


</details>

<details>
<summary>Why does `df[m]["a"] = 1` not work?</summary>


The assignment goes to a temporary object.


</details>

<details>
<summary>What does `where` do?</summary>


Keeps values by condition, replaces the rest.


</details>

<details>
<summary>How is a `Series` assigned to a column?</summary>


By index labels.


</details>

<details>
<summary>When `at`?</summary>


A single cell.


</details>

<details>
<summary>How to select numeric columns?</summary>


`select_dtypes("number")`.


</details>

## Code review checklist

- Assignment through `loc`, no chains.
- Explicit `loc` or `iloc` with integer labels.
- Conditions are parenthesised.
- No loops over rows where a column operation exists.
- `query` gets no user input.

## Related materials

- [Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Data cleaning](../05-cleaning/overview.en.md)
- [SELECT in SQL](../../../sql/modules/02-select/overview.en.md)

## Sources

- [Indexing: returning a view versus a copy](https://pandas.pydata.org/docs/user_guide/indexing.html)
- [MultiIndex / advanced indexing](https://pandas.pydata.org/docs/user_guide/advanced.html)
- [DataFrame.where](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.where.html)
