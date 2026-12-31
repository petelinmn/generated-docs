---
title: "07 · Сложные запросы: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Сложные запросы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Возможности PostgreSQL

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, func, select, true
from sqlalchemy.dialects.postgresql import JSONB, aggregate_order_by

engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/postgres")
orders = Table(
    "orders", MetaData(),
    Column("id", Integer, primary_key=True), Column("customer", String), Column("total", Integer),
    Column("details", JSONB), prefixes=["TEMPORARY"],
)
with engine.connect() as connection:
    orders.create(connection)
    connection.execute(orders.insert(), [
        {"customer": "Anna", "total": 300, "details": {"gift": True, "teas": ["Sencha"]}},
        {"customer": "Anna", "total": 700, "details": {"gift": False, "teas": ["Assam", "Sencha"]}},
        {"customer": "Boris", "total": 900, "details": {"gift": True, "teas": ["Assam"]}},
    ])
    latest = select(orders.c.customer, orders.c.total).distinct(orders.c.customer)
    print("DISTINCT ON:", connection.execute(latest.order_by(orders.c.customer, orders.c.id.desc())).all())

    names = select(orders.c.customer).distinct().subquery()
    top = (
        select(orders.c.total).where(orders.c.customer == names.c.customer)
        .order_by(orders.c.total.desc()).limit(1).lateral()
    )
    pairs = select(names.c.customer, top.c.total).join(top, true()).order_by(names.c.customer)
    print("LATERAL:", connection.execute(pairs).all())

    gifts = select(orders.c.id).where(orders.c.details["gift"].as_boolean())
    sencha = select(orders.c.id).where(orders.c.details.contains({"teas": ["Sencha"]}))
    print("JSON:", connection.scalars(gifts).all(), connection.scalars(sencha).all())

    listed = select(func.string_agg(orders.c.customer, aggregate_order_by(", ", orders.c.id.desc())))
    filtered = select(func.count(), func.count().filter(orders.c.total > 500)).select_from(orders)
    print("aggregates:", connection.scalar(listed), connection.execute(filtered).one())
```

```text
DISTINCT ON: [('Anna', 700), ('Boris', 900)]
LATERAL: [('Anna', 700), ('Boris', 900)]
JSON: [1, 3] [1, 2]
aggregates: Boris, Anna, Anna (3, 2)
```

- `DISTINCT ON` оставляет первую строку каждой группы в заданном порядке — короче, чем нумерация.
- `LATERAL` выполняет подзапрос для каждой строки слева: «лучшие N для каждого» с индексом быстрее окна.
- `contains` у JSONB — оператор `@>`, его ускоряет индекс GIN.

## Справочник

| SQL | SQLAlchemy |
|---|---|
| `(SELECT …) AS t` | `.subquery("t")` |
| `(SELECT …)` как значение | `.scalar_subquery()` |
| `WITH t AS` | `.cte("t")` |
| `WITH RECURSIVE` | `.cte("t", recursive=True)` и `.union_all()` |
| `EXISTS` | `.exists()`, `Model.rel.any()`, `.has()` |
| `OVER (PARTITION BY … ORDER BY …)` | `.over(partition_by=, order_by=)` |
| `ROWS BETWEEN 2 PRECEDING AND CURRENT ROW` | `.over(rows=(-2, 0))` |
| `FILTER (WHERE …)` | `.filter()` |
| `CASE WHEN` | `case((условие, значение), else_=…)` |
| `UNION ALL` | `union_all(a, b)` |
| `LATERAL` | `.lateral()` |
| `ON CONFLICT` | `insert` из диалекта |
| `ON DUPLICATE KEY` | `insert` из диалекта MySQL |

## Подвохи

```python
from sqlalchemy import func, null, select, union_all
from sqlalchemy.orm import Session

from data import Customer, Order, engine

with_null = union_all(select(Order.customer_id), select(null()))
no_orders = select(Customer.name).where(Customer.id.not_in(with_null))
correct = select(Customer.name).where(~Customer.orders.any())

with Session(engine) as session:
    print("NOT IN with a NULL:", session.scalars(no_orders).all())
    print("NOT EXISTS:", session.scalars(correct).all())
    print("last value:", session.execute(
        select(Order.total, func.last_value(Order.total).over(order_by=Order.id)).limit(2)
    ).all())
```

```bash
python notin.py
```

```text
NOT IN with a NULL: []
NOT EXISTS: ['Clara']
last value: [(300, 300), (700, 700)]
```

- `NOT IN` со списком, где есть `NULL`, не возвращает ничего. `NOT EXISTS` верен.
- `last_value` с `order_by` дал текущее значение, а не последнее: окно по умолчанию кончается текущей строкой. Задайте `rows=(None, None)`.
- Соединение двух коллекций сразу перемножает строки, и суммы завышены: агрегируйте в подзапросах.
- Upsert минует события ORM и значения `default` на стороне Python при `set_`: `onupdate` нужно указать вручную.
- Объекты, уже загруженные в сессию, после upsert устарели: нужен `populate_existing`.
- Коррелированный подзапрос SQLAlchemy связывает с внешним автоматически; если связь лишняя, помогает `.correlate(None)`.

## Вопросы с собеседований

<details>
<summary>Чем `subquery` отличается от `cte`?</summary>


Местом в тексте и повторным использованием; CTE может быть рекурсивным.


</details>

<details>
<summary>Чем окно отличается от `GROUP BY`?</summary>


Окно сохраняет строки, группировка сжимает.


</details>

<details>
<summary>Как получить последний заказ каждого клиента?</summary>


`row_number` в подзапросе, `DISTINCT ON` или `LATERAL`.


</details>

<details>
<summary>Почему нельзя фильтровать по окну в `WHERE`?</summary>


Окна вычисляются после `WHERE`; нужен внешний запрос.


</details>

<details>
<summary>Что такое upsert и зачем он атомарный?</summary>


Вставка с обработкой конфликта; нет промежутка между проверкой и записью.


</details>

<details>
<summary>Как вернуть объекты ORM из подзапроса?</summary>


`aliased(Model, subquery)`.


</details>

<details>
<summary>Чем опасен `NOT IN`?</summary>


Один `NULL` делает условие неизвестным для всех строк.


</details>

<details>
<summary>Как прервать бесконечную рекурсию?</summary>


Ограничить глубину или использовать `UNION`, который отбрасывает повторы.


</details>

<details>
<summary>Ускоряет ли CTE запрос?</summary>


Сам по себе нет: PostgreSQL с версии 12 обычно встраивает его; `MATERIALIZED` заставляет вычислить отдельно.


</details>

<details>
<summary>Когда писать `text()`?</summary>


Когда запрос сложный, привязан к одной СУБД и не собирается из частей.


</details>

## Чек-лист code review

- Агрегаты по двум коллекциям считаются раздельно.
- Вместо `NOT IN` с подзапросом — `NOT EXISTS`.
- Рекурсия ограничена.
- Upsert указывает и служебные столбцы (`updated_at`).
- Тяжёлый запрос проверен `EXPLAIN`.

## Связанные материалы

- [Запросы Core](../02-core-queries/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Соединения и подзапросы в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- [Чистый SQL в EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.ru.md)

## Источники

- [PostgreSQL dialect](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html)
- [Selectables](https://docs.sqlalchemy.org/en/21/core/selectable.html)
- [ORM upsert statements](https://docs.sqlalchemy.org/en/21/orm/queryguide/dml.html#orm-upsert-statements)
