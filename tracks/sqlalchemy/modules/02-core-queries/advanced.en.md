---
title: "02 · Core queries: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Core queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Dynamic filters and aggregates

A query is immutable, so it grows by assignment. An empty list in `in_` is valid and means "nothing".

```python
from sqlalchemy import func, or_, select

from db import category, make_engine, product

engine = make_engine()


def search(conn, text=None, max_price=None, categories=None):
    query = select(product.c.name).order_by(product.c.name)
    if text:
        query = query.where(or_(product.c.name.icontains(text), category.c.name.icontains(text))).join(category)
    if max_price is not None:
        query = query.where(product.c.price <= max_price)
    if categories is not None:
        query = query.where(product.c.category_id.in_(categories))
    return conn.execute(query).scalars().all()


with engine.connect() as conn:
    print(search(conn))
    print(search(conn, text="green", max_price=600))
    print(search(conn, categories=[2]))
    print(search(conn, categories=[]))

    stats = (
        select(category.c.name, func.count(product.c.id).label("items"), func.avg(product.c.price).label("avg"))
        .outerjoin(product)
        .group_by(category.c.id)
        .order_by(category.c.id)
    )
    for row in conn.execute(stats):
        print(row.name, row.items, row.avg)

    busy = stats.having(func.count(product.c.id) > 1)
    print([row.name for row in conn.execute(busy)])
```

```text
['Assam', 'Gyokuro', 'Sencha']
['Sencha']
['Assam']
[]
green 2 700.0
black 1 400.0
white 0 None
['green']
```

- Without filters everything came back; `categories=[]` gives an empty result, `None` means no filter. These differ.
- `outerjoin` kept the category without products, `count(product.c.id)` gave 0 for it.
- `group_by` and `having` filter groups, `where` filters rows.

## Subqueries, EXISTS and RETURNING

```python
from sqlalchemy import exists, func, insert, select

from db import category, make_engine, product

engine = make_engine()

with engine.begin() as conn:
    average = select(func.avg(product.c.price)).scalar_subquery()
    print(conn.execute(select(product.c.name).where(product.c.price > average)).scalars().all())

    empty = select(category.c.name).where(~exists().where(product.c.category_id == category.c.id))
    print(conn.execute(empty).scalars().all())

    top = (select(product.c.category_id, func.max(product.c.price).label("max_price"))
           .group_by(product.c.category_id).subquery())
    query = select(category.c.name, top.c.max_price).join(top, top.c.category_id == category.c.id)
    print(conn.execute(query).all())

    new = conn.execute(insert(product).values(category_id=2, name="Ceylon", price=350)
                       .returning(product.c.id, product.c.name)).one()
    print(tuple(new))
```

```text
['Gyokuro']
['white']
[('green', 900), ('black', 400)]
(4, 'Ceylon')
```

| Construct | Gives |
|---|---|
| `.scalar_subquery()` | one value inside an expression |
| `.subquery()` | a table for `FROM` and `JOIN`, columns through `.c` |
| `exists().where(...)` | an existence check correlated with the outer query |
| `.cte()` | a `WITH` common table expression |
| `.returning(...)` | rows back from `INSERT`, `UPDATE`, `DELETE` |

`RETURNING` is supported by PostgreSQL, SQLite 3.35+, MariaDB (for some statements), SQL Server through `OUTPUT`.

## Typical mistakes

- Two sources in `select` without a join condition give a cartesian product.
- A `join` with two foreign keys to one table is ambiguous — state the condition.
- The same subquery twice without an alias.

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [Selecting Rows with Core](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [UPDATE and DELETE](https://docs.sqlalchemy.org/en/21/tutorial/data_update.html)
- [Insert, Update, Delete: RETURNING](https://docs.sqlalchemy.org/en/21/core/dml.html)
