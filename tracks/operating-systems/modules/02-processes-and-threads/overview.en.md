---
title: "Processes and threads"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 02-processes-and-threads
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Processes and threads

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A process is a running program with its own address space and resources. A thread is a sequence of execution inside a process: threads share memory but have their own stack and registers. Coroutines and green threads switch in user space and are cheaper.

## Key ideas

- A process isolates, a thread shares.
- States: ready, running, blocked, terminated.
- A context switch saves and restores registers.
- `fork` copies a process, `exec` replaces the program.
- A finished but unreaped process is a zombie.
- Coroutines switch only at await points.

## Minimal example

```python
import os, threading

shared = []

def work(name):
    shared.append((name, os.getpid()))       # threads share the address space

threads = [threading.Thread(target=work, args=(n,)) for n in "ab"]
for t in threads: t.start()
for t in threads: t.join()
print(sorted(n for n, _ in shared), len({p for _, p in shared}))
```

```text
['a', 'b'] 1
```

## When to use and when not

- ✅ Processes for isolation and parallel computation under CPython's GIL.
- ✅ Threads and coroutines for I/O waiting.
- ❌ Do not create a thread per tiny task: use a pool.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | processes, threads, isolation |
| [2. Advanced](advanced.en.md) | states, switching, fork/exec, pools |
| [3. Expert](expert.en.md) | threading models, gotchas, interviews |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 02-processes-and-threads level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 02-processes-and-threads level 6` |

## Related materials

- Prerequisites: [01 · What an OS does](../01-os-structure/overview.en.md)
- Next: [03 · CPU scheduling](../03-cpu-scheduling/overview.en.md)
- In languages: [Python concurrency](../../../python/modules/15-concurrency/overview.en.md), [asyncio](../../../python/modules/14-asyncio/overview.en.md)
