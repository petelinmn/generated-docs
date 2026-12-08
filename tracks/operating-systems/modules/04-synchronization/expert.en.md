---
title: "Synchronization: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Synchronization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Futex.** On Linux acquiring a free lock is an atomic instruction without a system call; the kernel is needed only to put waiters to sleep and wake them.

**Spin or sleep.** If waiting is shorter than a context switch, spinning wins; kernels often combine both.

**Peterson's algorithm** gives mutual exclusion for two threads with plain variables — but only under sequential consistency. Exhaustive search of the model confirms it.

```python
def explore():
    start = (0, 0, False, False, 0)                 # pc0, pc1, flag0, flag1, turn
    seen, stack = {start}, [start]
    while stack:
        state = stack.pop()
        for i in (0, 1):
            pc = list(state[:2]); flag = list(state[2:4]); turn = state[4]
            if pc[i] == 0:   flag[i], pc[i] = True, 1
            elif pc[i] == 1: turn, pc[i] = 1 - i, 2
            elif pc[i] == 2:
                if flag[1 - i] and turn == 1 - i: continue     # keep waiting
                pc[i] = 3                                       # enter
            else:            flag[i], pc[i] = False, 0
            new = (*pc, *flag, turn)
            if new not in seen:
                seen.add(new); stack.append(new)
    return any(s[0] == 3 and s[1] == 3 for s in seen)

print("both in critical section:", explore())
```

```text
both in critical section: False
```

## Reference

| Primitive | Who may release | Typical use |
|---|---|---|
| `Lock` | any thread (in Python) | critical section |
| `RLock` | owner only | re-entry |
| `Semaphore` | anyone | limit concurrency |
| `Condition` | with its lock | wait for a state |
| `Event` | anyone | one-off signal |
| `Barrier` | — | phases |
| `Queue` | — | data hand-off |

| Classic problem | Essence | Solution |
|---|---|---|
| producer–consumer | bounded buffer | two conditions or a queue |
| readers–writers | parallel reads | RW lock |
| dining philosophers | circular wait | lock ordering |

## Gotchas

### A plain lock is not re-entrant

```python
import threading

plain, reentrant = threading.Lock(), threading.RLock()
plain.acquire()
print(plain.acquire(timeout=0.1))            # the same thread would wait for itself
plain.release()
with reentrant:
    with reentrant:
        print("nested acquire works")
```

```text
False
nested acquire works
```

### A signal before the wait is lost

```python
import threading

cond = threading.Condition()

with cond:
    cond.notify()                     # nobody is waiting: the signal is lost
with cond:
    print(cond.wait(timeout=0.1))

done = threading.Event()
done.set()                            # an event remembers that it happened
print(done.wait(timeout=0.1))
```

```text
False
True
```

### An extra semaphore `release`

```python
import threading

s = threading.Semaphore(1)
s.release()
print(s.acquire(blocking=False), s.acquire(blocking=False))     # capacity silently grew to 2

b = threading.BoundedSemaphore(1)
try:
    b.release()
except ValueError:
    print("BoundedSemaphore catches the bug")
```

```text
True True
BoundedSemaphore catches the bug
```

### Atomic operations do not make a sequence atomic

`if key not in d: d[key] = ...` can be run by two threads at once even if each dictionary operation is safe.

## Trade-offs and alternatives

- **One lock or many:** simplicity versus concurrency.
- **RW lock:** pays off only with long, frequent reads; otherwise overhead outweighs the benefit.
- **Locks or immutability:** copies instead of locks simplify code.

## Interview questions

**1. Mutex vs binary semaphore?**

<details><summary>Answer</summary>

A mutex has an owner; a semaphore may be released by another thread.

</details>

**2. Why `while` around `wait`?**

<details><summary>Answer</summary>

Spurious wakeups and the condition changing before the lock is reacquired.

</details>

**3. What is a critical section?**

<details><summary>Answer</summary>

Code touching shared data that must not run concurrently.

</details>

**4. Properties of a good lock?**

<details><summary>Answer</summary>

Mutual exclusion, progress, bounded waiting.

</details>

**5. What is backpressure?**

<details><summary>Answer</summary>

The producer slows when the consumer cannot keep up.

</details>

**6. When is a spinlock justified?**

<details><summary>Answer</summary>

Very short waits on multicore where the holder is not preempted.

</details>

**7. What is a monitor?**

<details><summary>Answer</summary>

An object with a lock and condition variables guarding its state.

</details>

**8. What is livelock?**

<details><summary>Answer</summary>

Threads keep reacting to each other without progress.

</details>

**9. Are locks needed in asyncio?**

<details><summary>Answer</summary>

Yes, if an invariant spans an `await`.

</details>

**10. How do you synchronize processes?**

<details><summary>Answer</summary>

With inter-process locks, file locks or an external system (a database).

</details>

## Cheat sheet

| Need | Use |
|---|---|
| protect data | `with lock` |
| at most N | `BoundedSemaphore` |
| wait for a state | `Condition.wait_for` |
| signal an event | `Event` |
| pass jobs | `Queue(maxsize=…)` |

## Related materials

- [asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: futex(2)](https://man7.org/linux/man-pages/man2/futex.2.html)
- [Python: threading — Semaphore objects](https://docs.python.org/3/library/threading.html#semaphore-objects)
- [Python: asyncio — Synchronization Primitives](https://docs.python.org/3/library/asyncio-sync.html)
