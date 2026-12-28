---
title: "CPU scheduling: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# CPU scheduling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Linux.** Normal tasks were served by CFS for many years; since kernel 6.6 the fair class uses EEVDF: among tasks owed time, the one with the earliest virtual deadline is chosen.

**Multicore:** each core has its own run queue and tasks are periodically rebalanced; migrating to another core loses the warm cache.

```python
import os

count = os.cpu_count()
usable = os.process_cpu_count()
print(count >= usable >= 1)
```

```text
True
```

## Reference

| Algorithm | Preemptive | Strength | Weakness |
|---|---|---|---|
| FCFS | no | simple | convoy |
| SJF | no | low waiting | needs durations, starvation |
| SRTF | yes | even lower waiting | same |
| round-robin | yes | response time | long turnaround |
| priorities | either | important first | starvation, inversion |
| MLFQ | yes | adaptivity | tuning, gaming |
| proportional share | yes | fairness | no deadline guarantees |

| Linux policy | Purpose |
|---|---|
| `SCHED_OTHER` | normal tasks |
| `SCHED_BATCH`, `SCHED_IDLE` | background work |
| `SCHED_FIFO`, `SCHED_RR` | real-time by priority |
| `SCHED_DEADLINE` | budget, period and deadline |

## Gotchas

### Priority inversion

The low-priority task has 3 ticks of work left under the lock, the medium one 10 ticks without a lock, the high-priority one waits for the lock:

| Mode | Who runs tick by tick | High gets the lock |
|---|---|---|
| without inheritance | medium (ticks 1–10), then low (11–13) | after 13 ticks |
| with priority inheritance | low (ticks 1–3) | after 3 ticks |

```mermaid
sequenceDiagram
    participant L as Low (holds the lock)
    participant M as Medium
    participant H as High
    H->>L: waits for the lock
    M->>L: preempts for 10 ticks
    L->>L: 3 ticks under the lock
    L-->>H: the lock is free (tick 13)
```

A high-priority task waits for a low one's lock while a medium one preempts the holder. Priority inheritance fixes it; the Mars Pathfinder is the famous case.

### Starvation and aging

A task with priority 1 waits while the stream of priority-5 tasks never ends. It runs only when its priority exceeds 5. With aging the priority grows by 1 for every 10 ticks of waiting:

| Ticks waited | Priority without aging | Priority with aging |
|---|---|---|
| 0 | 1 | 1 |
| 20 | 1 | 3 |
| 40 | 1 | 5 |
| 50 | 1 | 6: the task is picked |

Without aging the task never runs: this is **starvation**.

### Load average is not CPU utilization

On Linux it also counts tasks in uninterruptible sleep, usually disk waits.

### `sleep` is not a precise timer

The task becomes ready no earlier than the deadline and runs when the scheduler decides.

## Trade-offs and alternatives

- **Response or throughput:** frequent switches versus locality.
- **Fairness or priority:** guarantees for important tasks squeeze the others.
- **Migration or pinning:** balance versus warm caches.

## Interview questions

**1. What is a time quantum?**

<details><summary>Answer</summary>

The slice of time a task is given.

</details>

**2. Response vs turnaround?**

<details><summary>Answer</summary>

Until first run versus until completion.

</details>

**3. What is the convoy effect?**

<details><summary>Answer</summary>

Short jobs queue behind a long one.

</details>

**4. Why is SJF optimal for waiting?**

<details><summary>Answer</summary>

Exchange argument: moving a shorter job earlier lowers total waiting.

</details>

**5. How is a duration estimated?**

<details><summary>Answer</summary>

By an exponential average of past bursts.

</details>

**6. What does MLFQ give?**

<details><summary>Answer</summary>

Responsiveness for interactive tasks without knowing durations.

</details>

**7. How can naive MLFQ be gamed?**

<details><summary>Answer</summary>

Yield just before the quantum ends to avoid demotion.

</details>

**8. What is priority inheritance?**

<details><summary>Answer</summary>

The lock holder temporarily gets the waiter's priority.

</details>

**9. What does `nice` do?**

<details><summary>Answer</summary>

Changes a task's weight in the fair class.

</details>

**10. When is real-time scheduling needed?**

<details><summary>Answer</summary>

When meeting deadlines matters more than averages.

</details>

## Cheat sheet

| Goal | Approach |
|---|---|
| minimum waiting | shortest first |
| responsiveness | preemption, small quantum |
| shares between groups | weights |
| hard deadlines | real-time |

## Related materials

- [Synchronization](../04-synchronization/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: EEVDF Scheduler](https://docs.kernel.org/scheduler/sched-eevdf.html)
- [Linux man-pages: sched(7)](https://man7.org/linux/man-pages/man7/sched.7.html)
- [Linux kernel: CFS Scheduler](https://docs.kernel.org/scheduler/sched-design-CFS.html)
