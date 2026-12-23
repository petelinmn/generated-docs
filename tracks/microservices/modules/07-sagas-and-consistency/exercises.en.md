---
title: "Exercises: Sagas and consistency"
lang: en
track: microservices
kind: module
doc: exercises
slug: 07-sagas-and-consistency
part: 2
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Sagas and consistency

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An idempotent compensation

**Task:** Make releasing a reservation idempotent: a repeated call with the same reservation id must not increase the stock.

**Expected result:**

stock after two releases: 5

<details><summary>Hint</summary>

Keep a set of reservations that were already released.

</details>

<details><summary>Solution</summary>

```python
stock = 4
reservations = {"r1"}     # active reservations
released = set()

def release(reservation_id):
    global stock
    if reservation_id in released or reservation_id not in reservations:
        return
    released.add(reservation_id)
    stock += 1

release("r1")
release("r1")             # a repeated compensation
print("stock after two releases:", stock)
```

```text
stock after two releases: 5
```

A repeated call does nothing, so the compensation can safely be retried until it succeeds.

</details>

## 2. 🟡 An inbox on SQLite

**Task:** Implement a consumer with an `inbox` table: a message is processed once, a repeat is ignored.

**Expected result:**

balance = 100 (processed 1 of 2 deliveries)

<details><summary>Hint</summary>

Insert the id into `inbox` with `INSERT OR IGNORE` and check the number of changed rows in the same transaction as the result.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.executescript("""
    CREATE TABLE inbox (message_id TEXT PRIMARY KEY);
    CREATE TABLE accounts (id INTEGER PRIMARY KEY, balance INTEGER);
    INSERT INTO accounts VALUES (1, 0);
""")

def handle(message_id, amount):
    with db:                                       # one transaction
        cur = db.execute("INSERT OR IGNORE INTO inbox VALUES (?)", (message_id,))
        if cur.rowcount == 0:
            return False                           # already processed
        db.execute("UPDATE accounts SET balance = balance + ? WHERE id = 1", (amount,))
        return True

processed = sum(handle("m1", 100) for _ in range(2))   # the same message delivered twice
balance = db.execute("SELECT balance FROM accounts").fetchone()[0]
print(f"balance = {balance} (processed {processed} of 2 deliveries)")
```

```text
balance = 100 (processed 1 of 2 deliveries)
```

The `inbox` record and the balance change are in one transaction: either both happen or neither.

</details>

## 3. 🔴 Choreography or orchestration

**Task:** For an "order checkout" process of six steps with branching and timeouts, choose the saga coordination style and justify it.

<details><summary>Hint</summary>

Think about process visibility, the number of steps and the need for timeouts.

</details>

<details><summary>Solution</summary>

**Orchestration** is better: six steps with branching and timeouts turn into a tangled web of events in choreography, where it is hard to tell at which step the saga hung. An orchestrator stores the state, sees the whole process, sets timeouts and starts compensations. Choreography would suit two or three steps, where it is convenient for services to react to each other's events and the process is simple.

</details>
