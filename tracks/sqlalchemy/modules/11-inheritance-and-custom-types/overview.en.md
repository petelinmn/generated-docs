---
title: "11 · Inheritance and custom types"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 11-inheritance-and-custom-types
part: 3
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Inheritance and custom types

🌐 [Русский](overview.ru.md) · **English**

> A model may be richer than a table: different kinds of goods are different classes, money is a custom type, and a computed price works both in Python and in SQL.

## In short

The module describes the stall's goods with inheritance, stores prices in cents without the code noticing and filters by a computed price.

## Key ideas

- Inheritance: one table for all, a table per class or fully separate tables.
- `TypeDecorator` converts a value on the way in and out.
- `hybrid_property` is one expression for an object and for a query.
- A change inside JSON must be tracked explicitly.
- A relationship or a `kind` column is often enough instead of inheritance.

## Minimal example

```python
from decimal import Decimal

from sqlalchemy import BigInteger, create_engine, select, text
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column
from sqlalchemy.types import TypeDecorator


class Cents(TypeDecorator):
    """Decimal in Python, a whole number of cents in the database."""

    impl = BigInteger
    cache_ok = True  # the type has no parameters that change the SQL

    def process_bind_param(self, value, dialect):
        if value is None:
            return None
        if value != round(value, 2):
            raise ValueError(f"a fraction of a cent: {value}")
        return int(value * 100)

    def process_result_value(self, value, dialect):
        return None if value is None else Decimal(value) / 100


class Base(DeclarativeBase):
    type_annotation_map = {Decimal: Cents}  # every Mapped[Decimal] uses it


class Tea(Base):
    __tablename__ = "tea"

    name: Mapped[str] = mapped_column(primary_key=True)
    price: Mapped[Decimal]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Sencha", price=Decimal("12.30")), Tea(name="Assam", price=Decimal("7"))])

with Session(engine) as session:
    print("in the database:", session.execute(text("SELECT price FROM tea ORDER BY name")).scalars().all())
    print("in Python:", session.scalars(select(Tea.price).order_by(Tea.name)).all())
    print("filter:", session.scalars(select(Tea.name).where(Tea.price > Decimal("10"))).all())
```

```text
in the database: [700, 1230]
in Python: [Decimal('7'), Decimal('12.3')]
filter: ['Sencha']
```

## When to use it and when not

| Task | Tool |
|---|---|
| kinds differ by two or three fields | one table |
| kinds have many mandatory fields | a table per class |
| kinds are not related | different models |
| a special storage format | `TypeDecorator` |
| a computed field in a filter | `hybrid_property` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a single table, `TypeDecorator`, `hybrid_property` |
| [2. Advanced](advanced.en.md) | a joined table, polymorphic loading, JSON, composite values |
| [3. Expert](expert.en.md) | comparing strategies, enumerations, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 11-inheritance-and-custom-types level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 11-inheritance-and-custom-types level 6` |

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Advanced modeling in EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.en.md)
