---
title: "Quiz: deadlocks"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: deadlocks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many conditions must hold at once?

- A) одно
- B) два
- C) четыре

<details><summary>Answer</summary>

**C.** All four Coffman conditions; breaking any prevents deadlock, so one or two are not enough to cause it.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a global lock order remove?

- A) mutual exclusion
- B) circular wait
- C) preemption

<details><summary>Answer</summary>

**B.** One can only wait "forward" in the order. Locks remain exclusive and non-preemptible.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import threading

lock = threading.Lock()
lock.acquire()
print(lock.acquire(blocking=False))
```

<details><summary>Answer</summary>

```text
False
```

The lock is held, and even the same thread cannot take it again.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How does deadlock look in a wait-for graph?

<details><summary>Answer</summary>

As a cycle.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What should an application do after a database deadlock error?

<details><summary>Answer</summary>

Retry the whole transaction.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem: a task in a 1-thread pool waits on another task of the same pool

<details><summary>Answer</summary>

The second task never gets a thread.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is livelock with retries?

<details><summary>Answer</summary>

Both release and retry in lockstep, colliding again.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the banker check before granting?

<details><summary>Answer</summary>

Whether the state stays safe.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does lockdep do?

<details><summary>Answer</summary>

Tracks the order of lock classes and warns about possible cycles.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A service hangs completely once a week. How do you investigate?

<details><summary>Key points of a good answer</summary>

- Capture thread dumps on timeout.
- Pool and queue metrics.
- Database lock wait logs.
- Check for sync-over-async.
- Add timeouts and a lock order.

→ [Expert](expert.en.md)

</details>
