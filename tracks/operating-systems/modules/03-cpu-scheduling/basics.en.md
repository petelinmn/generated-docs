---
title: "CPU scheduling: basics"
lang: en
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

# CPU scheduling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

## Why it matters

There are almost always more ready tasks than cores. The order determines how responsive the system feels.

## Queue order and shortest first

One long job at the front makes everyone else wait.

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

Each task gets a quantum and goes to the back. A small quantum improves response time.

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

## Switching cost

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

## Beginner mistakes

- ❌ Thinking a tiny quantum is always better → ✅ overhead grows.
- ❌ Mixing response and turnaround → ✅ they are different metrics.
- ❌ Expecting SJF in practice → ✅ durations are unknown in advance.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Greedy scheduling](../../../algorithms/modules/10-greedy/overview.en.md)

## Sources

- [OSTEP: Scheduling — Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched.pdf)
