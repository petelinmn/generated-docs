---
title: "I/O and asynchrony: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 09-io-and-async
part: 3
tags: [computer-science, operating-systems, non-blocking-io, epoll, io-uring, iocp, event-loop]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# I/O and asynchrony: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## Why it matters

A server spending a thread per slow connection soon hits memory and scheduler limits.

```python
def threads_needed(requests_per_second, wait_seconds):
    return requests_per_second * wait_seconds        # Little's law: concurrency = rate x time

print(threads_needed(1000, 0.05), threads_needed(1000, 2.0))
```

```text
50.0 2000.0
```

## Non-blocking mode

Instead of waiting the call reports immediately that there is no data.

```python
import socket

a, b = socket.socketpair()
b.setblocking(False)
try:
    b.recv(10)
except BlockingIOError:
    print("would block")
a.send(b"x")
import select
select.select([b], [], [], 1)
print(b.recv(10))
a.close(); b.close()
```

```text
would block
b'x'
```

## Selector

Register interest and sleep until something becomes ready.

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

## Beginner mistakes

- ❌ Spinning over a non-blocking socket → ✅ wait with a selector.
- ❌ Treating one `recv` as one message → ✅ use framing.
- ❌ Ignoring an empty `recv` → ✅ it means the connection closed.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Networks](../../../networks/overview.en.md)

## Sources

- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: socket](https://docs.python.org/3/library/socket.html)
