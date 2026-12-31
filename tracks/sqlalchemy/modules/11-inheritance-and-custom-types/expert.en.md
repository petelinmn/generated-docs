---
title: "11 · Inheritance and custom types: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# 11 · Inheritance and custom types: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## Comparing strategies

| | Single table | Joined table | Concrete tables |
|---|---|---|---|
| reading a list | one query | `JOIN` or more queries | `UNION` |
| `NOT NULL` of a kind's fields | only `CHECK` | yes | yes |
| a new kind | new columns | a new table | a new table |
| a foreign key to the base class | yes | yes | no |
| setting | `polymorphic_on` | a foreign key to the base | `concrete: True` |

## Enumerations

```python
import enum

from sqlalchemy import Enum, create_engine, text
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Status(enum.Enum):
    NEW = "new"
    PAID = "paid"


class Base(DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    by_name: Mapped[Status]
    by_value: Mapped[Status] = mapped_column(
        Enum(Status, values_callable=lambda e: [m.value for m in e], native_enum=False, create_constraint=True)
    )


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add(Order(by_name=Status.PAID, by_value=Status.PAID))
with engine.connect() as connection:
    print(connection.execute(text("SELECT by_name, by_value FROM orders")).one())
```

```text
('PAID', 'paid')
```

By default the **name** of a member (`PAID`) and not its value gets into the database. Renaming it in the code breaks reading old rows. `values_callable` stores values. `native_enum=False` creates a string with a `CHECK` instead of the `ENUM` type, which is hard to change in PostgreSQL.

## A reference of `TypeDecorator`

| Method or field | What for |
|---|---|
| `impl` | the type that is in the database |
| `cache_ok` | allows caching queries with this type |
| `process_bind_param` | Python → database |
| `process_result_value` | database → Python |
| `load_dialect_impl` | another type for each DBMS |
| `coerce_compared_value` | which type the second operand is considered |
| `comparator_factory` | custom operators |

## Gotchas

- Without `cache_ok` SQLAlchemy warns and does not cache the query: every call builds the SQL again.
- `CHECK` and aggregates see cents: `func.sum(Tea.price)` keeps the type, and `text()` returns a whole number.
- `@validates` does not fire on `update()` and a bulk insert.
- Division in a hybrid behaves differently: `//` in Python rounds down, whole division in SQL towards zero.
- `isinstance` is stale after `kind` is changed with plain SQL until a reread: the identity map keeps the old class.
- Deep joined inheritance adds a `JOIN` per level.

## Interview questions

<details>
<summary>Which inheritance strategies are there?</summary>


Single table, joined table, concrete tables.


</details>

<details>
<summary>What is a discriminator?</summary>


A column by which the class of a row is chosen.


</details>

<details>
<summary>The main drawback of a single table?</summary>


The fields of kinds must allow `NULL`.


</details>

<details>
<summary>The main drawback of a joined table?</summary>


Joins or additional queries.


</details>

<details>
<summary>How does a hybrid differ from a property?</summary>


It also works at the class level, producing SQL.


</details>

<details>
<summary>When does a hybrid need a separate expression?</summary>


When Python code is not translated: `if`, function calls, strings.


</details>

<details>
<summary>What is `cache_ok` for?</summary>


It confirms that the type is safe to use in the key of the query cache.


</details>

<details>
<summary>Why was a change in JSON not saved?</summary>


The plain type does not track changes inside the dictionary.


</details>

<details>
<summary>How do you store money?</summary>


`NUMERIC` or a whole number of cents, never `float`.


</details>

<details>
<summary>What does `Enum` store by default?</summary>


The names of members and not the values.


</details>

## Code review checklist

- Inheritance is justified by behaviour and not by saving lines.
- A list of the base class does not produce N+1.
- Custom types have `cache_ok` set and handle `None`.
- Mutable JSON is wrapped in `MutableDict`.
- Rules important for the data are in the database too.

## Related materials

- [ORM mapping](../03-orm-mapping/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Advanced modeling in EF Core](../../../entity-framework-core/modules/11-advanced-modeling/overview.en.md)

## Sources

- [Concrete table inheritance](https://docs.sqlalchemy.org/en/21/orm/inheritance.html#concrete-table-inheritance)
- [TypeDecorator](https://docs.sqlalchemy.org/en/21/core/custom_types.html#sqlalchemy.types.TypeDecorator)
- [Enum](https://docs.sqlalchemy.org/en/21/core/type_basics.html#sqlalchemy.types.Enum)
