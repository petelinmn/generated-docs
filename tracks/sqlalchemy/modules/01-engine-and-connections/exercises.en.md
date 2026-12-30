---
title: "Exercises: 01 · Engine and connections"
lang: en
track: sqlalchemy
kind: module
doc: exercises
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · Engine and connections

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A catalogue

**Task:** a `category` table; insert three categories with one call and print the names alphabetically.

<details>
<summary>Hint</summary>


A list of dictionaries and `scalars()`.


</details>

<details>
<summary>Solution</summary>


```python
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE category (name TEXT)"))
    conn.execute(text("INSERT INTO category VALUES (:n)"), [{"n": "green"}, {"n": "black"}, {"n": "white"}])
    print(conn.execute(text("SELECT name FROM category ORDER BY name")).scalars().all())
```


</details>

## 2. Placing an order

**Task:** a function takes stock and creates an order in one transaction; on shortage it changes nothing.

**Expected result:** from 3 items, two orders of 2: the first passes, the second does not.

<details>
<summary>Hint</summary>


The `qty >= :q` condition and `rowcount`.


</details>

<details>
<summary>Solution</summary>


```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")
with engine.begin() as conn:
    conn.execute(text("CREATE TABLE stock (name TEXT PRIMARY KEY, qty INTEGER)"))
    conn.execute(text("CREATE TABLE orders (id INTEGER PRIMARY KEY, name TEXT, qty INTEGER)"))
    conn.execute(text("INSERT INTO stock VALUES ('Sencha', 3)"))


def order(name, qty):
    with engine.begin() as conn:
        updated = conn.execute(
            text("UPDATE stock SET qty = qty - :q WHERE name = :n AND qty >= :q"), {"n": name, "q": qty})
        if updated.rowcount == 0:
            return "out of stock"
        conn.execute(text("INSERT INTO orders (name, qty) VALUES (:n, :q)"), {"n": name, "q": qty})
        return "ok"


print(order("Sencha", 2), order("Sencha", 2))
with engine.connect() as conn:
    print(conn.execute(text("SELECT count(*) FROM orders")).scalar_one(),
          conn.execute(text("SELECT qty FROM stock")).scalar_one())
```

```text
ok out of stock
1 1
```


</details>

## 3. Safe sorting

**Task:** a function takes a sort column name from the user and allows no injection.

<details>
<summary>Hint</summary>


A column name cannot be a parameter: an allow-list.


</details>

<details>
<summary>Solution</summary>


```python
ALLOWED = {"name": "name", "price": "price"}


def products(conn, sort):
    column = ALLOWED.get(sort)
    if column is None:
        raise ValueError("unknown sort column")
    return conn.execute(text(f"SELECT name, price FROM product ORDER BY {column}")).all()
```

Only a value from the dictionary defined in the code gets into the string.


</details>

## 4. An import that skips duplicates

**Task:** insert a list of names with a unique constraint, skipping repeats without losing the rest.

<details>
<summary>Hint</summary>


`begin_nested()` per row with the SQLite setting from the advanced part — or `INSERT OR IGNORE`.


</details>

<details>
<summary>Solution</summary>


```python
with engine.begin() as conn:
    conn.execute(text("INSERT OR IGNORE INTO tag (name) VALUES (:name)"), [{"name": n} for n in names])
```

`INSERT OR IGNORE` is SQLite syntax; in PostgreSQL it is `ON CONFLICT DO NOTHING`.


</details>
