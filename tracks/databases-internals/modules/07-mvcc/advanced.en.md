---
title: "MVCC: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 07-mvcc
part: 2
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The price of versions: dead tuples

Old versions that nobody will ever see are called **dead tuples**. They occupy space until `VACUUM` removes them. In the model:

```python
# (class Store from above)
db = Store()
t0 = db.begin(); db.write(t0, "x", 0); db.commit(t0)
old = db.begin()                          # a long-running reader
for i in range(1, 6):
    t = db.begin(); db.write(t, "x", i); db.commit(t)
print("versions:", len(db.versions["x"]), " removed by vacuum with the old reader open:", db.vacuum())
print("old reader still reads:", db.read(old, "x"))
db.commit(old)
print("removed after the reader finished:", db.vacuum(), " versions left:", len(db.versions["x"]))
```

```text
versions: 6  removed by vacuum with the old reader open: 0
old reader still reads: 0
removed after the reader finished: 5  versions left: 1
```

While the old reader is alive, `vacuum` removed none of the six versions: the reader may still see them. After it finished, five extra versions remained, and they were removed. The same in PostgreSQL with a real 20,000-row table (the `pgstattuple` extension counts dead tuples):

```sql
CREATE TABLE bl (id int PRIMARY KEY, pad text);
INSERT INTO bl SELECT g, repeat('x', 100) FROM generate_series(1, 20000) g;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
UPDATE bl SET pad = repeat('y', 100);
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
```

```text
  size   | dead
---------+------
 2760 kB |    0
(1 row)

  size   | dead
---------+-------
 5520 kB | 20000
(1 row)
```

A single update of all rows doubled the table size (2760 → 5520 kB): 20,000 dead versions appeared. Now `VACUUM`, a repeated update and `VACUUM FULL`:

```sql
VACUUM bl;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size, (pgstattuple('bl')).dead_tuple_count AS dead;
UPDATE bl SET pad = repeat('w', 100);
SELECT pg_size_pretty(pg_relation_size('bl')) AS size_after_reuse, (pgstattuple('bl')).dead_tuple_count AS dead;
VACUUM FULL bl;
SELECT pg_size_pretty(pg_relation_size('bl')) AS size_after_full, (pgstattuple('bl')).dead_tuple_count AS dead;
```

```text
  size   | dead
---------+------
 5520 kB |    0
(1 row)

 size_after_reuse | dead
------------------+-------
 5520 kB          | 20000
(1 row)

 size_after_full | dead
-----------------+------
 2760 kB         |    0
(1 row)
```

- **`VACUUM`** removes dead versions (`dead` became 0) but **does not return space to the OS**: the size stayed 5520 kB. The freed space is reused.
- The repeated update fit into the same space: the size did not grow, again 20,000 dead versions.
- **`VACUUM FULL`** rewrites the table and returns the space (2760 kB) but takes an exclusive lock while it works.

A table without regular cleanup swells: this is called **bloat**. Cleanup is normally done by **autovacuum**, a background process triggered by the number of changed rows.

## A long transaction hinders cleanup

A version cannot be removed while at least one snapshot may see it. An open `REPEATABLE READ` transaction holds the cleanup "horizon":

```text
S1> BEGIN ISOLATION LEVEL REPEATABLE READ;
S1> SELECT count(*) FROM bl;
 count
-------
 20000
(1 row)
S2> UPDATE bl SET pad = repeat('v', 100);
S2> VACUUM bl;
S2> SELECT (pgstattuple('bl')).dead_tuple_count AS dead;
 dead
-------
 20000
(1 row)
S1> COMMIT;
S2> VACUUM bl;
S2> SELECT (pgstattuple('bl')).dead_tuple_count AS dead;
 dead
------
    0
(1 row)
```

While S1 is open, `VACUUM` in S2 removed nothing: all 20,000 dead versions stayed because S1 may still see them. After its `COMMIT` the repeated `VACUUM` cleaned everything. The practical conclusion: **long transactions are harmful** — even an idle transaction with an open snapshot (`idle in transaction`) bloats tables.

## HOT updates

An update creates a new version and therefore new entries in **all** indexes of the table. If the changed column is in no index and there is room on the same page, PostgreSQL uses **HOT** (heap-only tuple): the new version lies on the same page and is chained to the previous one, and the indexes are untouched.

