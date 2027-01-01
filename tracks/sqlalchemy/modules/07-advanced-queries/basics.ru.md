---
title: "07 · Сложные запросы: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Сложные запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы Core](../02-core-queries/basics.ru.md), [связи](../05-relationships/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Простой `select` отвечает на вопрос «какие заказы есть». Лавке нужны ответы сложнее: кто потратил больше среднего, как росла выручка покупателя, что изменилось с прошлого заказа. Всё это умеет SQL; модуль показывает, как записать это на Python без склеивания строк. К концу модуля читатель умеет:

- использовать запрос внутри запроса;
- давать имя промежуточному шагу;
- считать накопленные суммы;
- вставлять или обновлять одной командой.

## Модель: заготовки на кухне

Сложное блюдо готовят из заготовок: сначала соус, потом тесто. **Подзапрос** — заготовка, которую сделали прямо внутри рецепта. **CTE** (common table expression) — заготовка с наклейкой: имя вынесено наверх, и к ней можно обратиться несколько раз. **Оконная функция** смотрит на соседние строки, но сами строки оставляет на месте — в отличие от `GROUP BY`, который их сминает в одну.

```mermaid
flowchart LR
  O[orders] -->|GROUP BY| S[spent: a row per customer]
  O -->|OVER| W[every order plus a running total]
  S --> R[report]
```

## Подготовка

Файл `data.py` — покупатели, заказы и склад:

```python
from datetime import date

from sqlalchemy import ForeignKey, create_engine
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column, relationship


class Base(DeclarativeBase):
    pass


class Customer(Base):
    __tablename__ = "customer"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    orders: Mapped[list["Order"]] = relationship(back_populates="customer")


class Order(Base):
    __tablename__ = "orders"

    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customer.id"))
    placed: Mapped[date]
    total: Mapped[int]
    customer: Mapped[Customer] = relationship(back_populates="orders")


class Stock(Base):
    __tablename__ = "stock"

    tea: Mapped[str] = mapped_column(primary_key=True)
    count: Mapped[int]


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([Customer(id=1, name="Anna"), Customer(id=2, name="Boris"), Customer(id=3, name="Clara")])
    rows = [(1, 5, 300), (1, 9, 700), (1, 20, 200), (2, 7, 900), (2, 11, 100)]
    session.add_all(Order(customer_id=c, placed=date(2026, 12, day), total=total) for c, day, total in rows)
    session.add(Stock(tea="Sencha", count=10))
```

## Подзапросы

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

average = select(func.avg(Order.total)).scalar_subquery()
big = select(Order.id, Order.total).where(Order.total > average)

spent = (
    select(Order.customer_id, func.sum(Order.total).label("spent"))
    .group_by(Order.customer_id)
    .subquery()
)
report = (
    select(Customer.name, func.coalesce(spent.c.spent, 0))
    .outerjoin(spent, spent.c.customer_id == Customer.id)
    .order_by(Customer.name)
)

with Session(engine) as session:
    print("above average:", session.execute(big).all())
    print("spent:", session.execute(report).all())
```

```bash
python sub.py
```

```text
above average: [(2, 700), (4, 900)]
spent: [('Anna', 1200), ('Boris', 1000), ('Clara', 0)]
```

Разбор:

- `scalar_subquery()` — запрос, который даёт одно значение; его можно сравнивать, как число. Среднее — 440.
- `subquery()` — запрос как таблица: столбцы доступны через `.c`, имя столбца задал `label`.
- У Клары заказов нет: `outerjoin` её сохранил, а `coalesce` заменил `NULL` нулём.

## CTE

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

spent = (
    select(Order.customer_id, func.sum(Order.total).label("spent"))
    .group_by(Order.customer_id)
    .cte("spent")
)
best = select(func.max(spent.c.spent)).scalar_subquery()
statement = (
    select(Customer.name, spent.c.spent)
    .join(spent, spent.c.customer_id == Customer.id)
    .where(spent.c.spent == best)
)
print(statement)
with Session(engine) as session:
    print(session.execute(statement).all())
```

```bash
python cte.py
```

```text
WITH spent AS 
(SELECT orders.customer_id AS customer_id, sum(orders.total) AS spent 
FROM orders GROUP BY orders.customer_id)
 SELECT customer.name, spent.spent 
FROM customer JOIN spent ON spent.customer_id = customer.id 
WHERE spent.spent = (SELECT max(spent.spent) AS max_1 
FROM spent)
[('Anna', 1200)]
```

