---
title: "Asyncio: expert"
lang: en
track: python
kind: module
doc: expert
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Asyncio: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Function | Purpose |
|---|---|
| `asyncio.run(coro, debug=)`, `asyncio.Runner` | the entry point |
| `create_task(coro, name=)`, `TaskGroup` | tasks |
| `gather(*aws, return_exceptions=)` | wait for all, results in order |
| `wait(aws, return_when=)` | wait with a condition (`FIRST_COMPLETED`, `FIRST_EXCEPTION`, `ALL_COMPLETED`) |
| `as_completed(aws)` | as they complete |
| `timeout(s)`, `timeout_at(when)`, `wait_for(aw, s)` | timeouts |
| `shield(aw)` | protect from outside cancellation |
| `sleep(s)`, `sleep(0)` | wait; yield control |
| `to_thread(f, *a)`, `loop.run_in_executor(ex, f, *a)` | blocking code |
| `Lock`, `Semaphore`, `BoundedSemaphore`, `Event`, `Condition`, `Barrier` | synchronization |
| `Queue`, `PriorityQueue`, `LifoQueue` | queues |
| `current_task()`, `all_tasks()` | introspection |
| `eager_task_factory` | tasks that run immediately until the first `await` (3.12+) |

## Internals

- **The event loop** keeps a queue of ready callbacks and asks the OS (`select`/`epoll`/IOCP) which sockets are ready. On each iteration it runs the ready callbacks to completion.
- A **Future** is a "the result will come later" object; a **Task** is a Future that runs a coroutine: it calls `coro.send(None)` up to the next `await` of an unfinished Future and subscribes to its completion.
- Coroutines are relatives of generators: under the hood `await` is a `yield from` over a Future ([07 · Iterators and generators](../07-iterators-and-generators/expert.en.md)).

```python
import asyncio


async def main() -> None:
    loop = asyncio.get_running_loop()
    print(type(loop).__name__)
    fut = loop.create_future()
    loop.call_later(0.05, fut.set_result, "set by a callback")
    print(await fut)
    task = asyncio.current_task()
    print(type(task).__name__, isinstance(task, asyncio.Future))


asyncio.run(main())
```

```text
ProactorEventLoop
set by a callback
Task True
```

On Windows the default loop is `ProactorEventLoop` (IOCP), on Linux and macOS — `SelectorEventLoop` (epoll/kqueue).

- **A switch happens only at an `await`** that actually suspends the task. `await asyncio.sleep(0)` is an explicit yield:

```python
import asyncio


async def worker(name: str) -> None:
    for i in range(2):
        print(f"{name}{i}", end=" ")
        await asyncio.sleep(0)                     # a suspension point: switch here


async def main() -> None:
    await asyncio.gather(worker("a"), worker("b"), worker("c"))
    print()


asyncio.run(main())
```

```text
a0 b0 c0 a1 b1 c1 
```

- **Eager tasks** (3.12+) run the coroutine synchronously until its first real suspension — if it finished right away (a cache), the task never reaches the scheduler:

```python
import asyncio


async def cached() -> str:
    return "from cache"                            # completes without suspending


async def main() -> None:
    loop = asyncio.get_running_loop()
    loop.set_task_factory(asyncio.eager_task_factory)   # 3.12+
    task = asyncio.create_task(cached())
    print("done before the first await:", task.done(), task.result())


asyncio.run(main())
```

```text
done before the first await: True from cache
```

- Python 3.14 added introspection of a running program: `python -m asyncio ps PID` and `python -m asyncio pstree PID` show the task tree.

## Gotchas

### Races without threads

```python
import asyncio

balance = 100


async def withdraw(amount: int) -> None:
    global balance
    if balance >= amount:
        await asyncio.sleep(0)                     # a switch between check and act
        balance -= amount


async def main() -> None:
    await asyncio.gather(withdraw(80), withdraw(80))
    print("balance:", balance)


asyncio.run(main())
```

```text
balance: -60
```

Both tasks checked the balance before anyone withdrew the money: there was an `await` between the check and the action. With a lock:

