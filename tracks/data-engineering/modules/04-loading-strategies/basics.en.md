---
title: "Loading strategies: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Loading strategies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-data-pipelines/overview.en.md): idempotency · **Time:** ~3 h

## What this module is about

The Tea Shop's orders table has grown. Copying it whole every hour has become slow and noticeable for the shop database. "Take only the new" suggests itself — and a month later the total in the warehouse does not match the total in the shop.

By the end you can choose a loading strategy and know which changes each of them loses.

## The model

There are three ways to follow someone else's notebook: copy it anew; copy the pages marked later than yesterday; or receive a copy of every edit at the moment it is made.

```mermaid
flowchart LR
  S["source table"] -->|full| T["copy everything"]
  S -->|incremental| W["rows with updated_at > watermark"]
  S -->|CDC| L["read the database change log"]
```

## Key concepts

**A full load** takes everything anew, usually into a new table that is swapped in.

**An incremental** one takes only changes since last time.

**A watermark** is a mark of how far loading has got: the maximum `updated_at` or `id`.

**Upsert** inserts, and updates if the key already exists.

**CDC** (change data capture) obtains every change from the database log: inserts, updates and deletes.

**Backfill** is loading or recomputing past periods.

**Hard and soft delete** — a row disappears or gets a `deleted_at` mark.

## What breaks in "take only the new"

```python
import duckdb

con = duckdb.connect()
con.execute("CREATE TABLE source (id INTEGER, status VARCHAR, updated_at TIMESTAMP)")
con.execute("CREATE TABLE target (id INTEGER PRIMARY KEY, status VARCHAR, updated_at TIMESTAMP)")
con.execute("""INSERT INTO source VALUES
 (1,'new','2026-03-01 10:00'), (2,'new','2026-03-01 10:05'), (3,'new','2026-03-01 10:10')""")

def incremental(overlap_minutes=0):
    mark = con.execute("SELECT coalesce(max(updated_at), '1970-01-01') FROM target").fetchone()[0]
    rows = con.execute("""SELECT * FROM source WHERE updated_at > ? - to_minutes(?)""",
                       [mark, overlap_minutes]).fetchall()
    for row in rows:
        con.execute("""INSERT INTO target VALUES (?, ?, ?)
            ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at""", row)
    return len(rows)

def state():
    return con.execute("SELECT id, status FROM target ORDER BY id").fetchall()

print("first load:", incremental(), state())

con.execute("UPDATE source SET status='paid', updated_at='2026-03-01 11:00' WHERE id=1")
# committed late: the timestamp is older than what we have already loaded
con.execute("INSERT INTO source VALUES (4,'new','2026-03-01 10:08')")
con.execute("DELETE FROM source WHERE id=2")

print("watermark:", incremental(), state())
print("with overlap:", incremental(overlap_minutes=60), state())
```

```text
first load: 3 [(1, 'new'), (2, 'new'), (3, 'new')]
watermark: 1 [(1, 'paid'), (2, 'new'), (3, 'new')]
with overlap: 3 [(1, 'paid'), (2, 'new'), (3, 'new'), (4, 'new')]
```

Reading it:

- The first load took everything.
- The update of order 1 was noticed: its `updated_at` is newer than the mark.
- Order 4 is lost. Its transaction got the time 10:08 but committed later, when the mark was already at 10:10.
- The deleted order 2 stayed in the target: a query cannot select what is not there.
- A load with an hour of overlap brought order 4 back. Rows read again did not double, because the write is an upsert by key.
- Order 2 is still there: overlap does not find deletes.

None of these losses looks like an error: the pipeline is "green", the data is wrong.

## How to catch deletes

| Way | What is needed | Cost |
|---|---|---|
| soft delete | changing the application | rows pile up |
| comparing keys | occasionally reading all `id` | load |
| periodic full load | a time window | slow |
| CDC | access to the log | separate infrastructure |

## When to use what

| Strategy | Fits | Does not fit |
|---|---|---|
| full | small tables, reference lists | hundreds of millions of rows |
| append by `id` | immutable events | rows that are edited |
| `updated_at` + upsert | a reliable time column exists | all deletes matter |
| partition replacement | data by day | edits of the distant past |
| CDC | all changes and low delay are needed | no access to the log |

Start with a full load and add complexity when it stops fitting the window.

## Backfill

If a load takes the period as a parameter, the past is loaded by the same code in a loop over periods. Go in portions so as not to overload the source, and reconcile totals: the row count and sum per period.

## Try it yourself

<details>
<summary>Set the overlap to 1 minute.</summary>

The mark is 11:00, the bound becomes 10:59, and order 4 with time 10:08 is missed again.

</details>

<details>
<summary>Replace the upsert with a plain <code>INSERT</code> without a primary key.</summary>

The overlap doubles rows already loaded.

</details>

<details>
<summary>Load everything anew into an empty table.</summary>

Order 4 appears and order 2 does not: a full load is correct by construction.

</details>

## Beginner mistakes

- ❌ A watermark from the loader's clock, not the source's.
- ❌ `>` without overlap.
- ❌ An `updated_at` that the application sometimes does not update.
- ❌ Forgetting deletes.
- ❌ Not reconciling with the source.

## Summary

- Incremental loading saves but loses changes unnoticed.
- Overlap and upsert handle latecomers.
- Deletes need a separate solution.
- Reconciliation with the source is mandatory.

**Next:** who runs these loads on a schedule and retries on failure — [module 05](../05-orchestration/overview.en.md). More on CDC in [advanced theory](advanced.en.md).

## Related materials

- [SQL: transactions and isolation](../../../sql/overview.en.md)

## Sources

- [DuckDB: INSERT ON CONFLICT](https://duckdb.org/docs/stable/sql/statements/insert)
- [PostgreSQL: Logical decoding](https://www.postgresql.org/docs/current/logicaldecoding.html)
- [Debezium: Features](https://debezium.io/documentation/reference/stable/features.html)
