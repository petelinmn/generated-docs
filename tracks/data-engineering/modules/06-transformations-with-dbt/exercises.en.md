---
title: "Exercises: Transformations with dbt"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Exercises: Transformations with dbt

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A values test

**Task:** allow only `anna` and `boris` in `customer`.

**Expected result:** the test passes.

<details><summary>Hint</summary>

`accepted_values`.

</details>

<details><summary>Solution</summary>

```yaml
      - name: customer
        data_tests:
          - accepted_values:
              arguments:
                values: [anna, boris]
```

</details>

## 2. 🟡 A clean layer

**Task:** a model dropping negative totals and the mart over it.

**Expected result:** the mart is built.

<details><summary>Hint</summary>

Move the test to the new model.

</details>

<details><summary>Solution</summary>

```sql
-- models/clean_orders.sql
select * from {{ ref('stg_orders') }} where total >= 0
```

```sql
-- tests/no_negative_totals.sql
select * from {{ ref('clean_orders') }} where total < 0
```

In `customer_revenue` change the reference to `ref('clean_orders')`.

</details>

## 3. 🔴 The dropped rows are not lost

**Task:** replace `tests/no_negative_totals.sql` with a warning test showing the number of negative source rows.

**Expected result:** `WARN`, the build continues.

<details><summary>Hint</summary>

`config(severity='warn')`.

</details>

<details><summary>Solution</summary>

```sql
{{ config(severity='warn') }}
select * from {{ ref('stg_orders') }} where total < 0
```

</details>
