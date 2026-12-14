---
title: "Business logic and races: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 12-business-logic-and-races
part: 3
tags: [security, application-security, race-condition, business-logic, idempotency]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Business logic and races: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Races

"Check, then act" (TOCTOU) breaks when two requests run at once. The account holds 100, two withdrawals of 80; a barrier makes both threads pass the check before the change:

```python
import sqlite3, threading

def run(withdraw):
    db = sqlite3.connect(":memory:", check_same_thread=False, isolation_level=None)
    db.execute("CREATE TABLE account (id INTEGER PRIMARY KEY, balance INTEGER)")
    db.execute("INSERT INTO account VALUES (1, 100)")
    barrier, results = threading.Barrier(2), []
    threads = [threading.Thread(target=lambda: results.append(withdraw(db, barrier))) for _ in range(2)]
    for t in threads: t.start()
    for t in threads: t.join()
    print(sorted(results), db.execute("SELECT balance FROM account").fetchone()[0])

def check_then_act(db, barrier):
    balance = db.execute("SELECT balance FROM account WHERE id = 1").fetchone()[0]
    barrier.wait()
    if balance < 80:
        return "refused"
    db.execute("UPDATE account SET balance = balance - 80 WHERE id = 1")
    return "paid"

def atomic(db, barrier):
    barrier.wait()
    cur = db.execute("UPDATE account SET balance = balance - 80 WHERE id = 1 AND balance >= 80")
    return "paid" if cur.rowcount == 1 else "refused"

run(check_then_act)
run(atomic)
```

```text
['paid', 'paid'] -60
['paid', 'refused'] 20
```

In the fixed variant the condition is part of the change itself, and the database applies them together.

## Ways to get atomicity

| Way | When |
|---|---|
| conditional `UPDATE` | a single value |
| unique index | "at most one" |
| optimistic locking (row version) | rare conflicts |
| `SELECT ... FOR UPDATE` | several related rows |
| `SERIALIZABLE` level with retry | complex invariants |

A lock in process memory does not help when there are several instances.

## Idempotency

The client sends an operation key, the server stores it under a unique constraint:

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE payment (key TEXT PRIMARY KEY, amount INTEGER)")
def pay(key, amount):
    try:
        with db:
            db.execute("INSERT INTO payment VALUES (?, ?)", (key, amount))
        return "created"
    except sqlite3.IntegrityError:
        return "duplicate"
print(pay("k1", 50), pay("k1", 50), pay("k2", 50))
```

```text
created duplicate created
```

The key is bound to the user, and a repeat with a different body returns an error.

## Best practices

- Express invariants as database constraints: `CHECK (balance >= 0)`.
- Write tests with parallel requests for critical operations.
- Keep a journal of operations, not only the current balance.

## Common mistakes

- ❌ `if not exists: insert` → ✅ a unique index.
- ❌ A `lock` in code with three instances → ✅ a guarantee in the database.
- ❌ An external call inside a transaction without an idempotency key → ✅ a key and repeatability.

## Related materials

- [Idempotency and API design](../../../system-design/modules/05-api-design/overview.en.md)
- [Distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [PostgreSQL: Transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html)
- [OWASP: Transaction Authorization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Transaction_Authorization_Cheat_Sheet.html)
