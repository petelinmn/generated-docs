---
title: "I/O and asynchrony"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 09-io-and-async
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# I/O and asynchrony

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

I/O is slow, so the main question is what to do while it runs. A blocking call puts the thread to sleep. Non-blocking calls with multiplexing (select, epoll) let one thread serve thousands of connections. io_uring and IOCP report completion of operations.

## Key ideas

- A blocking call is simple but occupies a thread.
- Multiplexing: wait on many descriptors at once.
- Readiness: "you can read". Completion: "it has been read".
- The event loop is built on these mechanisms.
- A TCP stream keeps no message boundaries.
- One blocking operation stalls the whole loop.

## Minimal example

```python
import selectors, socket

selector = selectors.DefaultSelector()
a, b = socket.socketpair()
b.setblocking(False)
selector.register(b, selectors.EVENT_READ, data="peer")

print(selector.select(timeout=0))              # nothing to read yet
a.send(b"ping")
for key, events in selector.select(timeout=1):
    print(key.data, key.fileobj.recv(100))
selector.close(); a.close(); b.close()
```

```text
[]
peer b'ping'
```

## When to use and when not

- ✅ Servers with many connections, proxies, chats.
- ✅ Understanding what happens under `async/await`.
- ❌ For a dozen requests ordinary threads suffice.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | blocking and non-blocking I/O |
| [2. Advanced](advanced.en.md) | multiplexing and the event loop |
| [3. Expert](expert.en.md) | epoll, io_uring, IOCP, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 09-io-and-async level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 09-io-and-async level 6` |

## Related materials

- Prerequisites: [02 · Processes and threads](../02-processes-and-threads/overview.en.md)
- Next: [10 · Virtualization and containers](../10-virtualization/overview.en.md)
- In languages: [asyncio](../../../python/modules/14-asyncio/overview.en.md), [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [08 · OS interfaces (Rust systems)](../../../rust-systems/modules/08-os-interfaces/overview.en.md)
