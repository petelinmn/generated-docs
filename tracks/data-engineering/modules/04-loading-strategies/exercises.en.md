---
title: "Exercises: Loading strategies"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Exercises: Loading strategies

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Reconciliation

**Task:** find `id` differing between `source` and `target`.

**Expected result:** order 2 is extra in the target.

<details><summary>Hint</summary>

`EXCEPT`.

</details>

<details><summary>Solution</summary>

```python
print("extra:", con.execute("SELECT id FROM target EXCEPT SELECT id FROM source").fetchall())
print("missing:", con.execute("SELECT id FROM source EXCEPT SELECT id FROM target").fetchall())
```

</details>

## 2. 🟡 Soft delete

**Task:** pass a deletion through the incremental load.

**Expected result:** order 3 has status `deleted` in the target.

<details><summary>Hint</summary>

A delete as an update.

</details>

<details><summary>Solution</summary>

```python
con.execute("UPDATE source SET status='deleted', updated_at='2026-03-01 12:00' WHERE id=3")
incremental(overlap_minutes=60)
print(state())
```

</details>

## 3. 🔴 The mark in the same transaction

**Task:** keep the watermark in a table and update it with the data.

**Expected result:** on an exception neither data nor mark change.

<details><summary>Hint</summary>

`BEGIN`, `ROLLBACK`.

</details>

<details><summary>Solution</summary>

```python
con.execute("CREATE TABLE marks (name VARCHAR PRIMARY KEY, value TIMESTAMP)")
con.execute("INSERT INTO marks VALUES ('orders', '1970-01-01')")

def load(fail=False):
    con.execute("BEGIN")
    try:
        mark = con.execute("SELECT value FROM marks WHERE name='orders'").fetchone()[0]
        con.execute("""INSERT INTO target SELECT * FROM source WHERE updated_at > ? - INTERVAL 1 HOUR
            ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at""", [mark])
        if fail:
            raise RuntimeError("crash")
        con.execute("UPDATE marks SET value = (SELECT max(updated_at) FROM target) WHERE name='orders'")
        con.execute("COMMIT")
    except Exception:
        con.execute("ROLLBACK")
        raise
```

</details>
