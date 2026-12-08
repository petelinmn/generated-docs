---
title: "Упражнения: планирование процессора"
lang: ru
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

# Упражнения: планирование процессора

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Невытесняющий SJF

**Задача:** определи порядок запуска задач с временем прибытия.

**Ожидаемый результат:**

```text
['a', 'c', 'b', 'd']
```

<details><summary>Подсказка</summary>

Выбирай среди уже прибывших.

</details>

<details><summary>Решение</summary>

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

Задача `a` не вытесняется, хотя позже приходят более короткие.

</details>

## 2. 🟡 Прогноз длительности

**Задача:** построй прогнозы экспоненциальным средним.

**Ожидаемый результат:**

```text
[10, 8.0, 6.0, 6.0, 5.0, 9.0]
```

<details><summary>Подсказка</summary>

Новый прогноз смешивает факт и старый прогноз.

</details>

<details><summary>Решение</summary>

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

Прогноз догоняет изменение характера задачи с задержкой.

</details>

## 3. 🔴 Планируемость

**Задача:** проверь периодические задачи по границе Лью — Лейланда.

**Ожидаемый результат:**

```text
(0.65, 0.78, True)
```

<details><summary>Подсказка</summary>

Утилизация — сумма стоимость/период.

</details>

<details><summary>Решение</summary>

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

Условие достаточное, но не необходимое для rate-monotonic планирования.

</details>
