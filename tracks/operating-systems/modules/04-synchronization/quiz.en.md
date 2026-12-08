---
title: "Quiz: synchronization"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: synchronization

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a mutex do?

- A) admits one thread into a section
- B) speeds threads up
- C) shares memory between processes

<details><summary>Answer</summary>

**A.** It is mutual exclusion. A lock slows rather than speeds and creates no shared memory.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `Semaphore(3)` allows…

- A) one thread to enter three times only
- B) up to three holders at once
- C) only three threads in the program

<details><summary>Answer</summary>

**B.** It is a permit counter, not tied to a thread and not limiting thread creation.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import threading

s = threading.Semaphore(2)
print([s.acquire(blocking=False) for _ in range(3)])
```

<details><summary>Answer</summary>

```text
[True, True, False]
```

There are only two permits.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why bound a queue?

<details><summary>Answer</summary>

So a fast producer cannot exhaust memory.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `Condition.wait` do?

<details><summary>Answer</summary>

Releases the lock and sleeps; reacquires it before returning.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: `if not items: cond.wait()`

<details><summary>Answer</summary>

There may be no items after waking. Use `while`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why does an `Event` keep a signal while `notify` loses it?

<details><summary>Answer</summary>

An event holds state; a notification affects only current waiters.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the risk of a reader-preferring RW lock?

<details><summary>Answer</summary>

The writer may starve.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does Peterson's algorithm fail on real hardware without barriers?

<details><summary>Answer</summary>

Stores and loads get reordered.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you limit a service to 100 concurrent calls to an external API?

<details><summary>Key points of a good answer</summary>

- A semaphore (or asyncio.Semaphore).
- A wait timeout and rejection when saturated.
- Queue metrics.
- Several instances need a shared limit in external storage.
- Limit request rate separately.

→ [Expert](expert.en.md)

</details>
