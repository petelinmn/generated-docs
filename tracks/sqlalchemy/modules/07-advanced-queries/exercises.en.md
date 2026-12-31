---
title: "Exercises: 07 · Advanced queries"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Advanced queries

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The data is `data.py` from the basics.

## 1. A customer's share

**Task:** print the total and the percentage of all revenue for every customer with orders, with one query.

<details>
<summary>Hint</summary>


A window function can work on top of an aggregate: `func.sum(total).over()`.


</details>

<details>
<summary>Solution</summary>


The query `share` in the solution of task 2: an empty window `over()` is all groups at once.


</details>

## 2. Two best orders

**Task:** find the two largest orders of every customer.

<details>
<summary>Solution</summary>


```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

total = func.sum(Order.total)
share = (
    select(Customer.name, total, func.round(100.0 * total / func.sum(total).over()).label("percent"))
    .join(Order.customer)
    .group_by(Customer.name)
    .order_by(total.desc())
)
best_two = (
    select(Order.customer_id, Order.total,
           func.row_number().over(partition_by=Order.customer_id, order_by=Order.total.desc()).label("place"))
    .subquery()
)
top = (
    select(Customer.name, best_two.c.total)
    .join(best_two, best_two.c.customer_id == Customer.id)
    .where(best_two.c.place <= 2)
    .order_by(Customer.name, best_two.c.place)
)
with Session(engine) as session:
    print("share:", session.execute(share).all())
    print("top 2:", session.execute(top).all())
```

```bash
python ex.py
```

```text
share: [('Anna', 1200, 55.0), ('Boris', 1000, 45.0)]
top 2: [('Anna', 700), ('Anna', 300), ('Boris', 900), ('Boris', 100)]
```


</details>

## 3. Replenishing without waste

**Task:** write an upsert for PostgreSQL that does not create a new row version if the count did not change.

<details>
<summary>Solution</summary>


```python
from sqlalchemy.dialects.postgresql import insert

statement = insert(Stock).values(arrived)
statement = statement.on_conflict_do_update(
    index_elements=[Stock.tea],
    set_={"count": statement.excluded.count},
    where=Stock.count.is_distinct_from(statement.excluded.count),
)
```

The `where` condition skips rows without changes: fewer dead versions and less work for `VACUUM`. `RETURNING` does not return skipped rows.


</details>
