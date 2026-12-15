---
title: "Locking and isolation: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 08-locking-and-isolation
part: 2
tags: [locks, two-phase-locking, deadlock, write-skew, ssi, select-for-update, skip-locked, advisory-locks, lock-modes, isolation-levels]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Locking and isolation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [MVCC](../07-mvcc/basics.en.md), [Transactions and ACID](../06-transactions-and-acid/basics.en.md) · **Time:** ~2 h

Row versions ([MVCC](../07-mvcc/basics.en.md)) free readers from waiting, but writers must still agree on who changes a row. That is what **locks** are for. The module builds a lock manager in Python 3.14, then explores PostgreSQL 17.5 locks and shows how to protect against the anomalies that snapshot isolation lets through. Output is copied from a run.

## Two modes: shared and exclusive

- A **shared** (S) lock is for reading: several transactions can hold it at once.
- An **exclusive** (X) lock is for writing: while it exists nobody else gets S or X.

Only S with S is compatible. The lock manager in the model:

```python
COMPAT = {("S", "S"): True, ("S", "X"): False, ("X", "S"): False, ("X", "X"): False}

class LockManager:
    """Shared (S) and exclusive (X) locks per item; waiting transactions form a wait-for graph."""
    def __init__(self):
        self.held = {}       # item -> {tx: mode}
        self.waits = {}      # tx -> set of transactions it waits for

    def request(self, tx, item, mode):
        holders = self.held.setdefault(item, {})
        blockers = {t for t, m in holders.items() if t != tx and not COMPAT[(m, mode)]}
        if blockers:
            self.waits[tx] = blockers
            return False                                     # the caller must wait
        self.waits.pop(tx, None)
        holders[tx] = "X" if "X" in (mode, holders.get(tx)) else "S"   # S -> X upgrade when alone
        return True

    def release_all(self, tx):
        """Strict 2PL: locks are released only at commit/abort."""
        for holders in self.held.values():
            holders.pop(tx, None)
        self.waits.pop(tx, None)

    def find_deadlock(self):
        """Return a cycle in the wait-for graph as a list of transactions, or None."""
        def dfs(node, path):
            if node in path:
                return path[path.index(node):]
            for nxt in sorted(self.waits.get(node, ())):
                cycle = dfs(nxt, path + [node])
                if cycle:
                    return cycle
            return None
        for start in sorted(self.waits):
            cycle = dfs(start, [])
            if cycle:
                return cycle
        return None
```

```python
# (class LockManager from above)
lm = LockManager()
print("T1 S(x):", lm.request("T1", "x", "S"))
print("T2 S(x):", lm.request("T2", "x", "S"), "  <- readers share")
print("T3 X(x):", lm.request("T3", "x", "X"), " <- a writer waits for both readers; waits-for:", sorted(lm.waits["T3"]))
lm.release_all("T1"); lm.release_all("T2")                       # commit of the readers
print("T3 X(x) again:", lm.request("T3", "x", "X"))
```

```text
T1 S(x): True
T2 S(x): True   <- readers share
T3 X(x): False  <- a writer waits for both readers; waits-for: ['T1', 'T2']
T3 X(x) again: True
```

Two readers got S at the same time, the writer's X waits for both (`waits-for: ['T1', 'T2']`). After the readers committed and released their locks, the writer got access.

## Two-phase locking

The rule of **two-phase locking** (2PL): a transaction first only acquires locks (the growing phase), then only releases them (the shrinking phase); acquiring a new lock after a release would break the rule. The strict variant (**strict 2PL**), as in the model's `release_all`, holds all locks until `COMMIT`/`ROLLBACK`: nobody reads uncommitted data. 2PL guarantees serializability but pays with waits: readers and writers block each other. So PostgreSQL uses snapshots for reading ([module 07](../07-mvcc/basics.en.md)) and keeps locks for writing and explicit requests.

## Row locks: `FOR UPDATE`

To read a row **and guarantee** that nobody changes it until the end of the transaction, add `FOR UPDATE`. A typical case is a job queue: each worker takes its own job.

```text
S1> BEGIN;
S1> SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED;
 id
----
  1
(1 row)
S2> BEGIN;
S2> SELECT id FROM jobs WHERE NOT done ORDER BY id LIMIT 1 FOR UPDATE SKIP LOCKED;
 id
----
  2
(1 row)
S3> SELECT id FROM jobs WHERE id = 1 FOR UPDATE NOWAIT;
ERROR:  could not obtain lock on row in relation "jobs"
S1> ROLLBACK;
S2> ROLLBACK;
```

