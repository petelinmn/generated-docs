---
title: "Exercises: Data quality"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Exercises: Data quality

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An upper bound

**Task:** add a check for a total over 10,000.

**Expected result:** it catches the million order.

<details><summary>Hint</summary>

The `checks` dictionary.

</details>

<details><summary>Solution</summary>

```python
con.execute("INSERT INTO orders VALUES (5, 1, 1000000, '2026-03-01')")
print(con.execute("SELECT count(*) FROM orders WHERE total > 10000").fetchone()[0])
```

</details>

## 2. 🟡 Quarantine

**Task:** set rows aside with a reason.

**Expected result:** a table with two columns: id and reason.

<details><summary>Hint</summary>

`UNION ALL`.

</details>

<details><summary>Solution</summary>

```python
con.execute("INSERT INTO orders VALUES (6, 1, -1, '2026-03-01'), (7, 9, 3, '2026-03-01')")
con.execute("""CREATE TABLE quarantine AS
    SELECT id, 'negative total' AS reason FROM orders WHERE total < 0
    UNION ALL
    SELECT id, 'unknown customer' FROM orders o ANTI JOIN customers c ON o.customer_id = c.id""")
print(con.execute("SELECT * FROM quarantine ORDER BY id").fetchall())
```

</details>

## 3. 🔴 Publication by results

**Task:** a function replacing a mart only if critical checks pass.

**Expected result:** on failure the mart stays.

<details><summary>Hint</summary>

A transaction.

</details>

<details><summary>Solution</summary>

```python
con.execute("CREATE TABLE mart (total DOUBLE)")
con.execute("INSERT INTO mart VALUES (100)")

def publish():
    critical = [checks["id is unique"], checks["total is not negative"],
                "SELECT CAST(count(*) = 0 AS INTEGER) FROM orders"]
    if any(con.execute(sql).fetchone()[0] for sql in critical):
        return "kept old"
    con.execute("BEGIN; DELETE FROM mart; INSERT INTO mart SELECT sum(total) FROM orders; COMMIT")
    return "published"

print(publish(), con.execute("SELECT * FROM mart").fetchall())
```

</details>
