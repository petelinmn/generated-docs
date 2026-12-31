---
title: "Упражнения: 07 · Сложные запросы"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Сложные запросы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Данные — `data.py` из базовой теории.

## 1. Доля покупателя

**Задача:** для каждого покупателя с заказами выведите сумму и процент от общей выручки одним запросом.

<details>
<summary>Подсказка</summary>


Оконная функция может работать поверх агрегата: `func.sum(total).over()`.


</details>

<details>
<summary>Решение</summary>


Запрос `share` в решении задачи 2: пустое окно `over()` — все группы сразу.


</details>

## 2. Два лучших заказа

**Задача:** найдите два самых крупных заказа каждого покупателя.

<details>
<summary>Решение</summary>


```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

total = func.sum(Order.total)
share = (
    select(Customer.name, total, func.round(100.0 * total / func.sum(total).over()).label("percent"))
    .join(Order.customer)
    .group_by(Customer.name)
    .order_by(total.desc())
)
best_two = (
    select(Order.customer_id, Order.total,
           func.row_number().over(partition_by=Order.customer_id, order_by=Order.total.desc()).label("place"))
    .subquery()
)
top = (
    select(Customer.name, best_two.c.total)
    .join(best_two, best_two.c.customer_id == Customer.id)
    .where(best_two.c.place <= 2)
    .order_by(Customer.name, best_two.c.place)
)
with Session(engine) as session:
    print("share:", session.execute(share).all())
    print("top 2:", session.execute(top).all())
```

```bash
python ex.py
```

```text
share: [('Anna', 1200, 55.0), ('Boris', 1000, 45.0)]
top 2: [('Anna', 700), ('Anna', 300), ('Boris', 900), ('Boris', 100)]
```


</details>

## 3. Пополнение без потерь

**Задача:** напишите upsert для PostgreSQL, который не создаёт новую версию строки, если количество не изменилось.

<details>
<summary>Решение</summary>


```python
from sqlalchemy.dialects.postgresql import insert

statement = insert(Stock).values(arrived)
statement = statement.on_conflict_do_update(
    index_elements=[Stock.tea],
    set_={"count": statement.excluded.count},
    where=Stock.count.is_distinct_from(statement.excluded.count),
)
```

Условие `where` пропускает строки без изменений: меньше мёртвых версий и работы для `VACUUM`. `RETURNING` пропущенные строки не вернёт.


</details>
