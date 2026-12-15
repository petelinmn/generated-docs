---
title: "Transactions and ACID: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 06-transactions-and-acid
part: 2
tags: [transactions, acid, atomicity, isolation, serializability, snapshot-isolation, write-skew, savepoint, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Transactions and ACID: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What a "correct" interleaving is

When transactions run in parallel, their operations interleave. An interleaving (a schedule) is correct if the result equals running the transactions **one at a time** in some order. This property is called **serializability**. The most practical criterion is **conflict serializability**.

Two operations **conflict** if they belong to different transactions, touch the same item and at least one is a write. We build a **precedence graph**: an edge `Ti → Tj` if an operation of `Ti` conflicts with a later operation of `Tj`. A schedule is conflict-serializable if and only if the graph has **no cycle**; a topological sort gives the order of transactions.

```python
def precedence_graph(schedule):
    """schedule: list of (tx, op, item). Edge Ti -> Tj if an op of Ti conflicts with a LATER op of Tj."""
    edges = set()
    for i, (t1, op1, x1) in enumerate(schedule):
        for t2, op2, x2 in schedule[i + 1:]:
            if t1 != t2 and x1 == x2 and "w" in (op1, op2):     # same item, at least one write
                edges.add((t1, t2))
    return edges

def serial_order(txs, edges):
    """Topological sort: returns an equivalent serial order, or None if the graph has a cycle."""
    order, left = [], set(txs)
    while left:
        free = [t for t in sorted(left) if not any(b == t and a in left for a, b in edges)]
        if not free:
            return None
        order.append(free[0]); left.discard(free[0])
    return order

def check(name, schedule):
    txs = sorted({t for t, _, _ in schedule})
    edges = precedence_graph(schedule)
    order = serial_order(txs, edges)
    print(f"{name}: edges={sorted(edges)} -> " + (f"serializable as {order}" if order else "NOT serializable (cycle)"))

```

Let us check five schedules:

```python
# (functions from above)
check("serial        ", [("T1","r","x"),("T1","w","x"),("T2","r","x"),("T2","w","x")])
check("interleaved ok", [("T1","r","x"),("T2","r","y"),("T1","w","x"),("T2","w","y")])
check("lost update   ", [("T1","r","x"),("T2","r","x"),("T1","w","x"),("T2","w","x")])
check("write skew    ", [("T1","r","x"),("T1","r","y"),("T2","r","x"),("T2","r","y"),("T1","w","x"),("T2","w","y")])
check("dirty read    ", [("T1","w","x"),("T2","r","x"),("T2","w","y"),("T1","r","y")])
```

```text
serial        : edges=[('T1', 'T2')] -> serializable as ['T1', 'T2']
interleaved ok: edges=[] -> serializable as ['T1', 'T2']
lost update   : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
write skew    : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
dirty read    : edges=[('T1', 'T2'), ('T2', 'T1')] -> NOT serializable (cycle)
```

- The "serial" one and the "safe interleaving" (transactions touch different items) are serializable.
- **Lost update**: both transactions read `x`, then both write — a cycle, with both edges `T1→T2` and `T2→T1`.
- **Write skew**: both read `x` and `y`, then each writes its own item — a cycle.
- "Dirty read" (`w1(x) r2(x) …`): a cycle, because `T2` saw what `T1` had not finished.

What share of all interleavings is correct? For two transactions of three operations:

```python
import itertools
# how many interleavings of two 3-operation transactions exist, and how many are conflict-serializable
def schedules(a, b):
    n = len(a) + len(b)
    for pos in itertools.combinations(range(n), len(a)):
        sa, sb, out = iter(a), iter(b), []
        for i in range(n):
            out.append(next(sa) if i in pos else next(sb))
        yield out
T1 = [("T1","r","x"),("T1","w","x"),("T1","w","y")]
T2 = [("T2","r","x"),("T2","w","x"),("T2","r","y")]
def cycle(s):
    e = {(a, b) for i, (a, o1, x1) in enumerate(s) for b, o2, x2 in s[i+1:] if a != b and x1 == x2 and "w" in (o1, o2)}
    return ("T1", "T2") in e and ("T2", "T1") in e
all_s = list(schedules(T1, T2))
print("interleavings:", len(all_s), " serializable:", sum(not cycle(s) for s in all_s))
```

```text
interleavings: 20  serializable: 6
```

Of 20 possible interleavings only 6 are conflict-serializable. The database must prevent the rest with locks, row versions or by aborting one of the transactions.

## Anomalies

Isolation violations are called **anomalies**:

| Anomaly | What happens |
|---|---|
| Dirty read | an uncommitted change by another transaction is read |
| Non-repeatable read | reading a row again gives a different value |
| Phantom | a repeated query by condition returns a different set of rows |
| Lost update | one update overwrites another |
| Write skew | two transactions read shared data, write different items and together break an invariant |

## The data snapshot

In PostgreSQL reads do not block writes thanks to row versions ([module 07](../07-mvcc/basics.en.md)): a transaction sees a **snapshot** — the set of transaction ids whose changes are visible to it. At `REPEATABLE READ` the snapshot is taken once at the start of the transaction. Let us look at it and at row visibility across three sessions:

```text
S1> BEGIN;
S1> INSERT INTO acc VALUES (3, 5);
S1> SELECT pg_current_xact_id() AS s1_xid;
 s1_xid
--------
   2379
(1 row)
S3> INSERT INTO acc VALUES (4, 6);
S3> SELECT xmin AS s3_xid FROM acc WHERE id = 4;
 s3_xid
--------
   2380
(1 row)
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT pg_current_snapshot() AS snapshot;
    snapshot
----------------
 2379:2381:2379
(1 row)
S1> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  4
(3 rows)
S2> COMMIT;
S2> SELECT id FROM acc ORDER BY id;
 id
----
  1
  2
  3
  4
(4 rows)
```

`pg_current_snapshot()` returned `2379:2381:2379`. The format is `xmin:xmax:xip`: everything before `2379` is finished; everything from `2381` has not started; `2379` is in progress (that is transaction S1, `xid = 2379`). S2 sees the row of S3 (`xid = 2380`) because S3 committed before the snapshot, but not the row of S1 — even after its `COMMIT`: the snapshot is fixed. After its own `COMMIT`, S2 takes a new snapshot and sees all four rows.

## Isolation levels in PostgreSQL

| Level | Snapshot | Anomalies still possible |
|---|---|---|
| `READ COMMITTED` (default) | new for each command | non-repeatable read, phantom, lost update, write skew |
| `REPEATABLE READ` | one per transaction | write skew (phantoms and non-repeatable reads are impossible in PostgreSQL) |
| `SERIALIZABLE` | one per transaction + dependency tracking | none; `could not serialize access` failures (SQLSTATE 40001) are possible — the transaction must be retried |

`READ UNCOMMITTED` in PostgreSQL = `READ COMMITTED`. `REPEATABLE READ` is implemented as **snapshot isolation**: stronger than the standard requires, but not equal to serializability, because it allows write skew ([module 08](../08-locking-and-isolation/advanced.en.md)). `SERIALIZABLE` in PostgreSQL uses SSI (serializable snapshot isolation): the snapshot is supplemented with tracking of dangerous read-write dependencies, and when a cycle is suspected one of the transactions is aborted.

> ⚠️ Verify: the statements about which anomalies are possible per level come from the PostgreSQL 17 documentation ("Transaction Isolation"); in this module `READ UNCOMMITTED` = `READ COMMITTED`, the default and snapshot behavior were verified by running.

## Retrying aborted transactions

A serialization failure is a normal situation, not a bug: the application must catch code `40001` (and `40P01` — deadlock) and **retry the whole transaction** from the start, because on retry it may see a different state:

```python
def run_in_tx(conn, work, retries=5):
    for attempt in range(retries):
        try:
            with conn.transaction():
                return work(conn)          # the whole unit of work is retried
        except SerializationFailure:       # SQLSTATE 40001
            continue
    raise RuntimeError("too many retries")
```

A retry is safe only if everything inside the transaction is repeatable: no external side effects (emails, payments) inside it.

> ⚠️ Verify: the snippet illustrates the retry scheme and was not run (it needs a driver with a `SerializationFailure` exception, such as `psycopg`, which is not installed).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL 17: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [PostgreSQL 17: CREATE TABLE (DEFERRABLE constraints)](https://www.postgresql.org/docs/17/sql-createtable.html)
- [PostgreSQL 17: System Information Functions (pg_current_snapshot)](https://www.postgresql.org/docs/17/functions-info.html#FUNCTIONS-PG-SNAPSHOT)
- [SQLite: Transaction (BEGIN IMMEDIATE, locking)](https://www.sqlite.org/lang_transaction.html)
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Bernstein, Hadzilacos, Goodman. Concurrency Control and Recovery in Database Systems, 1987
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
