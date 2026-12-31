---
title: "02 · Core queries"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 02-core-queries
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Core queries

🌐 [Русский](overview.ru.md) · **English**

> Core describes tables with Python objects and builds SQL from expressions: a query can be assembled piece by piece, and values always travel as parameters.

## In short

The module is about the SQLAlchemy expression language: `Table`, `select`, `insert`, `update`, `delete`, joins, grouping and subqueries.

## Key ideas

- `Table` and `MetaData` describe the schema.
- A query is an object; every method returns a new one.
- Comparing a column gives an SQL expression, not a `bool`.
- Values become bound parameters.
- One query compiles for different DBMSs.

## Minimal example

`db.py` with the schema:

```python
from sqlalchemy import Column, ForeignKey, Integer, MetaData, String, Table, create_engine, insert

metadata = MetaData()

category = Table(
    "category", metadata,
    Column("id", Integer, primary_key=True),
    Column("name", String(50), nullable=False, unique=True),
)

product = Table(
    "product", metadata,
    Column("id", Integer, primary_key=True),
    Column("category_id", ForeignKey("category.id"), nullable=False),
    Column("name", String(100), nullable=False),
    Column("price", Integer, nullable=False),
)


def make_engine():
    engine = create_engine("sqlite:///:memory:")
    metadata.create_all(engine)
    with engine.begin() as conn:
        conn.execute(insert(category), [{"id": 1, "name": "green"}, {"id": 2, "name": "black"},
                                        {"id": 3, "name": "white"}])
        conn.execute(insert(product), [
            {"category_id": 1, "name": "Sencha", "price": 500},
            {"category_id": 1, "name": "Gyokuro", "price": 900},
            {"category_id": 2, "name": "Assam", "price": 400},
        ])
    return engine
```

`main.py`:

```python
from sqlalchemy import delete, select, update

from db import category, make_engine, product

engine = make_engine()

query = (
    select(product.c.name, product.c.price, category.c.name.label("category"))
    .join(category)
    .where(product.c.price >= 450)
    .order_by(product.c.price.desc())
)
print(query)

with engine.begin() as conn:
    for row in conn.execute(query):
        print(row.name, row.price, row.category)
    result = conn.execute(update(product).where(product.c.category_id == 1)
                          .values(price=product.c.price + 50))
    print("updated:", result.rowcount)
    print("deleted:", conn.execute(delete(product).where(product.c.name == "Assam")).rowcount)
    print(conn.execute(select(product.c.name, product.c.price)).all())
```

```text
SELECT product.name, product.price, category.name AS category 
FROM product JOIN category ON category.id = product.category_id 
WHERE product.price >= :price_1 ORDER BY product.price DESC
Gyokuro 900 green
Sencha 500 green
updated: 2
deleted: 1
[('Sencha', 550), ('Gyokuro', 950)]
```

## When to use it and when not

| Task | Tool |
|---|---|
| Filters assembled on the fly | Core |
| Reports and bulk changes | Core |
| Changing related objects | [ORM](../../overview.en.md) |
| SQL specific to one DBMS | `text()` from [module 01](../01-engine-and-connections/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Table`, `insert`, `select`, `update`, `delete`, joins |
| [2. Advanced](advanced.en.md) | dynamic filters, grouping, subqueries, `RETURNING` |
| [3. Expert](expert.en.md) | compiling to SQL, dialects, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 02-core-queries level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 02-core-queries level 6` |

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [pandas](../../../pandas/overview.en.md)
- [05 · Diesel (Rust databases)](../../../rust-databases/modules/05-diesel/overview.en.md)
- [07 · Advanced queries (SQLAlchemy)](../07-advanced-queries/overview.en.md)
