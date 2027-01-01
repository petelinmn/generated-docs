---
title: "11 · Inheritance and custom types: basics"
lang: en
track: sqlalchemy
kind: module
doc: basics
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Inheritance and custom types: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [ORM mapping](../03-orm-mapping/basics.en.md), [OOP in Python](../../../python/modules/05-oop/basics.en.md) · **Time:** ~1 h

## What this module is about

The stall sells tea and teapots. Tea has a weight, a teapot a volume, and both have a price and a name. A relational table knows no inheritance. By the end of the module the reader can:

- store related classes in a database;
- create a custom column type;
- use a computed field in a query.

## Model: a form with a common part

There are three ways to collect forms from different visitors. One form for all, where extra fields are empty, is a **single table**. A common page with an attached sheet is a **joined table**. Different forms with nothing in common are **concrete tables**. In the first case the form needs a mark of whose it is: a **discriminator** column.

```mermaid
flowchart LR
  subgraph single[single table]
    P1[product: id, kind, name, grams, volume_ml]
  end
  subgraph joined[joined table]
    P2[payment: id, kind, amount] --- C[payment_card: id, last4]
    P2 --- D[payment_cash: id, given]
  end
```

## Setup

```bash
python -m pip install sqlalchemy
```

## One table

```python
from sqlalchemy import create_engine, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Base(DeclarativeBase):
    pass


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    kind: Mapped[str]
    name: Mapped[str]

    __mapper_args__ = {"polymorphic_on": "kind", "polymorphic_identity": "product"}

    def label(self) -> str:
        return self.name


class Tea(Product):
    grams: Mapped[int | None]  # stored in the same table, so it may be NULL

    __mapper_args__ = {"polymorphic_identity": "tea"}

    def label(self) -> str:
        return f"{self.name}, {self.grams} g"


class Teapot(Product):
    volume_ml: Mapped[int | None]

    __mapper_args__ = {"polymorphic_identity": "teapot"}

    def label(self) -> str:
        return f"{self.name}, {self.volume_ml} ml"


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
print("tables:", list(Base.metadata.tables), "columns:", Product.__table__.columns.keys())
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Sencha", grams=100), Teapot(name="Kyusu", volume_ml=300)])

with Session(engine) as session:
    for product in session.scalars(select(Product).order_by(Product.id)):
        print(type(product).__name__, "|", product.kind, "|", product.label())
    print(select(Tea.name).compile(engine, compile_kwargs={"literal_binds": True}))
```

```text
tables: ['product'] columns: ['id', 'kind', 'name', 'grams', 'volume_ml']
Tea | tea | Sencha, 100 g
Teapot | teapot | Kyusu, 300 ml
SELECT product.name 
FROM product 
WHERE product.kind IN ('tea')
```

Walkthrough:

- `polymorphic_on` names the discriminator, `polymorphic_identity` its value for the class.
- The query `select(Product)` returned objects of different classes, and each has its own `label()`.
- `select(Tea)` added the condition on `kind` itself.
- `grams` and `volume_ml` are in the common table, so they must allow `NULL`.

## A custom type

Money must not be stored in a `float`: `0.1 + 0.2` is not equal to `0.3`. A whole number of cents is convenient in the database, a `Decimal` in the code:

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

- `process_bind_param` works on the way to the database, `process_result_value` on the way back.
- The condition `Tea.price > Decimal("10")` went through the type too and compared cents.
- `type_annotation_map` applies the type to every `Mapped[Decimal]`.

## A computed field

```python
from sqlalchemy import case, create_engine, select
from sqlalchemy.ext.hybrid import hybrid_property
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, validates


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    price: Mapped[int]
    discount: Mapped[int] = mapped_column(default=0)

    @validates("discount")
    def check_discount(self, key, value):
        if not 0 <= value <= 90:
            raise ValueError(f"a discount of {value}%")
        return value

    @hybrid_property
    def final_price(self) -> int:
        return self.price * (100 - self.discount) // 100

    @hybrid_property
    def level(self) -> str:
        return "expensive" if self.final_price > 1000 else "ordinary"

    @level.inplace.expression
    @classmethod
    def _level_sql(cls):
        return case((cls.final_price > 1000, "expensive"), else_="ordinary")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Tea(name="Gyokuro", price=2000, discount=20), Tea(name="Sencha", price=500)])

tea = Tea(name="Matcha", price=1500, discount=50)
print("without a database:", tea.final_price, tea.level)
with Session(engine) as session:
    print("in a query:", session.execute(select(Tea.name, Tea.final_price).where(Tea.level == "expensive")).all())
print(select(Tea.final_price))
try:
    Tea(name="Free", price=1, discount=100)
except ValueError as error:
    print("ValueError:", error)
```

```text
without a database: 750 ordinary
in a query: [('Gyokuro', 1600)]
SELECT (tea.price * (:discount_1 - tea.discount)) / :param_1 AS final_price 
FROM tea
ValueError: a discount of 100%
```

- The same `final_price` was computed in Python without a database and turned into SQL in a query.
- `level` needs a second version: an `if` is not translated into SQL, so a `case` expression is given.
- `@validates` checks a value when it is assigned.

## When to use

| Criterion | Inheritance | A `kind` column | Separate models |
|---|---|---|---|
| different behaviour | class methods | `if` in the code | their own methods |
| a common list | one query | one query | `UNION` |
| mandatory fields of a kind | in joined | no | yes |

## Try it yourself

<details>
<summary>Add a row with `kind = 'cup'` with plain SQL and read `select(Product)`.</summary>


An error: `No such polymorphic_identity 'cup' is defined`. SQLAlchemy does not know which class to create.


</details>

<details>
<summary>Remove `@level.inplace.expression`.</summary>


`Tea.level == "expensive"` does not work as needed: the `if` gets a SQL expression instead of a value and raises a `TypeError`.


</details>

## Beginner mistakes

- ❌ `float` for money → ✅ whole cents or `NUMERIC`.
- ❌ Inheritance for the sake of one field → ✅ a column.
- ❌ An ordinary `@property` in `where` → ✅ `hybrid_property`.

## Summary

- A discriminator tells which class to create.
- A custom type hides the storage format.
- A hybrid describes a calculation once.

**Next:** two people change one row at the same time: [module 12](../12-concurrency/overview.en.md).

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Advanced modeling in EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.en.md)

## Sources

- [Mapping class inheritance hierarchies](https://docs.sqlalchemy.org/en/21/orm/inheritance.html)
- [Custom types](https://docs.sqlalchemy.org/en/21/core/custom_types.html)
- [Hybrid attributes](https://docs.sqlalchemy.org/en/21/orm/extensions/hybrid.html)