```python
import asyncio

balance = 100
lock = asyncio.Lock()


async def withdraw(amount: int) -> None:
    global balance
    async with lock:                               # check-and-act is atomic now
        if balance >= amount:
            await asyncio.sleep(0)
            balance -= amount


async def main() -> None:
    await asyncio.gather(withdraw(80), withdraw(80))
    print("balance:", balance)


asyncio.run(main())
```

```text
balance: 20
```

### A forgotten await

```python
import asyncio


async def save() -> None:
    print("saved")


async def main() -> None:
    save()                      # forgot await: nothing happens
    print("main finished")


asyncio.run(main())
```

```text
main finished
snippet.py:9: RuntimeWarning: coroutine 'save' was never awaited
  save()                      # forgot await: nothing happens
RuntimeWarning: Enable tracemalloc to get the object allocation traceback
```

### References to background tasks

```python
import asyncio

background: set[asyncio.Task] = set()


async def job(n: int) -> None:
    await asyncio.sleep(0.01)
    print("job", n, "done")


async def main() -> None:
    for n in range(2):
        task = asyncio.create_task(job(n))
        background.add(task)                       # keep a strong reference
        task.add_done_callback(background.discard)
    await asyncio.sleep(0.05)


asyncio.run(main())
```

```text
job 0 done
job 1 done
```

The event loop keeps only weak references to tasks. A task nobody refers to can be removed by the garbage collector mid-work. Keep references (a set + `add_done_callback`) or use a `TaskGroup`.

### Swallowed cancellation

```python
import asyncio


async def stubborn() -> str:
    try:
        await asyncio.sleep(10)
    except asyncio.CancelledError:
        return "swallowed"                         # cancellation is lost


async def main() -> None:
    try:
        async with asyncio.timeout(0.1):
            print("result:", await stubborn())
    except TimeoutError:
        print("timed out")
    print("no TimeoutError: the block finished as if nothing happened")


asyncio.run(main())
```

```text
result: swallowed
no TimeoutError: the block finished as if nothing happened
```

The timeout cancelled the task, but the coroutine caught `CancelledError` and returned a value — `asyncio.timeout` did not turn the cancellation into `TimeoutError`, and the code went on as if nothing had happened. `CancelledError` inherits from `BaseException` (since 3.8), so `except Exception` does not catch it, but an explicit `except CancelledError` without `raise` breaks cancellation and timeouts.

### Debug mode

```python
import asyncio
import logging
import time

logging.basicConfig(level=logging.WARNING, format="%(levelname)s %(message)s")


async def main() -> None:
    asyncio.get_running_loop().slow_callback_duration = 0.05
    time.sleep(0.1)                                # blocking call


asyncio.run(main(), debug=True)
```

```text
WARNING Executing <Task finished name='Task-1' coro=<main() done, defined at snippet.py:8> result=None created at .../Lib/asyncio/runners.py:110> took 0.10… seconds
```

In debug mode the loop logs callbacks and task steps that ran longer than `slow_callback_duration` (0.1 s by default) and warns about coroutines without `await`. The path and the time in the output are shortened.

### contextvars

```python
import asyncio
import contextvars

request_id = contextvars.ContextVar("request_id", default="-")


async def log(msg: str) -> None:
    await asyncio.sleep(0.01)
    print(f"[{request_id.get()}] {msg}")


async def handle(rid: str) -> None:
    request_id.set(rid)                            # each task has its own context copy
    await log("start")
    await log("end")


async def main() -> None:
    await asyncio.gather(handle("req-1"), handle("req-2"))
    print("outside:", request_id.get())


asyncio.run(main())
```

```text
[req-1] start
[req-2] start
[req-1] end
[req-2] end
outside: -
```

Each task gets a copy of the context when created, so `ContextVar` values do not mix between concurrent requests — this is how request ids in logs and transactions work.

## Trade-offs and alternatives

- **asyncio or threads**: asyncio scales to thousands of connections and makes switch points explicit; threads are simpler with third-party synchronous code.
- **"Coloured" functions**: async code infects callers — `async` spreads upwards. Mixing is easier with `to_thread` and separate sync/async APIs.
- **Libraries**: `anyio` and `trio` are alternatives with strict structured concurrency; `uvloop` is a faster event loop for Linux/macOS.
- **Free threading (free-threaded Python 3.13+)**: removes the GIL for threads but does not replace asyncio for a huge number of connections.

