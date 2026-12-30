---
title: "02 · Series and DataFrame: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Series and DataFrame: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Copy-on-write

Since pandas 3.0 every derived object behaves as a copy: changing it does not affect the source. The physical copy is postponed until the first write.

```python
import pandas as pd

df = pd.DataFrame({"price": [500, 400], "qty": [3, 5]})

price = df["price"]
price.iloc[0] = 1            # changes only the derived object
print(df["price"].tolist(), price.tolist())

df[df["qty"] > 4]["price"] = 0   # chained assignment does nothing
print(df["price"].tolist())

df.loc[df["qty"] > 4, "price"] = 0
print(df["price"].tolist())

values = df.to_numpy()
print(values.flags.writeable, df["price"].to_numpy().flags.writeable)
```

```text
[500, 400] [1, 400]
[500, 400]
[500, 0]
False False
```

- A two-step assignment (`df[...]["col"] = …`) changes a temporary object.
- The right form is a single access, `loc[rows, column]`.
- The array from `to_numpy()` of one column may be read-only: it shares memory with the table.

## A multi-level index

```python
import pandas as pd

sales = pd.DataFrame({"city": ["Riga", "Riga", "Oslo"], "product": ["Sencha", "Assam", "Sencha"], "qty": [3, 5, 2]})
indexed = sales.set_index(["city", "product"]).sort_index()
print(indexed)
print(indexed.loc["Riga"])
print(indexed.loc[("Riga", "Assam"), "qty"])
print(indexed.xs("Sencha", level="product"))
```

```text
              qty
city product     
Oslo Sencha     2
Riga Assam      5
     Sencha     3
         qty
product     
Assam      5
Sencha     3
5
      qty
city     
Oslo    2
Riga    3
```

A `MultiIndex` allows selecting by the outer level and by any level through `xs`. A sorted index makes selection faster. It mostly appears after `groupby` and `pivot`; `reset_index()` returns ordinary columns.

## Gotcha: labels and positions

```python
import pandas as pd

df = pd.DataFrame({"qty": [3, 5]}, index=[10, 20])
print(df["qty"][10], df["qty"].iloc[0])
try:
    df["qty"][0]
except KeyError as error:
    print("KeyError:", error)
dup = pd.Series([1, 2], index=["a", "a"])
print(dup["a"].tolist(), dup.index.is_unique)
if not df.empty and (df["qty"] > 4).any():
    print("some rows are large")
try:
    bool(df["qty"] > 4)
except ValueError:
    print("the truth value of a Series is ambiguous")
```

```text
3 3
KeyError: 0
[1, 2] False
some rows are large
the truth value of a Series is ambiguous
```

- `df["qty"][0]` looks for the label `0`, not the first row. Use `iloc` for positions.
- Index labels may repeat, and then an access returns several values.
- A `Series` has no truth value: use `any`, `all`, `empty`.

## Reference

| Attribute or method | Purpose |
|---|---|
| `index`, `columns`, `dtypes`, `shape`, `empty` | description |
| `info`, `describe`, `memory_usage` | summary |
| `set_index`, `reset_index`, `rename`, `reindex` | working with labels |
| `assign`, `drop`, `astype` | columns |
| `sort_values`, `sort_index`, `nlargest` | order |
| `to_numpy`, `to_dict`, `to_list` | export |

## Interview questions

<details>
<summary>`Series` and `DataFrame`?</summary>


A one-dimensional labelled array and a table of such columns with a shared index.


</details>

<details>
<summary>What is the index for?</summary>


Row labels for alignment, fast lookup and joins.


</details>

<details>
<summary>What is copy-on-write?</summary>


A derived object does not change the source; a copy is made on write.


</details>

<details>
<summary>Why does `df[mask]["a"] = 1` not work?</summary>


The write goes into a temporary object. Use `df.loc[mask, "a"] = 1`.


</details>

<details>
<summary>Why did an integer column become `float64`?</summary>


A missing value appeared: `NaN` is a float. There is an `Int64` type.


</details>

<details>
<summary>What is `object`?</summary>


A column of references to Python objects: slow and with no type guarantee.


</details>

<details>
<summary>`map`, `apply`, `agg`?</summary>


`map` works on `Series` elements, `apply` on rows or columns, `agg` reduces.


</details>

<details>
<summary>What happens when `Series` with different labels are added?</summary>


The union of labels, unmatched ones give a missing value.


</details>

<details>
<summary>How to avoid loops over rows?</summary>


Vector operations, `np.where`, `map`, joins.


</details>

<details>
<summary>How does `loc` differ from square brackets?</summary>


`loc` selects rows and columns by labels in one action; `df[...]` depends on the argument type.


</details>

## Code review checklist

- No two-step assignment.
- Positions and labels are not mixed.
- Column types are set and checked.
- A row-wise `apply` is justified.
- Index alignment is accounted for.

## Related materials

- [01 · NumPy arrays](../01-numpy-arrays/overview.en.md)
- [Data analysis in Python](../../../python/modules/21-data-analysis/overview.en.md)
- [SQL track](../../../sql/overview.en.md)

## Sources

- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [MultiIndex / advanced indexing](https://pandas.pydata.org/docs/user_guide/advanced.html)
- [DataFrame API](https://pandas.pydata.org/docs/reference/frame.html)
