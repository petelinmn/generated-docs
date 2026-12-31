---
title: "07 · Сложные запросы"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 07-advanced-queries
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Сложные запросы

🌐 **Русский** · [English](overview.en.md)

> Подзапрос, CTE и оконная функция в SQLAlchemy — такие же объекты Python, как таблица: у них есть столбцы `.c`, их можно соединять и передавать в функции.

## Коротко

Модуль строит отчёты лавки чая: доля каждого покупателя, накопленная сумма, последний заказ, дерево категорий и пополнение склада одной командой.

## Ключевые идеи

- `.subquery()` — запрос как таблица, `.scalar_subquery()` — как значение.
- `.cte()` даёт запросу имя; с `recursive=True` обходит деревья.
- `.over()` превращает агрегат в оконную функцию.
- `insert().on_conflict_do_update()` вставляет или изменяет атомарно.
- `aliased(Model, subquery)` возвращает объекты ORM из сложного запроса.

## Минимальный пример

Сумма заказов каждого покупателя через CTE; модели описаны в [базовой теории](basics.ru.md):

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| сравнить с агрегатом | скалярный подзапрос |
| отчёт в несколько шагов | CTE |
| номер, накопление, разница с прошлой строкой | оконная функция |
| «добавь или обнови» | upsert |
| запрос на экран текста, свойственный одной СУБД | `text()` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | подзапросы, CTE, оконные функции, upsert |
| [2. Продвинутая теория](advanced.ru.md) | рекурсия, несколько upsert, запрос в объекты ORM |
| [3. Экспертная теория](expert.ru.md) | LATERAL, DISTINCT ON, JSON, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 07-advanced-queries level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 07-advanced-queries level 6` |

## Связанные материалы

- [Запросы Core](../02-core-queries/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Соединения и подзапросы в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- [Чистый SQL в EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.ru.md)
