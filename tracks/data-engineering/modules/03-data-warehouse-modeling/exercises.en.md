---
title: "Exercises: Warehouse modeling"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Exercises: Warehouse modeling

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Reconciliation

**Task:** compare the sum of facts with the sum by city.

**Expected result:** both 75.

<details><summary>Hint</summary>

Two queries.

</details>

<details><summary>Solution</summary>

```python
a = con.execute("SELECT sum(amount) FROM fact_sales").fetchone()[0]
b = con.execute("SELECT sum(amount) FROM fact_sales JOIN dim_customer USING (customer_key)").fetchone()[0]
assert a == b, (a, b)
```

</details>

## 2. 🟡 A new version

**Task:** Boris moved to Vilnius on 1 April. Record it as SCD 2.

**Expected result:** two rows for Boris, one current.

<details><summary>Hint</summary>

`UPDATE` and `INSERT` in a transaction.

</details>

<details><summary>Solution</summary>

```sql
BEGIN;
UPDATE dim_customer SET valid_to = '2026-04-01', is_current = false
WHERE customer_id = 'boris' AND is_current;
INSERT INTO dim_customer VALUES (4, 'boris', 'Vilnius', '2026-04-01', '9999-12-31', true);
COMMIT;
```

</details>

## 3. 🔴 A key by date

**Task:** for a sale by `customer_id` and date find the `customer_key`.

**Expected result:** 2 for Anna on 1 March.

<details><summary>Hint</summary>

A half-open interval.

</details>

<details><summary>Solution</summary>

```python
print(con.execute("""SELECT customer_key FROM dim_customer
    WHERE customer_id = ? AND DATE '2026-03-01' >= valid_from AND DATE '2026-03-01' < valid_to""",
    ["anna"]).fetchall())
```

</details>
