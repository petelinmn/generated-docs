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
updated: 2026-12-28
---

# I/O and asynchrony: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [system calls](../01-os-structure/basics.en.md) · **Time:** ~1 h

## What this module is about

The threads from [module 02](../02-processes-and-threads/basics.en.md) easily block on slow I/O: a thread waits for the network and does nothing. The module explains how to serve many slow connections with few threads. By the end of the module the reader can:

- tell blocking and non-blocking I/O;
- estimate the number of simultaneous operations with Little's law;
- write a loop on a selector that serves many sockets with one thread.

## The model: a waiter and guests

A **blocking** call (`recv`) stops a thread until data arrives. The analogy is a waiter standing at one table waiting for an order. A **non-blocking** call at once says “no data” (`BlockingIOError`). Polling constantly like that is no good (the waiter running in circles) so there is a **selector** (system calls `epoll`, `kqueue`, `select`): a program registers the descriptors it is interested in and sleeps until any of them is ready. One waiter serves many tables while each order takes little time. **Little's law**: the number of simultaneous requests equals the arrival rate multiplied by the processing time: 1000 requests per second at 2 s each give 2000 simultaneous ones.

```mermaid
flowchart LR
  S1["socket 1"] --> SEL["selector: sleeps until something is ready"]
  S2["socket 2"] --> SEL
  S3["socket N"] --> SEL
  SEL -->|"ready list"| L["one thread handles ready sockets"]
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example uses only loopback (`127.0.0.1`) and runs with `python app.py`.

## Why it matters

A server spending a thread per slow connection soon hits memory and scheduler limits.

By Little's law the number of requests in service at once is the arrival rate per second multiplied by the waiting time:

| Requests per second | Waiting per request | Threads needed (one per request) |
|---|---|---|
| 1000 | 50 ms | 50 |
| 1000 | 2 s | 2000 |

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

## A scenario: one thread serves 200 connections

An echo server on a selector accepts 200 client connections over loopback and answers each of them with one thread. The threads of the program are counted at the end.

`app.py`:

```python
import selectors
import socket
import threading

CLIENTS = 200
selector = selectors.DefaultSelector()

server = socket.socket()
server.bind(("127.0.0.1", 0))              # port 0: the OS picks a free port
server.listen(CLIENTS)
server.setblocking(False)
selector.register(server, selectors.EVENT_READ, "accept")
port = server.getsockname()[1]

clients = [socket.create_connection(("127.0.0.1", port)) for _ in range(CLIENTS)]

accepted = echoed = 0
for client in clients:
    client.send(b"ping")

# one thread serves every connection: sleep in select() until some socket is ready
while echoed < CLIENTS:
    for key, _ in selector.select(timeout=1):
        if key.data == "accept":
            conn, _ = server.accept()
            conn.setblocking(False)
            selector.register(conn, selectors.EVENT_READ, "serve")
            accepted += 1
        else:
            data = key.fileobj.recv(100)
            if data:
                key.fileobj.send(data.upper())     # echo in upper case
                echoed += 1
            else:
                selector.unregister(key.fileobj)
                key.fileobj.close()

replies = {c.recv(10) for c in clients}
print("accepted:", accepted, "| echoed:", echoed, "| distinct replies:", replies)
print("threads in the program:", threading.active_count())
```

```text
accepted: 200 | echoed: 200 | distinct replies: {b'PING'}
threads in the program: 1
```

### Walkthrough

- Port 0 asks the OS to choose a free port: this way examples do not collide.
- The server registered sockets in the selector once and slept in `select()` until readiness: when a connection arrived it accepted it, when data arrived it answered. All 200 clients are served and each reply is `b'PING'`.
- The program has one thread (`threading.active_count()` is 1): a “thread per connection” model would need 200 threads and stacks.
- A selector fits while handling each event is short; a slow computation in a handler would delay all the others so heavy work goes to separate threads or processes.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| thousands of long connections, little work per event | a selector or async | a thread per connection |
| several slow requests to external services | threads | a selector: excessive |
| heavy computation per request | processes or a pool | a selector with computation in the handler |
| a protocol with messages | a buffer and splitting into messages | counting one `recv` as one message |
| detecting a close | an empty `recv` | ignoring an empty reply |

Comparison with analogues: A selector is the base of async runtimes: the `asyncio` event loop in [Python](../../../python/overview.en.md), the reactor in Node ([JavaScript](../../../javascript/overview.en.md)), the goroutine scheduler in [Go](../../../golang/overview.en.md), `async/await` in [C#](../../../csharp/modules/10-async-await/overview.en.md). The “thread per connection” model is simpler for code but limited by memory and switches ([scheduling](../03-cpu-scheduling/basics.en.md)). Network protocols and sockets are covered in detail in the [networks](../../../networks/overview.en.md) track.

## Try it yourself

1. How many threads does Little's law need for 500 requests per second if each takes 0.2 s?
2. What does an empty result of `recv` on a socket mean?
3. Why does a heavy computation inside a selector handler harm all connections?

<details>
<summary>Answers</summary>

1. 100 simultaneous requests: 500 × 0.2 (section “Why it matters”).
2. The peer closed the connection (section “Beginner mistakes”).
3. There is one thread: while it computes it does not return to `select()` and the other sockets wait (scenario).

</details>

## Summary

- A blocking call stops a thread; a non-blocking one reports the absence of data at once.
- A selector puts the program to sleep until any of the registered descriptors is ready.
- Little's law: concurrency = rate × time.
- One thread with a selector serves hundreds of connections if events are handled quickly.
- One `recv` is not one message: a protocol needs boundaries.

**Next:** how the OS isolates whole systems from each other, virtualization and containers, is in [module 10](../10-virtualization/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Networks](../../../networks/overview.en.md)

## Sources

- [Python: selectors](https://docs.python.org/3/library/selectors.html)
- [Python: socket](https://docs.python.org/3/library/socket.html)
