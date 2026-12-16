---
title: "MVCC"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 07-mvcc
part: 2
levels: [1, 2, 3, 4]
tags: [mvcc, row-versions, snapshot, vacuum, dead-tuples, hot-update, bloat, xid-wraparound, visibility]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# MVCC

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

MVCC keeps several versions of a row: an update closes the old version (`xmax`) and creates a new one (`xmin`), and a transaction sees versions by its snapshot, so readers and writers do not block each other. The price is dead versions: `VACUUM` removes them and long transactions hinder it. In PostgreSQL the versions live in the table, which brings bloat, HOT updates and freezing of transaction ids.

## Key ideas

- A row version is `(xmin, xmax, value)`; an update does not change the row in place.
- A snapshot decides which versions are visible; readers do not wait for writers (verified).
- Two writers of one row: `READ COMMITTED` waits and applies to the new version (85); `REPEATABLE READ` gives a serialization error.
- Dead versions take space: updating all rows doubled the table.
- `VACUUM` does not return space to the OS, `VACUUM FULL` does but locks.
- A long transaction holds the cleanup horizon: all dead versions stayed.
- A HOT update leaves the indexes alone if the column is not indexed and the page has room.

## Minimal example

```python
db = Store()
t = db.begin(); db.write(t, "x", 100); db.commit(t)
reader, writer = db.begin(), db.begin()
db.write(writer, "x", 90); db.commit(writer)
print(db.read(reader, "x"), db.read(db.begin(), "x"))   # old snapshot vs new one
```

```text
100 90
```

## When to use and when not to

- ✅ To understand why tables bloat and to tune `VACUUM` and autovacuum.
- ✅ When analyzing locks and serialization errors: what waits and what fails.
- ❌ As an exact description of all DBMSs: the InnoDB, Oracle and SQL Server implementations come from documentation and are marked.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | row versions, snapshots, the visibility rule, writer conflict, `xmin`/`xmax`/`ctid`, hint bits |
| [2. Advanced](advanced.en.md) | dead tuples, `VACUUM`, bloat, the cleanup horizon, HOT, freezing, SQLite WAL |
| [3. Expert](expert.en.md) | comparison of implementations (PostgreSQL, InnoDB, Oracle, SQL Server), code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [Next module: locking and isolation](../08-locking-and-isolation/overview.en.md)
- [Storage and pages](../01-storage-and-pages/overview.en.md)
- [SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [MS SQL Server](../../../mssql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Spanner and NewSQL (snapshot reads)](../../../distributed-systems/modules/14-spanner-and-newsql/overview.en.md)
- [Oracle: transactions and undo](../../../oracle/modules/03-transactions-and-undo/overview.en.md)