## Interview questions

<details><summary>1. How does concurrency differ from parallelism?</summary>

Concurrency — several tasks run interleaved, switching at waiting points (one thread, asyncio). Parallelism — simultaneously on several cores (processes, threads without the GIL). asyncio speeds up I/O, not computation.

→ [basics](basics.en.md#concurrency-without-threads)

</details>

<details><summary>2. What happens when an `async def` function is called?</summary>

A coroutine object is created, the body does not run. The event loop runs it: through `await`, `asyncio.run` or a task.

→ [basics](basics.en.md#coroutines)

</details>

<details><summary>3. How does `await coro` differ from `create_task(coro)`?</summary>

`await` runs the coroutine now and waits for the result; `create_task` schedules it concurrently with the current code and returns a task immediately.

→ [basics](basics.en.md#tasks)

</details>

<details><summary>4. Why is `time.sleep` in a coroutine a mistake?</summary>

It blocks the only thread, and the event loop cannot run other tasks. Use `await asyncio.sleep` or `asyncio.to_thread` for blocking code.

→ [basics](basics.en.md#blocking-calls)

</details>

<details><summary>5. Why is `TaskGroup` better than `gather`?</summary>

Structured concurrency: when one task fails, the others are cancelled, all errors are collected into an `ExceptionGroup`, tasks do not "leak" out of the block.

→ [advanced](advanced.en.md#taskgroup)

</details>

<details><summary>6. How do you limit the number of concurrent requests?</summary>

`asyncio.Semaphore(n)` and `async with sem:` around the request; for HTTP — also the client's connection pool limits.

→ [advanced](advanced.en.md#semaphore)

</details>

<details><summary>7. How does cancellation work?</summary>

`task.cancel()` raises `CancelledError` at the task's `await` point. The task may clean up, but must re-raise the exception.

→ [advanced](advanced.en.md#cancellation)

</details>

<details><summary>8. Why does `CancelledError` not inherit from `Exception`?</summary>

Since Python 3.8 it inherits from `BaseException` so that `except Exception` does not swallow cancellation by accident.

→ [expert](expert.en.md#swallowed-cancellation)

</details>

<details><summary>9. Are there races in asyncio?</summary>

Yes: an `await` can sit between a check and an action, and another task changes the state. Protection — `asyncio.Lock` or no `await` inside the critical section.

→ [expert](expert.en.md#races-without-threads)

</details>

<details><summary>10. Why keep a reference to a task from `create_task`?</summary>

The event loop holds only weak references; a task without a strong reference can be garbage collected before it finishes.

→ [expert](expert.en.md#references-to-background-tasks)

</details>

<details><summary>11. How do you find blocking code in an async application?</summary>

Debug mode (`asyncio.run(..., debug=True)` or `PYTHONASYNCIODEBUG=1`) logs callbacks that ran longer than `slow_callback_duration`.

→ [expert](expert.en.md#debug-mode)

</details>

<details><summary>12. How do you pass a "request context" without parameters?</summary>

`contextvars.ContextVar`: each task gets a copy of the context, values do not mix between tasks.

→ [expert](expert.en.md#contextvars)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: async/await](../../../csharp/modules/10-async-await/expert.en.md)
- [JavaScript: the event loop and concurrency](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md)

## Sources

- [asyncio: Event Loop](https://docs.python.org/3/library/asyncio-eventloop.html)
- [asyncio: Futures](https://docs.python.org/3/library/asyncio-future.html)
- [asyncio.create_task (keep references)](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: Debug mode](https://docs.python.org/3/library/asyncio-dev.html#debug-mode)
- [asyncio.eager_task_factory](https://docs.python.org/3/library/asyncio-task.html#asyncio.eager_task_factory)
- [contextvars: asyncio support](https://docs.python.org/3/library/contextvars.html#asyncio-support)
- [asyncio introspection (python -m asyncio ps)](https://docs.python.org/3/library/asyncio.html)
