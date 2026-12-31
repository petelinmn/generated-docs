---
title: "03 · ORM mapping"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 03-orm-mapping
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · ORM mapping

🌐 [Русский](overview.ru.md) · **English**

> The ORM ties a class to a table: an object corresponds to a row, and a session tracks changes and writes them to the database.

## In short

The module is about declarative mapping in SQLAlchemy 2.x: `DeclarativeBase`, `Mapped` annotations, `mapped_column`, a relation between two classes and the first operations through a `Session`.

## Key ideas

- A `Mapped[T]` annotation sets the column type and whether it is required.
- `Mapped[str | None]` means the column allows `NULL`.
- `relationship` links objects, `ForeignKey` links rows.
- A class attribute builds an expression, an instance attribute holds a value.
- Changes are written on `commit()`.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| Domain objects with relations | ORM |
| Bulk changes, reports | [Core](../02-core-queries/overview.en.md) |
| Someone else's schema, a one-off script | `text()` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `DeclarativeBase`, `Mapped`, `mapped_column`, first objects |
| [2. Advanced](advanced.en.md) | types and defaults, mixins, constraints, `Annotated` |
| [3. Expert](expert.en.md) | how mapping works, imperative style, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 03-orm-mapping level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 03-orm-mapping level 6` |

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [02 · Core queries](../02-core-queries/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [08 · Alembic migrations (SQLAlchemy)](../08-alembic/overview.en.md)
- [11 · Inheritance and custom types (SQLAlchemy)](../11-inheritance-and-custom-types/overview.en.md)
