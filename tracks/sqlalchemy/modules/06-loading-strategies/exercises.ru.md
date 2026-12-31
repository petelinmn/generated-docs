---
title: "Упражнения: 06 · Стратегии загрузки"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 06 · Стратегии загрузки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `data.py` — из [базовой теории](basics.ru.md).

## 1. Только числа

**Задача:** выведите число позиций каждого заказа одним запросом, не загружая объекты.

<details>
<summary>Подсказка</summary>


`func.count` и `group_by`.


</details>

<details>
<summary>Решение</summary>


```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Line, Order, engine, queries

with Session(engine) as session:
    queries.clear()
    statement = (
        select(Order.id, func.count(Line.id))
        .join(Order.lines)
        .group_by(Order.id)
        .order_by(Order.id)
    )
    print(session.execute(statement).all())
    print("queries:", len(queries))
```

```bash
python ex.py
```

```text
[(1, 2), (2, 2), (3, 2), (4, 2), (5, 2)]
queries: 1
```

Заказы без позиций при `join` пропадут; для них нужен `outerjoin`.


</details>

## 2. Тест на N+1

**Задача:** напишите проверку, что отчёт укладывается в три запроса при любом числе заказов.

<details>
<summary>Подсказка</summary>


Список `queries` из `data.py`.


</details>

<details>
<summary>Решение</summary>


```python
def test_report_queries():
    queries.clear()
    with Session(engine) as session:
        build_report(session)
    assert len(queries) <= 3
```


</details>

## 3. Фильтр и полная коллекция

**Задача:** выберите заказы, где есть `assam`, но покажите все их позиции.

<details>
<summary>Подсказка</summary>


`any` для фильтра, `selectinload` для загрузки.


</details>

<details>
<summary>Решение</summary>


```python
statement = (
    select(Order)
    .where(Order.lines.any(Line.product == "assam"))
    .options(selectinload(Order.lines))
)
```

С `join` и `contains_eager` в коллекции остались бы только позиции `assam`.


</details>
