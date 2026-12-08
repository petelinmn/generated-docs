---
title: "CPU scheduling"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 03-cpu-scheduling
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# CPU scheduling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The scheduler decides which task gets the processor and for how long. Response time, turnaround time and overhead cannot all be minimized while staying fair, so different algorithms choose differently. Modern general-purpose schedulers divide time proportionally to weights and take task behaviour into account.

## Key ideas

- Metrics: waiting, response, turnaround, throughput.
- FCFS suffers the convoy effect.
- Shortest first minimizes average waiting.
- Round-robin buys responsiveness with switches.
- MLFQ infers a task's nature from behaviour.
- Priorities need protection against starvation and inversion.

## Minimal example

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

## When to use and when not

- ✅ Explaining latency under load and tuning priorities.
- ✅ The same ideas in job queues and load balancers.
- ❌ Changing real-time priorities without understanding is dangerous.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | metrics, FCFS, SJF, round-robin |
| [2. Advanced](advanced.en.md) | preemption, MLFQ, fair sharing |
| [3. Expert](expert.en.md) | Linux, priority inversion, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 03-cpu-scheduling level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 03-cpu-scheduling level 6` |

## Related materials

- Prerequisites: [02 · Processes and threads](../02-processes-and-threads/overview.en.md)
- Next: [04 · Synchronization](../04-synchronization/overview.en.md)
- Data structure: [heaps](../../../algorithms/modules/07-heaps-and-priority-queues/overview.en.md)
