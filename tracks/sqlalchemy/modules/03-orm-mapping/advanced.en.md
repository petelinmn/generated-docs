---
title: "03 · ORM mapping: advanced"
lang: en
track: sqlalchemy
kind: module
doc: advanced
slug: 03-orm-mapping
part: 1
tags: [sqlalchemy, orm, declarative, mapped-column, session]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 03 · ORM mapping: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Reusable declarations

`Annotated` gives a type a ready column setting, and a **mixin** adds columns to several models. Multi-column constraints and checks go into `__table_args__`.

```python
from datetime import datetime
from typing import Annotated

from sqlalchemy import CheckConstraint, String, UniqueConstraint, create_engine, func
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column

intpk = Annotated[int, mapped_column(primary_key=True)]
str50 = Annotated[str, mapped_column(String(50))]


class Base(DeclarativeBase):
    pass


class Timestamped:  # mixin: the column is copied into every subclass
    created: Mapped[datetime] = mapped_column(server_default=func.now())


class Customer(Timestamped, Base):
    __tablename__ = "customer"
    __table_args__ = (UniqueConstraint("email", name="uq_customer_email"),
                      CheckConstraint("bonus >= 0", name="ck_bonus"))

    id: Mapped[intpk]
    email: Mapped[str50]
    bonus: Mapped[int] = mapped_column(default=0)


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)

customer = Customer(email="ann@example.com")
print("new object:", customer.bonus, customer.created)
with Session(engine) as session:
    session.add(customer)
    session.flush()
    print("after flush:", customer.bonus, isinstance(customer.created, datetime))
    session.commit()
print([c.name for c in Customer.__table__.columns])
```

```text
new object: None None
after flush: 0 True
['id', 'email', 'bonus', 'created']
```

- `default` is applied at `flush`, not in the constructor: a new object still has `bonus` as `None`.
- `server_default` is computed by the database; the value is read after the insert.
- Named constraints are needed for migrations: unnamed ones are hard to change.

| Where the default is | When it appears | Applies to inserts bypassing the ORM |
|---|---|---|
| `default` | at flush | no |
| `server_default` | in the database | yes |
| `onupdate` | on UPDATE through SQLAlchemy | no |

## Uniform constraint names

```python
from sqlalchemy import MetaData


class Base(DeclarativeBase):
    metadata = MetaData(naming_convention={
        "uq": "uq_%(table_name)s_%(column_0_name)s",
        "fk": "fk_%(table_name)s_%(column_0_name)s_%(referred_table_name)s",
        "pk": "pk_%(table_name)s",
    })
```

With a naming convention Alembic creates and drops constraints predictably.

## Models as dataclasses

`MappedAsDataclass` generates `__init__`, `__repr__` and `__eq__`.

```python
from sqlalchemy import create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, MappedAsDataclass, Session, mapped_column


class Base(MappedAsDataclass, DeclarativeBase):
    pass


class Tea(Base):
    __tablename__ = "tea"

    id: Mapped[int] = mapped_column(primary_key=True, init=False)
    name: Mapped[str]
    price: Mapped[int] = mapped_column(default=100)


print(Tea("Sencha"))
print(Tea("Assam", price=200) == Tea("Assam", price=200))
```

```text
Tea(id=None, name='Sencha', price=100)
True
```

`init=False` removes the key from the constructor. Value comparison is handy in tests, but objects with `eq` are not hashable by default.

## Typical mistakes

- A mixin with a `relationship` or `ForeignKey` as a plain attribute: `declared_attr` is needed.
- `default=[]` or a function call: pass the function itself (`default=list`).
- SQLite does not check the length in `String(50)`; PostgreSQL does.

## Related materials

- [01 · Engine and connections](../01-engine-and-connections/overview.en.md)
- [02 · Core queries](../02-core-queries/overview.en.md)
- [Django models](../../../django/modules/03-models-and-migrations/overview.en.md)
- [Entity Framework Core](../../../entity-framework-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)

## Sources

- [Composing mapped hierarchies with mixins](https://docs.sqlalchemy.org/en/21/orm/declarative_mixins.html)
- [Column INSERT/UPDATE defaults](https://docs.sqlalchemy.org/en/21/core/defaults.html)
- [Declarative Dataclass Mapping](https://docs.sqlalchemy.org/en/21/orm/dataclasses.html)
