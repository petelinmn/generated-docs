---
title: "Transformations with dbt: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 06-transformations-with-dbt
part: 2
tags: [data-engineering, dbt, elt, data-testing, lineage]
versions: "Python 3.13; dbt-core 1.12; dbt-duckdb 1.12"
status: draft
updated: 2026-12-30
---

# Transformations with dbt: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Materializations

| Kind | What | When |
|---|---|---|
| view | a query without storage | light transformations |
| table | recreated whole | moderate volume |
| incremental | adds the new | large tables |
| ephemeral | inlined into the query | intermediate steps |

## An incremental model

```sql
{{ config(materialized='incremental', unique_key='order_id') }}
select * from {{ ref('stg_orders') }}
{% if is_incremental() %}
where updated_at > (select max(updated_at) - interval 1 day from {{ this }})
{% endif %}
```

[The same traps](../04-loading-strategies/basics.en.md) as with any incremental load apply. `dbt build --full-refresh` recreates the table.

## Snapshots

Keep the history of a changing table by SCD 2 rules.

## Sources

Declared sources take part in the graph and are checked for freshness.

## Best practices

- Layers `staging` → `intermediate` → `marts`.
- In CI build only the changed and dependent (`state:modified+`).

## Common mistakes

- ❌ Incremental without `unique_key` when rows are updated.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [dbt: Incremental models](https://docs.getdbt.com/docs/build/incremental-models)
- [dbt: Node selection](https://docs.getdbt.com/reference/node-selection/syntax)
