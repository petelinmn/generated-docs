---
title: "Transformations with dbt: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Transformations with dbt: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How it works

dbt parses the project, builds a manifest, compiles Jinja into SQL and executes along the graph in several threads. Artifacts: `manifest.json`, `run_results.json`; compiled SQL lies in `target/`.

## Macros and packages

Jinja allows macros; packages (`dbt_utils`) give ready tests and functions.

## Unit tests and contracts

Unit tests check a model's logic on given rows; a model contract fixes column names and types.

> ⚠️ Check: incremental models, snapshots, unit tests and contracts were not run here.

## Gotchas

- `ref` must be visible at parsing: a conditional `ref` needs a `-- depends_on` hint.
- Schema changes of an incremental model are controlled by `on_schema_change`.
- The `unique` test does not check `NULL`.
- SQL dialects differ between databases.
- `build` skips descendants of a failed test, a separate `run` does not.

## Trade-offs

One more tool and Jinja against order, tests and review.

## Code review

Bad:

```sql
select o.*, c.city from raw.orders o left join raw.customers c using (customer_id)
```

Comments: direct names; `*`; no uniqueness test after the join.

Better: `ref`/`source`, explicit columns, a `unique` test on the grain key.

## Code review checklist

- Do all references go through `ref`/`source`?
- Is the grain declared and the key tested?
- Is incremental needed?
- Are columns described?

## Interview questions

**1. What does dbt do?**

<details><summary>Answer</summary>

Transformations in a warehouse by means of SQL.

</details>

**2. Why `ref`?**

<details><summary>Answer</summary>

Dependencies and environments.

</details>

**3. What is a dbt test?**

<details><summary>Answer</summary>

A query for bad rows.

</details>

**4. `run` versus `build`?**

<details><summary>Answer</summary>

`build` also tests and skips descendants.

</details>

**5. Materializations?**

<details><summary>Answer</summary>

view, table, incremental, ephemeral.

</details>

**6. What is `is_incremental()`?**

<details><summary>Answer</summary>

The branch for a repeat run over an existing table.

</details>

**7. Why a snapshot?**

<details><summary>Answer</summary>

A history of changes.

</details>

**8. What is lineage?**

<details><summary>Answer</summary>

The graph of origin.

</details>

**9. How to check freshness?**

<details><summary>Answer</summary>

`freshness` on sources.

</details>

**10. Where to keep a password?**

<details><summary>Answer</summary>

In environment variables, not in git.

</details>

**11. Does dbt replace an orchestrator?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- `ref` → tests → `dbt build` → CI.

## Related materials

- [Data quality](../10-data-quality/overview.en.md)

## Sources

- [dbt: Unit tests](https://docs.getdbt.com/docs/build/unit-tests)
- [dbt: Artifacts](https://docs.getdbt.com/reference/artifacts/dbt-artifacts)
