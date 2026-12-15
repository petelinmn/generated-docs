---
title: "MVCC: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and ACID](../06-transactions-and-acid/basics.en.md), [Storage and pages](../01-storage-and-pages/basics.en.md) · **Time:** ~2 h

**MVCC** (multi-version concurrency control) solves one problem: readers must not wait for writers, nor writers for readers. Instead of one copy of a row the database keeps several **versions**; each transaction sees the version that was current at the moment of its snapshot. The module builds a small MVCC store in Python 3.14 and then finds the same mechanisms in PostgreSQL 17.5 pages. Output is copied from a run.

## Row versions in a model

A version is a triple `(xmin, xmax, value)`: `xmin` is the transaction that created the version, `xmax` the transaction that deleted or replaced it (`None` if the version is alive). A transaction starts with a **snapshot**: the set of already committed transactions. A version is visible if its creator committed before the snapshot (or is the transaction itself) and the deleter did not.

```python
class Conflict(Exception):
    pass

class Store:
    """A toy MVCC store: every key has a chain of versions (xmin, xmax, value)."""
    def __init__(self):
        self.versions = {}          # key -> list of [xmin, xmax, value]
        self.committed = set()      # ids of committed transactions
        self.aborted = set()
        self.active = {}            # xid -> snapshot (frozenset of xids committed at start)
        self.next_xid = 1

    def begin(self):
        xid = self.next_xid; self.next_xid += 1
        self.active[xid] = frozenset(self.committed)
        return xid

    def _sees(self, xid, v):
        snap, (xmin, xmax, _) = self.active[xid], v
        made = xmin == xid or xmin in snap                     # creator is me or was committed before my snapshot
        gone = xmax is not None and (xmax == xid or xmax in snap)   # deleter is me or was committed before my snapshot
        return made and not gone

    def read(self, xid, key):
        for v in self.versions.get(key, []):
            if self._sees(xid, v):
                return v[2]
        return None

    def write(self, xid, key, value):
        for v in self.versions.get(key, []):
            if self._sees(xid, v):
                if v[1] is not None and v[1] != xid and v[1] not in self.aborted:
                    raise Conflict(f"tx{xid}: row already updated by tx{v[1]}")
                v[1] = xid                                       # mark the old version as deleted by me
                break
        self.versions.setdefault(key, []).append([xid, None, value])

    def commit(self, xid):
        self.committed.add(xid); del self.active[xid]

    def abort(self, xid):
        self.aborted.add(xid); del self.active[xid]

    def vacuum(self):
        """Drop versions nobody can see: deleted by a committed tx that every active snapshot already sees, or created by an aborted tx."""
        removed = 0
        for key, chain in self.versions.items():
            keep = []
            for v in chain:
                dead = v[0] in self.aborted or (v[1] in self.committed and all(v[1] in s for s in self.active.values()))
                removed += dead
                if not dead:
                    keep.append(v)
            self.versions[key] = keep
        return removed

    def dump(self, key):
        return [tuple(v) for v in self.versions[key]]
```

A reader that started before the writer committed keeps seeing the old value:

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 100); db.commit(t0)

reader = db.begin()
writer = db.begin()
db.write(writer, "x", 90)
print("reader before commit:", db.read(reader, "x"))
db.commit(writer)
print("reader after commit :", db.read(reader, "x"), "(snapshot is fixed)")
newcomer = db.begin()
print("new transaction     :", db.read(newcomer, "x"))
print("version chain (xmin, xmax, value):", db.dump("x"))
```

```text
reader before commit: 100
reader after commit : 100 (snapshot is fixed)
new transaction     : 90
version chain (xmin, xmax, value): [(1, 3, 100), (3, None, 90)]
```

An update does not change the row in place: it closes the old version (`xmax = 3`) and adds a new one. The reader (transaction 2) sees `100` even after the writer's commit, the newcomer sees `90`. Nobody waited for anybody.

## Two writers conflict

If two transactions change the same row, one of them must lose. The rule "first updater wins": the second one finds that the version it needs was already closed by another transaction.

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 100); db.commit(t0)

a, b = db.begin(), db.begin()
db.write(a, "x", 90); db.commit(a)
try:
    db.write(b, "x", 80)                 # b works on an old snapshot, but the row has been changed since
except Conflict as e:
    print("conflict:", e)
db.abort(b)
print("chain:", db.dump("x"))
```

```text
conflict: tx3: row already updated by tx2
chain: [(1, 2, 100), (2, None, 90)]
```

Transaction 3 worked on an old snapshot but the row had changed meanwhile, so its write is rejected. Aborting the second transaction leaves the version chain tidy: the old version closed by the first one, the new one alive.

## The same versions in PostgreSQL

In PostgreSQL each row version (a tuple) holds `t_xmin`, `t_xmax` and `t_ctid` in its header — a pointer to the next version. Let us look at the page with `pageinspect` ([module 01](../01-storage-and-pages/basics.en.md)):

```sql
CREATE TABLE acc (id int, bal int);
INSERT INTO acc VALUES (1, 100);
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
UPDATE acc SET bal = 90 WHERE id = 1;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
SELECT ctid, xmin, xmax, * FROM acc;
```

