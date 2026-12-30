---
title: "Transformations with dbt: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Transformations with dbt: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md), [module 03](../03-data-warehouse-modeling/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop warehouse has accumulated forty SQL scripts. Nobody knows in which order to run them, what breaks after renaming a column and why a customer's revenue became negative.

By the end you can describe transformations as dbt models, link them and check them with tests.

## The model

Instead of a notebook of instructions "first this, then that" — recipes each naming its ingredients. The order of cooking follows from the recipes themselves.

```mermaid
flowchart LR
  S["stg_orders"] --> M["customer_revenue"]
  S -. tests .-> T["unique, not_null, no negative totals"]
```

## Key concepts

**A model** is a `.sql` file with one `SELECT`. dbt creates a view or a table from it.

**`ref('name')`** is a reference to another model. The graph is built from references.

**Materialization** is what a model becomes: `view`, `table`, `incremental`.

**A data test** is a query that must return an empty result. Built in: `unique`, `not_null`, `accepted_values`, `relationships`.

**A profile** says where to connect: database type and parameters.

**Lineage** is the origin of data: what every table was derived from.

## A whole project

The example creates a project of five files in a temporary folder and runs `dbt build`. The database is a DuckDB file, no server is needed. The `dbt-duckdb` package is required. A negative total is planted in the data.

```python
import os, pathlib, re, subprocess, sys, tempfile

os.chdir(tempfile.mkdtemp())
files = {
    "dbt_project.yml": "name: tea\nprofile: tea\nversion: '1.0'\nmodel-paths: [models]\n",
    "profiles.yml": "tea:\n  target: dev\n  outputs:\n    dev: {type: duckdb, path: tea.duckdb}\n",
    "models/stg_orders.sql": "select * from (values (1, 'anna', 12.5), (2, 'boris', 7.0), (3, 'anna', -5.0))\n  as t(order_id, customer, total)\n",
    "models/customer_revenue.sql": "select customer, sum(total) as revenue\nfrom {{ ref('stg_orders') }}\ngroup by customer\n",
    "models/schema.yml": """version: 2
models:
  - name: stg_orders
    columns:
      - name: order_id
        data_tests: [unique, not_null]
      - name: total
        data_tests:
          - dbt_utils_is_not_needed
""",
}
files["models/schema.yml"] = files["models/schema.yml"].replace("""      - name: total
        data_tests:
          - dbt_utils_is_not_needed
""", "")
files["tests/no_negative_totals.sql"] = "select * from {{ ref('stg_orders') }} where total < 0\n"
for name, text in files.items():
    path = pathlib.Path(name)
    path.parent.mkdir(exist_ok=True)
    path.write_text(text)

dbt = pathlib.Path(sys.executable).with_name("dbt")
result = subprocess.run([str(dbt), "build", "--profiles-dir", ".", "--no-use-colors"], capture_output=True, text=True)
for line in result.stdout.splitlines():
    if re.search(r"(OK|PASS|FAIL|SKIP|ERROR) |Done\.", line):
        print(re.sub(r"^\d\d:\d\d:\d\d +| in \d+\.\d+s| *\[|\]$", " ", line).strip())
print("exit code:", result.returncode)
```

```text
1 of 5 OK created sql view model main.stg_orders ............................... OK
2 of 5 FAIL 1 no_negative_totals ............................................... FAIL 1
3 of 5 PASS not_null_stg_orders_order_id ....................................... PASS
4 of 5 PASS unique_stg_orders_order_id ......................................... PASS
5 of 5 SKIP relation main.customer_revenue ..................................... SKIP
Done. PASS=3 WARN=0 ERROR=1 SKIP=1 NO-OP=0 REUSED=0 TOTAL=5
exit code: 1
```

Reading it:

- dbt worked out the order itself: first `stg_orders`, then the tests on it.
- Two tests from `schema.yml` passed.
- The `no_negative_totals` test is an ordinary query in `tests/`; it returned one row and failed.
- `customer_revenue` was skipped (`SKIP`): dbt did not build a mart on bad data.
- The exit code is 1: an orchestrator or CI sees the failure.

## What the project files do

| File | Role |
|---|---|
| `dbt_project.yml` | project name, where models are |
| `profiles.yml` | connection; holds secrets and is not committed |
| `models/*.sql` | transformations |
| `models/schema.yml` | descriptions and tests |
| `tests/*.sql` | your own checks |

Transformations lie in git: they are reviewed and run in CI on a test schema.

## When to use what

| Way | Fits | Does not fit |
|---|---|---|
| dbt | many SQL models, a team of analysts | loading from sources, stream processing |
| views by hand | a few objects | tests and ordering |
| stored procedures | complex procedural logic | a transparent graph and review |
| Spark | volumes beyond the database | ordinary warehouse transformations |

dbt does no computation: it sends SQL to the database.

## Try it yourself

<details>
<summary>Replace <code>-5.0</code> with <code>5.0</code>.</summary>

All tests pass, `customer_revenue` is built, exit code 0.

</details>

<details>
<summary>Replace <code>ref('stg_orders')</code> with <code>main.stg_orders</code>.</summary>

dbt does not see the dependency: in the check run the mart started before `stg_orders` existed and failed with an error.

</details>

<details>
<summary>Make two orders with <code>order_id = 1</code>.</summary>

The `unique` test fails and the dependent model is skipped.

</details>

## Beginner mistakes

- ❌ Writing table names instead of `ref`.
- ❌ Models without tests.
- ❌ One model of 500 lines.
- ❌ A profile with a password in the repository.
- ❌ Making everything incremental from day one.

## Summary

- A model is a `SELECT` in a file.
- `ref` builds the graph.
- Tests keep bad data from going further.
- The project lives in git.

**Next:** what to do when one machine is not enough — [module 07](../07-distributed-processing/overview.en.md). Incremental models are in [advanced theory](advanced.en.md).

## Related materials

- [ClickHouse](../../../clickhouse/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [dbt: SQL models](https://docs.getdbt.com/docs/build/sql-models)
- [dbt: Data tests](https://docs.getdbt.com/docs/build/data-tests)
- [dbt-duckdb](https://github.com/duckdb/dbt-duckdb)
