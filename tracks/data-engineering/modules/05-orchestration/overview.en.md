---
title: "Orchestration"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 05-orchestration
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Orchestration

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An orchestrator runs pipeline tasks in the right order and on a schedule, retries failed ones and shows what exactly broke. The most widespread is Apache Airflow, where a pipeline is described in Python code.

## Key ideas

- A pipeline is a directed graph of tasks without cycles.
- A task starts when the previous ones are ready.
- A retry helps against temporary errors, not permanent ones.
- A task receives the period as a parameter.

## Minimal example

```python
extract >> clean >> daily_revenue >> send_report
```

## When you need it

- ✅ Several dependent steps, a schedule, retries, run history.
- ❌ One script a day — the system task scheduler will do.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | DAG, dependencies, schedule, retries |
| [2. Advanced](advanced.en.md) | sensors, pools, passing data, backfill |
| [3. Expert](expert.en.md) | scheduler internals, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 05-orchestration level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 05-orchestration level 6` |

## Related materials

- Before: [01 · Data pipelines](../01-data-pipelines/overview.en.md), [04 · Loading strategies](../04-loading-strategies/overview.en.md)
- Next: [06 · Transformations with dbt](../06-transformations-with-dbt/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
