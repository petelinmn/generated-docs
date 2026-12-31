---
title: "06 · Loading strategies: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Loading strategies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-relationships/basics.en.md), [module 04](../04-session/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Orders" page shows each order with its customer and lines. Two lines of code work instantly on five test orders and send two thousand queries on a thousand. Nothing in the code says so: `order.lines` looks like an ordinary attribute. By the end of the module the reader can:

- detect extra queries;
- choose a loading strategy;
- forbid accidental loading.

## Model: a trip to the storeroom

**Lazy loading** reads related objects only on first access. It is like going to the storeroom for each pack separately.

**Eager loading** takes everything needed in advance.

```mermaid
flowchart LR
  subgraph lazy["lazy: 1 + N + N"]
    A[SELECT orders] --> B[SELECT lines of 1] --> C[SELECT customer of 1] --> D[...]
  end
  subgraph selectin["selectinload: 1 + 2"]
    E[SELECT orders] --> F["SELECT lines WHERE order_id IN (...)"] --> G["SELECT customers WHERE id IN (...)"]
  end
```

**N+1** is one query for a list of N objects and one more query for each.

## Setup

The `data.py` file: models, five orders and recording of every sent query into the `queries` list.

```python
from sqlalchemy import ForeignKey, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Customer(Base):
    __tablename__ = "customer"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customer.id"))
    customer: Mapped[Customer] = relationship()
    lines: Mapped[list["Line"]] = relationship(order_by="Line.id")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    product: Mapped[str]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    for n in range(1, 6):
        session.add(Order(customer=Customer(name=f"c{n}"),
                          lines=[Line(product="sencha"), Line(product="assam")]))

queries: list[str] = []


@event.listens_for(engine, "before_cursor_execute")
def record(conn, cursor, statement, *args):
    queries.append(" ".join(statement.split()))
```

## Four ways

```python
from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload, selectinload

from data import Order, engine, queries


def report(title, *options):
    queries.clear()
    with Session(engine) as session:
        statement = select(Order).options(*options).order_by(Order.id)
        orders = session.scalars(statement).unique().all()
        total = sum(len(o.lines) for o in orders)
        names = [o.customer.name for o in orders]
    print(f"{title:9} queries={len(queries)} orders={len(orders)} lines={total} last={names[-1]}")


report("lazy")
report("selectin", selectinload(Order.lines), selectinload(Order.customer))
report("joined", joinedload(Order.lines), joinedload(Order.customer))
report("mixed", selectinload(Order.lines), joinedload(Order.customer))
for query in queries:
    print(" ", query[query.index("FROM"):])
```

```bash
python nplus.py
```

```text
lazy      queries=11 orders=5 lines=10 last=c5
selectin  queries=3 orders=5 lines=10 last=c5
joined    queries=1 orders=5 lines=10 last=c5
mixed     queries=2 orders=5 lines=10 last=c5
  FROM orders LEFT OUTER JOIN customer AS customer_1 ON customer_1.id = orders.customer_id ORDER BY orders.id
  FROM line WHERE line.order_id IN (?, ?, ?, ?, ?) ORDER BY line.id
```

Walkthrough:

- `lazy`: 11 queries — one for orders, five for lines, five for customers.
- `selectin`: 3 queries. Each relationship is read by one query over a list of keys.
- `joined`: 1 query with a `LEFT OUTER JOIN` of both relationships.
- `mixed`: 2 queries — the customer is joined to orders, the lines read separately. That is what the printed `FROM` clauses show.

The result is the same in all cases: only the number and shape of queries change.

## Why `unique()`

```python
from sqlalchemy import select
from sqlalchemy.exc import InvalidRequestError
from sqlalchemy.orm import Session, joinedload

from data import Order, engine

with Session(engine) as session:
    statement = select(Order).options(joinedload(Order.lines))
    try:
        session.scalars(statement).all()
    except InvalidRequestError as error:
        print("unique()" in str(error))
    rows = session.connection().execute(statement).all()
    print("rows from the database:", len(rows))
    print("objects:", len(session.scalars(statement).unique().all()))
```

```bash
python unique.py
```

```text
True
rows from the database: 10
objects: 5
```

A `JOIN` with a collection repeats the order in every row: 10 rows for 5 orders. SQLAlchemy requires an explicit `unique()` to assemble the objects.

## Forbidding lazy loading

```python
from sqlalchemy import select
from sqlalchemy.exc import InvalidRequestError
from sqlalchemy.orm import Session, raiseload, selectinload
from sqlalchemy.orm.exc import DetachedInstanceError

from data import Order, engine

with Session(engine) as session:
    order = session.scalars(select(Order).options(raiseload("*"))).first()
    try:
        order.lines
    except InvalidRequestError as error:
        print(error)

with Session(engine) as session:
    lazy = session.get(Order, 1)
    eager = session.scalars(select(Order).options(selectinload(Order.lines)).where(Order.id == 2)).one()
print("eager:", [line.product for line in eager.lines])
try:
    lazy.lines
except DetachedInstanceError:
    print("lazy: DetachedInstanceError")
```

```bash
python guard.py
```

```text
'Order.lines' is not available due to lazy='raise'
eager: ['sencha', 'assam']
lazy: DetachedInstanceError
```

- `raiseload("*")` makes any unplanned access an error: N+1 is found in a test rather than on the server.
- A relationship loaded in advance is available after the session is closed, a lazy one is not.

## When to use

| Strategy | Fits | Does not fit |
|---|---|---|
| `selectinload` | collections | composite keys in databases without tuple `IN` |
| `joinedload` | "many-to-one", one row | several collections at once: rows multiply |
| lazy | an object needed not always and only one | loops over a list |
| an aggregate in the query | only sums and counts are needed | the objects themselves are needed |

## Try it yourself

<details>
<summary>Raise the number of orders to 100. How many queries do `lazy` and `selectin` make?</summary>


`lazy` makes 201. `selectin` still 3 (keys are passed in `IN` in batches of 500).


</details>

<details>
<summary>Remove the access to `o.customer.name` from `report`. How many queries will `lazy` make?</summary>


6: nobody asked for the customers.


</details>

## Beginner mistakes

- ❌ Checking performance on three rows → ✅ count the queries.
- ❌ `joinedload` of two collections → ✅ `selectinload`.
- ❌ `lazy="joined"` in the model "just in case" → ✅ options in a particular query.
- ❌ `len(order.lines)` for a number → ✅ `count` in the query.

## Summary

- Lazy loading produces N+1 unnoticed.
- `selectinload` is for collections, `joinedload` for a single object.
- The strategy is set in the query.
- `raiseload` helps tests catch extra queries.

**Next:** reports need subqueries, window functions and upsert: [module 07](../07-advanced-queries/overview.en.md).

## Related materials

- [Relationships](../05-relationships/overview.en.md)
- [QuerySets and N+1 in Django](../../../django/modules/04-querysets/overview.en.md)
- [Loading related data in EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.en.md)

## Sources

- [Relationship loading techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [Select IN loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#select-in-loading)
- [Joined eager loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#joined-eager-loading)
