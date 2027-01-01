---
title: "07 · Advanced queries: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Advanced queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Core queries](../02-core-queries/basics.en.md), [relationships](../05-relationships/basics.en.md) · **Time:** ~1 h

## What this module is about

A simple `select` answers the question "which orders are there". The stall needs harder answers: who spent more than average, how a customer's spending grew, what changed since the previous order. SQL can do all this; the module shows how to write it in Python without gluing strings. By the end of the module the reader can:

- use a query inside a query;
- give an intermediate step a name;
- compute running totals;
- insert or update with one statement.

## Model: preparations in a kitchen

A complex dish is cooked from preparations: first the sauce, then the dough. A **subquery** is a preparation made right inside the recipe. A **CTE** (common table expression) is a preparation with a label: the name is moved to the top, and it can be used several times. A **window function** looks at neighbouring rows but leaves the rows themselves in place, unlike `GROUP BY`, which squeezes them into one.

```mermaid
flowchart LR
  O[orders] -->|GROUP BY| S[spent: a row per customer]
  O -->|OVER| W[every order plus a running total]
  S --> R[report]
```

## Setup

The file `data.py` has customers, orders and a warehouse:

```python
from datetime import date

from sqlalchemy import ForeignKey, create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Customer(Base):
    __tablename__ = "customer"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    orders: Mapped[list["Order"]] = relationship(back_populates="customer")


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customer.id"))
    placed: Mapped[date]
    total: Mapped[int]
    customer: Mapped[Customer] = relationship(back_populates="orders")


class Stock(Base):
    __tablename__ = "stock"

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Customer(id=1, name="Anna"), Customer(id=2, name="Boris"), Customer(id=3, name="Clara")])
    rows = [(1, 5, 300), (1, 9, 700), (1, 20, 200), (2, 7, 900), (2, 11, 100)]
    session.add_all(Order(customer_id=c, placed=date(2026, 12, day), total=total) for c, day, total in rows)
    session.add(Stock(tea="Sencha", count=10))
```

## Subqueries

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

average = select(func.avg(Order.total)).scalar_subquery()
big = select(Order.id, Order.total).where(Order.total > average)

spent = (
    select(Order.customer_id, func.sum(Order.total).label("spent"))
    .group_by(Order.customer_id)
    .subquery()
)
report = (
    select(Customer.name, func.coalesce(spent.c.spent, 0))
    .outerjoin(spent, spent.c.customer_id == Customer.id)
    .order_by(Customer.name)
)

with Session(engine) as session:
    print("above average:", session.execute(big).all())
    print("spent:", session.execute(report).all())
```

```bash
python sub.py
```

```text
above average: [(2, 700), (4, 900)]
spent: [('Anna', 1200), ('Boris', 1000), ('Clara', 0)]
```

Walkthrough:

- `scalar_subquery()` is a query that gives one value; it can be compared like a number. The average is 440.
- `subquery()` is a query as a table: the columns are available through `.c`, the column name was set by `label`.
- Clara has no orders: `outerjoin` kept her, and `coalesce` replaced the `NULL` with zero.

## CTE

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

spent = (
    select(Order.customer_id, func.sum(Order.total).label("spent"))
    .group_by(Order.customer_id)
    .cte("spent")
)
best = select(func.max(spent.c.spent)).scalar_subquery()
statement = (
    select(Customer.name, spent.c.spent)
    .join(spent, spent.c.customer_id == Customer.id)
    .where(spent.c.spent == best)
)
print(statement)
with Session(engine) as session:
    print(session.execute(statement).all())
```

```bash
python cte.py
```

```text
WITH spent AS 
(SELECT orders.customer_id AS customer_id, sum(orders.total) AS spent 
FROM orders GROUP BY orders.customer_id)
 SELECT customer.name, spent.spent 
FROM customer JOIN spent ON spent.customer_id = customer.id 
WHERE spent.spent = (SELECT max(spent.spent) AS max_1 
FROM spent)
[('Anna', 1200)]
```

