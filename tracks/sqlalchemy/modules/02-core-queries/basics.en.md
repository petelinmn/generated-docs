---
title: "02 · Core queries: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Core queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-engine-and-connections/basics.en.md); [SQL](../../../sql/overview.en.md): joins · **Time:** ~2 h

## What this module is about

The "Tea Stall" catalogue is searched by name, price and category, and any filter may be absent. Gluing such a `WHERE` from strings is awkward and dangerous. **SQLAlchemy Core** describes tables with objects and assembles a query from expressions. By the end of the module the reader can:

- declare tables and create them;
- select, insert, update and delete rows;
- join tables;
- see the SQL that results.

## Model: a query builder

`MetaData` is a catalogue of table descriptions, `Table` describes one, `Column` a column. A query like `select(...)` is not a string but a blueprint object: `where`, `join`, `order_by` add details, and only `execute` turns the blueprint into SQL of the right dialect.

```mermaid
flowchart LR
  T["Table objects"] --> Q["select().where().order_by()"]
  Q -->|"compile for dialect"| S["SQL + parameters"]
  S --> DB[("database")]
```

## Preparation

Installation is as in [module 01](../01-engine-and-connections/basics.en.md). The schema and test data are in `db.py`; all following scripts import it:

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

`create_all` creates missing tables. It does not change existing ones: migrations (Alembic) do that.

## Select, update, delete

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

Walkthrough:

- `product.c.price` is a column; `c` is short for columns.
- `print(query)` showed the SQL: instead of `450` there is a `:price_1` parameter.
- `join(category)` derived the join condition from the `ForeignKey`.
- `label` set the name of a result column.
- `values(price=product.c.price + 50)` is computed in the database, rows are not read into Python.

## Conditions

| Need | Expression |
|---|---|
| equal, greater | `c.price == 5`, `c.price > 5` |
| and | several `where` arguments or `&` |
| or | `or_(a, b)` or `\|` |
| not | `~a` |
| in a list | `c.id.in_([1, 2])` |
| substring | `c.name.contains("te")`, `icontains` ignoring case |
| `NULL` | `c.name.is_(None)` |

The Python keywords `and`, `or`, `not` do not work here: use operators or functions.

## When to use

**Fits:** dynamic filters, reports, bulk `UPDATE` and `DELETE`.

**Does not fit:** complex domain logic with objects and relations — the ORM is more convenient.

| Tool | Name checking | Piecewise assembly | Portability |
|---|---|---|---|
| `text()` | none | awkward | depends on the SQL |
| Core | when built | yes | high |
| ORM | when built | yes | high |

## Try it yourself

<details>
<summary>What does the query print if `.where(...)` is removed?</summary>


All three products by descending price: Gyokuro, Sencha, Assam.


</details>

<details>
<summary>What happens if `update(product).values(price=0)` runs without `where`?</summary>


Every row changes. Core asks for no confirmation.


</details>

## Beginner mistakes

- ❌ `where(c.a and c.b)` → ✅ `where(c.a, c.b)`.
- ❌ `query.where(...)` without assignment → ✅ `query = query.where(...)`: the object is immutable.
- ❌ `update` or `delete` without `where` by oversight → ✅ check `rowcount`.
- ❌ Expecting `create_all` to update a table → ✅ migrations.

## Summary

- Tables are described by objects, queries built by methods.
- `join` takes its condition from the foreign key.
- Values are always parameters.
- Changes can be computed on the database side.

**Next:** rows are not yet domain objects. [Module 03](../03-orm-mapping/overview.en.md) maps tables to classes.

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [SQL track](../../../sql/overview.en.md)
- [pandas](../../../pandas/overview.en.md)

## Sources

- [Working with Data](https://docs.sqlalchemy.org/en/21/tutorial/data.html)
- [Using SELECT Statements](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [Describing Databases with MetaData](https://docs.sqlalchemy.org/en/21/core/metadata.html)
