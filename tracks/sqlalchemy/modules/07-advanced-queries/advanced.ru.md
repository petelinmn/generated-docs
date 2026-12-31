---
title: "07 · Сложные запросы: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Сложные запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [стратегии загрузки](../06-loading-strategies/basics.ru.md) · **Время:** ~1 ч

## Объекты ORM из сложного запроса

Нужен последний заказ каждого покупателя, причём объектами, а не строками:

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session, aliased

from data import Order, engine

numbered = select(
    Order,
    func.row_number().over(partition_by=Order.customer_id, order_by=Order.placed.desc()).label("number"),
).subquery()
Latest = aliased(Order, numbered)
statement = select(Latest).where(numbered.c.number == 1).order_by(Latest.id)

with Session(engine) as session, session.begin():
    for order in session.scalars(statement):
        print(type(order).__name__, order.id, order.placed, order.customer.name)
        order.total += 1  # a real object of the session: the change is saved
with Session(engine) as session:
    print("totals after the commit:", session.scalars(select(Order.total).order_by(Order.id)).all())
```

```bash
python latest.py
```

```text
Order 3 2026-12-20 Anna
Order 5 2026-12-11 Boris
totals after the commit: [300, 700, 201, 900, 101]
```

`aliased(Order, numbered)` говорит: «столбцы этого подзапроса — это заказ». Объекты полноценные: работают связи, изменения попали в базу (третья и пятая суммы выросли на единицу). Номер строки нельзя проверить в `where` того же запроса — окна вычисляются позже, поэтому нужен подзапрос.

## Рекурсивный CTE

```python
from sqlalchemy import ForeignKey, Integer, String, create_engine, literal, select
from sqlalchemy.orm import DeclarativeBase, Mapped, Session, mapped_column


class Base(DeclarativeBase):
    pass


class Category(Base):
    __tablename__ = "category"

    id: Mapped[int] = mapped_column(primary_key=True)
    name: Mapped[str]
    parent_id: Mapped[int | None] = mapped_column(ForeignKey("category.id"))


engine = create_engine("sqlite:///:memory:")
Base.metadata.create_all(engine)
with Session(engine) as session, session.begin():
    session.add_all([
        Category(id=1, name="Tea"), Category(id=2, name="Green", parent_id=1),
        Category(id=3, name="Black", parent_id=1), Category(id=4, name="Japanese", parent_id=2),
    ])

tree = (
    select(Category.id, Category.name.label("path"), literal(0, Integer).label("depth"))
    .where(Category.parent_id.is_(None))
    .cte("tree", recursive=True)
)
tree = tree.union_all(
    select(Category.id, tree.c.path + " / " + Category.name, tree.c.depth + 1)
    .join(tree, Category.parent_id == tree.c.id)
    .where(tree.c.depth < 10)  # protection from a cycle in the data
)
with Session(engine) as session:
    for row in session.execute(select(tree.c.depth, tree.c.path).order_by(tree.c.path)):
        print(row.depth, row.path)
```

```text
0 Tea
1 Tea / Black
1 Tea / Green
2 Tea / Green / Japanese
```

Первая часть даёт корни, вторая присоединяет детей к уже найденному, пока находится новое. Ограничение глубины защищает от цикла в данных: без него такой запрос не закончится.

## Приёмы

- Собирайте запрос функциями: `def paid(statement): return statement.where(...)`.
- Для «есть ли хоть один» — `Customer.orders.any()`: это `EXISTS`, он останавливается на первой строке.
- `select(...).with_only_columns(func.count())` считает строки того же фильтра для страниц.
- `func.count().filter(условие)` считает по нескольким условиям за один проход.

## Связанные материалы

- [Запросы Core](../02-core-queries/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Соединения и подзапросы в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- [Чистый SQL в EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.ru.md)

## Источники

- [Recursive CTE](https://docs.sqlalchemy.org/en/21/core/selectable.html#sqlalchemy.sql.expression.Select.cte)
- [Entities from subqueries](https://docs.sqlalchemy.org/en/21/orm/queryguide/select.html#selecting-entities-from-subqueries)
