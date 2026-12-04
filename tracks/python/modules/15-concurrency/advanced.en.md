---
title: "Threads and processes: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Threads and processes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Races and Lock

```python
import threading
import time

counter = 0


def increment(times: int) -> None:
    global counter
    for _ in range(times):
        value = counter
        time.sleep(0)               # a thread switch between read and write
        counter = value + 1


threads = [threading.Thread(target=increment, args=(1000,)) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("expected 4000, got", counter, "| lost updates:", counter < 4000)
```

```text
expected 4000, got 1238 | lost updates: True
```

Here `time.sleep(0)` only makes the switch between the read and the write guaranteed; in real code it happens less often, but it does happen. The protection is a lock around the whole "read — modify — write" operation:

```python
import threading
import time

counter = 0
lock = threading.Lock()


def increment(times: int) -> None:
    global counter
    for _ in range(times):
        with lock:                  # read-modify-write is atomic now
            value = counter
            time.sleep(0)
            counter = value + 1


threads = [threading.Thread(target=increment, args=(1000,)) for _ in range(4)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("expected 4000, got", counter)
```

```text
expected 4000, got 4000
```

| `threading` primitive | Purpose |
|---|---|
| `Lock` | mutual exclusion |
| `RLock` | re-acquirable by the same thread |
| `Semaphore(n)` | at most `n` threads |
| `Event` | a signal flag between threads |
| `Condition` | waiting for a condition with notification |
| `Barrier(n)` | wait until `n` threads reach a point |

## Queues

```python
import queue
import threading

tasks: queue.Queue[int | None] = queue.Queue(maxsize=5)
results: list[int] = []
results_lock = threading.Lock()


def worker() -> None:
    while (n := tasks.get()) is not None:       # None is the stop signal
        with results_lock:
            results.append(n * n)
        tasks.task_done()
    tasks.task_done()


workers = [threading.Thread(target=worker) for _ in range(3)]
for w in workers:
    w.start()
for n in range(10):
    tasks.put(n)
for _ in workers:
    tasks.put(None)
tasks.join()
print(sorted(results))
```

```text
[0, 1, 4, 9, 16, 25, 36, 49, 64, 81]
```

`queue.Queue` is thread-safe and gives backpressure (`maxsize`). Passing data through a queue is simpler and more reliable than sharing it under locks. `None` (or a special object) is the stop signal for workers.

## Event

```python
import threading
import time

stop = threading.Event()


def heartbeat() -> None:
    beats = 0
    while not stop.wait(timeout=0.05):          # sleeps, but wakes up on stop.set()
        beats += 1
    print("heartbeat stopped after", "several" if beats >= 2 else beats, "beats")


t = threading.Thread(target=heartbeat)
t.start()
time.sleep(0.2)
stop.set()
t.join()
```

```text
heartbeat stopped after several beats
```

`Event.wait(timeout)` is both a pause and a check of the stop flag — the thread reacts to `set()` immediately, not after a full `sleep`. This is how background threads are stopped correctly.

## thread-local

```python
import threading
from concurrent.futures import ThreadPoolExecutor

ctx = threading.local()                         # each thread sees its own attributes


def handle(request_id: int) -> str:
    ctx.request_id = request_id
    return f"thread handled {ctx.request_id}"


with ThreadPoolExecutor(max_workers=2) as pool:
    print(list(pool.map(handle, [1, 2, 3])))
```

```text
['thread handled 1', 'thread handled 2', 'thread handled 3']
```

`threading.local()` keeps values separately for each thread — for example, a DB connection per thread. In asyncio `contextvars` serve the same purpose.

## Errors and timeouts in pools

```python
from concurrent.futures import ThreadPoolExecutor, TimeoutError
import time


def parse(x: str) -> int:
    return int(x)


with ThreadPoolExecutor() as pool:
    results = pool.map(parse, ["1", "2", "x", "4"])
    try:
        for r in results:                       # the error surfaces when its result is reached
            print("got", r)
    except ValueError as e:
        print("ValueError:", e)

with ThreadPoolExecutor() as pool:
    slow = pool.submit(time.sleep, 1)
    try:
        slow.result(timeout=0.1)
    except TimeoutError:
        print("result() timed out; cancel ->", slow.cancel())
```

