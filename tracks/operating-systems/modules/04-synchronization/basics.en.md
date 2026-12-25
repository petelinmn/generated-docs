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
updated: 2026-12-24
---

# Synchronization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [processes and threads](../02-processes-and-threads/basics.en.md) · **Time:** ~1 h

## What this module is about

The threads from [module 02](../02-processes-and-threads/basics.en.md) share memory and the scheduler from [module 03](../03-cpu-scheduling/basics.en.md) may switch a thread at any moment. By the end of the module the reader can:

- explain a data race and a critical section;
- protect shared data with a mutex and limit users with a semaphore;
- pass jobs between threads through a queue.

## The model: one cabin for two

A **data race** (race condition) happens when two threads change shared data and the result depends on the order of their switches. “Read, change, write” are three actions between which the scheduler may switch a thread. The analogy is a cabin with a lock: while one is inside the other waits outside. A **mutex** (lock) is such a lock: the code between `acquire` and `release` is a **critical section** and one thread at a time is in it. A **semaphore** is a counter of permits: it lets up to N threads through. A **queue** (`queue.Queue`) already contains synchronisation and suits passing jobs.

```mermaid
sequenceDiagram
  participant A as thread A
  participant L as lock
  participant B as thread B
  A->>L: acquire
  B->>L: acquire (waits)
  A->>A: read, change, write
  A->>L: release
  L->>B: acquired
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`.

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

## A scenario: a lost update and a critical section

Four threads increment a shared counter 500 times each. Between the read and the write a thread calls `time.sleep(0)` and gives up the processor as a scheduler could at any moment. The result is compared with a lock.

`app.py`:

```python
import threading
import time

THREADS, STEPS = 4, 500

def run(step):
    threads = [threading.Thread(target=lambda: [step() for _ in range(STEPS)]) for _ in range(THREADS)]
    for t in threads: t.start()
    for t in threads: t.join()

counter = 0

def unsafe_increment():
    global counter
    value = counter          # read
    time.sleep(0)            # give up the processor: another thread may run here
    counter = value + 1      # write back a stale value

run(unsafe_increment)
print("without lock:", "lost updates" if counter < THREADS * STEPS else "lucky run", "| expected", THREADS * STEPS)

counter = 0
lock = threading.Lock()

def safe_increment():
    global counter
    with lock:               # read, switch and write are one critical section
        value = counter
        time.sleep(0)
        counter = value + 1

run(safe_increment)
print("with lock:   ", counter)

# a Lock is not re-entrant: the same thread cannot take it twice
lock.acquire()
print("second acquire by the same thread:", lock.acquire(timeout=0.1))
lock.release()

rlock = threading.RLock()
with rlock:
    with rlock:
        print("RLock allows nesting")
```

```text
without lock: lost updates | expected 2000
with lock:    2000
second acquire by the same thread: False
RLock allows nesting
```

### Walkthrough

- Without a lock the total was less than the expected 2000 (`lost updates`): a thread read the value, gave up the processor, another thread incremented the counter and the first wrote the stale value over it. This is a **data race** (race condition): the result depends on the order of switches.
- With the lock `with lock` the read and the write form a **critical section**: one thread at a time is inside, so all 2000 increments are kept.
- An ordinary `Lock` is not re-entrant: the second `acquire` from the same thread waits for itself and by timeout returns `False` (this is how a self-deadlock looks). `RLock` allows nested acquisition by the same thread.
- A race does not always show: on another run or without `sleep(0)` the counter may accidentally be right so the absence of errors in tests does not prove correctness.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a shared counter or dictionary | a mutex around “check and change” | reads and writes without protection |
| no more than N connections | a semaphore | a counter without a lock |
| producer and consumer | `queue.Queue` | a shared list with a hand-made lock |
| many reads, few writes | a read-write lock or copy-on-write | an ordinary mutex: readers wait for each other |
| simple counters | atomic operations of the language | a lock for a single `+=` |

Comparison with analogues: A mutex is simple but allows self-deadlock and lowers parallelism. A message queue removes shared state: data is passed and not shared ([Go](../../../golang/overview.en.md) with channels builds a whole approach on this idea). [C#](../../../csharp/overview.en.md) has `lock`, `SemaphoreSlim` and `Channel<T>` with the same roles. At the processor level such operations rest on atomic instructions and the memory model ([computer architecture](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)).

## Try it yourself

1. Why was the counter without a lock in the scenario less than 2000?
2. What does the second `acquire(timeout=0.1)` of an ordinary `Lock` return in the same thread?
3. How does a semaphore differ from a mutex?

<details>
<summary>Answers</summary>

1. A thread read the value, gave up the processor and another thread incremented the counter; the first wrote the stale value over it (scenario).
2. `False`: an ordinary `Lock` is not re-entrant, the thread waits for itself (scenario).
3. A mutex lets one in, a semaphore up to N threads (section “Semaphore”).

</details>

## Summary

- A data race: the result depends on the order of thread switches.
- A critical section protects “check and change” as a whole; read inside it also what drives the decision.
- A mutex lets one in, a semaphore up to N, `RLock` nested acquisitions by the same thread.
- `queue.Queue` passes jobs between threads with no hand-made locks.
- The absence of errors in tests does not prove the absence of a race.

**Next:** what happens when threads wait for each other's locks forever is in [module 05](../05-deadlocks/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Races at hardware level](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)

## Sources

- [Python: threading — Lock objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [Python: queue](https://docs.python.org/3/library/queue.html)
- [OSTEP: Locks](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-locks.pdf)
