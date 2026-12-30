---
title: "02 · Запросы Core: продвинутая теория"
lang: ru
track: sqlalchemy
kind: module
doc: advanced
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Запросы Core: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Динамические фильтры и агрегаты

Запрос неизменяем, поэтому его наращивают присваиванием. Пустой список в `in_` корректен и означает «ничего».

```python
from sqlalchemy import func, or_, select

from db import category, make_engine, product

engine = make_engine()


def search(conn, text=None, max_price=None, categories=None):
    query = select(product.c.name).order_by(product.c.name)
    if text:
        query = query.where(or_(product.c.name.icontains(text), category.c.name.icontains(text))).join(category)
    if max_price is not None:
        query = query.where(product.c.price <= max_price)
    if categories is not None:
        query = query.where(product.c.category_id.in_(categories))
    return conn.execute(query).scalars().all()


with engine.connect() as conn:
    print(search(conn))
    print(search(conn, text="green", max_price=600))
    print(search(conn, categories=[2]))
    print(search(conn, categories=[]))

    stats = (
        select(category.c.name, func.count(product.c.id).label("items"), func.avg(product.c.price).label("avg"))
        .outerjoin(product)
        .group_by(category.c.id)
        .order_by(category.c.id)
    )
    for row in conn.execute(stats):
        print(row.name, row.items, row.avg)

    busy = stats.having(func.count(product.c.id) > 1)
    print([row.name for row in conn.execute(busy)])
```

```text
['Assam', 'Gyokuro', 'Sencha']
['Sencha']
['Assam']
[]
green 2 700.0
black 1 400.0
white 0 None
['green']
```

- Без фильтров вернулось всё; `categories=[]` — пустой результат, а `None` — отсутствие фильтра. Это разные вещи.
- `outerjoin` сохранил категорию без товаров, `count(product.c.id)` дал для неё 0.
- `group_by` и `having` фильтруют группы, `where` — строки.

## Подзапросы, EXISTS и RETURNING

```python
from sqlalchemy import exists, func, insert, select

from db import category, make_engine, product

engine = make_engine()

with engine.begin() as conn:
    average = select(func.avg(product.c.price)).scalar_subquery()
    print(conn.execute(select(product.c.name).where(product.c.price > average)).scalars().all())

    empty = select(category.c.name).where(~exists().where(product.c.category_id == category.c.id))
    print(conn.execute(empty).scalars().all())

    top = (select(product.c.category_id, func.max(product.c.price).label("max_price"))
           .group_by(product.c.category_id).subquery())
    query = select(category.c.name, top.c.max_price).join(top, top.c.category_id == category.c.id)
    print(conn.execute(query).all())

    new = conn.execute(insert(product).values(category_id=2, name="Ceylon", price=350)
                       .returning(product.c.id, product.c.name)).one()
    print(tuple(new))
```

```text
['Gyokuro']
['white']
[('green', 900), ('black', 400)]
(4, 'Ceylon')
```

| Конструкция | Что даёт |
|---|---|
| `.scalar_subquery()` | одно значение внутри выражения |
| `.subquery()` | таблица для `FROM` и `JOIN`, столбцы через `.c` |
| `exists().where(...)` | проверка наличия, коррелирует с внешним запросом |
| `.cte()` | общее табличное выражение `WITH` |
| `.returning(...)` | вернуть строки из `INSERT`, `UPDATE`, `DELETE` |

`RETURNING` поддерживают PostgreSQL, SQLite 3.35+, MariaDB (для части операторов), SQL Server — через `OUTPUT`.

## Типичные ошибки

- Два источника в `select` без условия соединения дают декартово произведение.
- `join` при двух внешних ключах на одну таблицу неоднозначен — условие задают явно.
- Один и тот же подзапрос дважды без псевдонима.

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [Selecting Rows with Core](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [UPDATE and DELETE](https://docs.sqlalchemy.org/en/21/tutorial/data_update.html)
- [Insert, Update, Delete: RETURNING](https://docs.sqlalchemy.org/en/21/core/dml.html)
