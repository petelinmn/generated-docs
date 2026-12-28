---
title: "Планирование процессора: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Планирование процессора: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Вытесняющий SJF

Если пришла задача с меньшим остатком, текущая вытесняется (SRTF).

```python
import heapq

def srtf(jobs):                                  # jobs: (arrival, burst, name)
    jobs = sorted(jobs)
    clock, ready, done, i = 0, [], {}, 0
    while len(done) < len(jobs):
        while i < len(jobs) and jobs[i][0] <= clock:
            arrival, burst, name = jobs[i]
            heapq.heappush(ready, (burst, arrival, name))
            i += 1
        if not ready:
            clock = jobs[i][0]
            continue
        left, arrival, name = heapq.heappop(ready)
        clock += 1                               # re-decide every tick: preemption
        if left > 1:
            heapq.heappush(ready, (left - 1, arrival, name))
        else:
            done[name] = clock
    return done

print(srtf([(0, 8, "a"), (1, 4, "b"), (2, 9, "c"), (3, 5, "d")]))
```

```text
{'b': 5, 'd': 10, 'a': 17, 'c': 26}
```

## Многоуровневые очереди с обратной связью

Задача, исчерпавшая квант, опускается ниже; короткие и интерактивные остаются наверху.

```python
def mlfq(jobs, quanta=(1, 2, 4)):
    queues = [[(n, t) for n, t in jobs.items()], [], []]
    trace = []
    while any(queues):
        level = next(i for i, q in enumerate(queues) if q)
        name, left = queues[level].pop(0)
        run = min(left, quanta[level])
        trace.append((name, level, run))
        if left > run:                                       # used the whole quantum: demote
            queues[min(level + 1, 2)].append((name, left - run))
    return trace

print(mlfq({"long": 7, "short": 1}))
```

```text
[('long', 0, 1), ('short', 0, 1), ('long', 1, 2), ('long', 2, 4)]
```

## Справедливое деление

Выбирается задача с наименьшим «виртуальным временем», а оно растёт медленнее у задач с большим весом.

```python
def fair(weights, ticks):
    vruntime = {n: 0.0 for n in weights}
    got = {n: 0 for n in weights}
    for _ in range(ticks):
        name = min(vruntime, key=vruntime.get)        # the task that is furthest behind
        got[name] += 1
        vruntime[name] += 1 / weights[name]           # heavier tasks age more slowly
    return got

print(fair({"a": 2, "b": 1, "c": 1}, 400))
```

```text
{'a': 200, 'b': 100, 'c': 100}
```

## Лотерея

У процесса `a` 75 билетов, у `b` 25. На каждом такте случайно выбирается билет, и процессор получает его владелец:

```mermaid
flowchart LR
    R["случайный билет из 100"] -->|"1–75"| A["выполняется a"]
    R -->|"76–100"| B["выполняется b"]
```

На малом числе тактов доли отклоняются от заданных, а на больших сходятся к ним: при 10 000 розыгрышей доля `a` отличается от 75% меньше чем на 2 процентных пункта.

## Лучшие практики

- Менять `nice` и веса cgroups вместо реального времени.
- Смотреть на длину очереди готовых задач (load).
- Не блокировать интерактивные пути долгими вычислениями.

## Частые ошибки

- ❌ Фиксированные приоритеты без старения → ✅ низкий приоритет может голодать.
- ❌ Игнорировать ограничения CPU в контейнере → ✅ троттлинг выглядит как задержки.

## Сравнение с другими треками

Ограничения CPU в [Kubernetes](../../../kubernetes/overview.ru.md) реализуются квотами cgroups планировщика.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Кучи](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)

## Источники

- [OSTEP: Multi-level Feedback Queue](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched-mlfq.pdf)
- [OSTEP: Proportional Share](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched-lottery.pdf)
