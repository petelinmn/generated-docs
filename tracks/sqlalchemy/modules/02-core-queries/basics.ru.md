---
title: "02 · Запросы Core: базовая теория"
lang: ru
track: sqlalchemy
kind: module
doc: basics
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 02 · Запросы Core: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-engine-and-connections/basics.ru.md); [SQL](../../../sql/overview.ru.md): соединения таблиц · **Время:** ~2 ч

## О чём этот модуль

Каталог «Лавки чая» ищут по названию, цене и категории, причём любой фильтр может отсутствовать. Склеивать такой `WHERE` из строк неудобно и опасно. **SQLAlchemy Core** описывает таблицы объектами и собирает запрос из выражений. К концу модуля читатель умеет:

- объявить таблицы и создать их;
- выбирать, добавлять, изменять и удалять строки;
- соединять таблицы;
- увидеть SQL, который получится.

## Модель: конструктор запроса

`MetaData` — каталог описаний таблиц, `Table` — описание одной, `Column` — столбца. Запрос вроде `select(...)` — это не строка, а объект-чертёж: методы `where`, `join`, `order_by` добавляют детали, и только `execute` превращает чертёж в SQL нужного диалекта.

```mermaid
flowchart LR
  T["Table objects"] --> Q["select().where().order_by()"]
  Q -->|"compile for dialect"| S["SQL + parameters"]
  S --> DB[("database")]
```

## Подготовка

Установка — как в [модуле 01](../01-engine-and-connections/basics.ru.md). Схема и тестовые данные лежат в `db.py`; все следующие скрипты импортируют его:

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

`create_all` создаёт отсутствующие таблицы. Существующие он не изменяет: для этого нужны миграции (Alembic).

## Выборка, изменение, удаление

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

Разбор:

- `product.c.price` — столбец; `c` — сокращение от columns.
- `print(query)` показал SQL: вместо `450` стоит параметр `:price_1`.
- `join(category)` вывел условие соединения из `ForeignKey`.
- `label` задал имя столбца результата.
- `values(price=product.c.price + 50)` вычисляется в базе, строки не читаются в Python.

## Условия

| Нужно | Выражение |
|---|---|
| равно, больше | `c.price == 5`, `c.price > 5` |
| и | несколько аргументов `where` или `&` |
| или | `or_(a, b)` или `\|` |
| не | `~a` |
| в списке | `c.id.in_([1, 2])` |
| подстрока | `c.name.contains("te")`, `icontains` без учёта регистра |
| `NULL` | `c.name.is_(None)` |

Ключевые слова Python `and`, `or`, `not` здесь не работают: нужны операторы или функции.

## Когда использовать

**Подходит:** динамические фильтры, отчёты, массовые `UPDATE` и `DELETE`.

**Не подходит:** сложная доменная логика с объектами и связями — удобнее ORM.

| Средство | Проверка имён | Сборка по частям | Переносимость |
|---|---|---|---|
| `text()` | нет | неудобно | зависит от SQL |
| Core | при построении | да | высокая |
| ORM | при построении | да | высокая |

## Попробуйте сами

<details>
<summary>Что выведет запрос, если убрать `.where(...)`?</summary>


Все три товара по убыванию цены: Gyokuro, Sencha, Assam.


</details>

<details>
<summary>Что произойдёт, если `update(product).values(price=0)` выполнить без `where`?</summary>


Изменятся все строки. Core не спрашивает подтверждения.


</details>

## Ошибки новичка

- ❌ `where(c.a and c.b)` → ✅ `where(c.a, c.b)`.
- ❌ `query.where(...)` без присваивания → ✅ `query = query.where(...)`: объект неизменяемый.
- ❌ `update` или `delete` без `where` по невнимательности → ✅ проверять `rowcount`.
- ❌ Надеяться, что `create_all` обновит таблицу → ✅ миграции.

## Итоги

- Таблицы описываются объектами, запросы строятся методами.
- `join` берёт условие из внешнего ключа.
- Значения всегда параметры.
- Изменения можно вычислять на стороне базы.

**Дальше:** строки — это ещё не объекты предметной области. [Модуль 03](../03-orm-mapping/overview.ru.md) отображает таблицы на классы.

## Связанные материалы

- [01 · Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Трек SQL](../../../sql/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [Working with Data](https://docs.sqlalchemy.org/en/21/tutorial/data.html)
- [Using SELECT Statements](https://docs.sqlalchemy.org/en/21/tutorial/data_select.html)
- [Describing Databases with MetaData](https://docs.sqlalchemy.org/en/21/core/metadata.html)
