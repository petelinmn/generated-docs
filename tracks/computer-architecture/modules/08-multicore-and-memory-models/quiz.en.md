---
title: "Quiz: multicore and memory models"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: multicore and memory models

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why can `counter += 1` from two threads give 1?

- A) overflow
- B) both read the old value
- C) rounding

<details><summary>Answer</summary>

**B.** Read, add and write interleave. No overflow or floating point is involved.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a write do under MESI?

- A) invalidates other copies
- B) always updates all copies at once
- C) flushes the whole cache

<details><summary>Answer</summary>

**A.** Other copies become Invalid. MESI neither broadcasts values nor touches other lines.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
import threading

lock = threading.Lock()
with lock:
    print(lock.locked())
print(lock.locked())
```

<details><summary>Answer</summary>

```text
True
False
```

The `with` block releases the lock on exit.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which atomic instruction underlies lock-free structures?

<details><summary>Answer</summary>

Compare-and-swap (or the LL/SC pair).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Is (0, 0) possible in the "write mine, read yours" test?

<details><summary>Answer</summary>

Yes without barriers: a load may pass a store.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: thread A writes data and sets a plain flag, thread B spins on the flag

<details><summary>Answer</summary>

No visibility or ordering guarantees. Use an event, release/acquire atomics or a lock.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you avoid deadlock with two locks?

<details><summary>Answer</summary>

Always acquire them in the same order.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is ABA?

<details><summary>Answer</summary>

A value changed and changed back, and CAS does not notice.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How is x86 stricter than ARM?

<details><summary>Answer</summary>

x86 only lets a load pass an earlier store; ARM reorders many more pairs.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A service does not speed up with more cores. Where do you look?

<details><summary>Key points of a good answer</summary>

- Lock contention.
- Shared counters and false sharing.
- Sequential parts (Amdahl).
- Memory and I/O limits.
- An off-CPU profile.

→ [Expert](expert.en.md)

</details>
