---
title: "06 · Стратегии загрузки"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 06-loading-strategies
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Стратегии загрузки

🌐 **Русский** · [English](overview.en.md)

> Обращение к связи по умолчанию отправляет запрос. В цикле это превращается в N+1; стратегия загрузки задаёт, когда и как читать связанные строки.

## Коротко

Модуль разбирает ленивую загрузку, проблему N+1, `selectinload`, `joinedload` и запрет ленивой загрузки.

## Ключевые идеи

- Ленивая загрузка — запрос при первом обращении.
- N+1 — один запрос за списком и по одному на элемент.
- `selectinload` — отдельный запрос по всем ключам.
- `joinedload` — один запрос с `JOIN`.
- `raiseload` превращает незаметный запрос в ошибку.

## Минимальный пример

```python
from sqlalchemy import ForeignKey, create_engine, event
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Customer(Base):
    __tablename__ = "customer"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customer.id"))
    customer: Mapped[Customer] = relationship()
    lines: Mapped[list["Line"]] = relationship(order_by="Line.id")


class Line(Base):
    __tablename__ = "line"

    id: Mapped[int] = mapped_column(primary_key=True)
    order_id: Mapped[int] = mapped_column(ForeignKey("orders.id"))
    product: Mapped[str]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    for n in range(1, 6):
        session.add(Order(customer=Customer(name=f"c{n}"),
                          lines=[Line(product="sencha"), Line(product="assam")]))

queries: list[str] = []


@event.listens_for(engine, "before_cursor_execute")
def record(conn, cursor, statement, *args):
    queries.append(" ".join(statement.split()))
```

```python
from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload, selectinload

from data import Order, engine, queries


def report(title, *options):
    queries.clear()
    with Session(engine) as session:
        statement = select(Order).options(*options).order_by(Order.id)
        orders = session.scalars(statement).unique().all()
        total = sum(len(o.lines) for o in orders)
        names = [o.customer.name for o in orders]
    print(f"{title:9} queries={len(queries)} orders={len(orders)} lines={total} last={names[-1]}")


report("lazy")
report("selectin", selectinload(Order.lines), selectinload(Order.customer))
report("joined", joinedload(Order.lines), joinedload(Order.customer))
report("mixed", selectinload(Order.lines), joinedload(Order.customer))
for query in queries:
    print(" ", query[query.index("FROM"):])
```

```bash
python nplus.py
```

```text
lazy      queries=11 orders=5 lines=10 last=c5
selectin  queries=3 orders=5 lines=10 last=c5
joined    queries=1 orders=5 lines=10 last=c5
mixed     queries=2 orders=5 lines=10 last=c5
  FROM orders LEFT OUTER JOIN customer AS customer_1 ON customer_1.id = orders.customer_id ORDER BY orders.id
  FROM line WHERE line.order_id IN (?, ?, ?, ?, ?) ORDER BY line.id
```

## Когда использовать и когда нет

| Связь | Стратегия |
|---|---|
| коллекция | `selectinload` |
| объект «много к одному» | `joinedload` |
| нужны только числа | запрос с агрегатом |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ленивая загрузка, N+1, `selectinload`, `joinedload` |
| [2. Продвинутая теория](advanced.ru.md) | вложенная загрузка, `raiseload`, `contains_eager`, страницы |
| [3. Экспертная теория](expert.ru.md) | все стратегии, столбцы по требованию, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 06-loading-strategies level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 06-loading-strategies level 6` |

## Связанные материалы

- [Связи](../05-relationships/overview.ru.md)
- [QuerySet и N+1 в Django](../../../django/modules/04-querysets/overview.ru.md)
- [Загрузка связанных данных в EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.ru.md)
- [06 · GORM (Go databases)](../../../go-databases/modules/06-gorm/overview.ru.md)
- [11 · Производительность ORM (Django)](../../../django/modules/11-orm-performance/overview.ru.md)
- [07 · База данных (FastAPI)](../../../fastapi/modules/07-database/overview.ru.md)
- [09 · Асинхронный доступ (SQLAlchemy)](../09-asyncio/overview.ru.md)
