---
title: "I/O and asynchrony: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# I/O and asynchrony: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**`select` and `poll`** pass the whole descriptor list to the kernel on every call; **`epoll`** keeps the set in the kernel and returns only ready ones.

**io_uring:** two ring buffers shared with the kernel — a submission queue and a completion queue; a batch of operations can be submitted with one call.

```python
from collections import deque

submission, completion = deque(), deque()

def submit(*requests):
    submission.extend(requests)

def kernel_process():                       # one entry into the kernel handles a whole batch
    while submission:
        op, value = submission.popleft()
        completion.append((op, value * 2))

submit(("read", 1), ("read", 2), ("write", 3))
kernel_process()
print(list(completion))
```

```text
[('read', 2), ('read', 4), ('write', 6)]
```

**IOCP** on Windows is completion-based: the program starts an operation and is notified through a completion port. The default asyncio event loop on Windows (Proactor) uses it.

## Reference

| Mechanism | OS | Model | Waiting cost |
|---|---|---|---|
| `select` | everywhere | readiness | `O(n)`, descriptor limit |
| `poll` | POSIX | readiness | `O(n)` |
| `epoll` | Linux | readiness | by ready count |
| `kqueue` | BSD, macOS | readiness | by event count |
| IOCP | Windows | completion | by event count |
| io_uring | Linux | completion | batched rings |

| Server model | Pro | Con |
|---|---|---|
| process per connection | isolation | expensive |
| thread per connection | simple code | memory, switching |
| thread pool | bounded | queueing on long waits |
| event loop | scale | must never block |
| loop per core | scale and parallelism | harder shared state |

## Gotchas

### Blocking the loop

```python
import asyncio, time

async def ticker(log):
    for _ in range(3):
        log.append(time.perf_counter())
        await asyncio.sleep(0.01)

async def main(blocking):
    log = []
    async def work():
        await asyncio.sleep(0.005)
        if blocking:
            time.sleep(0.2)                        # freezes the whole loop
        else:
            await asyncio.to_thread(time.sleep, 0.2)
    await asyncio.gather(ticker(log), work())
    return max(b - a for a, b in zip(log, log[1:])) > 0.1

print(asyncio.run(main(True)), asyncio.run(main(False)))
```

```text
True False
```

### A stream without boundaries

```python
import socket

a, b = socket.socketpair()
a.sendall(b"HELLO")
a.sendall(b"WORLD")
first = b.recv(7)                      # a stream has no message boundaries
print(first, b.recv(100))
a.close(); b.close()
```

```text
b'HELLOWO' b'RLD'
```

### Edge-triggered requires draining

```python
def notifications(arrivals, reads_per_event, mode):
    buffered, events = 0, 0
    for amount in arrivals:
        buffered += amount
        if mode == "edge":
            events += 1                                   # only when new data arrives
            buffered -= min(buffered, reads_per_event)
        else:
            while buffered:                               # as long as data remains
                events += 1
                buffered -= min(buffered, reads_per_event)
    return events, buffered

print(notifications([10], 4, "level"), notifications([10], 4, "edge"))
```

```text
(3, 0) (1, 6)
```

In edge mode leftover data triggers no new notification: read until `EAGAIN`.

### A forgotten task

A task from `asyncio.create_task` with no stored reference may be garbage collected before finishing; keep references or use `TaskGroup`.

## Trade-offs and alternatives

- **Readiness or completion:** the former is simpler and traditional on Unix, the latter saves calls but requires buffers to stay alive.
- **async or threads:** scale versus the viral nature of async signatures.
- **Level or edge:** the former forgives, the latter reduces notifications.

## Interview questions

**1. Blocking vs non-blocking call?**

<details><summary>Answer</summary>

The first waits, the second returns "nothing yet" at once.

</details>

**2. Synchronous vs asynchronous?**

<details><summary>Answer</summary>

In asynchronous I/O the caller does not wait for completion and learns of it later.

</details>

**3. Why is `epoll` better than `select`?**

<details><summary>Answer</summary>

It does not pass and scan the whole set each time.

</details>

**4. What is C10k?**

<details><summary>Answer</summary>

The problem of serving ten thousand concurrent connections.

</details>

**5. How does an event loop work?**

<details><summary>Answer</summary>

It waits on a selector and runs the associated callbacks or coroutines.

</details>

**6. What is backpressure?**

<details><summary>Answer</summary>

Slowing the sender when the receiver is overloaded.

</details>

**7. Why io_uring?**

<details><summary>Answer</summary>

Fewer system calls and true asynchrony, including for files.

</details>

**8. Does async speed up computation?**

<details><summary>Answer</summary>

No, only waiting.

</details>

**9. What does an empty `recv` mean?**

<details><summary>Answer</summary>

The peer closed the connection.

</details>

**10. What is zero-copy?**

<details><summary>Answer</summary>

Moving data without copying through process buffers, for example `sendfile`.

</details>

## Cheat sheet

| Task | Tool |
|---|---|
| many sockets by hand | `selectors` |
| applications | `asyncio` |
| blocking call in async | `to_thread` |
| concurrency limit | `asyncio.Semaphore` |
| timeout | `asyncio.timeout` |

## Related materials

- [Interrupts and DMA](../../../computer-architecture/modules/07-virtual-memory/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux man-pages: epoll(7)](https://man7.org/linux/man-pages/man7/epoll.7.html)
- [Linux man-pages: io_uring(7)](https://man7.org/linux/man-pages/man7/io_uring.7.html)
- [Microsoft: I/O Completion Ports](https://learn.microsoft.com/en-us/windows/win32/fileio/i-o-completion-ports)
- [Python: asyncio — Platform Support](https://docs.python.org/3/library/asyncio-platforms.html)
