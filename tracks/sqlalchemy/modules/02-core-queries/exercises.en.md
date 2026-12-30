---
title: "Exercises: 02 · Core queries"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Exercises: 02 · Core queries

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. `db.py` from the basics is used.

## 1. Cheap products

**Task:** names of products cheaper than 600 by ascending price.

<details>
<summary>Hint</summary>


`where`, `order_by`, `scalars()`.


</details>

<details>
<summary>Solution</summary>


```python
query = select(product.c.name).where(product.c.price < 600).order_by(product.c.price)
print(conn.execute(query).scalars().all())  # ['Assam', 'Sencha']
```


</details>

## 2. A report by category

**Task:** the sum of prices per category including empty ones (0), by descending sum.

<details>
<summary>Hint</summary>


`outerjoin`, `func.coalesce`, `group_by`.


</details>

<details>
<summary>Solution</summary>


```python
from sqlalchemy import func, select

from db import category, make_engine, product

with make_engine().connect() as conn:
    total = func.coalesce(func.sum(product.c.price), 0).label("total")
    query = select(category.c.name, total).outerjoin(product).group_by(category.c.id).order_by(total.desc())
    print(conn.execute(query).all())
```

```text
[('green', 1400), ('black', 400), ('white', 0)]
```


</details>

## 3. A filtered search

**Task:** a function with optional `min_price` and `category_name`.

<details>
<summary>Hint</summary>


Add conditions only for values that are given; `join` only when needed.


</details>

<details>
<summary>Solution</summary>


```python
def find(conn, min_price=None, category_name=None):
    query = select(product.c.name)
    if min_price is not None:
        query = query.where(product.c.price >= min_price)
    if category_name is not None:
        query = query.join(category).where(category.c.name == category_name)
    return conn.execute(query).scalars().all()
```


</details>

## 4. Repricing

**Task:** raise the prices of the `green` category by 10% with one query and return the new names and prices.

<details>
<summary>Hint</summary>


A subquery for `category_id`, `returning`.


</details>

<details>
<summary>Solution</summary>


```python
green = select(category.c.id).where(category.c.name == "green").scalar_subquery()
rows = conn.execute(
    update(product)
    .where(product.c.category_id == green)
    .values(price=product.c.price * 11 / 10)
    .returning(product.c.name, product.c.price)
).all()
```


</details>
