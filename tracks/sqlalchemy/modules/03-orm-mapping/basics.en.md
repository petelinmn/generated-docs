---
title: "03 · ORM mapping: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · ORM mapping: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-core-queries/basics.en.md); Python: [OOP](../../../python/modules/05-oop/basics.en.md), [type hints](../../../python/modules/09-type-hints/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 02](../02-core-queries/basics.en.md) a query returned rows. Shop code is easier to write when a product is an object with fields, methods and a category. An **ORM** (object-relational mapping) maps tables to classes. By the end of the module the reader can:

- describe models with types and a relation;
- create objects and save them;
- find objects by a query and by key;
- change an object and write the changes.

## Model: cards and a card index

A **model** is a class whose attributes correspond to columns. An object is one card, a table is the card index. A **session** (`Session`) is the desk where cards being worked on lie: it remembers what changed and on `commit` moves the changes into the index.

```mermaid
flowchart LR
  P["Product objects"] <--> S["Session"]
  S -->|"INSERT / UPDATE / SELECT"| DB[("database")]
  M["class Product(Base)"] -.->|"describes"| T["table product"]
```

## Describing models

`models.py`:

```python
from decimal import Decimal

from sqlalchemy import ForeignKey, Numeric, String
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Category(Base):
    __tablename__ = "category"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(50), unique=True)
    products: Mapped[list["Product"]] = relationship(back_populates="category")


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    category_id: Mapped[int] = mapped_column(ForeignKey("category.id"))
    name: Mapped[str] = mapped_column(String(100))
    price: Mapped[Decimal] = mapped_column(Numeric(8, 2))
    description: Mapped[str | None]
    category: Mapped[Category] = relationship(back_populates="products")

    def __repr__(self) -> str:
        return f"Product({self.id}, {self.name!r})"
```

| Declaration | Column |
|---|---|
| `Mapped[int]` + `primary_key=True` | primary key |
| `Mapped[str]` | a `NOT NULL` string |
| `Mapped[str \| None]` | a string that allows `NULL` |
| `mapped_column(String(100))` | sets the length |
| `relationship(...)` | not a column: a link between objects |

`ForeignKey` is a relation in the database, `relationship` is convenient access in Python. `back_populates` ties the two sides: a change on one shows on the other.

The table that results from the `Product` class:

```python
from sqlalchemy.dialects import sqlite
from sqlalchemy.schema import CreateTable

from models import Product

print(str(CreateTable(Product.__table__).compile(dialect=sqlite.dialect())).strip().replace("\t", "    "))
```

```text
CREATE TABLE product (
    id INTEGER NOT NULL, 
    category_id INTEGER NOT NULL, 
    name VARCHAR(100) NOT NULL, 
    price NUMERIC(8, 2) NOT NULL, 
    description VARCHAR, 
    PRIMARY KEY (id), 
    FOREIGN KEY(category_id) REFERENCES category (id)
)
```

## Objects and the session

`main.py`:

```python
from decimal import Decimal

from sqlalchemy import create_engine, select
from sqlalchemy.orm import Session

from models import Base, Category, Product

engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)

green = Category(name="green")
sencha = Product(name="Sencha", price=Decimal("500"))
green.products.append(sencha)
print("before:", sencha.id, sencha.category.name)

with Session(engine) as session:
    session.add(green)  # the product is added through the relationship
    session.commit()
    print("after:", sencha.id, sencha.category_id)

with Session(engine) as session:
    cheap = session.scalars(select(Product).where(Product.price < 600)).all()
    print(cheap, cheap[0].category.name)
    product = session.get(Product, 1)
    print(product is cheap[0], product.price, product.description)
    product.price = Decimal("550")
    session.commit()

with Session(engine) as session:
    print(session.scalar(select(Product.price).where(Product.name == "Sencha")))
```

```text
before: None green
after: 1 1
[Product(1, 'Sencha')] green
True 500.00 None
550.00
```

Walkthrough:

- Before saving, `id` is `None`, but the relation already works: `sencha.category` was filled through `back_populates`.
- `session.add(green)` added the product too: it is reachable through the relation (cascade).
- `commit()` ran two `INSERT`s and filled the keys.
- `scalars(select(Product))` returns objects, not rows.
- `session.get` found the same object that was already in the session: one key, one object.
- Assigning `price` and calling `commit()` gave an `UPDATE`; there is no separate `save` method.

## When to use

**Fits:** applications with domain logic where objects are read, changed and saved.

**Does not fit:** loading millions of rows or recalculating a whole table: objects cost more than rows.

| Approach | Where saving lives | Example |
|---|---|---|
| Data Mapper | a separate session | SQLAlchemy |
| Active Record | an object method `save()` | [Django ORM](../../../django/modules/03-models-and-migrations/overview.en.md) |
| No ORM | SQL in code | `text()`, Core |

## Try it yourself

<details>
<summary>What does `print(product.price)` show after `commit()` in the same session?</summary>


`550.00`: by default objects are expired after `commit` and reread on access.


</details>

<details>
<summary>What happens if `session.add(green)` is removed?</summary>


Nothing is saved: the session does not know about the objects, `commit` is empty and `sencha.id` stays `None`.


</details>

## Beginner mistakes

- ❌ A `ForeignKey` without a `relationship` while expecting `product.category` → ✅ declare the relation.
- ❌ `Mapped[str]` for an optional field → ✅ `Mapped[str | None]`.
- ❌ Money as `float` → ✅ `Numeric` and `Decimal`.
- ❌ One session for the whole application → ✅ one per request or task.

## Summary

- A class describes a table through `Mapped` and `mapped_column`.
- `relationship` gives access to related objects.
- The session saves changes on `commit()`.
- One object per key within a session.

**Next:** when exactly the session writes to the database and what object states are — module 04 in the [roadmap](../../overview.en.md).

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [02 · Core queries](../02-core-queries/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)

## Sources

- [ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [Declarative Mapping](https://docs.sqlalchemy.org/en/21/orm/declarative_mapping.html)
- [Mapped column](https://docs.sqlalchemy.org/en/21/orm/declarative_tables.html)
