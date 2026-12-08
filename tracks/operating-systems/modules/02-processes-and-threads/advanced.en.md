---
title: "Processes and threads: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Processes and threads: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Control block and switching

The kernel keeps a structure per process: identifier, state, registers, memory, open files.

```python
from dataclasses import dataclass, field

@dataclass
class PCB:
    pid: int
    state: str = "ready"
    registers: dict = field(default_factory=dict)

def context_switch(cpu, old, new):
    old.registers = dict(cpu)          # save
    cpu.clear()
    cpu.update(new.registers)          # restore
    old.state, new.state = "ready", "running"

cpu = {"pc": 100, "sp": 5000}
a, b = PCB(1, "running"), PCB(2, registers={"pc": 700, "sp": 9000})
context_switch(cpu, a, b)
print(cpu, a.registers, a.state, b.state)
```

```text
{'pc': 700, 'sp': 9000} {'pc': 100, 'sp': 5000} ready running
```

## fork, exec, wait

Unix obtains a new process by copying and replacing the program; Windows with one `CreateProcess` call. Below is a model of the process table.

```python
table = {1: {"parent": None, "program": "init", "state": "running"}}

def fork(pid):
    child = max(table) + 1
    table[child] = dict(table[pid], parent=pid)
    return child

def execve(pid, program):
    table[pid]["program"] = program           # same PID, new program

def exit_(pid):
    table[pid]["state"] = "zombie"            # stays until the parent collects the status

def wait(parent):
    for pid, p in list(table.items()):
        if p["parent"] == parent and p["state"] == "zombie":
            del table[pid]
            return pid

c = fork(1)
execve(c, "ls")
exit_(c)
print(c, table[c]["program"], table[c]["state"])
print(wait(1), c in table)
```

```text
2 ls zombie
2 False
```

## Cooperative switching

Generators show the essence of coroutines: a task yields control itself.

```python
def task(name, steps, log):
    for i in range(steps):
        log.append(f"{name}{i}")
        yield                       # voluntarily give up the processor

def scheduler(tasks):
    while tasks:
        t = tasks.pop(0)
        try:
            next(t)
            tasks.append(t)
        except StopIteration:
            pass

log = []
scheduler([task("A", 3, log), task("B", 2, log)])
print(log)
```

```text
['A0', 'B0', 'A1', 'B1', 'A2']
```

```python
import asyncio

async def fetch(name, delay, log):
    log.append(f"start {name}")
    await asyncio.sleep(delay)          # yields to the event loop
    log.append(f"end {name}")

async def main():
    log = []
    await asyncio.gather(fetch("a", 0.02, log), fetch("b", 0.01, log))
    return log

print(asyncio.run(main()))
```

```text
['start a', 'start b', 'end b', 'end a']
```

## Pools

```python
from concurrent.futures import ThreadPoolExecutor
import time

def io_task(x):
    time.sleep(0.1)
    return x * 2

start = time.perf_counter()
with ThreadPoolExecutor(max_workers=10) as pool:
    results = list(pool.map(io_task, range(10)))
print(results[:4], time.perf_counter() - start < 0.8)
```

```text
[0, 2, 4, 6] True
```

## Best practices

- Bound pool size.
- Get results via futures so exceptions are not lost.
- Stop threads with a signal rather than killing them.

## Common mistakes

- ❌ A blocking call inside a coroutine → ✅ it halts the whole event loop.
- ❌ `fork` in a multithreaded program → ✅ the child has one thread and possibly held locks.

## Comparison with other tracks

Goroutines in [Go](../../../golang/overview.en.md) are lightweight tasks that the runtime maps onto OS threads.

## Related materials

- Next: [expert theory](expert.en.md)
- [The call stack](../../../computer-architecture/modules/04-assembly-and-calls/overview.en.md)

## Sources

- [Python: concurrent.futures](https://docs.python.org/3/library/concurrent.futures.html)
- [Python: asyncio — Coroutines and Tasks](https://docs.python.org/3/library/asyncio-task.html)
- [Linux man-pages: fork(2)](https://man7.org/linux/man-pages/man2/fork.2.html)
