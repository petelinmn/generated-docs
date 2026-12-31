---
title: "Упражнения: 04 · Сессия"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Упражнения: 04 · Сессия

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `db.py` — из [базовой теории](basics.ru.md).

## 1. Перенос остатка

**Задача:** переместите остаток между товарами так, чтобы при нехватке не изменилось ничего.

<details>
<summary>Подсказка</summary>


`session.begin()` и исключение.


</details>

<details>
<summary>Решение</summary>


```python
from sqlalchemy import select
from sqlalchemy.orm import Session

from db import Product, engine, reset

reset()
with Session(engine) as session, session.begin():
    session.add_all([Product(name="Sencha", stock=5), Product(name="Assam", stock=2)])


def move(source: int, target: int, quantity: int):
    with Session(engine) as session, session.begin():
        giver = session.get(Product, source)
        taker = session.get(Product, target)
        taker.stock += quantity
        if giver.stock < quantity:
            raise ValueError("not enough stock")
        giver.stock -= quantity


move(1, 2, 3)
try:
    move(1, 2, 10)
except ValueError as error:
    print(error)
with Session(engine) as session:
    print(session.execute(select(Product.name, Product.stock)).all())
```

```bash
python ex.py
```

```text
    SQL: INSERT ('Sencha', 5)
    SQL: INSERT ('Assam', 2)
    SQL: SELECT (1,)
    SQL: SELECT (2,)
    SQL: UPDATE ((2, 1), (5, 2))
    SQL: SELECT (1,)
    SQL: SELECT (2,)
not enough stock
    SQL: SELECT ()
[('Sencha', 2), ('Assam', 5)]
```

`taker.stock` изменён до проверки, но откат отменил всё.


</details>

## 2. Функция без своей транзакции

**Задача:** напишите `reserve(session, product_id, quantity)`, которую можно вызывать внутри чужой транзакции.

<details>
<summary>Подсказка</summary>


Функция не вызывает `commit`.


</details>

<details>
<summary>Решение</summary>


```python
def reserve(session: Session, product_id: int, quantity: int) -> None:
    product = session.get_one(Product, product_id)
    if product.stock < quantity:
        raise ValueError("not enough stock")
    product.stock -= quantity
```

Вызывающий решает, что входит в транзакцию. Для одновременных вызовов добавьте счётчик версии или изменение выражением.


</details>

## 3. Без гонки

**Задача:** уменьшите остаток одним запросом так, чтобы он не стал отрицательным.

<details>
<summary>Подсказка</summary>


`update` с условием и `rowcount`.


</details>

<details>
<summary>Решение</summary>


```python
result = session.execute(
    update(Product)
    .where(Product.id == product_id, Product.stock >= quantity)
    .values(stock=Product.stock - quantity)
)
ok = result.rowcount == 1
```

Проверка и изменение выполняются базой как одно действие.


</details>
