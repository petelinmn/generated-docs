---
title: "02 · Запросы Core"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 02-core-queries
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Запросы Core

🌐 **Русский** · [English](overview.en.md)

> Core описывает таблицы объектами Python и строит SQL из выражений: запрос можно собирать по частям, а значения всегда уходят параметрами.

## Коротко

Модуль про язык выражений SQLAlchemy: `Table`, `select`, `insert`, `update`, `delete`, соединения, группировки и подзапросы.

## Ключевые идеи

- `Table` и `MetaData` описывают схему.
- Запрос — объект; каждый метод возвращает новый.
- Сравнение столбца даёт не `bool`, а SQL-выражение.
- Значения становятся связанными параметрами.
- Один запрос компилируется под разные СУБД.

## Минимальный пример

`db.py` со схемой:

```python
from sqlalchemy import Column, ForeignKey, Integer, MetaData, String, Table, create_engine, insert

metadata = MetaData()

category = Table(
    "category", metadata,
    Column("id", Integer, primary_key=True),
    Column("name", String(50), nullable=False, unique=True),
)

product = Table(
    "product", metadata,
    Column("id", Integer, primary_key=True),
    Column("category_id", ForeignKey("category.id"), nullable=False),
    Column("name", String(100), nullable=False),
    Column("price", Integer, nullable=False),
)


def make_engine():
    engine = create_engine("sqlite:///:memory:")
    metadata.create_all(engine)
    with engine.begin() as conn:
        conn.execute(insert(category), [{"id": 1, "name": "green"}, {"id": 2, "name": "black"},
                                        {"id": 3, "name": "white"}])
        conn.execute(insert(product), [
            {"category_id": 1, "name": "Sencha", "price": 500},
            {"category_id": 1, "name": "Gyokuro", "price": 900},
            {"category_id": 2, "name": "Assam", "price": 400},
        ])
    return engine
```

`main.py`:

```python
from sqlalchemy import delete, select, update

from db import category, make_engine, product

engine = make_engine()

query = (
    select(product.c.name, product.c.price, category.c.name.label("category"))
    .join(category)
    .where(product.c.price >= 450)
    .order_by(product.c.price.desc())
)
print(query)

with engine.begin() as conn:
    for row in conn.execute(query):
        print(row.name, row.price, row.category)
    result = conn.execute(update(product).where(product.c.category_id == 1)
                          .values(price=product.c.price + 50))
    print("updated:", result.rowcount)
    print("deleted:", conn.execute(delete(product).where(product.c.name == "Assam")).rowcount)
    print(conn.execute(select(product.c.name, product.c.price)).all())
```

```text
SELECT product.name, product.price, category.name AS category 
FROM product JOIN category ON category.id = product.category_id 
WHERE product.price >= :price_1 ORDER BY product.price DESC
Gyokuro 900 green
Sencha 500 green
updated: 2
deleted: 1
[('Sencha', 550), ('Gyokuro', 950)]
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Фильтры, собираемые на ходу | Core |
| Отчёты и массовые изменения | Core |
| Изменение связанных объектов | [ORM](../../overview.ru.md) |
| Уникальный для СУБД SQL | `text()` из [модуля 01](../01-engine-and-connections/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Table`, `insert`, `select`, `update`, `delete`, соединения |
| [2. Продвинутая теория](advanced.ru.md) | динамические фильтры, группировка, подзапросы, `RETURNING` |
| [3. Экспертная теория](expert.ru.md) | компиляция в SQL, диалекты, справочник, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 02-core-queries level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 02-core-queries level 6` |

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)
- [05 · Diesel (Rust databases)](../../../rust-databases/modules/05-diesel/overview.ru.md)
- [07 · Сложные запросы (SQLAlchemy)](../07-advanced-queries/overview.ru.md)
