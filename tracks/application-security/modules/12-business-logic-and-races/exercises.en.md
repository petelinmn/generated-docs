---
title: "Exercises: business logic and races"
lang: en
track: application-security
kind: module
doc: exercises
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: business logic and races

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Checking a cart

**Task:** compute the total from your own prices; quantity is an integer from 1 to 10, and the item must exist.

**Expected result:**

```text
1000
invalid
invalid
```

<details><summary>Hint</summary>

Checks first, then the sum.

</details>

<details><summary>Solution</summary>

```python
PRICES = {"tea": 500}

def total(cart):
    for name, qty in cart:
        if name not in PRICES or type(qty) is not int or not 1 <= qty <= 10:
            return "invalid"
    return sum(PRICES[name] * qty for name, qty in cart)

print(total([("tea", 2)]))
print(total([("tea", -2)]))
print(total([("gold", 1)]))
```

A price from the request is never read.

</details>

## 2. 🟡 A coupon once

**Task:** implement coupon redemption so that one user cannot apply it twice, using the database.

**Expected result:**

```text
True False True
```

<details><summary>Hint</summary>

A composite primary key and `INSERT OR IGNORE`.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE used (coupon TEXT, user TEXT, PRIMARY KEY (coupon, user))")

def redeem(coupon, user):
    with db:
        return db.execute("INSERT OR IGNORE INTO used VALUES (?, ?)", (coupon, user)).rowcount == 1

print(redeem("SALE", "a"), redeem("SALE", "a"), redeem("SALE", "b"))
```

There is no separate "already used?" check, so there is no window for a race.

</details>

## 3. 🟡 Optimistic locking

**Task:** update a record only if its version has not changed.

**Expected result:**

```text
True False
('B', 2)
```

<details><summary>Hint</summary>

`WHERE version = ?` and increment the version.

</details>

<details><summary>Solution</summary>

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE doc (id INTEGER PRIMARY KEY, text TEXT, version INTEGER)")
db.execute("INSERT INTO doc VALUES (1, 'A', 1)")

def save(text, version):
    cur = db.execute("UPDATE doc SET text = ?, version = version + 1 WHERE id = 1 AND version = ?", (text, version))
    return cur.rowcount == 1

print(save("B", 1), save("C", 1))
print(db.execute("SELECT text, version FROM doc").fetchone())
```

The second author learns of the conflict instead of silently overwriting the other edit.

</details>

## 4. 🔴 An invariant under load

**Task:** 50 threads try to buy one ticket each out of 10. Make sure exactly 10 are sold.

**Expected result:**

```text
10 0
```

<details><summary>Hint</summary>

A conditional `UPDATE`; count successes by `rowcount`.

</details>

<details><summary>Solution</summary>

```python
import sqlite3, threading

db = sqlite3.connect(":memory:", check_same_thread=False, isolation_level=None)
db.execute("CREATE TABLE event (seats INTEGER CHECK (seats >= 0))")
db.execute("INSERT INTO event VALUES (10)")
sold = []

def buy():
    cur = db.execute("UPDATE event SET seats = seats - 1 WHERE seats > 0")
    if cur.rowcount == 1:
        sold.append(1)

threads = [threading.Thread(target=buy) for _ in range(50)]
for t in threads: t.start()
for t in threads: t.join()
print(len(sold), db.execute("SELECT seats FROM event").fetchone()[0])
```

`CHECK` is the second line of defence: even faulty code cannot make the remainder negative.

</details>
