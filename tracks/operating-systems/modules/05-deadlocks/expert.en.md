---
title: "Deadlocks: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Deadlocks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**System strategies.** Prevention (break a condition), avoidance (banker), detection with recovery (databases) and ignoring — which general-purpose OSes do for application locks.

**Choosing a victim:** usually the work cheapest to roll back is aborted.

**lockdep** in the Linux kernel records the order in which lock classes are taken and reports a possible deadlock before it happens.

## Reference

| Condition | How to break it | Cost |
|---|---|---|
| mutual exclusion | immutable data, lock-free | harder design |
| hold and wait | take everything at once or release | less concurrency |
| no preemption | timeouts, rollback | actions must be undoable |
| circular wait | lock ordering | discipline |

| Phenomenon | Sign |
|---|---|
| deadlock | everyone waits, CPU idle |
| livelock | everyone active, no progress |
| starvation | progress, but not for all |

## Gotchas

### A thread pool waiting on itself

```python
from concurrent.futures import ThreadPoolExecutor, TimeoutError

pool = ThreadPoolExecutor(max_workers=1)

def outer():
    inner = pool.submit(lambda: "inner result")
    try:
        return inner.result(timeout=0.2)          # the only worker is waiting for itself
    except TimeoutError:
        return "pool deadlock"

print(pool.submit(outer).result())
pool.shutdown()
```

```text
pool deadlock
```

### Deadlock in asyncio

```python
import asyncio

async def main():
    a, b = asyncio.Lock(), asyncio.Lock()

    async def take(first, second):
        async with first:
            await asyncio.sleep(0.01)
            async with second:
                return "done"

    try:
        async with asyncio.timeout(0.2):
            await asyncio.gather(take(a, b), take(b, a))
    except TimeoutError:
        return "deadlock detected by timeout"

print(asyncio.run(main()))
```

```text
deadlock detected by timeout
```

### Waiting for yourself

```python
import threading

def work():
    try:
        threading.current_thread().join()
    except RuntimeError as e:
        print(e)

t = threading.Thread(target=work)
t.start()
t.join()
```

```text
cannot join current thread
```

### Sync-over-async

Blocking on an async task (`.Result` in C#) on a thread with a synchronization context can hang: the continuation needs that very thread.

## Trade-offs and alternatives

- **One big lock:** no cycles but no concurrency.
- **Detection:** gives freedom at the cost of rollbacks.
- **Banker:** needs maximum demands in advance — a rare luxury.

## Interview questions

**1. What is a deadlock?**

<details><summary>Answer</summary>

Circular waiting that nobody can leave on their own.

</details>

**2. Name the Coffman conditions.**

<details><summary>Answer</summary>

Mutual exclusion, hold and wait, no preemption, circular wait.

</details>

**3. The most practical prevention?**

<details><summary>Answer</summary>

A global lock order.

</details>

**4. How does livelock differ?**

<details><summary>Answer</summary>

Participants change state yet make no progress.

</details>

**5. What is a safe state?**

<details><summary>Answer</summary>

There is an order in which all processes can finish.

</details>

**6. Does unsafe mean deadlocked?**

<details><summary>Answer</summary>

No, only that one is possible.

</details>

**7. How do databases handle deadlocks?**

<details><summary>Answer</summary>

They detect them and abort one transaction.

</details>

**8. How do you diagnose a hung Python application?**

<details><summary>Answer</summary>

Dump thread stacks, for example with `faulthandler` or an external profiler.

</details>

**9. Can one thread deadlock?**

<details><summary>Answer</summary>

Yes: re-acquiring a non-reentrant lock.

</details>

**10. Why not call callbacks under a lock?**

<details><summary>Answer</summary>

They may take other locks and break the order.

</details>

## Cheat sheet

| Symptom | Action |
|---|---|
| hung, CPU at 0% | dump stacks |
| deadlock error from the DB | retry, align order |
| pool hangs | never wait on tasks of the same pool |

## Related materials

- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [Topological sorting](../../../algorithms/modules/08-graphs/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: Runtime locking correctness validator](https://docs.kernel.org/locking/lockdep-design.html)
- [Python: faulthandler](https://docs.python.org/3/library/faulthandler.html)
- [PostgreSQL: Deadlocks](https://www.postgresql.org/docs/current/explicit-locking.html#LOCKING-DEADLOCKS)
