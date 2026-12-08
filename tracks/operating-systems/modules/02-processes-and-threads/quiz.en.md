---
title: "Quiz: processes and threads"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: processes and threads

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do threads of a process NOT share?

- A) the heap
- B) the stack
- C) open files

<details><summary>Answer</summary>

**B.** Each thread has its own stack and registers. Heap and files are shared.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where does a running process go when waiting for disk?

- A) ready
- B) blocked
- C) terminated

<details><summary>Answer</summary>

**B.** It cannot run until the event. Ready means waiting only for the processor.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
def gen():
    yield 1
    yield 2

g = gen()
print(next(g), next(g))
```

<details><summary>Answer</summary>

```text
1 2
```

The generator resumes where it stopped.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `exec` do?

<details><summary>Answer</summary>

Replaces the program in the current process, keeping the PID.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why is a thread switch cheaper?

<details><summary>Answer</summary>

The address space does not change.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: `time.sleep(5)` inside `async def`

<details><summary>Answer</summary>

It blocks the event loop; use `await asyncio.sleep(5)`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you learn about an exception in a pool task?

<details><summary>Answer</summary>

Call `future.result()` — the exception is raised there.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the M:N model?

<details><summary>Answer</summary>

M lightweight tasks run on N OS threads.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `fork` risky in a multithreaded program?

<details><summary>Answer</summary>

Only the calling thread is copied, while locks held by others stay locked.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you structure a service doing computation and database calls for many requests?

<details><summary>Key points of a good answer</summary>

- Asynchronous I/O for the database.
- Computation in a process pool.
- Bounded queues and timeouts.
- Several instances matching cores.
- Saturation metrics.

→ [Expert](expert.en.md)

</details>
