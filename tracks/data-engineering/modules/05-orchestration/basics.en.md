---
title: "Orchestration: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Orchestration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-data-pipelines/overview.en.md), [module 04](../04-loading-strategies/overview.en.md) · **Time:** ~3 h

## What this module is about

In the Tea Shop five scripts are scheduled half an hour apart: export orders, export payments, clean, compute revenue, send the report. When the payment export once took an hour, the report still went out on time — with half of the revenue.

By the end you understand what a DAG is, how to describe dependencies and what happens when a task fails.

## The model

An orchestrator is a kitchen dispatcher: knows that the sauce cannot be started before the stock, asks to redo it if burnt, and does not serve the dish until all parts are ready.

```mermaid
flowchart LR
  A["extract_orders"] --> C["clean"]
  B["extract_payments"] --> C
  C --> D["daily_revenue"] --> E["send_report"]
```

## Key concepts

**A task** is one step: a query, a script, a copy.

**A DAG** (directed acyclic graph) is tasks and the dependencies between them without cycles.

**An orchestrator** is a system that runs DAGs on a schedule or event and keeps the state of every run.

**A DAG run** is one execution for a particular period.

**A data interval** is the period whose data a run processes.

**A retry** is a new attempt of a task after an error, usually after a pause.

**A backfill** is runs for past intervals.

## How a graph is executed

Below is not Airflow but twenty lines on the standard `graphlib` module: the order by dependencies and the retries are fully visible. The payment export fails twice, the revenue calculation fails always.

```python
from graphlib import CycleError, TopologicalSorter

# task -> tasks it depends on
dag = {
    "extract_orders": set(),
    "extract_payments": set(),
    "clean": {"extract_orders", "extract_payments"},
    "daily_revenue": {"clean"},
    "send_report": {"daily_revenue"},
}

attempts = {}
def run_task(name):
    attempts[name] = attempts.get(name, 0) + 1
    if name == "extract_payments" and attempts[name] < 3:
        raise ConnectionError("provider is unavailable")
    if name == "daily_revenue":
        raise ValueError("revenue is negative")

def run(retries=2):
    order = TopologicalSorter(dag)
    order.prepare()
    state = {}
    while order.is_active():
        for name in sorted(order.get_ready()):
            if any(state[d] != "success" for d in dag[name]):
                state[name] = "upstream_failed"
            else:
                for attempt in range(1, retries + 2):
                    try:
                        run_task(name)
                        state[name] = "success"
                        break
                    except Exception as error:
                        state[name] = "failed"
                        print(f"  {name}, attempt {attempt}: {error}")
            order.done(name)
    return state

for name, result in run().items():
    print(f"{name:17} {result}")

try:
    TopologicalSorter({"a": {"b"}, "b": {"a"}}).prepare()
except CycleError as error:
    print("cycle:", error.args[1])
```

```text
  extract_payments, attempt 1: provider is unavailable
  extract_payments, attempt 2: provider is unavailable
  daily_revenue, attempt 1: revenue is negative
  daily_revenue, attempt 2: revenue is negative
  daily_revenue, attempt 3: revenue is negative
extract_orders    success
extract_payments  success
clean             success
daily_revenue     failed
send_report       upstream_failed
cycle: ['a', 'b', 'a']
```

Reading it:

- The temporary error of the payment provider passed on the third attempt.
- Negative revenue is an error in data: three attempts gave the same.
- The report did not run: its predecessor did not succeed. A clock-based schedule would have sent a wrong report.
- A cycle is detected before running: such a graph cannot be executed.

A real orchestrator adds a schedule, parallelism, history, an interface, notifications and rerunning single tasks.

## The same in Airflow

```python
from datetime import datetime, timedelta
from airflow.sdk import DAG, task

with DAG("daily_sales", schedule="0 6 * * *", start_date=datetime(2026, 1, 1),
         catchup=False, default_args={"retries": 2, "retry_delay": timedelta(minutes=5)}):

    @task
    def extract_orders(data_interval_start=None):
        print("loading", data_interval_start)

    @task
    def daily_revenue():
        ...

    extract_orders() >> daily_revenue()
```

> ⚠️ Check: the code was not run — Airflow does not support running directly on Windows.

`schedule` sets a cron-format schedule, `>>` a dependency, `default_args` common task settings. The period comes to the task from the orchestrator and is not computed from the clock.

## When to use what

| Tool | Fits | Does not fit |
|---|---|---|
| cron, Windows Task Scheduler | one independent script | dependencies and retries |
| Airflow | many dependent batch tasks | processing events within seconds |
| Dagster, Prefect | similar tasks with another way of describing | the team already lives on Airflow |
| CI/CD | building and deploying code | regular data processing with backfill |

An orchestrator manages work but does not do heavy computation itself: large data is processed by a database or [Spark](../07-distributed-processing/overview.en.md).

## Try it yourself

<details>
<summary>Set <code>retries=0</code>.</summary>

The payment export fails on the first error, and everything below gets `upstream_failed`.

</details>

<details>
<summary>Remove the exception in <code>daily_revenue</code>.</summary>

All five tasks succeed and the report is sent.

</details>

<details>
<summary>Add a task without dependencies.</summary>

It runs regardless of failures in the rest of the graph.

</details>

## Beginner mistakes

- ❌ One huge task instead of several.
- ❌ `datetime.now()` instead of the data interval.
- ❌ Non-idempotent tasks with retries.
- ❌ Passing large data between tasks through the orchestrator.
- ❌ Heavy code at the top level of a DAG file.

## Summary

- A DAG describes order, not time.
- Retries only for idempotent tasks.
- A failure stops dependent steps.
- The period comes from outside.

**Next:** transformation steps are conveniently described as dependent SQL models — [module 06](../06-transformations-with-dbt/overview.en.md). Sensors and pools are in [advanced theory](advanced.en.md).

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Python: graphlib](https://docs.python.org/3/library/graphlib.html)
- [Airflow: DAGs](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/dags.html)
- [Airflow: Tasks](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/tasks.html)
