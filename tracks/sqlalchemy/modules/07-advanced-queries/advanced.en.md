---
title: "07 · Advanced queries: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Advanced queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [loading strategies](../06-loading-strategies/basics.en.md) · **Time:** ~1 h

## ORM objects from a complex query

The latest order of every customer is needed, and as objects, not rows:

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session, aliased

from data import Order, engine

numbered = select(
    Order,
    func.row_number().over(partition_by=Order.customer_id, order_by=Order.placed.desc()).label("number"),
).subquery()
Latest = aliased(Order, numbered)
statement = select(Latest).where(numbered.c.number == 1).order_by(Latest.id)

with Session(engine) as session, session.begin():
    for order in session.scalars(statement):
        print(type(order).__name__, order.id, order.placed, order.customer.name)
        order.total += 1  # a real object of the session: the change is saved
with Session(engine) as session:
    print("totals after the commit:", session.scalars(select(Order.total).order_by(Order.id)).all())
```

```bash
python latest.py
```

```text
Order 3 2026-12-20 Anna
Order 5 2026-12-11 Boris
totals after the commit: [300, 700, 201, 900, 101]
```

`aliased(Order, numbered)` says: "the columns of this subquery are an order". The objects are complete: relationships work, the changes got into the database (the third and fifth totals grew by one). The row number cannot be checked in the `where` of the same query, windows are computed later, so a subquery is needed.

## A recursive CTE

```python
from sqlalchemy import ForeignKey, Integer, String, create_engine, literal, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Base(DeclarativeBase):
    pass


class Category(Base):
    __tablename__ = "category"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    parent_id: Mapped[int | None] = mapped_column(ForeignKey("category.id"))


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([
        Category(id=1, name="Tea"), Category(id=2, name="Green", parent_id=1),
        Category(id=3, name="Black", parent_id=1), Category(id=4, name="Japanese", parent_id=2),
    ])

tree = (
    select(Category.id, Category.name.label("path"), literal(0, Integer).label("depth"))
    .where(Category.parent_id.is_(None))
    .cte("tree", recursive=True)
)
tree = tree.union_all(
    select(Category.id, tree.c.path + " / " + Category.name, tree.c.depth + 1)
    .join(tree, Category.parent_id == tree.c.id)
    .where(tree.c.depth < 10)  # protection from a cycle in the data
)
with Session(engine) as session:
    for row in session.execute(select(tree.c.depth, tree.c.path).order_by(tree.c.path)):
        print(row.depth, row.path)
```

```text
0 Tea
1 Tea / Black
1 Tea / Green
2 Tea / Green / Japanese
```

The first part gives the roots, the second joins children to what is already found, as long as something new is found. The depth limit protects from a cycle in the data: without it such a query never ends.

## Techniques

- Assemble a query from functions: `def paid(statement): return statement.where(...)`.
- For "is there at least one" use `Customer.orders.any()`: it is an `EXISTS`, which stops at the first row.
- `select(...).with_only_columns(func.count())` counts the rows of the same filter for pages.
- `func.count().filter(condition)` counts by several conditions in one pass.

## Related materials

- [Core queries](../02-core-queries/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Joins and subqueries in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
- [Raw SQL in EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.en.md)

## Sources

- [Recursive CTE](https://docs.sqlalchemy.org/en/21/core/selectable.html#sqlalchemy.sql.expression.Select.cte)
- [Entities from subqueries](https://docs.sqlalchemy.org/en/21/orm/queryguide/select.html#selecting-entities-from-subqueries)
