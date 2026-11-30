---
title: "SQLAlchemy: базовая теория"
lang: ru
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

# SQLAlchemy: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [psycopg](../psycopg/basics.ru.md), [соединения таблиц](../../modules/04-joins-and-subqueries/basics.ru.md) · **Время:** ~2 ч

SQLAlchemy — это Core (построитель SQL и соединения) и ORM (классы, отображённые на таблицы).

## Установка и модели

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

`postgresql+psycopg` явно указывает psycopg 3 (в SQLAlchemy 2.1 он же используется и для `postgresql://` без драйвера). `create_all` создаёт отсутствующие таблицы, но не изменяет существующие — для этого [миграции](../../recipes/schema-migrations/overview.ru.md).

## Сессия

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

## Запросы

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

Значения всегда становятся параметрами.

## Ошибки новичка

- ❌ Одна глобальная сессия на всё приложение → ✅ сессия на запрос или единицу работы.
- ❌ Забыть `commit` → ✅ `with s.begin()`.
- ❌ Ждать, что `create_all` обновит схему → ✅ миграции.

## Связанные материалы

- [psycopg](../psycopg/overview.ru.md)
- [EF Core: тот же подход в .NET](../../../csharp/modules/15-ef-core/overview.ru.md)

## Источники

- [ORM Quick Start](https://docs.sqlalchemy.org/en/21/orm/quickstart.html)
- [PostgreSQL dialect: psycopg](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html)
