---
title: "Processes and threads: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Processes and threads: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## Why it matters

A computer runs hundreds of programs on a few cores. The OS gives each the illusion of its own processor and memory.

## Threads share memory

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

## Processes are isolated

Changes in a child process are invisible to the parent.

```python
import subprocess, sys

value = 1
code = "value = 100; print(value)"          # runs in another address space
child = subprocess.run([sys.executable, "-c", code], capture_output=True, text=True)
print(child.stdout.strip(), value)
```

```text
100 1
```

## States

```python
TRANSITIONS = {
    ("new", "admit"): "ready", ("ready", "dispatch"): "running", ("running", "preempt"): "ready",
    ("running", "wait"): "blocked", ("blocked", "wakeup"): "ready", ("running", "exit"): "terminated",
}

def run(events):
    state, path = "new", ["new"]
    for e in events:
        state = TRANSITIONS[state, e]
        path.append(state)
    return " -> ".join(path)

print(run(["admit", "dispatch", "wait", "wakeup", "dispatch", "exit"]))
```

```text
new -> ready -> running -> blocked -> ready -> running -> terminated
```

## Beginner mistakes

- ❌ Expecting a variable to change from another process → ✅ use inter-process communication.
- ❌ Forgetting `join` → ✅ wait for completion.
- ❌ Expecting Python threads to speed up computation → ✅ not in a build with the GIL.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: subprocess](https://docs.python.org/3/library/subprocess.html)
- [OSTEP: The Process API](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-api.pdf)
