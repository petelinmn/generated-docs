---
title: "03 · ORM mapping: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · ORM mapping: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What a declarative class does

When the class is declared, `DeclarativeBase` analyses the annotations, builds a `Table` object and a **mapper** — the description of how attributes correspond to columns. Class attributes are replaced with `InstrumentedAttribute` descriptors: on the class they build SQL, on an object they read and track values.

```python
from sqlalchemy import inspect, select
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str] = mapped_column("name")  # attribute title, column name
    note: str = "not a column"


mapper = inspect(Tea)
print([(a.key, a.columns[0].name) for a in mapper.column_attrs])
print(type(Tea.title).__name__, "|", Tea.title == "x")
print(str(select(Tea)).replace("\n", ""))
print(Tea.__table__ is mapper.local_table)
```

```text
[('id', 'id'), ('title', 'name')]
InstrumentedAttribute | tea.name = :name_1
SELECT tea.id, tea.name FROM tea
True
```

- The attribute name and the column name may differ.
- An attribute without `Mapped` is not mapped.
- `Tea.__table__` is an ordinary Core `Table`: models and Core combine.

## Gotcha: nullability from the annotation

```python
from sqlalchemy.dialects import sqlite
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column


class Base(DeclarativeBase):
    pass


class Sample(Base):
    __tablename__ = "sample"

    id: Mapped[int] = mapped_column(primary_key=True)
    a: Mapped[str]
    b: Mapped[str | None]
    c: Mapped[str] = mapped_column(nullable=True)
    d: Mapped[str | None] = mapped_column(nullable=False)


for column in Sample.__table__.columns:
    print(column.name, column.type.compile(sqlite.dialect()), "NULL" if column.nullable else "NOT NULL")
```

```text
id INTEGER NOT NULL
a VARCHAR NOT NULL
b VARCHAR NULL
c VARCHAR NULL
d VARCHAR NOT NULL
```

An explicit `nullable` is stronger than the annotation: `c` and `d` are declared contradictorily, which should be avoided.

## Gotcha: the constructor is not called on load

```python
from sqlalchemy import create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, reconstructor


class Base(DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    total: Mapped[int]

    def __init__(self, total):
        print("__init__")
        self.total = total

    @reconstructor
    def on_load(self):
        print("loaded from the database")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Order(10))
    session.commit()
with Session(engine) as session:
    order = session.get(Order, 1)
    print(order.total)
```

```text
__init__
loaded from the database
10
```

The ORM creates an object bypassing `__init__`. Caches and non-persistent attributes are initialised in `@reconstructor`.

## Imperative mapping

A class and a table can be described separately: the domain class then does not depend on SQLAlchemy.

```python
from dataclasses import dataclass

from sqlalchemy import Column, Integer, String, Table, create_engine, select
from sqlalchemy.orm import Session, registry

mapper_registry = registry()


@dataclass
class Tea:  # a plain class that knows nothing about the database
    name: str
    id: int | None = None


table = Table("tea", mapper_registry.metadata,
              Column("id", Integer, primary_key=True), Column("name", String))
mapper_registry.map_imperatively(Tea, table)

engine = create_engine("sqlite:///:memory:")
mapper_registry.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Tea("Sencha"))
    session.commit()
    print(session.scalars(select(Tea)).one())
```

```text
Tea(name='Sencha', id=1)
```

## Reference

| Object | Purpose |
|---|---|
| `DeclarativeBase` | base of declarative models |
| `registry` | mapping registry, imperative style |
| `mapped_column` | a column |
| `relationship` | an object relation |
| `column_property` | a computed SQL expression as an attribute |
| `deferred` | a column loaded on access |
| `__tablename__`, `__table_args__`, `__mapper_args__` | table and mapper settings |
| `inspect(obj_or_class)` | object state or mapper |

`__mapper_args__` sets, for example, `version_id_col` for optimistic locking and inheritance options.

## Interview questions

<details>
<summary>Data Mapper and Active Record?</summary>


In the first an object knows nothing about saving, the session does it; in the second an object saves itself.


</details>

<details>
<summary>What is a mapper?</summary>


The object that ties a class to a table and attributes to columns.


</details>

<details>
<summary>Where does column nullability come from?</summary>


From the annotation: `Optional` means `NULL`; an explicit `nullable` overrides.


</details>

<details>
<summary>`default` and `server_default`?</summary>


The first is filled in by Python at flush, the second by the database.


</details>

<details>
<summary>Is `__init__` called when loading from the database?</summary>


No.


</details>

<details>
<summary>What is `back_populates` for?</summary>


So that a change on one side of a relation shows on the other in memory at once.


</details>

<details>
<summary>What does `add` add besides the object itself?</summary>


Related objects through the `save-update` cascade.


</details>

<details>
<summary>How to use one class with Core?</summary>


Through `Model.__table__` or attributes in `select`.


</details>

<details>
<summary>How to name an attribute differently from the column?</summary>


The first argument of `mapped_column("name")`.


</details>

<details>
<summary>When is the imperative style justified?</summary>


When domain classes must not depend on the data access library.


</details>

## Code review checklist

- Annotations agree with column nullability.
- Strings have a length where the database needs one.
- Relations are two-way through `back_populates`.
- Constraints are named.
- Defaults needed beyond this code are set in the database.

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [02 · Core queries](../02-core-queries/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)

## Sources

- [Mapper configuration](https://docs.sqlalchemy.org/en/21/orm/mapping_styles.html)
- [Constructors and Object Initialization](https://docs.sqlalchemy.org/en/21/orm/constructors.html)
- [Mapping API](https://docs.sqlalchemy.org/en/21/orm/mapping_api.html)
