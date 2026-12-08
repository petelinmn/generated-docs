---
title: "Exercises: CPU scheduling"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: CPU scheduling

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Non-preemptive SJF

**Task:** determine the run order of jobs with arrival times.

**Expected result:**

```text
['a', 'c', 'b', 'd']
```

<details><summary>Hint</summary>

Choose among those already arrived.

</details>

<details><summary>Solution</summary>

```python
def sjf_nonpreemptive(jobs):                       # (arrival, burst, name)
    jobs, clock, order = list(jobs), 0, []
    while jobs:
        ready = [j for j in jobs if j[0] <= clock] or [min(jobs)]
        job = min(ready, key=lambda j: j[1])
        jobs.remove(job)
        clock = max(clock, job[0]) + job[1]
        order.append(job[2])
    return order

print(sjf_nonpreemptive([(0, 7, "a"), (2, 4, "b"), (4, 1, "c"), (5, 4, "d")]))
```

```text
['a', 'c', 'b', 'd']
```

Job `a` is not preempted although shorter ones arrive later.

</details>

## 2. 🟡 Predicting bursts

**Task:** build predictions with an exponential average.

**Expected result:**

```text
[10, 8.0, 6.0, 6.0, 5.0, 9.0]
```

<details><summary>Hint</summary>

The new guess mixes the actual value with the old guess.

</details>

<details><summary>Solution</summary>

```python
def predict(bursts, alpha=0.5, initial=10):
    guess, out = initial, []
    for actual in bursts:
        out.append(round(guess, 2))
        guess = alpha * actual + (1 - alpha) * guess      # exponential average
    return out

print(predict([6, 4, 6, 4, 13, 13]))
```

```text
[10, 8.0, 6.0, 6.0, 5.0, 9.0]
```

The prediction lags behind a change in behaviour.

</details>

## 3. 🔴 Schedulability

**Task:** check periodic tasks against the Liu–Layland bound.

**Expected result:**

```text
(0.65, 0.78, True)
```

<details><summary>Hint</summary>

Utilization is the sum of cost/period.

</details>

<details><summary>Solution</summary>

```python
def utilization(tasks):
    u = sum(cost / period for cost, period in tasks)
    n = len(tasks)
    bound = n * (2 ** (1 / n) - 1)
    return round(u, 3), round(bound, 3), u <= bound

print(utilization([(1, 4), (1, 5), (2, 10)]))
```

```text
(0.65, 0.78, True)
```

The condition is sufficient but not necessary for rate-monotonic scheduling.

</details>
