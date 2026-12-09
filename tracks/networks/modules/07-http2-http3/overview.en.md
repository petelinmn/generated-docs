---
title: "HTTP/2, HTTP/3 and QUIC"
lang: en
track: networks
kind: module
doc: overview
slug: 07-http2-http3
part: 1
levels: [1, 2, 3, 4]
tags: [networking, http2, http3, quic, hpack, multiplexing, head-of-line-blocking, udp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP/2, HTTP/3 and QUIC

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

[HTTP/1.1](../05-http/overview.en.md) handles requests one at a time per connection, so a page with dozens of resources opens many connections. **HTTP/2** carries requests and responses as **frames** of different **streams** in one TCP connection (multiplexing) and compresses headers (HPACK). But the loss of one TCP segment delays all streams. **HTTP/3** moves the same ideas onto **QUIC** — a protocol over UDP with TLS 1.3 built in, where streams are independent.

## Key ideas

- The semantics (methods, statuses, headers) are the same in all HTTP versions; only the way of transmission changes.
- HTTP/2 is binary: every frame begins with a 9-byte header (length, type, flags, stream number).
- Many requests flow interleaved in one connection; a slow response does not block the others at the HTTP level.
- **HPACK** compresses headers using a table shared by both sides: a repeated header takes one byte.
- In HTTP/2 over TCP head-of-line blocking remains at the transport: the loss of one packet stops all streams.
- **QUIC** gives independent streams, encryption by default, fast connection setup (1-RTT, 0-RTT on resumption) and connection migration when the network changes.
- The client learns about HTTP/3 support from the `Alt-Svc` header and falls back to HTTP/2 or HTTP/1.1 if UDP does not get through.

## Minimal example

```text
HTTP/1.1:  GET /a ──▶ ◀── response a      GET /b ──▶ ◀── response b      (one after another)
HTTP/2:    stream 1: GET /a ─┐
           stream 3: GET /b ─┴─▶ frames interleaved ◀─ frames of responses a and b
```

Working examples with frames, header compression and a blocking model are in the [basics](basics.en.md).

## When to use and when not

- ✅ HTTP/2 — almost always for websites and APIs over HTTPS; HTTP/3 — for mobile and unstable networks where loss and network changes matter.
- ❌ HTTP/3 may not get through networks that cut UDP; do not rely on it as the only option. Server push in HTTP/2 is practically unused.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | problems of HTTP/1.1, HTTP/2 frames and streams, HPACK, the idea of HTTP/3 |
| [2. Advanced](advanced.en.md) | flow control, head-of-line blocking, QUIC: packets, variable-length integers, migration |
| [3. Expert](expert.en.md) | reference of frames and packets, internals, gotchas, interview |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 07-http2-http3 level 5` |
| 6. Tests | not generated yet — `/learn networks 07-http2-http3 level 6` |

## Related materials

- Prerequisites: [HTTP](../05-http/overview.en.md), [TLS and certificates](../06-tls/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md)
- Next: [socket programming](../08-sockets/overview.en.md), [real-time communication and RPC](../09-realtime-and-rpc/overview.en.md) and the other modules of the roadmap
- In other tracks: [system design](../../../system-design/overview.en.md)
