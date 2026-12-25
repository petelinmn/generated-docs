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
updated: 2026-12-24
---

# CPU scheduling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 02](../02-processes-and-threads/basics.en.md) a process got the state “ready”: it waits for the processor. There are almost always more ready jobs than cores and someone has to choose. By the end of the module the reader can:

- explain the task of the scheduler and the metrics of scheduling quality;
- compare first-come-first-served, shortest job first and round-robin;
- estimate the cost of a context switch.

## The model: a queue at a till

The **scheduler** is the part of the kernel that picks which ready job gets the processor next. The analogy is a queue at a single till: one can serve in order of arrival, let those who need “a minute” go first or give everyone one minute and return them to the end. Quality is measured with metrics: **turnaround time** from arrival to completion, **response time** from arrival to the first run, throughput. A **quantum** is the span of time a job holds the processor before being preempted. A **context switch** is saving the state of one job and loading another; it takes time.

```mermaid
flowchart LR
  A["arrival"] --> R["ready queue"]
  R -->|"scheduler picks"| C["CPU"]
  C -->|"quantum over: preempt"| R
  C -->|"finished"| F["done"]
```

## Preparation

The simulator is ordinary Python; the example runs in the `python:3.13-slim` container or locally (`python app.py`).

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

## A scenario: three policies on one workload

Four jobs arrive at different times and have different lengths. The simulator runs them through first-come-first-served (FCFS), non-preemptive “shortest job first” (SJF) and round-robin with a quantum of 2 (RR) and prints a Gantt chart: one character per time unit.

`app.py`:

```python
from collections import deque

JOBS = {"A": (0, 7), "B": (1, 3), "C": (2, 1), "D": (3, 4)}   # name: (arrival, burst)

def simulate(policy, quantum=2):
    left = {n: b for n, (a, b) in JOBS.items()}
    arrival = {n: a for n, (a, b) in JOBS.items()}
    clock, line, finish, first = 0, [], {}, {}
    queue, pending = deque(), sorted(JOBS, key=lambda n: arrival[n])
    current, used = None, 0
    while len(finish) < len(JOBS):
        while pending and arrival[pending[0]] <= clock:
            queue.append(pending.pop(0))
        if current is None:
            if not queue:
                clock += 1; line.append("."); continue
            if policy == "sjf":                      # shortest remaining job first
                current = min(queue, key=lambda n: left[n]); queue.remove(current)
            else:
                current = queue.popleft()
            used = 0
        first.setdefault(current, clock)
        left[current] -= 1; used += 1; clock += 1; line.append(current)
        while pending and arrival[pending[0]] <= clock:
            queue.append(pending.pop(0))
        if left[current] == 0:
            finish[current] = clock; current = None
        elif policy == "rr" and used == quantum:
            queue.append(current); current = None
    turnaround = sum(finish[n] - arrival[n] for n in JOBS) / len(JOBS)
    response = sum(first[n] - arrival[n] for n in JOBS) / len(JOBS)
    return "".join(line), round(turnaround, 2), round(response, 2)

for policy in ("fcfs", "sjf", "rr"):
    line, turnaround, response = simulate(policy)
    print(f"{policy:5} {line}  turnaround={turnaround}  response={response}")
```

```text
fcfs  AAAAAAABBBCDDDD  turnaround=9.25  response=5.5
sjf   AAAAAAACBBBDDDD  turnaround=8.75  response=5.0
rr    AABBCAADDBAADDA  turnaround=9.5  response=1.75
```

### Walkthrough

- In FCFS the long job `A` (7 units) arrived first and took the processor: `B`, `C` and `D` wait so the average turnaround time (from arrival to completion) is 9.25 and the average response time (from arrival to the first run) is 5.5.
- SJF picks the shortest from the queue: after `A` comes `C` (1 unit) and then `B` and `D`. The average turnaround time drops to 8.75 (response 5.0) but SJF requires knowing the job length in advance which an OS usually does not.
- RR gives each job 2 units and puts it at the end of the queue: the response time is the smallest (1.75) because every job gets the processor soon after arrival; the price is a turnaround of 9.5: long jobs stretch because of switches.
- The metrics compete: the order best for turnaround (SJF) is not best for response (RR). The choice depends on whose work matters more: batch or interactive.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| batch computations, throughput matters | FCFS or SJF | RR with a small quantum |
| an interactive system, response matters | round-robin | FCFS: a long job blocks everyone |
| job lengths are known in advance | SJF, minimal waiting time | guessing the length |
| different priorities | priorities with “aging” | strict priorities: a low one may never get its turn |
| real systems | multilevel feedback queues | one simple algorithm |

Comparison with analogues: Real schedulers ([Linux](../../../linux/overview.en.md), Windows) combine ideas: priority queues, quanta, accounting of a “fair” share of time. The task of choosing an order also appears in algorithms as greedy strategies ([Greedy algorithms](../../../algorithms/modules/10-greedy/overview.en.md)); comparing metrics resembles the choice between latency and throughput in [distributed systems](../../../distributed-systems/overview.en.md). The Kubernetes scheduler solves a similar placement task of another nature: it picks a node and not a span of time.

## Try it yourself

1. How does the average response time change in the scenario when moving from FCFS to RR with a quantum of 2?
2. Why is SJF hard to apply in a real OS?
3. What happens to efficiency if the quantum is made equal to the switch time?

<details>
<summary>Answers</summary>

1. It falls from 5.5 to 1.75: jobs get the processor soon after arrival (scenario).
2. A job length is unknown in advance and estimates from the past are wrong (scenario).
3. Half of the time goes to switches: efficiency 0.5 (section “Switching cost”).

</details>

## Summary

- The scheduler picks which ready job gets the processor.
- Metrics: turnaround time, response time, throughput; they compete.
- FCFS is simple but a long job delays the rest; SJF minimises waiting but needs the length.
- Round-robin gives a small response at the cost of switches.
- Too small a quantum wastes time on context switches.

**Next:** what to do when several threads access shared data is in [module 04](../04-synchronization/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Greedy scheduling](../../../algorithms/modules/10-greedy/overview.en.md)

## Sources

- [OSTEP: Scheduling — Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-sched.pdf)
