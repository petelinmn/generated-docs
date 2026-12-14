---
title: "Exercises: psycopg"
lang: en
track: postgresql
kind: library
doc: exercises
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Exercises: psycopg

🌐 [Русский](exercises.ru.md) · **English**

> You need the `items` table from [basics](basics.en.md) and `DATABASE_URL`.

## 1. 🟢 Look up by name

**Task:** a function `find(conn, name)` returning a row or `None`, safe for any input.

<details><summary>Hint</summary>

A parameter and `fetchone`.

</details>

<details><summary>Solution</summary>

```python
def find(conn, name):
    return conn.execute("SELECT id, name FROM items WHERE name = %s", (name,)).fetchone()

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(find(conn, "pen"), find(conn, "x' OR '1'='1"))
```

The second call returns `None`: the string is looked up as a value.

</details>

## 2. 🟡 Insert without duplicates

**Task:** add a list of items, skipping existing ones, and return how many were inserted.

<details><summary>Hint</summary>

`ON CONFLICT DO NOTHING` and `rowcount`.

</details>

<details><summary>Solution</summary>

```python
def add_all(conn, rows):
    with conn.cursor() as cur:
        cur.executemany(
            "INSERT INTO items (name, price) VALUES (%s, %s) ON CONFLICT (name) DO NOTHING", rows)
        return cur.rowcount

with psycopg.connect(os.environ["DATABASE_URL"]) as conn:
    print(add_all(conn, [("pen", 1), ("cap", 2)]))
```

`1` on the first run, `0` on the second.

</details>

## 3. 🔴 Retry on a serialization conflict

**Task:** run a function in a `SERIALIZABLE` transaction and retry up to three times on `SerializationFailure`.

<details><summary>Hint</summary>

`conn.isolation_level` and `with conn.transaction()`.

</details>

<details><summary>Solution</summary>

```python
def run_serializable(dsn, work, attempts=3):
    with psycopg.connect(dsn) as conn:
        conn.isolation_level = psycopg.IsolationLevel.SERIALIZABLE
        for attempt in range(attempts):
            try:
                with conn.transaction():
                    return work(conn)
            except psycopg.errors.SerializationFailure:
                if attempt == attempts - 1:
                    raise

print(run_serializable(os.environ["DATABASE_URL"],
                       lambda c: c.execute("SELECT count(*) FROM items").fetchone()[0]))
```

The whole transaction is retried, including the reads; side effects outside the database are not allowed inside `work`.

</details>