`spent` записан один раз, а использован дважды. С подзапросом текст повторился бы.

## Оконные функции

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

by_customer = {"partition_by": Order.customer_id, "order_by": Order.placed}
statement = (
    select(
        Customer.name,
        Order.placed,
        Order.total,
        func.row_number().over(**by_customer).label("number"),
        func.sum(Order.total).over(**by_customer).label("running"),
        (Order.total - func.lag(Order.total).over(**by_customer)).label("change"),
    )
    .join(Order.customer)
    .order_by(Customer.name, Order.placed)
)
with Session(engine) as session:
    for row in session.execute(statement):
        print(f"{row.name:6}{row.placed}{row.total:5}  number={row.number} running={row.running:<5}change={row.change}")
```

```bash
python window.py
```

```text
Anna  2026-12-05  300  number=1 running=300  change=None
Anna  2026-12-09  700  number=2 running=1000 change=400
Anna  2026-12-20  200  number=3 running=1200 change=-500
Boris 2026-12-07  900  number=1 running=900  change=None
Boris 2026-12-11  100  number=2 running=1000 change=-800
```

- `partition_by` делит строки на группы, `order_by` задаёт порядок внутри группы.
- `row_number` нумерует, `sum` накапливает, `lag` берёт предыдущую строку. У первого заказа предыдущего нет — `None`.
- Строк столько же, сколько заказов.

## Вставить или обновить

Привезли чай. Если сорт уже есть, количество нужно прибавить, иначе — создать строку. Проверка «есть ли» отдельным запросом опасна: между проверкой и вставкой вмешается другой процесс. **Upsert** делает всё одной командой:

```python
from sqlalchemy.dialects.sqlite import insert
from sqlalchemy.orm import Session

from data import Stock, engine

arrived = [{"tea": "Sencha", "count": 5}, {"tea": "Assam", "count": 7}]
statement = insert(Stock)
statement = statement.on_conflict_do_update(
    index_elements=[Stock.tea],
    set_={"count": Stock.count + statement.excluded.count},
).returning(Stock.tea, Stock.count)

with Session(engine) as session, session.begin():
    print(session.execute(statement, arrived).all())
    print(session.execute(statement, arrived).all())
```

```bash
python upsert.py
```

```text
[('Sencha', 15), ('Assam', 7)]
[('Sencha', 20), ('Assam', 14)]
```

`excluded` — строка, которую не удалось вставить. `insert` взят из диалекта: синтаксис у СУБД разный, для PostgreSQL — `sqlalchemy.dialects.postgresql`.

## Когда использовать

| Критерий | Подзапрос | CTE | Окно | Python |
|---|---|---|---|---|
| использовать дважды | нет | да | — | да |
| сохранить строки | — | — | да | да |
| данные не покидают базу | да | да | да | нет |

## Попробуйте сами

<details>
<summary>Замените `outerjoin` на `join` в отчёте.</summary>


Клара исчезнет: для неё нет строки в `spent`.


</details>

<details>
<summary>Уберите `order_by` из `sum().over()`.</summary>


Сумма станет одинаковой у всех заказов покупателя: окно — вся группа, а не строки до текущей.


</details>

## Ошибки новичка

- ❌ `subquery()` там, где нужно значение → ✅ `scalar_subquery()`.
- ❌ `func.sum(...)` без `label`, потом поиск имени → ✅ давайте имена.
- ❌ «Проверил, потом вставил» → ✅ upsert.
- ❌ Загрузить всё и считать в Python → ✅ считать в базе.

## Итоги

- Запрос — объект, его можно вложить в другой.
- CTE даёт имя шагу.
- Окно видит соседей и не сжимает строки.
- Upsert атомарен.

**Дальше:** схема базы меняется вместе с кодом. Как менять её управляемо — [модуль 08](../08-alembic/overview.ru.md).

## Связанные материалы

- [Запросы Core](../02-core-queries/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Соединения и подзапросы в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- [Чистый SQL в EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.ru.md)

## Источники

- [Subqueries and CTEs](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html#subqueries-and-ctes)
- [Window functions](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html#using-window-functions)
- [SQLite upsert](https://docs.sqlalchemy.org/en/21/dialects/sqlite.html#insert-on-conflict-upsert)
