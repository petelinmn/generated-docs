---
title: "06 · Grouping: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Grouping: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## `apply` and built-in operations

`apply` takes any function of a group but calls Python once per group and guesses the shape of the result itself. The built-in `sum`, `mean`, `max`, `transform("...")`, `head`, `nlargest`, `rank` run in compiled code.

```python
from data import sales


def span(group):
    return group["revenue"].max() - group["revenue"].min()


print(sales.groupby("city")[["revenue"]].apply(span).to_dict())
fast = sales.groupby("city")["revenue"].agg(["max", "min"])
print((fast["max"] - fast["min"]).to_dict())
top = sales.sort_values("revenue", ascending=False).groupby("city").head(2)
print(top[["city", "revenue"]].sort_values(["city", "revenue"]).to_string(index=False))
```

```bash
python apply.py
```

```text
{'Kazan': 600, 'Moscow': 1950}
{'Kazan': 600, 'Moscow': 1950}
  city  revenue
 Kazan      900
 Kazan      900
Moscow     2250
Moscow     3150
```

## Reference

| Method | Result |
|---|---|
| `agg` | a row per group |
| `transform` | as many values as rows |
| `filter` | a subset of rows |
| `apply` | depends on the function |
| `size` | the number of rows, gaps included |
| `count` | the number of non-empty values per column |
| `resample` | grouping by time intervals |

## Gotchas

- In pandas 3 `apply` does not pass the key columns to the function.
- A function in `agg` given as a string (`"sum"`) is faster than a `lambda` or Python's `sum`.
- `first` skips gaps and takes the first non-empty value of each column: not necessarily the first row.
- Grouping by a `float` key is sensitive to rounding errors.
- Several functions on several columns give a `MultiIndex` in columns; named aggregation avoids this.

## Interview questions

<details>
<summary>What does split-apply-combine mean?</summary>


Split into groups, compute, assemble.


</details>

<details>
<summary>`agg` and `transform`?</summary>


A row per group and a value per row.


</details>

<details>
<summary>`size` and `count`?</summary>


All rows and non-empty values.


</details>

<details>
<summary>What about gaps in the key?</summary>


Dropped unless `dropna=False`.


</details>

<details>
<summary>How to get top-N in each group?</summary>


Sorting and `groupby().head(n)`.


</details>

<details>
<summary>The `HAVING` analogue?</summary>


`filter` or a mask on an aggregate.


</details>

<details>
<summary>Why is `apply` slow?</summary>


A Python call per group.


</details>

<details>
<summary>How does `pivot` differ from `pivot_table`?</summary>


`pivot` does not aggregate and requires unique pairs.


</details>

<details>
<summary>How to compute a share within a group?</summary>


Divide the value by `transform("sum")`.


</details>

<details>
<summary>Why is an average of averages wrong?</summary>


Groups have different sizes.


</details>

## Code review checklist

- The needed columns are selected before an aggregate.
- Gaps in keys are accounted for, totals match.
- `apply` only where there is no built-in operation.
- Data is sorted before `cumsum` and `shift`.
- Averages are computed from sums and counts.

## Related materials

- [Data cleaning](../05-cleaning/overview.en.md)
- [Aggregation in SQL](../../../sql/modules/04-aggregation/overview.en.md)
- [Window functions](../../../sql/modules/08-window-functions/overview.en.md)

## Sources

- [Flexible apply](https://pandas.pydata.org/docs/user_guide/groupby.html#flexible-apply)
- [GroupBy reference](https://pandas.pydata.org/docs/reference/groupby.html)
- [pivot_table](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.pivot_table.html)
