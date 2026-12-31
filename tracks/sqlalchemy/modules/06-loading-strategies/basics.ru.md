---
title: "06 · Стратегии загрузки: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Стратегии загрузки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-relationships/basics.ru.md), [модуль 04](../04-session/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Страница «Заказы» показывает каждый заказ с покупателем и позициями. Код из двух строк работает на пяти тестовых заказах мгновенно, а на тысяче отправляет две тысячи запросов. Ничего в коде об этом не говорит: `order.lines` выглядит как обычный атрибут. К концу модуля читатель умеет:

- обнаруживать лишние запросы;
- выбирать стратегию загрузки;
- запрещать случайную загрузку.

## Модель: поход в кладовую

**Ленивая загрузка** (lazy loading) — связанные объекты читаются только при первом обращении. Это как ходить в кладовую за каждой пачкой по отдельности.

**Жадная загрузка** (eager loading) — всё нужное берётся заранее.

```mermaid
flowchart LR
  subgraph lazy["lazy: 1 + N + N"]
    A[SELECT orders] --> B[SELECT lines of 1] --> C[SELECT customer of 1] --> D[...]
  end
  subgraph selectin["selectinload: 1 + 2"]
    E[SELECT orders] --> F["SELECT lines WHERE order_id IN (...)"] --> G["SELECT customers WHERE id IN (...)"]
  end
```

**N+1** — один запрос за списком из N объектов и ещё по запросу на каждый.

## Подготовка

Файл `data.py`: модели, пять заказов и запись каждого отправленного запроса в список `queries`.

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

## Четыре способа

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

Разбор:

- `lazy`: 11 запросов — один за заказами, пять за позициями, пять за покупателями.
- `selectin`: 3 запроса. Каждая связь читается одним запросом по списку ключей.
- `joined`: 1 запрос с `LEFT OUTER JOIN` обеих связей.
- `mixed`: 2 запроса — покупатель присоединён к заказам, позиции прочитаны отдельно. Это и видно в напечатанных `FROM`.

Результат во всех случаях одинаков: меняется только число и форма запросов.

## Почему `unique()`

```python
from sqlalchemy import select
from sqlalchemy.exc import InvalidRequestError
from sqlalchemy.orm import Session, joinedload

from data import Order, engine

with Session(engine) as session:
    statement = select(Order).options(joinedload(Order.lines))
    try:
        session.scalars(statement).all()
    except InvalidRequestError as error:
        print("unique()" in str(error))
    rows = session.connection().execute(statement).all()
    print("rows from the database:", len(rows))
    print("objects:", len(session.scalars(statement).unique().all()))
```

```bash
python unique.py
```

```text
True
rows from the database: 10
objects: 5
```

`JOIN` с коллекцией повторяет заказ в каждой строке: 10 строк на 5 заказов. SQLAlchemy требует явно вызвать `unique()`, чтобы собрать объекты.

## Запретить ленивую загрузку

```python
from sqlalchemy import select
from sqlalchemy.exc import InvalidRequestError
from sqlalchemy.orm import Session, raiseload, selectinload
from sqlalchemy.orm.exc import DetachedInstanceError

from data import Order, engine

with Session(engine) as session:
    order = session.scalars(select(Order).options(raiseload("*"))).first()
    try:
        order.lines
    except InvalidRequestError as error:
        print(error)

with Session(engine) as session:
    lazy = session.get(Order, 1)
    eager = session.scalars(select(Order).options(selectinload(Order.lines)).where(Order.id == 2)).one()
print("eager:", [line.product for line in eager.lines])
try:
    lazy.lines
except DetachedInstanceError:
    print("lazy: DetachedInstanceError")
```

```bash
python guard.py
```

```text
'Order.lines' is not available due to lazy='raise'
eager: ['sencha', 'assam']
lazy: DetachedInstanceError
```

- `raiseload("*")` делает любое незапланированное обращение ошибкой: N+1 обнаруживается в тесте, а не на сервере.
- Загруженная заранее связь доступна после закрытия сессии, ленивая — нет.

## Когда использовать

| Стратегия | Подходит | Не подходит |
|---|---|---|
| `selectinload` | коллекции | составные ключи в СУБД без `IN` по кортежам |
| `joinedload` | «много к одному», одна строка | несколько коллекций сразу: строки перемножаются |
| ленивая | объект нужен не всегда и один | циклы по списку |
| агрегат в запросе | нужны только суммы и количества | нужны сами объекты |

## Попробуйте сами

<details>
<summary>Увеличьте число заказов до 100. Сколько запросов у `lazy` и `selectin`?</summary>


`lazy` — 201. `selectin` — по-прежнему 3 (ключи в `IN` передаются пачками по 500).


</details>

<details>
<summary>Уберите обращение `o.customer.name` из `report`. Сколько запросов будет у `lazy`?</summary>


6: покупателей никто не запрашивал.


</details>

## Ошибки новичка

- ❌ Проверять производительность на трёх строках → ✅ считать запросы.
- ❌ `joinedload` двух коллекций → ✅ `selectinload`.
- ❌ `lazy="joined"` в модели «на всякий случай» → ✅ опции в конкретном запросе.
- ❌ `len(order.lines)` ради числа → ✅ `count` в запросе.

## Итоги

- Ленивая загрузка незаметно порождает N+1.
- `selectinload` — для коллекций, `joinedload` — для одного объекта.
- Стратегию задают в запросе.
- `raiseload` помогает тестам ловить лишние запросы.

**Дальше:** отчётам нужны подзапросы, оконные функции и upsert: [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Связи](../05-relationships/overview.ru.md)
- [QuerySet и N+1 в Django](../../../django/modules/04-querysets/overview.ru.md)
- [Загрузка связанных данных в EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.ru.md)

## Источники

- [Relationship loading techniques](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html)
- [Select IN loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#select-in-loading)
- [Joined eager loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#joined-eager-loading)
