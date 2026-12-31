---
title: "Exercises: 07 · Joins and reshaping"
lang: en
track: pandas
kind: module
doc: exercises
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Joins and reshaping

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The data is `data.py`.

## 1. Tea nobody buys

**Task:** find the kinds in the price list that are not in the orders.

<details>
<summary>Hint</summary>


Rows on the left without a pair are needed.


</details>

<details>
<summary>Solution</summary>


The variable `never` in the solution of task 2: `how="left_anti"`.


</details>

## 2. A report with totals

**Task:** build a table "customer × tea" with sums and totals on the edges.

<details>
<summary>Solution</summary>


```python
from data import orders, teas

never = teas.merge(orders, on="tea", how="left_anti")
print("never ordered:", never["tea"].tolist())
report = (
    orders.merge(teas, on="tea", validate="many_to_one")
    .assign(total=lambda t: t["packs"] * t["price"])
    .pivot_table(index="customer", columns="tea", values="total", aggfunc="sum", fill_value=0, margins=True)
)
print(report)
```

```bash
python ex.py
```

```text
never ordered: ['matcha']
tea       assam  sencha   All
customer                     
anna          0     900   900
boris       300       0   300
zoe           0     450   450
All         300    1350  1650
```

`inner` dropped the oolong here: the report must say so.


</details>

## 3. Comparing two exports

**Task:** there are yesterday's and today's price lists. Find new, removed and changed kinds.

<details>
<summary>Solution</summary>


```python
both = old.merge(new, on="tea", how="outer", suffixes=("_old", "_new"), indicator=True, validate="one_to_one")
added = both[both["_merge"] == "right_only"]
removed = both[both["_merge"] == "left_only"]
changed = both[(both["_merge"] == "both") & (both["price_old"] != both["price_new"])]
```


</details>
