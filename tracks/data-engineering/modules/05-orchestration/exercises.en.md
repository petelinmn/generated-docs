---
title: "Exercises: Orchestration"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 05-orchestration
part: 2
tags: [data-engineering, orchestration, airflow, dag, scheduling, retry]
versions: "Python 3.13; Apache Airflow 3 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Exercises: Orchestration

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A new task

**Task:** add `cleanup` depending on `send_report` with an "always" rule.

**Expected result:** `success` even after a failure.

<details><summary>Hint</summary>

A separate set of such tasks.

</details>

<details><summary>Solution</summary>

```python
dag["cleanup"] = {"send_report"}
ALWAYS = {"cleanup"}
# in run(): replace the condition
#   if name not in ALWAYS and any(state[d] != "success" for d in dag[name]):
```

</details>

## 2. 🟡 Waves

**Task:** print the tasks that can run at the same time.

**Expected result:** the two exports first.

<details><summary>Hint</summary>

`get_ready()` returns the whole wave.

</details>

<details><summary>Solution</summary>

```python
order = TopologicalSorter(dag)
order.prepare()
while order.is_active():
    wave = sorted(order.get_ready())
    print(wave)
    order.done(*wave)
```

</details>

## 3. 🔴 Do not retry permanent errors

**Task:** retry only `ConnectionError`.

**Expected result:** one attempt of `daily_revenue`.

<details><summary>Hint</summary>

Two `except` blocks.

</details>

<details><summary>Solution</summary>

```python
def execute(name, retries=2):
    for attempt in range(1, retries + 2):
        try:
            run_task(name)
            return "success"
        except ConnectionError as error:
            print(f"  {name}, attempt {attempt}: {error}")
        except Exception as error:
            print(f"  {name}, permanent: {error}")
            break
    return "failed"

attempts.clear()
print(execute("extract_payments"), execute("daily_revenue"))
```

</details>
