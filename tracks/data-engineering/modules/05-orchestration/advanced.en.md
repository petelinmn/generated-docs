---
title: "Orchestration: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Orchestration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Waiting for external events

**A sensor** waits for a file or a record. A long wait must not occupy a worker: `reschedule` mode or deferrable tasks.

## Limiting load

Pools limit simultaneous access to one system; `max_active_runs` limits parallel DAG runs.

## Passing data

XCom is for small values: a file path, a row count. The data itself lies in storage.

## Trigger rules

By default all predecessors must succeed (`all_success`); there are `all_done`, `one_failed` — for cleanup or notification.

## Dynamic tasks

The number of tasks can be determined at run time: a task per file.

## Best practices

- Check in CI that all DAGs import.
- Notify about delays, not only failures.

## Common mistakes

- ❌ Database calls while the DAG file is parsed.

## Related materials

- [Data quality](../10-data-quality/overview.en.md)

## Sources

- [Airflow: Sensors](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/sensors.html)
- [Airflow: Pools](https://airflow.apache.org/docs/apache-airflow/stable/administration-and-deployment/pools.html)
