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
updated: 2026-12-08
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

```python
def timeline(inheritance):
    low_left, medium_left, clock = 3, 10, 0        # low holds a lock that high needs
    while low_left:
        if medium_left and not inheritance:
            medium_left -= 1                       # medium preempts the lock holder
        else:
            low_left -= 1
        clock += 1
    return clock                                   # when high can finally run

print(timeline(False), timeline(True))
```

```text
13 3
```

A high-priority task waits for a low one's lock while a medium one preempts the holder. Priority inheritance fixes it; the Mars Pathfinder is the famous case.

### Starvation and aging

```python
def run(aging):
    low = {"priority": 1, "waited": 0}
    for tick in range(100):
        effective = low["priority"] + (low["waited"] // 10 if aging else 0)
        if effective > 5:                      # a stream of priority-5 jobs never stops
            return tick
        low["waited"] += 1
    return "starved"

print(run(False), run(True))
```

```text
starved 50
```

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
