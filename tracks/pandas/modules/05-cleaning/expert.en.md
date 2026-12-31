---
title: "05 · Data cleaning: expert"
lang: en
track: pandas
kind: module
doc: expert
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Data cleaning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Strings

Since pandas 3.0 strings have the `str` type by default (not `object`), and a gap in it is `NaN`. The `.str` methods support regular expressions.

```python
import pandas as pd

lines = pd.Series(["Sencha 100 g", "Assam 250g", "gift card"])
parts = lines.str.extract(r"^(?P<name>\D+?)\s*(?P<grams>\d+)\s*g$")
print(parts)
print(lines.str.contains("assam", case=False).tolist())
print(lines.str.split().str[0].tolist())
```

```bash
python extract.py
```

```text
     name grams
0  Sencha   100
1   Assam   250
2     NaN   NaN
[False, True, False]
['Sencha', 'Assam', 'gift']
```

## Kinds of gaps

| Value | Where | The `x == x` comparison |
|---|---|---|
| `NaN` | `float64`, `str` | `False` |
| `NaT` | dates and durations | `False` |
| `pd.NA` | `Int64`, `boolean`, `string` | `<NA>` |
| `None` | `object` | `True` |

## Gotchas

- `astype(str)` before cleaning turned a gap into the string `"nan"` in older versions; check the result on yours.
- `bool(pd.NA)` raises `TypeError`.
- Integers with gaps without `Int64` become `float64`, and large identifiers lose precision.
- `inplace` on a column taken from a table does not change the table (copy-on-write).
- `replace` changes whole values, `str.replace` parts of strings.

## Interview questions

<details>
<summary>How to find gaps?</summary>


`isna().sum()`.


</details>

<details>
<summary>Why did an integer column become fractional?</summary>


A gap appeared.


</details>

<details>
<summary>`NaN == NaN`?</summary>


`False`.


</details>

<details>
<summary>How does `count` differ from `len`?</summary>


It does not count gaps.


</details>

<details>
<summary>`replace` and `str.replace`?</summary>


Whole values and substrings.


</details>

<details>
<summary>Why `errors="coerce"`?</summary>


To get a gap instead of an exception.


</details>

<details>
<summary>When `category`?</summary>


Few distinct values, many rows.


</details>

<details>
<summary>How to remove repeats by one column?</summary>


`drop_duplicates(subset=[...])`.


</details>

<details>
<summary>What is `pd.NA`?</summary>


The gap of nullable types.


</details>

<details>
<summary>Why give the date format explicitly?</summary>


Not to swap day and month and to notice errors.


</details>

## Code review checklist

- Gaps are handled deliberately per column.
- Dropped rows are accounted for and visible.
- The date format is set.
- Keys are checked for repeats.
- Cleaning is repeatable from the source file, not hand editing.

## Related materials

- [Selecting and filtering](../04-selecting-and-filtering/overview.en.md)
- [Grouping](../06-groupby/overview.en.md)
- [Data engineering](../../../data-engineering/overview.en.md)

## Sources

- [Missing data: NA semantics](https://pandas.pydata.org/docs/user_guide/missing_data.html)
- [Migration guide for the new string data type](https://pandas.pydata.org/docs/user_guide/migration-3-strings.html)
- [Series.str.extract](https://pandas.pydata.org/docs/reference/api/pandas.Series.str.extract.html)
