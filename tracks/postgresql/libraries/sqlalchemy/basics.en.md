---
title: "SQLAlchemy: basics"
lang: en
track: postgresql
kind: library
doc: basics
slug: sqlalchemy
part: 2
tags: [sqlalchemy,orm,python,n-plus-one,unit-of-work]
versions: "SQLAlchemy 2.1.9, psycopg 3.3.9, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# SQLAlchemy: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [psycopg](../psycopg/basics.en.md), [joins](../../modules/04-joins-and-subqueries/basics.en.md) · **Time:** ~2 h

SQLAlchemy is Core (SQL builder and connections) plus ORM (classes mapped to tables).

## Installation and models

```bash
pip install sqlalchemy "psycopg[binary]"
export DATABASE_URL=postgresql+psycopg://postgres:learn@127.0.0.1:5432/learn
```

```python
import os
from decimal import Decimal
from sqlalchemy import ForeignKey, Numeric, String, create_engine, event, func, insert, select, text
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, joinedload, mapped_column, relationship, selectinload

engine = create_engine(os.environ["DATABASE_URL"])

class Base(DeclarativeBase):
    pass

class Author(Base):
    __tablename__ = "authors"
    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(String(100), unique=True)
    books: Mapped[list["Book"]] = relationship(back_populates="author", cascade="all, delete-orphan")

class Book(Base):
    __tablename__ = "books"
    id: Mapped[int] = mapped_column(primary_key=True)
    title: Mapped[str]
    price: Mapped[Decimal] = mapped_column(Numeric(10, 2))
    author_id: Mapped[int] = mapped_column(ForeignKey("authors.id"))
    author: Mapped[Author] = relationship(back_populates="books")

Base.metadata.drop_all(engine)      # lab only: deletes the tables
Base.metadata.create_all(engine)
```

`postgresql+psycopg` names psycopg 3 explicitly (SQLAlchemy 2.1 also uses it for a bare `postgresql://`). `create_all` creates missing tables but does not alter existing ones: use [migrations](../../recipes/schema-migrations/overview.en.md) for that.

## Session

```python
with Session(engine) as s, s.begin():          # commits on success
    s.add_all([
        Author(name="Ann", books=[Book(title="A1", price=10), Book(title="A2", price=20)]),
        Author(name="Ben", books=[Book(title="B1", price=5)]),
    ])

with Session(engine) as s:
    for a in s.scalars(select(Author).order_by(Author.name)):
        print(a.name, len(a.books))
```

```text
Ann 2
Ben 1
```

## Queries

```python
with Session(engine) as s:
    print(s.execute(select(Author.name, func.sum(Book.price))
                    .join(Book).group_by(Author.name).order_by(Author.name)).all())
print(select(Author).where(Author.name == "x"))   # see the SQL
```

```text
[('Ann', Decimal('30.00')), ('Ben', Decimal('5.00'))]
SELECT authors.id, authors.name
FROM authors
WHERE authors.name = :name_1
```

Values always become parameters.

## Beginner mistakes

- ❌ One global session for the whole application → ✅ a session per request or unit of work.
- ❌ Forgetting `commit` → ✅ `with s.begin()`.
- ❌ Expecting `create_all` to update the schema → ✅ migrations.

## Related materials

- [psycopg](../psycopg/overview.en.md)
- [EF Core: the same idea in .NET](../../../csharp/modules/15-ef-core/overview.en.md)

## Sources

- [ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [PostgreSQL dialect: psycopg](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html)