`spent` is written once and used twice. With a subquery the text would be repeated.

## Window functions

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

by_customer = {"partition_by": Order.customer_id, "order_by": Order.placed}
statement = (
    select(
        Customer.name,
        Order.placed,
        Order.total,
        func.row_number().over(**by_customer).label("number"),
        func.sum(Order.total).over(**by_customer).label("running"),
        (Order.total - func.lag(Order.total).over(**by_customer)).label("change"),
    )
    .join(Order.customer)
    .order_by(Customer.name, Order.placed)
)
with Session(engine) as session:
    for row in session.execute(statement):
        print(f"{row.name:6}{row.placed}{row.total:5}  number={row.number} running={row.running:<5}change={row.change}")
```

```bash
python window.py
```

```text
Anna  2026-12-05  300  number=1 running=300  change=None
Anna  2026-12-09  700  number=2 running=1000 change=400
Anna  2026-12-20  200  number=3 running=1200 change=-500
Boris 2026-12-07  900  number=1 running=900  change=None
Boris 2026-12-11  100  number=2 running=1000 change=-800
```

- `partition_by` splits rows into groups, `order_by` sets the order inside a group.
- `row_number` numbers, `sum` accumulates, `lag` takes the previous row. The first order has no previous one, hence `None`.
- There are as many rows as orders.

## Insert or update

Tea was delivered. If the kind already exists, the count must be added, otherwise a row must be created. Checking "is it there" with a separate query is dangerous: another process gets in between the check and the insert. An **upsert** does everything with one statement:

```python
from sqlalchemy.dialects.sqlite import insert
from sqlalchemy.orm import Session

from data import Stock, engine

arrived = [{"tea": "Sencha", "count": 5}, {"tea": "Assam", "count": 7}]
statement = insert(Stock)
statement = statement.on_conflict_do_update(
    index_elements=[Stock.tea],
    set_={"count": Stock.count + statement.excluded.count},
).returning(Stock.tea, Stock.count)

with Session(engine) as session, session.begin():
    print(session.execute(statement, arrived).all())
    print(session.execute(statement, arrived).all())
```

```bash
python upsert.py
```

```text
[('Sencha', 15), ('Assam', 7)]
[('Sencha', 20), ('Assam', 14)]
```

`excluded` is the row that could not be inserted. `insert` is taken from the dialect: the syntax differs between DBMSs, for PostgreSQL it is `sqlalchemy.dialects.postgresql`.

## When to use

| Criterion | Subquery | CTE | Window | Python |
|---|---|---|---|---|
| use it twice | no | yes | — | yes |
| keep the rows | — | — | yes | yes |
| data does not leave the database | yes | yes | yes | no |

## Try it yourself

<details>
<summary>Replace `outerjoin` with `join` in the report.</summary>


Clara disappears: there is no row for her in `spent`.


</details>

<details>
<summary>Remove `order_by` from `sum().over()`.</summary>


The sum becomes the same for all orders of a customer: the window is the whole group and not the rows up to the current one.


</details>

## Beginner mistakes

- ❌ `subquery()` where a value is needed → ✅ `scalar_subquery()`.
- ❌ `func.sum(...)` without a `label`, then searching for the name → ✅ give names.
- ❌ "Checked, then inserted" → ✅ an upsert.
- ❌ Loading everything and counting in Python → ✅ count in the database.

## Summary

- A query is an object, it can be nested into another.
- A CTE gives a step a name.
- A window sees neighbours and does not squeeze rows.
- An upsert is atomic.

**Next:** a database schema changes together with the code. How to change it in a controlled way: [module 08](../08-alembic/overview.en.md).

## Related materials

- [Core queries](../02-core-queries/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Joins and subqueries in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
- [Raw SQL in EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.en.md)

## Sources

- [Subqueries and CTEs](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html#subqueries-and-ctes)
- [Window functions](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html#using-window-functions)
- [SQLite upsert](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#insert-on-conflict-upsert)
