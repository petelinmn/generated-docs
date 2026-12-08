---
title: "Планирование процессора: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Планирование процессора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессы и потоки](../02-processes-and-threads/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Готовых задач почти всегда больше, чем ядер. От порядка зависит, насколько отзывчивой кажется система.

## Очередь и короткие вперёд

Одна длинная задача впереди заставляет ждать все остальные.

```python
def average_waiting(bursts):
    clock, waits = 0, []
    for burst in bursts:
        waits.append(clock)
        clock += burst
    return sum(waits) / len(waits)

jobs = [24, 3, 3]
print(average_waiting(jobs), average_waiting(sorted(jobs)))      # FCFS vs shortest first
```

```text
17.0 3.0
```

## Round-robin

Каждая задача получает квант и встаёт в конец. Маленький квант улучшает отклик.

```python
from collections import deque

def round_robin(bursts, quantum):
    queue = deque(bursts.items())
    clock, first, done = 0, {}, {}
    while queue:
        name, left = queue.popleft()
        first.setdefault(name, clock)
        run = min(quantum, left)
        clock += run
        if left > run:
            queue.append((name, left - run))
        else:
            done[name] = clock
    avg = lambda d: round(sum(d.values()) / len(d), 2)
    return avg(first), avg(done)              # response time, turnaround time

jobs = {"a": 24, "b": 3, "c": 3}
for q in (1, 4, 100):
    print(q, round_robin(jobs, q))
```

```text
1 (1.0, 15.67)
4 (3.67, 15.67)
100 (17.0, 27.0)
```

## Цена переключений

```python
def efficiency(quantum_ms, switch_ms=0.01):
    return round(quantum_ms / (quantum_ms + switch_ms), 4)

for q in (0.01, 1, 10):
    print(q, efficiency(q))
```

```text
0.01 0.5
1 0.9901
10 0.999
```

## Ошибки новичка

- ❌ Считать, что очень маленький квант всегда лучше → ✅ растут накладные расходы.
- ❌ Смешивать отклик и полное время → ✅ это разные метрики.
- ❌ Ожидать SJF на практике → ✅ длительность заранее неизвестна.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Жадные расписания](../../../algorithms/modules/10-greedy/overview.ru.md)

## Источники

- [OSTEP: Scheduling — Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched.pdf)
