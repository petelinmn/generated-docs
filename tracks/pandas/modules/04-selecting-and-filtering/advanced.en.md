---
title: "04 · Selecting and filtering: advanced"
lang: en
track: pandas
kind: module
doc: advanced
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 04 · Selecting and filtering: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Copy-on-write

Since pandas 3.0 this is the only mode. A selection may temporarily share memory with the source but is copied on the first change.

```python
import warnings

from shop import sales

with warnings.catch_warnings(record=True) as caught:
    warnings.simplefilter("always")
    sales[sales["price"] > 500]["sold"] = 0
print(sales["sold"].tolist())
print(caught[0].category.__name__)

prices = sales["price"]
prices.iloc[0] = 1
print(prices.iloc[0], sales.loc["p1", "price"])
```

```bash
python chained.py
```

```text
[12, 30, 4, 7, 19]
ChainedAssignmentError
1 450
```

- **Chained assignment** (`df[mask]["col"] = ...`) changes nothing: the value is written into a temporary object. pandas warns about it.
- Changing `prices` did not touch the table.
- The former `SettingWithCopyWarning` and "defensive" `.copy()` calls are no longer needed.

## Other ways to select

```python
from shop import sales

limit = 500
print(sales.query("kind == 'green' and price < @limit")["product"].tolist())
print(sales[sales["price"].between(300, 650)]["product"].tolist())
print(sales.sort_values(["kind", "price"], ascending=[True, False])["product"].tolist())
print(sales.nlargest(2, "sold")["product"].tolist())
print(sales.filter(like="pri", axis=1).columns.tolist())
print(sales.select_dtypes("number").columns.tolist())
```

```bash
python query.py
```

```text
['sencha', 'gunpowder']
['sencha', 'assam', 'longjing']
['assam', 'puer', 'longjing', 'sencha', 'gunpowder']
['assam', 'gunpowder']
['price']
['price', 'sold']
```

`query` takes a condition as a string, `@` inserts a Python variable. A string from user input must not be passed to `query`: it is an expression, not data.

## Related materials

- [Series and DataFrame](../02-series-and-dataframe/overview.en.md)
- [Data cleaning](../05-cleaning/overview.en.md)
- [SELECT in SQL](../../../sql/modules/02-select/overview.en.md)

## Sources

- [Copy-on-Write](https://pandas.pydata.org/docs/user_guide/copy_on_write.html)
- [The query() method](https://pandas.pydata.org/docs/user_guide/indexing.html#the-query-method)
- [Sorting](https://pandas.pydata.org/docs/user_guide/basics.html#sorting)
