---
title: "05 · Связи"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 05-relationships
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 05 · Связи

🌐 **Русский** · [English](overview.en.md)

> `relationship` связывает объекты так же, как внешние ключи связывают строки: у заказа есть список позиций, у позиции — заказ.

## Коротко

Модуль разбирает связи один ко многим и многие ко многим, заполнение внешних ключей, каскады и удаление.

## Ключевые идеи

- Внешний ключ — столбец, `relationship` — атрибут объекта; нужны оба.
- `back_populates` синхронизирует две стороны в памяти.
- Многие ко многим идут через таблицу-посредника.
- Каскад определяет, что происходит с дочерними объектами.
- `delete-orphan` удаляет объект, убранный из коллекции.

## Минимальный пример

```python
from sqlalchemy import Column, ForeignKey, Table, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, mapped_column, relationship


class Base(DeclarativeBase):
    pass


product_tag = Table(
    "product_tag",
    Base.metadata,
    Column("product_id", ForeignKey("product.id"), primary_key=True),
    Column("tag_id", ForeignKey("tag.id"), primary_key=True),
)


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    lines: Mapped[list["Line"]] = relationship(back_populates="order", cascade="all, delete-orphan")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    product_id: Mapped[int] = mapped_column(ForeignKey("product.id"))
    quantity: Mapped[int]
    order: Mapped[Order] = relationship(back_populates="lines")
    product: Mapped["Product"] = relationship()


class Product(Base):
    __tablename__ = "product"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    tags: Mapped[list["Tag"]] = relationship(secondary=product_tag, back_populates="products")


class Tag(Base):
    __tablename__ = "tag"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str] = mapped_column(unique=True)
    products: Mapped[list[Product]] = relationship(secondary=product_tag, back_populates="tags")


def make_engine():
    engine = create_engine("sqlite:///:memory:")

    @event.listens_for(engine, "connect")
    def enforce_foreign_keys(connection, record):
        connection.execute("PRAGMA foreign_keys=ON")

    Base.metadata.create_all(engine)
    return engine
```

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from models import Line, Order, Product, make_engine

with Session(make_engine()) as session:
    sencha, assam = Product(name="Sencha"), Product(name="Assam")
    order = Order(lines=[Line(product=sencha, quantity=2)])
    extra = Line(product=assam, quantity=1)
    print("before append:", extra.order)
    order.lines.append(extra)
    print("after append:", extra.order is order)

    session.add(order)  # lines and products are added by cascade
    print("pending:", len(session.new))
    session.commit()
    print("ids:", order.id, [(line.order_id, line.product.name, line.quantity) for line in order.lines])

    order.lines.remove(order.lines[0])
    session.commit()
    print("lines left:", session.scalar(select(func.count()).select_from(Line)))

    session.delete(order)
    session.commit()
    print("after delete:", session.scalar(select(func.count()).select_from(Line)),
          session.scalar(select(func.count()).select_from(Product)))
```

```bash
python orders.py
```

```text
before append: None
after append: True
pending: 5
ids: 1 [(1, 'Sencha', 2), (1, 'Assam', 1)]
lines left: 1
after delete: 0 2
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Работа с объектом и его частями | `relationship` |
| Подсчёт по множеству строк | запрос с `join` и агрегатом |
| Коллекция в миллионы элементов | запрос вместо атрибута или `lazy="write_only"` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `relationship`, один ко многим, многие ко многим, удаление |
| [2. Продвинутая теория](advanced.ru.md) | объект связи, один к одному, ссылки на себя, порядок |
| [3. Экспертная теория](expert.ru.md) | каскады ORM и базы, варианты `lazy`, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 05-relationships level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 05-relationships level 6` |

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [JOIN](../../../sql/modules/03-joins/overview.ru.md)