```text
 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |      0 | (0,1)
(1 row)

 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |   2447 | (0,2)
  2 |   2447 |      0 | (0,2)
(2 rows)

 ctid  | xmin | xmax | id | bal
-------+------+------+----+-----
 (0,2) | 2447 |    0 |  1 |  90
(1 row)
```

After the `UPDATE` the page holds two versions: the old one (`lp = 1`) got a `t_xmax` — the id of the updating transaction — and its `t_ctid` points to `(0,2)`; the new one (`lp = 2`) was created by that same transaction (`t_xmin` of the second version equals `t_xmax` of the first). A plain `SELECT` shows only the new one: `ctid = (0,2)`. Transaction ids in the output change from run to run; what matters is how they relate.

`DELETE` does not erase a version but sets `t_xmax`:

```sql
SELECT lp, t_xmin, t_xmax, t_ctid,
       (t_infomask & 256) <> 0 AS xmin_committed, (t_infomask & 1024) <> 0 AS xmax_committed
FROM heap_page_items(get_raw_page('acc', 0));
DELETE FROM acc WHERE id = 1;
SELECT lp, t_xmin, t_xmax, t_ctid FROM heap_page_items(get_raw_page('acc', 0));
SELECT count(*) AS visible_rows FROM acc;
```

```text
 lp | t_xmin | t_xmax | t_ctid | xmin_committed | xmax_committed
----+--------+--------+--------+----------------+----------------
  1 |   2446 |   2447 | (0,2)  | t              | t
  2 |   2447 |      0 | (0,2)  | t              | f
(2 rows)

 lp | t_xmin | t_xmax | t_ctid
----+--------+--------+--------
  1 |   2446 |   2447 | (0,2)
  2 |   2447 |   2448 | (0,2)
(2 rows)

 visible_rows
--------------
            0
(1 row)
```

The columns `xmin_committed` and `xmax_committed` are **hint bits** in the header: after the first access to the row PostgreSQL remembers that the creator and the deleter committed, so as not to consult the transaction status log on every read. The last query shows `0` visible rows although both versions physically lie on the page: they are invisible because a committed transaction deleted them.

## Readers do not wait for writers

```text
S1> BEGIN;
S1> UPDATE cc SET bal = 1 WHERE id = 1;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
  90
(1 row)
S1> ROLLBACK;
```

Session S1 holds an uncommitted update, and S2 instantly read the old value (90) without blocking. This is the main advantage of MVCC over the "reader blocks writer" scheme.

## Concurrent update of a row

What happens when two sessions change the same row depends on the isolation level ([module 06](../06-transactions-and-acid/advanced.en.md)). First `READ COMMITTED`:

```text
S1> BEGIN;
S1> UPDATE cc SET bal = bal - 10 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL READ COMMITTED;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
 100
(1 row)
S2> UPDATE cc SET bal = bal - 5 WHERE id = 1;
    -- S2 is waiting ...
S1> COMMIT;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
  85
(1 row)
S2> ROLLBACK;
```

The second session **waits** on `UPDATE` until the first one finishes. After the first's `COMMIT` it re-reads the new version of the row and applies its change to it: `100 − 10 − 5 = 85`, no update is lost. Now the same scenario at `REPEATABLE READ`:

```text
S1> BEGIN;
S1> UPDATE cc SET bal = bal - 10 WHERE id = 1;
S2> BEGIN ISOLATION LEVEL REPEATABLE READ;
S2> SELECT bal FROM cc WHERE id = 1;
 bal
-----
 100
(1 row)
S2> UPDATE cc SET bal = bal - 5 WHERE id = 1;
    -- S2 is waiting ...
S1> COMMIT;
    -- S2 resumed:
ERROR:  could not serialize access due to concurrent update
S2> SELECT bal FROM cc WHERE id = 1;
ERROR:  current transaction is aborted, commands ignored until end of transaction block
S2> ROLLBACK;
```

The session works on a fixed snapshot where the balance is 100. A change cannot be applied to it without losing the other one, so PostgreSQL aborts the transaction: `could not serialize access due to concurrent update`. The application must retry the transaction.

## Key points

- MVCC keeps several versions of a row; an update creates a new version and closes the old one (`xmax`).
- A transaction sees versions by its snapshot; readers do not block writers and vice versa.
- Two writers of one row conflict: at `READ COMMITTED` the second waits and applies its change to the new version, at `REPEATABLE READ` it gets a serialization error.
- In PostgreSQL the versions lie right in the table; `DELETE` sets `t_xmax`, the version stays physically.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Concurrency Control — Introduction (MVCC)](https://www.postgresql.org/docs/17/mvcc-intro.html)
- [PostgreSQL 17: Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
- [PostgreSQL 17: Heap-Only Tuples (HOT)](https://www.postgresql.org/docs/17/storage-hot.html)
- [PostgreSQL 17: Database Page Layout (tuple header)](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pgstattuple](https://www.postgresql.org/docs/17/pgstattuple.html)
- [SQLite: Write-Ahead Logging](https://www.sqlite.org/wal.html)
- Wu et al. An Empirical Evaluation of In-Memory Multi-Version Concurrency Control, VLDB 2017
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
