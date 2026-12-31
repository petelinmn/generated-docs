---
title: "06 · Стратегии загрузки: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 06 · Стратегии загрузки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## `contains_eager`, вложенность и страницы

Если `JOIN` уже нужен для фильтра, `contains_eager` заполняет связь из его строк — без второго соединения. Вложенные связи указывают цепочкой: `selectinload(Order.lines).selectinload(...)`; `load_only` ограничивает столбцы.

```python
from sqlalchemy import select
from sqlalchemy.orm import Session, contains_eager, joinedload, load_only, selectinload

from data import Customer, Line, Order, engine, queries

with Session(engine) as session:
    queries.clear()
    statement = (
        select(Order)
        .join(Order.customer)
        .where(Customer.name == "c2")
        .options(contains_eager(Order.customer), selectinload(Order.lines).load_only(Line.product))
    )
    order = session.scalars(statement).one()
    print(order.customer.name, len(order.lines), "queries:", len(queries))

with Session(engine) as session:
    page = select(Order).options(joinedload(Order.lines)).order_by(Order.id).limit(2)
    queries.clear()
    print([(o.id, len(o.lines)) for o in session.scalars(page).unique()])
    print("subquery used:", queries[0].count("SELECT") > 1)
```

```bash
python contains.py
```

```text
c2 2 queries: 2
[(1, 2), (2, 2)]
subquery used: True
```

- Заказ и покупатель пришли одним запросом, позиции вторым.
- `joinedload` коллекции вместе с `limit` заставляет SQLAlchemy обернуть запрос в подзапрос, чтобы `LIMIT` считал заказы, а не строки соединения. Для страниц с коллекциями проще `selectinload`.

`contains_eager` заполняет коллекцию тем, что вернул запрос: при фильтре по позициям в `order.lines` окажутся только подходящие.

## Связанные материалы

- [Связи](../05-relationships/overview.ru.md)
- [QuerySet и N+1 в Django](../../../django/modules/04-querysets/overview.ru.md)
- [Загрузка связанных данных в EF Core](../../../entity-framework-core/modules/07-loading-related-data/overview.ru.md)

## Источники

- [contains_eager](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#routing-explicit-joins-statements-into-eagerly-loaded-collections)
- [Column loading options](https://docs.sqlalchemy.org/en/21/orm/queryguide/columns.html)
- [The zen of joined eager loading](https://docs.sqlalchemy.org/en/21/orm/queryguide/relationships.html#the-zen-of-joined-eager-loading)
