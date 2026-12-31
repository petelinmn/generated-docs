---
title: "Exercises: 04 · The session"
lang: en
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

# Exercises: 04 · The session

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers. The `db.py` file is from the [basics](basics.en.md).

## 1. Moving stock

**Task:** move stock between products so that nothing changes if there is not enough.

<details>
<summary>Hint</summary>


`session.begin()` and an exception.


</details>

<details>
<summary>Solution</summary>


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

`taker.stock` was changed before the check, but the rollback undid everything.


</details>

## 2. A function without its own transaction

**Task:** write `reserve(session, product_id, quantity)` that can be called inside someone else's transaction.

<details>
<summary>Hint</summary>


The function does not call `commit`.


</details>

<details>
<summary>Solution</summary>


```python
def reserve(session: Session, product_id: int, quantity: int) -> None:
    product = session.get_one(Product, product_id)
    if product.stock < quantity:
        raise ValueError("not enough stock")
    product.stock -= quantity
```

The caller decides what is in the transaction. For simultaneous calls add a version counter or change by an expression.


</details>

## 3. Without a race

**Task:** decrease the stock with one query so that it never goes negative.

<details>
<summary>Hint</summary>


`update` with a condition and `rowcount`.


</details>

<details>
<summary>Solution</summary>


```python
result = session.execute(
    update(Product)
    .where(Product.id == product_id, Product.stock >= quantity)
    .values(stock=Product.stock - quantity)
)
ok = result.rowcount == 1
```

The check and the change are done by the database as one action.


</details>
