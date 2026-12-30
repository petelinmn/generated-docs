---
title: "Data quality: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data quality: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md), [module 01](../01-data-pipelines/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop dashboard showed 30% revenue growth for three days. The marketer raised the budget. Then it turned out: payments had been loaded twice. The pipeline was green all that time.

By the end you can write checks, notice their blind spots and decide what to do on failure.

## The model

Goods acceptance at a warehouse: count the boxes, look at the dates, compare with the invoice. Defects are not silently thrown away and not put on the shelf — they are set aside and the supplier is told.

```mermaid
flowchart LR
  D["new batch"] --> C{"checks"}
  C -->|pass| P["publish"]
  C -->|critical fail| S["stop and alert"]
  C -->|minor fail| Q["quarantine rows, warn"]
```

## Key concepts

| Dimension | Question |
|---|---|
| uniqueness | no duplicates? |
| completeness | no gaps, and did all rows arrive? |
| validity | are values acceptable? |
| consistency | do links and sums agree? |
| freshness | how new is the data? |

**A check** (test) is a query counting violations.

**Quarantine** is a place for set-aside bad rows.

**A data contract** is an agreement between producer and consumer about schema, meaning and guarantees.

## Five checks

```python
import duckdb

con = duckdb.connect()
con.execute("""
CREATE TABLE orders (id INTEGER, customer_id INTEGER, total DOUBLE, created DATE);
CREATE TABLE customers (id INTEGER);
INSERT INTO customers VALUES (1), (2);
INSERT INTO orders VALUES (1,1,20,'2026-03-01'), (2,2,15,'2026-03-01'),
  (2,2,15,'2026-03-01'), (3,9,-4,'2026-03-01'), (4,1,NULL,'2026-03-01');
""")

# each check is a query that counts the bad rows
checks = {
    "id is unique": "SELECT count(*) FROM (SELECT id FROM orders GROUP BY id HAVING count(*) > 1)",
    "total is present": "SELECT count(*) FROM orders WHERE total IS NULL",
    "total is not negative": "SELECT count(*) FROM orders WHERE total < 0",
    "customer exists": "SELECT count(*) FROM orders o ANTI JOIN customers c ON o.customer_id = c.id",
    "data is fresh": "SELECT CAST(max(created) < DATE '2026-03-02' - 1 AS INTEGER) FROM orders",
}
for name, sql in checks.items():
    bad = con.execute(sql).fetchone()[0]
    print(f"{'FAIL' if bad else 'ok':4} {name:22} {bad}")

print("sum over the dirty table:", con.execute("SELECT sum(total) FROM orders").fetchone()[0])
con.execute("DELETE FROM orders")
bad = sum(con.execute(sql).fetchone()[0] or 0 for name, sql in checks.items())
print("empty table, failed checks:", bad)
print("row count check:", con.execute("SELECT count(*) > 0 FROM orders").fetchone()[0])
```

```text
FAIL id is unique           1
FAIL total is present       1
FAIL total is not negative  1
FAIL customer exists        1
ok   data is fresh          0
sum over the dirty table: 46.0
empty table, failed checks: 0
row count check: False
```

Reading it:

- A duplicate, a missing total, a negative total and an order of a non-existent customer are found.
- Freshness is fine: that says nothing about the correctness of values.
- The sum over the dirty table — 46 — looks plausible. Without checks nobody has a reason to suspect it.
- On an empty table there are zero failures: there are no violating rows because there are no rows at all. A separate volume check is needed.

The last case is a typical accident: the source returned an empty response, all tests are green, the dashboard shows zero.

## What to do on failure

| Severity | Action | Example |
|---|---|---|
| critical | do not publish, wake the owner | duplicate payments |
| important | publish with a note, a task for today | 2% of orders without a city |
| watch | record a metric | long names |

Keeping yesterday's correct data is usually better than showing today's wrong data.

## Where to check

- **At the input** — catch a source problem at once.
- **After transformations** — catch your own mistake: row multiplication in a join.
- **Before publication** — reconcile totals with the source.

## When to use what

| Tool | Fits |
|---|---|
| SQL checks in a task | the start, a few tables |
| [dbt tests](../06-transformations-with-dbt/basics.en.md) | transformations already in dbt |
| Great Expectations, Soda | many sources, quality reports |
| anomaly monitoring | thresholds are hard to set by hand |

## Try it yourself

<details>
<summary>Add a check "rows no fewer than half of yesterday's".</summary>

An empty and a half-loaded table are caught; a false alarm is possible on a holiday.

</details>

<details>
<summary>Insert an order with a total of 1,000,000.</summary>

All five checks pass: there is no upper bound.

</details>

<details>
<summary>Remove the <code>WHERE total IS NULL</code> check.</summary>

The gap goes unnoticed: `total < 0` is not true for `NULL`.

</details>

## Beginner mistakes

- ❌ Checking only the schema.
- ❌ Forgetting volume and freshness.
- ❌ Alerts everyone has muted.
- ❌ Fixing data by hand in a mart.

## Summary

- A green pipeline does not guarantee correct data.
- Row checks are complemented by volume and freshness.
- Each has an action and an owner.

**Next:** who may see this data and what it costs to keep — [module 11](../11-governance-and-cost/overview.en.md). Contracts are in [advanced theory](advanced.en.md).

## Related materials

- [ML: data drift](../../../machine-learning/modules/12-ml-in-production/overview.en.md)

## Sources

- [dbt: Data tests](https://docs.getdbt.com/docs/build/data-tests)
- [Great Expectations: Docs](https://docs.greatexpectations.io/docs/core/introduction/)
- [DuckDB: FROM and JOIN clauses](https://duckdb.org/docs/stable/sql/query_syntax/from)
