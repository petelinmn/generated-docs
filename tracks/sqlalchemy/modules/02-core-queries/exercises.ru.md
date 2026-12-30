---
title: "Упражнения: 02 · Запросы Core"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 02 · Запросы Core

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используется `db.py` из базовой теории.

## 1. Дешёвые товары

**Задача:** названия товаров дешевле 600 по возрастанию цены.

<details>
<summary>Подсказка</summary>


`where`, `order_by`, `scalars()`.


</details>

<details>
<summary>Решение</summary>


```python
query = select(product.c.name).where(product.c.price < 600).order_by(product.c.price)
print(conn.execute(query).scalars().all())  # ['Assam', 'Sencha']
```


</details>

## 2. Отчёт по категориям

**Задача:** сумма цен по категориям, включая пустые (0), по убыванию суммы.

<details>
<summary>Подсказка</summary>


`outerjoin`, `func.coalesce`, `group_by`.


</details>

<details>
<summary>Решение</summary>


```python
from sqlalchemy import func, select

from db import category, make_engine, product

with make_engine().connect() as conn:
    total = func.coalesce(func.sum(product.c.price), 0).label("total")
    query = select(category.c.name, total).outerjoin(product).group_by(category.c.id).order_by(total.desc())
    print(conn.execute(query).all())
```

```text
[('green', 1400), ('black', 400), ('white', 0)]
```


</details>

## 3. Поиск с фильтрами

**Задача:** функция с необязательными `min_price` и `category_name`.

<details>
<summary>Подсказка</summary>


Добавляйте условия только для заданных значений; `join` — только если нужен.


</details>

<details>
<summary>Решение</summary>


```python
def find(conn, min_price=None, category_name=None):
    query = select(product.c.name)
    if min_price is not None:
        query = query.where(product.c.price >= min_price)
    if category_name is not None:
        query = query.join(category).where(category.c.name == category_name)
    return conn.execute(query).scalars().all()
```


</details>

## 4. Переоценка

**Задача:** поднимите на 10% цены категории `green` одним запросом и верните новые названия и цены.

<details>
<summary>Подсказка</summary>


Подзапрос для `category_id`, `returning`.


</details>

<details>
<summary>Решение</summary>


```python
green = select(category.c.id).where(category.c.name == "green").scalar_subquery()
rows = conn.execute(
    update(product)
    .where(product.c.category_id == green)
    .values(price=product.c.price * 11 / 10)
    .returning(product.c.name, product.c.price)
).all()
```


</details>
