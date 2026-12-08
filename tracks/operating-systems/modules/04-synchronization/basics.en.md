---
title: "Synchronization: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Synchronization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

## Why it matters

Checking a balance and debiting it are two actions. Between them another thread may spend the same money.

## Mutex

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

## Semaphore

It limits the number of concurrent users of a resource, for example connections.

```python
import threading, time

slots = threading.Semaphore(3)
active = peak = 0
guard = threading.Lock()

def use_resource():
    global active, peak
    with slots:                          # at most 3 threads inside
        with guard:
            active += 1
            peak = max(peak, active)
        time.sleep(0.02)
        with guard:
            active -= 1

threads = [threading.Thread(target=use_resource) for _ in range(10)]
for t in threads: t.start()
for t in threads: t.join()
print(peak)
```

```text
3
```

## Queue

`queue.Queue` is already synchronized and suits passing jobs around.

```python
import queue, threading

q = queue.Queue(maxsize=2)
total = []

def consumer():
    while (item := q.get()) is not None:
        total.append(item)
        q.task_done()
    q.task_done()

t = threading.Thread(target=consumer)
t.start()
for i in range(5):
    q.put(i)                  # blocks when the queue is full
q.put(None)
q.join()
t.join()
print(sum(total))
```

```text
10
```

## Beginner mistakes

- ❌ Locking only the write → ✅ the read that drives a decision belongs inside too.
- ❌ `acquire` without a guaranteed `release` → ✅ `with`.
- ❌ Slow I/O under a lock → ✅ move it out.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Races at hardware level](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)

## Sources

- [Python: threading — Lock objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [Python: queue](https://docs.python.org/3/library/queue.html)
- [OSTEP: Locks](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-locks.pdf)
