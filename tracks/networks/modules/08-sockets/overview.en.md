---
title: "Socket programming"
lang: en
track: networks
kind: module
doc: overview
slug: 08-sockets
part: 1
levels: [1, 2, 3, 4]
tags: [networking, sockets, tcp, udp, selectors, asyncio, framing, timeouts, non-blocking-io]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Socket programming

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **socket** is the operating system's interface for exchanging data over a network: the application creates a socket, and the kernel handles [TCP](../03-tcp-and-udp/overview.en.md), buffers and sending packets. A server creates a socket, binds it to an address (`bind`), switches it to listening mode (`listen`) and accepts connections (`accept`); a client calls `connect`. Almost any network code — from an HTTP client to a database — is a layer over sockets.

## Key ideas

- TCP is a **stream of bytes without message boundaries**: one `send` can arrive in several pieces, and two can arrive as one. You must define the boundaries yourself (a length prefix, a delimiter).
- `recv` returns empty bytes when the peer has closed its side; this is the end of the stream, not an error.
- `send` and `recv` may process fewer bytes than requested; `sendall` and "read exactly N bytes" must be done in a loop.
- Blocking calls wait forever by default: you need **timeouts**.
- To serve many clients you use threads, multiplexing (`select`, `epoll`, the `selectors` module) or asynchronous I/O (`asyncio`).
- A socket's behavior is tuned with options (`SO_REUSEADDR`, `TCP_NODELAY`).
- Closing a socket with unread data resets the connection (RST) instead of ending it politely.

## Minimal example

```text
server:  socket → bind → listen → accept → recv/send → close
client:  socket → connect → send/recv → close
```

A working echo server with a client is in the [basics](basics.en.md).

## When to use and when not

- ✅ Your own protocols, learning and diagnostic tools, understanding what libraries hide.
- ❌ For HTTP, gRPC and the like use ready-made libraries: they take care of connection pools, TLS, timeouts and retries.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the socket lifecycle, an echo server, end of stream, half-close |
| [2. Advanced](advanced.en.md) | message boundaries, timeouts and errors, threads, `selectors`, `asyncio`, options |
| [3. Expert](expert.en.md) | API reference, kernel queues, gotchas (RST, EADDRINUSE, SIGPIPE), interview |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 08-sockets level 5` |
| 6. Tests | not generated yet — `/learn networks 08-sockets level 6` |

## Related materials

- Prerequisites: [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)
- Next: [real-time communication and RPC](../09-realtime-and-rpc/overview.en.md)
- In other tracks: [Python](../../../python/overview.en.md) (`asyncio`), [operating systems](../../../operating-systems/overview.en.md), [Linux](../../../linux/overview.en.md)
