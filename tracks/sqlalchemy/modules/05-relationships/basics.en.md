---
title: "05 · Relationships: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Relationships: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-session/basics.en.md), [JOIN](../../../sql/modules/03-joins/basics.en.md) · **Time:** ~2 h

## What this module is about

A "Tea Stall" order consists of lines, a line refers to a product, a product has tags. In the database these are foreign keys. Code prefers to write `order.lines` and `product.tags` and not to fill in numbers by hand. By the end of the module the reader can:

- describe one-to-many and many-to-many relationships;
- save a graph of objects with one `add`;
- control what is deleted together with an object.

## Model: a key and a reference

A **foreign key** is a column holding the primary key value of another table. A **relationship** (`relationship`) is a model attribute giving the objects themselves by that key.

```mermaid
erDiagram
  ORDERS ||--o{ LINE : contains
  PRODUCT ||--o{ LINE : "is ordered in"
  PRODUCT ||--o{ PRODUCT_TAG : has
  TAG ||--o{ PRODUCT_TAG : marks
```

| Relationship | Where the foreign key is | Attributes |
|---|---|---|
| one-to-many | on the "many" side | a list on one, an object on the other |
| many-to-many | in a junction table | lists on both sides |

## Setup

The `models.py` file:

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

SQLite does not check foreign keys by default, so the `PRAGMA foreign_keys=ON` setting is enabled.

## One-to-many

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

Walkthrough:

- `back_populates` ties two attributes: adding to `order.lines` immediately filled `extra.order`, still with no database.
- `session.add(order)` added the lines and products: this is the `save-update` cascade, enabled by default. Five objects in total.
- `order_id` and `product_id` were filled by the session: it inserted the parents first.
- `delete-orphan`: a line removed from the list was deleted from the database.
- `cascade="all, ..."`: the lines were deleted together with the order. The products remained — there is no delete cascade from `Line` to `Product`.

## Many-to-many

```python
from sqlalchemy import select
from sqlalchemy.orm import Session

from models import Product, Tag, make_engine, product_tag

with Session(make_engine()) as session:
    green, japan = Tag(name="green"), Tag(name="japan")
    sencha = Product(name="Sencha", tags=[green, japan])
    longjing = Product(name="Longjing", tags=[green])
    session.add_all([sencha, longjing])
    session.commit()
    print([p.name for p in green.products])
    print(session.execute(select(product_tag).order_by(*product_tag.c)).all())

    sencha.tags.remove(japan)
    session.commit()
    print(session.execute(select(product_tag).order_by(*product_tag.c)).all())
    print(session.scalars(select(Tag.name).order_by(Tag.id)).all())

    found = session.scalars(select(Product.name).join(Product.tags).where(Tag.name == "green")).all()
    print(found)
    print(session.scalars(select(Product.name).where(~Product.tags.any())).all())
```

```bash
python tags.py
```

```text
['Sencha', 'Longjing']
[(1, 1), (1, 2), (2, 1)]
[(1, 1), (2, 1)]
['green', 'japan']
['Sencha', 'Longjing']
[]
```

- `secondary` names the junction table. The session adds and deletes its rows itself.
- `remove` removed only the link: the `japan` tag remained.
- A filter by a related table is written with `join(Product.tags)`; `any()` builds an `EXISTS`, and `~` negates it: products with no tags (there are none here).

## Deleting what is referenced

```python
from sqlalchemy.exc import IntegrityError
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha = Product(name="Sencha")
    session.add(Order(lines=[Line(product=sencha, quantity=1)]))
    session.commit()
    session.delete(sencha)
    try:
        session.commit()
    except IntegrityError as error:
        print(error.orig)
```

```bash
python nocascade.py
```

```text
FOREIGN KEY constraint failed
```

The product is in an order, and the database refused. This is correct behaviour: the order history must not lose lines. Such products are not deleted but marked as discontinued.

## When to use

**A delete cascade fits** when a child object makes no sense without the parent (a line without an order).

**It does not fit** independent objects: a product, a customer, a tag.

| Relation | Setting |
|---|---|
| a part of a whole | `cascade="all, delete-orphan"` |
| a reference to a catalogue | the default cascade |
| a link with data (date, quantity) | a separate class rather than `secondary` |

## Try it yourself

<details>
<summary>Remove `delete-orphan` from `Order.lines`. What happens on `order.lines.remove(...)`?</summary>


The session will try to write `order_id = NULL`; the column does not allow `NULL`, and `commit` gives `IntegrityError`.


</details>

<details>
<summary>What does the last line of `tags.py` print if all tags are removed from `Longjing`?</summary>


`['Longjing']`: `~Product.tags.any()` selects products with no tags.


</details>

## Beginner mistakes

- ❌ A `relationship` without a `ForeignKey` → ✅ a configuration error; both are needed.
- ❌ Two relationships without `back_populates` → ✅ the sides diverge in memory.
- ❌ `cascade="all, delete"` from a line to a product → ✅ cascade only from the whole to the part.
- ❌ Filling `order_id` and the object with different values → ✅ only one of them.

## Summary

- A foreign key stores the link, `relationship` gives the objects.
- The session fills keys and chooses the write order itself.
- Many-to-many goes through `secondary` or a separate class.
- Cascades set the fate of the parts.

**Next:** `order.lines` looks like an ordinary list, but each first access is a database query. A hundred orders is a hundred queries: [module 06](../06-loading-strategies/overview.en.md).

## Related materials

- [The session](../04-session/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [JOIN](../../../sql/modules/03-joins/overview.en.md)

## Sources

- [Basic relationship patterns](https://docs.sqlalchemy.org/en/21/orm/basic_relationships.html)
- [Cascades](https://docs.sqlalchemy.org/en/21/orm/cascades.html)
- [SQLite: foreign key support](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#foreign-key-support)
