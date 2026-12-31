---
title: "05 · Relationships"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 05-relationships
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Relationships

🌐 [Русский](overview.ru.md) · **English**

> `relationship` links objects the way foreign keys link rows: an order has a list of lines, a line has an order.

## In short

The module covers one-to-many and many-to-many relationships, filling foreign keys, cascades and deletion.

## Key ideas

- A foreign key is a column, `relationship` an object attribute; both are needed.
- `back_populates` synchronises the two sides in memory.
- Many-to-many goes through a junction table.
- A cascade defines what happens to child objects.
- `delete-orphan` deletes an object removed from a collection.

## Minimal example

```python
from sqlalchemy import Column, ForeignKey, Table, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


product_tag = Table(
    "product_tag",
    Base.metadata,
    Column("product_id", ForeignKey("product.id"), primary_key=True),
    Column("tag_id", ForeignKey("tag.id"), primary_key=True),
)


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    lines: Mapped[list["Line"]] = relationship(back_populates="order", cascade="all, delete-orphan")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"))
    quantity: Mapped[int]
    order: Mapped[Order] = relationship(back_populates="lines")
    product: Mapped["Product"] = relationship()


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    tags: Mapped[list["Tag"]] = relationship(secondary=product_tag, back_populates="products")


class Tag(Base):
    __tablename__ = "tag"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(unique=True)
    products: Mapped[list[Product]] = relationship(secondary=product_tag, back_populates="tags")


def make_engine():
    engine = create_engine("sqlite:///:memory:")

    @event.listens_for(engine, "connect")
    def enforce_foreign_keys(connection, record):
        connection.execute("PRAGMA foreign_keys=ON")

    Base.metadata.create_all(engine)
    return engine
```

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha, assam = Product(name="Sencha"), Product(name="Assam")
    order = Order(lines=[Line(product=sencha, quantity=2)])
    extra = Line(product=assam, quantity=1)
    print("before append:", extra.order)
    order.lines.append(extra)
    print("after append:", extra.order is order)

    session.add(order)  # lines and products are added by cascade
    print("pending:", len(session.new))
    session.commit()
    print("ids:", order.id, [(line.order_id, line.product.name, line.quantity) for line in order.lines])

    order.lines.remove(order.lines[0])
    session.commit()
    print("lines left:", session.scalar(select(func.count()).select_from(Line)))

    session.delete(order)
    session.commit()
    print("after delete:", session.scalar(select(func.count()).select_from(Line)),
          session.scalar(select(func.count()).select_from(Product)))
```

```bash
python orders.py
```

```text
before append: None
after append: True
pending: 5
ids: 1 [(1, 'Sencha', 2), (1, 'Assam', 1)]
lines left: 1
after delete: 0 2
```

## When to use it and when not

| Task | Tool |
|---|---|
| Work with an object and its parts | `relationship` |
| Counting over many rows | a query with `join` and an aggregate |
| A collection of millions of items | a query instead of an attribute, or `lazy="write_only"` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `relationship`, one-to-many, many-to-many, deletion |
| [2. Advanced](advanced.en.md) | the association object, one-to-one, self-reference, ordering |
| [3. Expert](expert.en.md) | ORM and database cascades, `lazy` options, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 05-relationships level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 05-relationships level 6` |

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [JOIN](../../../sql/modules/03-joins/overview.en.md)
