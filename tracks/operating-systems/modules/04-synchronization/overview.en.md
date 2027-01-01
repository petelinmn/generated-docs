---
title: "Synchronization"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 04-synchronization
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Synchronization

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When threads work with shared data they must be coordinated. A mutex admits one into a critical section, a semaphore limits the number of participants, a condition variable lets threads wait for a state, a barrier gathers them all. Correct synchronization protects invariants, not individual lines.

## Key ideas

- A critical section protects a whole invariant.
- A mutex is ownership, a semaphore a permit counter.
- Wait on a condition variable in a `while` loop.
- A bounded queue provides backpressure.
- Hold locks as briefly as possible.
- Ready-made structures beat home-grown ones.

## Minimal example

```python
import threading

class Account:
    def __init__(self):
        self.balance = 100
        self.lock = threading.Lock()

    def withdraw(self, amount):
        with self.lock:                      # check and update are one critical section
            if self.balance >= amount:
                self.balance -= amount
                return True
            return False

account = Account()
results = []
threads = [threading.Thread(target=lambda: results.append(account.withdraw(30))) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(results.count(True), account.balance)
```

```text
3 10
```

## When to use and when not

- ✅ Shared mutable data and limited resources.
- ✅ Handing work between threads.
- ❌ If data need not be shared, do not share it.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | mutex and semaphore |
| [2. Advanced](advanced.en.md) | condition variables, producer–consumer, barrier |
| [3. Expert](expert.en.md) | how primitives work, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 04-synchronization level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 04-synchronization level 6` |

## Related materials

- Prerequisites: [02 · Processes and threads](../02-processes-and-threads/overview.en.md)
- Next: [05 · Deadlocks](../05-deadlocks/overview.en.md)
- Hardware basis: [memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- Every .NET synchronization mechanism and how it works: [C#: synchronization catalog](../../../csharp/modules/18b-synchronization-catalog/overview.en.md)
- [09 · Lock-free structures (Rust systems)](../../../rust-systems/modules/09-lock-free/overview.en.md)
