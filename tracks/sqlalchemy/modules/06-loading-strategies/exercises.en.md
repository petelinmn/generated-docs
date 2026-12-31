---
title: "Exercises: 06 · Loading strategies"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Exercises: 06 · Loading strategies

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `data.py` file is from the [basics](basics.en.md).

## 1. Numbers only

**Task:** print the number of lines of each order with one query, without loading objects.

<details>
<summary>Hint</summary>


`func.count` and `group_by`.


</details>

<details>
<summary>Solution</summary>


```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Line, Order, engine, queries

with Session(engine) as session:
    queries.clear()
    statement = (
        select(Order.id, func.count(Line.id))
        .join(Order.lines)
        .group_by(Order.id)
        .order_by(Order.id)
    )
    print(session.execute(statement).all())
    print("queries:", len(queries))
```

```bash
python ex.py
```

```text
[(1, 2), (2, 2), (3, 2), (4, 2), (5, 2)]
queries: 1
```

Orders without lines disappear with `join`; they need `outerjoin`.


</details>

## 2. An N+1 test

**Task:** write a check that a report fits into three queries for any number of orders.

<details>
<summary>Hint</summary>


The `queries` list from `data.py`.


</details>

<details>
<summary>Solution</summary>


```python
def test_report_queries():
    queries.clear()
    with Session(engine) as session:
        build_report(session)
    assert len(queries) <= 3
```


</details>

## 3. A filter and the full collection

**Task:** select orders containing `assam` but show all their lines.

<details>
<summary>Hint</summary>


`any` for the filter, `selectinload` for loading.


</details>

<details>
<summary>Solution</summary>


```python
statement = (
    select(Order)
    .where(Order.lines.any(Line.product == "assam"))
    .options(selectinload(Order.lines))
)
```

With `join` and `contains_eager` only the `assam` lines would remain in the collection.


</details>