```sql
CREATE TABLE h1 (id int PRIMARY KEY, n int, pad text) WITH (fillfactor = 70);
CREATE TABLE h2 (id int PRIMARY KEY, n int, pad text) WITH (fillfactor = 70);
CREATE INDEX h2_n ON h2 (n);
INSERT INTO h1 SELECT g, 0, 'x' FROM generate_series(1, 1000) g;
INSERT INTO h2 SELECT g, 0, 'x' FROM generate_series(1, 1000) g;
UPDATE h1 SET pad = 'y' WHERE id <= 40;
UPDATE h2 SET n = n + 1 WHERE id <= 40;
SELECT pg_stat_force_next_flush();
SELECT relname, n_tup_upd, n_tup_hot_upd FROM pg_stat_user_tables WHERE schemaname = 'di07' AND relname IN ('h1', 'h2') ORDER BY relname;
```

```text
 pg_stat_force_next_flush
--------------------------

(1 row)

 relname | n_tup_upd | n_tup_hot_upd
---------+-----------+---------------
 h1      |        40 |            40
 h2      |        40 |             0
(2 rows)
```

In table `h1` an unindexed column was updated: all 40 updates were HOT. In `h2` the indexed column `n` was updated: not a single HOT update, every new version got entries in the indexes. Free space on the page is provided by `fillfactor` ([module 01](../01-storage-and-pages/advanced.en.md)): it is 70 in the example.

## Transaction age and freezing

Transaction ids in PostgreSQL are 32-bit numbers compared in a circle: the "past" is half a circle behind, the "future" half a circle ahead. If a very old version is never touched, in time its `xmin` would end up "in the future" and the row would vanish. To prevent this `VACUUM` **freezes** old versions: marks them visible to everyone. The age can be seen:

```sql
SELECT datname, age(datfrozenxid) AS db_age FROM pg_database WHERE datname = 'learn';
SELECT relname, age(relfrozenxid) AS table_age FROM pg_class WHERE oid = 'acc'::regclass;
SHOW autovacuum_freeze_max_age;
SHOW vacuum_freeze_min_age;
SHOW vacuum_freeze_table_age;
```

```text
 datname | db_age
---------+--------
 learn   |   1741
(1 row)

 relname | table_age
---------+-----------
 acc     |        26
(1 row)

 autovacuum_freeze_max_age
---------------------------
 200000000
(1 row)

 vacuum_freeze_min_age
-----------------------
 50000000
(1 row)

 vacuum_freeze_table_age
-------------------------
 150000000
(1 row)
```

`age(datfrozenxid)` is the number of transactions since the point up to which everything is frozen. Autovacuum is forced when the age exceeds `autovacuum_freeze_max_age` (200,000,000 by default, verified). The safety limit is about two billion; if the age nears it, PostgreSQL refuses to accept new transactions.

> ⚠️ Verify: the behavior near the limit (refusing new transactions) is described from the PostgreSQL documentation ("Routine Vacuuming"); it was not reproduced in this environment.

## MVCC in SQLite: WAL mode

By default SQLite uses a rollback journal and blocks readers while writing. In **WAL** mode the writer appends changes to the log while readers read the database as of their start:

```python
import sqlite3, os, tempfile
p = os.path.join(tempfile.mkdtemp(), "w.db")
w = sqlite3.connect(p, isolation_level=None)
print("journal_mode:", w.execute("PRAGMA journal_mode=WAL").fetchone()[0])
w.execute("CREATE TABLE t (id INTEGER PRIMARY KEY, v INT)")
w.execute("INSERT INTO t VALUES (1, 0)")
r = sqlite3.connect(p, isolation_level=None)
r.execute("BEGIN")
print("reader first read:", r.execute("SELECT v FROM t").fetchone()[0])
w.execute("UPDATE t SET v = 1")                  # the writer is not blocked by the open reader
print("reader second read:", r.execute("SELECT v FROM t").fetchone()[0], "(still its snapshot)")
r.execute("COMMIT")
print("reader after commit:", r.execute("SELECT v FROM t").fetchone()[0])
```

```text
journal_mode: wal
reader first read: 0
reader second read: 0 (still its snapshot)
reader after commit: 1
```

The open reader saw `0` even after another connection's write: it works with its own snapshot; it saw the new value `1` only in a new transaction. The writer was not blocked by the reader. This too is multiversioning, but of a different kind: versions are stored in the log, not in the table.

## Operations checklist

- Watch long and "stuck" transactions (`idle in transaction`): they hold the cleanup horizon.
- Do not disable autovacuum; tune thresholds for hot tables.
- For frequently updated tables keep `fillfactor` below 100 and do not index frequently changed columns needlessly: that enables HOT.
- Monitor `age(datfrozenxid)`.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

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
