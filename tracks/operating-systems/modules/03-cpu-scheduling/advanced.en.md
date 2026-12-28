---
title: "CPU scheduling: advanced"
lang: en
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

# CPU scheduling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Preemptive SJF

If a task with less remaining time arrives, the current one is preempted (SRTF).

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

## Multi-level feedback queue

A task that uses its whole quantum drops down; short and interactive ones stay at the top.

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

## Fair sharing

The task with the smallest "virtual runtime" is chosen, and it grows more slowly for heavier tasks.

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

## Lottery scheduling

Process `a` has 75 tickets and `b` has 25. On every tick a ticket is drawn at random and its owner gets the processor:

```mermaid
flowchart LR
    R["a random ticket of 100"] -->|"1–75"| A["a runs"]
    R -->|"76–100"| B["b runs"]
```

Over a few ticks the shares deviate from the set ones, over many they converge to them: with 10,000 draws the share of `a` differs from 75% by less than 2 percentage points.

## Best practices

- Adjust `nice` and cgroup weights instead of real-time classes.
- Watch the run queue length (load).
- Do not block interactive paths with long computations.

## Common mistakes

- ❌ Fixed priorities without aging → ✅ low priority can starve.
- ❌ Ignoring container CPU limits → ✅ throttling looks like latency.

## Comparison with other tracks

CPU limits in [Kubernetes](../../../kubernetes/overview.en.md) are implemented with scheduler cgroup quotas.

## Related materials

- Next: [expert theory](expert.en.md)
- [Heaps](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md)

## Sources

- [OSTEP: Multi-level Feedback Queue](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched-mlfq.pdf)
- [OSTEP: Proportional Share](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched-lottery.pdf)
