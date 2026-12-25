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
updated: 2026-12-24
---

# Processes and threads: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## What this module is about

In [module 01](../01-os-structure/basics.en.md) a program asked the kernel for files. Now the kernel starts the program itself and the question is how the unit of execution is arranged. By the end of the module the reader can:

- tell a process from a thread and know what they share;
- create processes and threads in Python and wait for them;
- read the life cycle of a process: states and transitions.

## The model: a process is a house, a thread is a tenant

A **process** is a running program with its own address space (memory, open files). The analogy is a flat: the walls protect from neighbours. A **thread** is a line of execution inside a process: the tenants of one flat share the kitchen (memory) but each has their own room (stack and registers). A processor runs one thread per core at a time and the others wait their turn; the OS switches them so fast that the illusion of parallel work appears. A process goes through **states**: new, ready, running, blocked (waiting for a file or network), terminated.

```mermaid
stateDiagram-v2
  [*] --> new
  new --> ready: admit
  ready --> running: dispatch
  running --> ready: preempt
  running --> blocked: wait
  blocked --> ready: wakeup
  running --> terminated: exit
```

## Preparation

Docker is needed to run the Linux container `python:3.13-slim` (the command is in [module 01](../01-os-structure/basics.en.md)); the other examples run with ordinary Python.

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

## A scenario: a thread shares memory, a process gets a copy

A list is changed by a thread and by a child process created with `fork`. Then the parent looks at the state of the finished but not yet collected child and collects its exit code with `waitpid`. It runs in a Linux container because `fork` exists only in Unix.

`app.py`:

```python
import os
import threading
import time

data = [1, 2, 3]

# a thread shares the address space with its creator
t = threading.Thread(target=lambda: data.append(4))
t.start()
t.join()
print("after thread:", data)

# a child process gets a copy: its changes stay in the copy
pid = os.fork()
if pid == 0:
    data.append(99)
    print("child sees:", data, "| own pid differs:", os.getpid() != os.getppid())
    os._exit(7)                      # exit code is passed to the parent
time.sleep(0.2)                      # the child is already finished but not yet waited for

with open(f"/proc/{pid}/stat") as f:
    print("state before wait:", f.read().split()[2])   # Z = zombie: only the exit code is kept

_, status = os.waitpid(pid, 0)
print("parent sees:", data, "| exit code:", os.WEXITSTATUS(status))
print("child still known:", os.path.exists(f"/proc/{pid}"))
```

```text
after thread: [1, 2, 3, 4]
state before wait: Z
parent sees: [1, 2, 3, 4] | exit code: 7
child still known: False
```

### Walkthrough

- The thread appended `4` to the same list: threads of one process see one memory so the change is visible at once.
- After `fork` the child got a copy of the address space: its `append(99)` changed only the copy and the parent later sees `[1, 2, 3, 4]`. (The kernel copies pages lazily on the first write: copy-on-write.)
- The kernel keeps the exit code 7 from `os._exit(7)` until the parent asks: before `waitpid` the process is in the state `Z` (zombie), leaving only an entry in the process table and the exit code. After `waitpid` the entry disappears and the directory `/proc/<pid>` is gone.
- Forgetting `wait` means piling up zombies; that is why `subprocess` and process pools call `wait` themselves.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| isolation: a failure of one part must not bring down the rest | processes | threads |
| a lot of waiting for I/O (network, disk) | threads or async | a process per request |
| a heavy computation on all cores (Python) | processes (`multiprocessing`) | threads in a build with the GIL |
| shared data and fast exchange | threads with synchronisation (module 04) | processes with copying |
| running somebody else's program | `subprocess` | `fork` by hand |

Comparison with analogues: A thread is cheaper than a process: creating it does not copy the address space and a switch is cheaper. But an error in a thread brings down the whole process. In [C#](../../../csharp/overview.en.md) and [Go](../../../golang/overview.en.md) light units (`Task`, goroutines) are built on top of OS threads and run by a small pool of threads; in Python using several cores runs into the GIL so processes are taken for computation. In [Linux](../../../linux/overview.en.md) processes can be observed through `/proc`.

## Try it yourself

1. How many entries will the list in the parent get if the child does an `append` after `fork`?
2. What state is a process in that has finished but whose exit code has not been collected?
3. Why do Python threads not speed up computation on several cores?

<details>
<summary>Answers</summary>

1. No changes: the child works with a copy (scenario).
2. `Z`, zombie: only the exit code is kept until the parent calls `waitpid` (scenario).
3. The global interpreter lock (GIL) lets one thread at a time run bytecode; processes are taken for computation (section “Beginner mistakes”).

</details>

## Summary

- A process is a program with its own address space; a thread is a line of execution inside a process.
- Threads share memory, processes are isolated and exchange data through the OS.
- `fork` creates a copy of a process, copying of pages is lazy.
- A finished process remains a zombie until the parent collects the exit code.
- The states of a process: ready, running, blocked, terminated.

**Next:** which of the ready processes gets the processor next is in [module 03](../03-cpu-scheduling/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: subprocess](https://docs.python.org/3/library/subprocess.html)
- [OSTEP: The Process API](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-api.pdf)
