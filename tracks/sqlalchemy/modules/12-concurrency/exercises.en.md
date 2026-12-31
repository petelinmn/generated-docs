---
title: "Exercises: 12 · Concurrency"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Concurrency

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A sale with one statement

**Task:** write off `n` packs without a locking read and learn whether there was enough tea.

<details>
<summary>Solution</summary>


```python
def take(session, tea, n) -> bool:
    statement = update(Stock).where(Stock.tea == tea, Stock.count >= n).values(count=Stock.count - n)
    return session.execute(statement).rowcount == 1
```

The condition is checked together with the change; zero rows means "not enough".


</details>

## 2. A transfer between warehouses

**Task:** move packs between two rows without a deadlock.

<details>
<summary>Hint</summary>


The order of locks must not depend on the direction of the transfer.


</details>

<details>
<summary>Solution</summary>


```python
def transfer(session, source, target, n):
    rows = select(Stock).where(Stock.tea.in_([source, target])).order_by(Stock.tea).with_for_update()
    stocks = {stock.tea: stock for stock in session.scalars(rows)}
    if stocks[source].count < n:
        raise ValueError("not enough")
    stocks[source].count -= n
    stocks[target].count += n
```


</details>

## 3. A version through HTTP

**Task:** how does an API client take part in optimistic locking?

<details>
<summary>Solution</summary>


`GET` returns the version in the header `ETag: "3"`. The client sends it in `If-Match: "3"` together with a `PUT`. The server compares the version with the one read and answers `412 Precondition Failed` on a difference; the race between the comparison and the write is closed by `version_id_col`, its `StaleDataError` is also turned into a `412`.


</details>
