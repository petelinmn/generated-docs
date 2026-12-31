---
title: "05 · Связи: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Связи: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Объект связи и ссылка на себя

Если у самой связи есть данные, посредник становится классом (**association object**). Дерево категорий — связь модели с собой: `remote_side` указывает, какая сторона «родитель».

```python
from datetime import date

from sqlalchemy import ForeignKey, create_engine, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Supply(Base):
    __tablename__ = "supply"

    supplier_id: Mapped[int] = mapped_column(ForeignKey("supplier.id"), primary_key=True)
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"), primary_key=True)
    since: Mapped[date]
    supplier: Mapped["Supplier"] = relationship(back_populates="supplies")
    product: Mapped["Product"] = relationship()


class Supplier(Base):
    __tablename__ = "supplier"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    supplies: Mapped[list[Supply]] = relationship(back_populates="supplier", cascade="all, delete-orphan")


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]


class Category(Base):
    __tablename__ = "category"

    id: Mapped[int] = mapped_column(primary_key=True)
    parent_id: Mapped[int | None] = mapped_column(ForeignKey("category.id"))
    name: Mapped[str]
    parent: Mapped["Category | None"] = relationship(back_populates="children", remote_side=[id])
    children: Mapped[list["Category"]] = relationship(back_populates="parent", order_by="Category.name")


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)

with Session(engine) as session:
    farm = Supplier(name="Uji farm")
    farm.supplies.append(Supply(product=Product(name="Sencha"), since=date(2025, 4, 1)))
    tea = Category(name="tea", children=[Category(name="green"), Category(name="black")])
    session.add_all([farm, tea])
    session.commit()
    for supply in farm.supplies:
        print(supply.supplier.name, supply.product.name, supply.since)
    session.expire_all()
    print([child.name for child in tea.children], tea.children[0].parent.name)
```

```bash
python assoc.py
```

```text
Uji farm Sencha 2025-04-01
['black', 'green'] tea
```

- `Supply` несёт дату начала поставок.
- `order_by` задаёт порядок коллекции при загрузке: `black` раньше `green`.
- Один к одному: `Mapped["Profile"]` без `list` и уникальный внешний ключ.

## Каскады базы данных

Каскады ORM выполняются сессией: она загружает дочерние объекты и удаляет их. `ondelete="CASCADE"` поручает это базе, а `passive_deletes=True` говорит ORM не загружать незагруженную коллекцию.

```python
from sqlalchemy import ForeignKey, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    lines: Mapped[list["Line"]] = relationship(cascade="all, delete-orphan", passive_deletes=True)


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id", ondelete="CASCADE"))


engine = create_engine("sqlite:///:memory:")


@event.listens_for(engine, "connect")
def enforce_foreign_keys(connection, record):
    connection.execute("PRAGMA foreign_keys=ON")


Base.metadata.create_all(engine)
with Session(engine) as session:
    session.add(Order(lines=[Line(), Line()]))
    session.commit()

event.listen(engine, "before_cursor_execute",
             lambda conn, cur, statement, *args: print(statement.split()[0], statement.split("FROM")[1].split()[0]))
with Session(engine) as session:
    session.delete(session.get(Order, 1))
    session.commit()
```

```bash
python dbcascade.py
```

```text
SELECT orders
DELETE orders
```

Отправлен один `DELETE`: позиции удалила база. Это быстрее и работает для удалений в обход ORM.

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [JOIN](../../../sql/modules/03-joins/overview.ru.md)

## Источники

- [Association object](https://docs.sqlalchemy.org/en/21/orm/basic_relationships.html#association-object)
- [Adjacency list relationships](https://docs.sqlalchemy.org/en/21/orm/self_referential.html)
- [Using foreign key ON DELETE cascade](https://docs.sqlalchemy.org/en/21/orm/cascades.html#passive-deletes)
