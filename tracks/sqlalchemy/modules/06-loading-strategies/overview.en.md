---
title: "06 · Loading strategies"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 06-loading-strategies
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Loading strategies

🌐 [Русский](overview.ru.md) · **English**

> Accessing a relationship sends a query by default. In a loop this becomes N+1; a loading strategy sets when and how related rows are read.

## In short

The module covers lazy loading, the N+1 problem, `selectinload`, `joinedload` and forbidding lazy loads.

## Key ideas

- Lazy loading is a query on first access.
- N+1 is one query for a list and one per item.
- `selectinload` is a separate query by all keys.
- `joinedload` is one query with a `JOIN`.
- `raiseload` turns a hidden query into an error.

## Minimal example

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

## When to use it and when not

| Relationship | Strategy |
|---|---|
| a collection | `selectinload` |
| a "many-to-one" object | `joinedload` |
| only numbers are needed | a query with an aggregate |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | lazy loading, N+1, `selectinload`, `joinedload` |
| [2. Advanced](advanced.en.md) | nested loading, `raiseload`, `contains_eager`, pages |
| [3. Expert](expert.en.md) | all strategies, deferred columns, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 06-loading-strategies level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 06-loading-strategies level 6` |

## Related materials

- [Relationships](../05-relationships/overview.en.md)
- [QuerySets and N+1 in Django](../../../django/modules/04-querysets/overview.en.md)
- [Loading related data in EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.en.md)
- [06 · GORM (Go databases)](../../../go-databases/modules/06-gorm/overview.en.md)
- [11 · ORM performance (Django)](../../../django/modules/11-orm-performance/overview.en.md)
- [07 · The database (FastAPI)](../../../fastapi/modules/07-database/overview.en.md)
- [09 · Asynchronous access (SQLAlchemy)](../09-asyncio/overview.en.md)
