---
title: "Exercises: Data pipelines"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Exercises: Data pipelines

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Recompute three days

**Task:** load 1–3 March in a loop using `load_replace`.

**Expected result:** rows for days with orders; repeating the loop changes nothing.

<details><summary>Hint</summary>

The period is a parameter.

</details>

<details><summary>Solution</summary>

```python
for day in ("2026-03-01", "2026-03-02", "2026-03-03"):
    load_replace(day)
show("three days:")
```

There is no row for 3 March: there were no orders.

</details>

## 2. 🟡 Bad rows

**Task:** set orders with a negative total aside into a `rejected` table.

**Expected result:** they do not reach the mart but are not lost.

<details><summary>Hint</summary>

Two statements with opposite conditions.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE rejected AS SELECT * FROM source_orders WHERE total < 0;
CREATE VIEW good_orders AS SELECT * FROM source_orders WHERE total >= 0;
```

Build the mart from `good_orders` and check and report the number of rows in `rejected`.

</details>

## 3. 🔴 A check before publishing

**Task:** do not replace a day if the source is empty for it while the mart already has a row.

**Expected result:** an exception, the mart unchanged.

<details><summary>Hint</summary>

Count the source rows before deleting.

</details>

<details><summary>Solution</summary>

```python
def load_checked(day):
    new = con.execute("SELECT count(*) FROM source_orders WHERE created = ?", [day]).fetchone()[0]
    old = con.execute("SELECT count(*) FROM daily_sales WHERE day = ?", [day]).fetchone()[0]
    if new == 0 and old > 0:
        raise ValueError(f"source is empty for {day}, keeping the old result")
    load_replace(day)
```

</details>
