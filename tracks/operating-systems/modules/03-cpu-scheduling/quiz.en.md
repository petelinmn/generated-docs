---
title: "Quiz: CPU scheduling"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: CPU scheduling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which order minimizes average waiting?

- A) FCFS
- B) shortest job first
- C) LIFO

<details><summary>Answer</summary>

**B.** Short jobs delay others least. FCFS and LIFO ignore duration.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does round-robin become with a huge quantum?

- A) FCFS
- B) SJF
- C) MLFQ

<details><summary>Answer</summary>

**A.** Every task finishes before preemption. Neither durations nor levels play a role.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
clock, waits = 0, []
for burst in [5, 2, 1]:
    waits.append(clock)
    clock += burst
print(waits)
```

<details><summary>Answer</summary>

```text
[0, 5, 7]
```

Each waits for the total duration of the previous ones.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is starvation?

<details><summary>Answer</summary>

A task never gets the resource.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How is starvation prevented?

<details><summary>Answer</summary>

By aging: a waiting task's priority rises.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem: a critical `SCHED_FIFO` thread spins forever

<details><summary>Answer</summary>

It never yields to lower tasks and can monopolize a core; it needs blocking waits and real-time limits.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does moving a task to another core cost time?

<details><summary>Answer</summary>

That core's caches do not hold its data.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does EEVDF choose?

<details><summary>Answer</summary>

Among eligible tasks, the one with the earliest virtual deadline.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does priority inheritance solve inversion?

<details><summary>Answer</summary>

The holder is temporarily boosted so medium tasks cannot preempt it.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A containerized service is slow at low CPU usage. Why?

<details><summary>Key points of a good answer</summary>

- cgroup quota throttling on short bursts.
- Too many threads for the allotted cores.
- Waiting on I/O or locks.
- Throttled-time metrics.
- Revisit limits and pool sizes.

→ [Expert](expert.en.md)

</details>