`SKIP LOCKED` skips rows locked by others: S1 took job 1 and S2 the next free one, 2, without waiting. `NOWAIT` returns the error `could not obtain lock on row` at once instead of waiting. Without these words the second worker would queue on job 1.

## Where PostgreSQL keeps locks

Let us update three rows and look at the `pg_locks` view:

```text
S1> BEGIN;
S1> UPDATE jobs SET done = true WHERE id <= 3;
S2> SELECT locktype, relation::regclass AS rel, mode, granted FROM pg_locks
S2> WHERE pid = (SELECT pid FROM pg_stat_activity WHERE xact_start IS NOT NULL AND state = 'idle in transaction' AND query LIKE 'UPDATE jobs%')
S2> ORDER BY locktype, relation::regclass::text;
   locktype    |    rel    |       mode       | granted
---------------+-----------+------------------+---------
 relation      | jobs      | RowExclusiveLock | t
 relation      | jobs_pkey | RowExclusiveLock | t
 transactionid |           | ExclusiveLock    | t
 virtualxid    |           | ExclusiveLock    | t
(4 rows)
S1> ROLLBACK;
```

There are no three rows here! PostgreSQL **does not keep row locks in memory**: the lock mark is written into the row version itself (`xmax`, [module 07](../07-mvcc/basics.en.md)). A waiting transaction waits not for the row but for the owner transaction to **finish** (`transactionid`). `pg_locks` shows only table and index locks (`RowExclusiveLock` is the usual one for `UPDATE`) and the transaction number. So locking a million rows does not use lock manager memory.

## Table locks and the queue

Even a plain `SELECT` takes a weak lock on the table, `ACCESS SHARE`. Only the strongest one, `ACCESS EXCLUSIVE`, conflicts with it, which `ALTER TABLE`, for example, requests. A scenario with three sessions:

```text
S1> BEGIN;
S1> SELECT count(*) FROM acc;
 count
-------
     2
(1 row)
S2> ALTER TABLE acc ADD COLUMN note text;
    -- S2 is waiting ...
S3> SELECT count(*) FROM acc;
    -- S3 is waiting ...
S1> COMMIT;
    -- S3 resumed:
 count
-------
     2
(1 row)
```

S1 reads the table inside an open transaction. S2 wants `ALTER TABLE` and waits for S1. And S3 with **another plain `SELECT`** waits too: it queued **behind** `ALTER`, although it is compatible with S1. After S1's `COMMIT`, first `ALTER` ran, then S3's `SELECT`. The conclusion: a long transaction plus a schema migration can stop a whole table. Migrations are run with a wait limit (`SET lock_timeout`) so as not to queue for long.

## Advisory locks

Sometimes you need a lock not on a row but on an arbitrary resource: "only one instance of the service runs the job". For that there are **advisory** locks: PostgreSQL stores a numeric key and the application gives it meaning.

```text
S1> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 t
(1 row)
S2> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 f
(1 row)
S1> SELECT pg_advisory_unlock(42);
 pg_advisory_unlock
--------------------
 t
(1 row)
S2> SELECT pg_try_advisory_lock(42) AS got_it;
 got_it
--------
 t
(1 row)
```

The first session got lock 42, the second (`pg_try_advisory_lock`) did not. After `pg_advisory_unlock` the second one got it.

## Key points

- S (read) and X (write) locks; only S with S is compatible.
- Strict 2PL: locks are held until the end of the transaction; gives serializability at the cost of waits.
- `FOR UPDATE` locks rows, `SKIP LOCKED` and `NOWAIT` remove waiting.
- Row locks in PostgreSQL live in the row version, not in `pg_locks`.
- A waiting `ALTER TABLE` also blocks subsequent reads: set `lock_timeout`.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL 17: Transaction Isolation (Serializable Isolation Level)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-SERIALIZABLE)
- [PostgreSQL 17: The SELECT command (The Locking Clause)](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL 17: The pg_locks view](https://www.postgresql.org/docs/17/view-pg-locks.html)
- [PostgreSQL 17: Lock Management settings (deadlock_timeout)](https://www.postgresql.org/docs/17/runtime-config-locks.html)
- Cahill, Röhm, Fekete. Serializable Isolation for Snapshot Databases, SIGMOD 2008
- Berenson et al. A Critique of ANSI SQL Isolation Levels, SIGMOD 1995
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
