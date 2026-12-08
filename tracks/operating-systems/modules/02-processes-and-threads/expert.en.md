---
title: "Processes and threads: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Processes and threads: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The **cost of a switch** is register saving plus indirect losses: cold caches and TLB. Between threads of one process the address space stays, so it is cheaper.

**Linux** does not distinguish processes and threads in the scheduler: both are tasks created by `clone` with different degrees of resource sharing.

**Models:** 1:1 (language thread = OS thread), N:1 (all on one thread), M:N (many tasks over several threads).

## Reference

| | Process | Thread | Coroutine |
|---|---|---|---|
| memory | own | shared | shared |
| switched by | kernel | kernel | event loop |
| preemption | yes | yes | no |
| creation cost | high | medium | small |
| failure | isolated | can crash the process | an exception in the task |

| IPC | Note |
|---|---|
| pipes | a byte stream |
| sockets | work across machines too |
| shared memory | fastest, needs synchronization |
| message queues | message boundaries kept |
| signals | notifications without data |

## Gotchas

### An exception in a thread does not propagate

```python
import threading

def worker():
    raise ValueError("boom")

caught = []
threading.excepthook = lambda args: caught.append(args.exc_type.__name__)
t = threading.Thread(target=worker)
t.start()
t.join()                              # join does not re-raise
print("main continues,", caught)
```

```text
main continues, ['ValueError']
```

### A daemon thread is cut off

```python
import subprocess, sys

code = """
import threading, time
def work():
    time.sleep(0.5)
    print("saved")
threading.Thread(target=work, daemon={daemon}).start()
"""
for daemon in (False, True):
    out = subprocess.run([sys.executable, "-c", code.format(daemon=daemon)], capture_output=True, text=True).stdout
    print(daemon, repr(out.strip()))
```

```text
False 'saved'
True ''
```

### Zombies accumulate

The parent must call `wait`; otherwise entries for finished processes remain. In a container this is the job of PID 1.

### multiprocessing without the `__main__` guard

With the spawn start method the child re-imports the main module; code outside `if __name__ == "__main__":` runs again.

## Trade-offs and alternatives

- **Processes or threads:** isolation versus cheap sharing.
- **Threads or async:** threads suit blocking libraries, async scales to thousands of connections.
- **Pool size:** about the core count for computation, more for waiting.

## Interview questions

**1. Process vs thread?**

<details><summary>Answer</summary>

A process owns resources and an address space, a thread is execution inside it.

</details>

**2. What do threads share?**

<details><summary>Answer</summary>

Heap, globals, open files; not the stack and registers.

</details>

**3. What is a context switch?**

<details><summary>Answer</summary>

Saving one task's state and restoring another's.

</details>

**4. What does `fork` return?**

<details><summary>Answer</summary>

0 in the child, the child PID in the parent, -1 on error.

</details>

**5. Zombie vs orphan?**

<details><summary>Answer</summary>

A zombie has exited but not been reaped; an orphan lost its parent and is adopted.

</details>

**6. Why coroutines?**

<details><summary>Answer</summary>

Thousands of waiting tasks without thousands of threads.

</details>

**7. What is preemptive multitasking?**

<details><summary>Answer</summary>

The scheduler takes the processor away itself.

</details>

**8. Why does the GIL matter?**

<details><summary>Answer</summary>

In the default CPython build one thread executes bytecode at a time.

</details>

**9. How do processes exchange data?**

<details><summary>Answer</summary>

Pipes, sockets, shared memory, queues.

</details>

**10. What if a thread dereferences a bad pointer in C?**

<details><summary>Answer</summary>

The whole process crashes.

</details>

## Cheat sheet

| Workload | Choice |
|---|---|
| lots of waiting | asyncio or threads |
| computation in CPython with the GIL | processes |
| fault isolation | processes |
| a blocking library | thread pool |

## Related materials

- [Memory models](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: clone(2)](https://man7.org/linux/man-pages/man2/clone.2.html)
- [Python: multiprocessing — Contexts and start methods](https://docs.python.org/3/library/multiprocessing.html#contexts-and-start-methods)
- [Microsoft: Processes and Threads](https://learn.microsoft.com/en-us/windows/win32/procthread/processes-and-threads)
