---
title: "Exercises: 13 · Performance and pooling"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 13 · Performance and pooling

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Loading a file in portions

**Task:** insert rows from a CSV of any size without reading it whole.

<details>
<summary>Hint</summary>


`itertools.batched` splits a stream into portions.


</details>

<details>
<summary>Solution</summary>


```python
with open("sales.csv", newline="", encoding="utf-8") as file:
    for portion in batched(csv.DictReader(file), 5000):
        rows = [{"tea": row["tea"], "total": int(row["total"])} for row in portion]
        with Session(engine) as session, session.begin():
            session.execute(insert(Sale), rows)
```

Every portion is its own transaction: on an error only it is lost, but the loading must be able to continue.


</details>

## 2. Freeing a connection

**Task:** a function reads an order, waits for a payment system for two seconds and saves the result. The connection is taken all the time. Fix it.

<details>
<summary>Solution</summary>


```python
with Session(engine) as session:
    amount = session.scalar(select(Order.total).where(Order.id == order_id))

receipt = pay(amount)  # no connection is taken here

with Session(engine) as session, session.begin():
    session.execute(update(Order).where(Order.id == order_id, Order.status == "new").values(status="paid", receipt=receipt))
```

The order may have changed between the transactions, so the condition on the status is mandatory, and the payment needs an idempotency key.


</details>

## 3. Calculating a pool

**Task:** 3 servers with 4 processes each, a peak of 600 requests per second, the database is busy for 25 ms per request, the database limit is 100 connections. Choose the settings.

<details>
<summary>Solution</summary>


On average 600 × 0.025 = 15 connections are taken, 1.25 per process. With a reserve for bursts: `pool_size=4, max_overflow=3`. The largest number is 12 × 7 = 84, and there is room for migrations and an administrator.


</details>
