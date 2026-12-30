---
title: "Orchestration: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Orchestration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Parts of Airflow

The scheduler creates runs and queues tasks; the executor decides where to run them (local, Celery, Kubernetes); the metadata database keeps state; a separate process parses DAG files; the web interface shows.

> ⚠️ Check: the structure is described from the documentation, not from a running installation.

## Schedules and intervals

In Airflow 3 the meaning of `logical_date` and the interval depends on the chosen timetable; check on your version.

## Gotchas

- Renaming a task breaks its history.
- Changing `start_date` does not behave intuitively.
- Time zones and daylight saving.
- A task killed for memory may not run its error callback.
- `catchup=True` creates hundreds of runs on first enabling.

## Trade-offs

Power against operational complexity; managed services take some of the burden.

## Code review

Bad:

```python
rows = requests.get(URL).json()          # at module level

@task
def load():
    insert(rows, day=date.today())
```

Comments: a request on every parse of the file; a date from the clock; a retry inserts duplicates.

Better: the request inside the task, the day from the interval, period replacement.

## Code review checklist

- Is every task idempotent?
- Are there timeouts and retries?
- Is there no work at module level?
- Who gets the notification?

## Interview questions

**1. What is a DAG?**

<details><summary>Answer</summary>

A dependency graph without cycles.

</details>

**2. Why an orchestrator instead of cron?**

<details><summary>Answer</summary>

Dependencies, retries, history, backfill.

</details>

**3. What is a data interval?**

<details><summary>Answer</summary>

The period a run processes.

</details>

**4. The requirement for a retried task?**

<details><summary>Answer</summary>

Idempotency.

</details>

**5. What is a sensor?**

<details><summary>Answer</summary>

A task waiting for an event.

</details>

**6. What goes through XCom?**

<details><summary>Answer</summary>

Small values.

</details>

**7. What is a pool?**

<details><summary>Answer</summary>

A concurrency limit.

</details>

**8. What does an executor do?**

<details><summary>Answer</summary>

Determines where tasks run.

</details>

**9. How to rerun a past day?**

<details><summary>Answer</summary>

Clear the run's tasks or backfill.

</details>

**10. Why not compute everything in a Python task?**

<details><summary>Answer</summary>

An orchestrator is not a compute engine.

</details>

**11. What is `catchup`?**

<details><summary>Answer</summary>

Creating missed runs.

</details>

## Cheat sheet

- Small idempotent tasks, the period from outside, retries, notifications.

## Related materials

- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Airflow: Executor](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/executor/index.html)
- [Airflow: Timetables](https://airflow.apache.org/docs/apache-airflow/stable/authoring-and-scheduling/timetable.html)