```text
got 1
got 2
ValueError: invalid literal for int() with base 10: 'x'
result() timed out; cancel -> False
```

`map` raises the exception when iteration reaches the failed item; the results before it have already been received. `result(timeout=)` limits the wait but does not stop a task already running: `cancel()` cancels only tasks that have not started.

## map and chunksize

```python
import time
from concurrent.futures import ProcessPoolExecutor


def tiny(x: int) -> int:
    return x + 1


if __name__ == "__main__":
    data = range(20_000)
    with ProcessPoolExecutor(max_workers=4) as pool:
        start = time.perf_counter()
        list(pool.map(tiny, data))                     # chunksize=1: a round trip per item
        one = time.perf_counter() - start
        start = time.perf_counter()
        list(pool.map(tiny, data, chunksize=2_000))    # far fewer round trips
        big = time.perf_counter() - start
    print("chunksize=2000 faster:", big < one)
```

```text
chunksize=2000 faster: True
```

For a process pool every item means serialization and a transfer between processes. `chunksize` sends items in batches and sharply reduces the overhead on tiny tasks.

## What can be passed to a process

```python
from concurrent.futures import ProcessPoolExecutor

if __name__ == "__main__":
    with ProcessPoolExecutor() as pool:
        try:
            print(list(pool.map(lambda x: x * 2, [1, 2])))
        except Exception as e:
            print(type(e).__name__ + ":", str(e).split(" at 0x")[0])
```

```text
PicklingError: Can't pickle <function <lambda>
```

Arguments, functions and results are passed with `pickle`. Functions must be reachable by name at module level; large data is better not passed but read inside the process (a file, shared memory).

## Sharing data between processes

```python
from multiprocessing import Manager, Pool, Process, Value


def add(total, numbers) -> None:
    for n in numbers:
        with total.get_lock():                 # a shared integer with its own lock
            total.value += n


def collect(args) -> None:
    store, key = args
    store[key] = key * key                     # a dict proxy living in a manager process


if __name__ == "__main__":
    total = Value("i", 0)                      # passed to Process at creation
    procs = [Process(target=add, args=(total, range(i, 101, 4))) for i in range(1, 5)]
    for p in procs:
        p.start()
    for p in procs:
        p.join()
    print("Value:", total.value)

    with Manager() as manager:
        store = manager.dict()
        with Pool(4) as pool:
            pool.map(collect, [(store, k) for k in range(5)])
        print("Manager dict:", dict(sorted(store.items())))
```

```text
Value: 5050
Manager dict: {0: 0, 1: 1, 2: 4, 3: 9, 4: 16}
```

| Tool | Purpose |
|---|---|
| `multiprocessing.Queue`, `Pipe` | passing messages |
| `Value`, `Array` | shared primitives in shared memory (with a lock) |
| `shared_memory.SharedMemory` | a shared byte buffer (for example, for a NumPy array) |
| `Manager()` | proxy objects (`dict`, `list`) in a separate process — convenient but slow |

## Best practices

- Pools (`concurrent.futures`) instead of manual threads and processes.
- Minimal shared mutable state; exchange through queues.
- Locks with `with`, short, in one order.
- For processes — large tasks and `chunksize`, functions at module level.
- A correct shutdown: an `Event`, a signal in the queue, `shutdown(wait=True)`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [C#: synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Linux: processes](../../../linux/overview.en.md)

## Sources

- [threading: Lock Objects](https://docs.python.org/3/library/threading.html#lock-objects)
- [queue](https://docs.python.org/3/library/queue.html)
- [concurrent.futures: Executor.map](https://docs.python.org/3/library/concurrent.futures.html#concurrent.futures.Executor.map)
- [multiprocessing: Sharing state between processes](https://docs.python.org/3/library/multiprocessing.html#sharing-state-between-processes)
- [multiprocessing.shared_memory](https://docs.python.org/3/library/multiprocessing.shared_memory.html)
- [multiprocessing: Programming guidelines](https://docs.python.org/3/library/multiprocessing.html#programming-guidelines)
