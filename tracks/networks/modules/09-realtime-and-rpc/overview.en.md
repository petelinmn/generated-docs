---
title: "Real-time communication and RPC"
lang: en
track: networks
kind: module
doc: overview
slug: 09-realtime-and-rpc
part: 2
levels: [1, 2, 3, 4]
tags: [networking, websocket, server-sent-events, rpc, grpc, protobuf, long-polling, framing, real-time]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Real-time communication and RPC

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Ordinary [HTTP](../05-http/overview.en.md) works as "request — response": the server never sends anything on its own. Chats, quotes and notifications need ways for the server to send data first. There are three: **long polling**, **Server-Sent Events** (SSE, a server-to-client event stream over HTTP) and **WebSocket** (a two-way channel after an "upgrade" of an HTTP connection). A separate task is calling functions on another machine as if they were local: **RPC** (remote procedure call), best known as gRPC over [HTTP/2](../07-http2-http3/overview.en.md) and Protocol Buffers.

## Key ideas

- Polling and long polling need no new protocols, but they waste connections and add latency.
- SSE is a one-way text stream `text/event-stream`: simple, with automatic reconnection and `Last-Event-ID`.
- WebSocket starts with an HTTP `Upgrade` request, then the connection switches to its own **frames**; client frames are masked.
- All three work on top of [TCP](../03-tcp-and-udp/overview.en.md), so [framing](../08-sockets/advanced.en.md) and timeouts matter again.
- RPC hides the network behind a function call, but errors, timeouts and retries do not go away.
- gRPC: Protocol Buffers messages with a length prefix, streams on top of HTTP/2, deadlines and status codes.
- For requests answered by `id`, one connection can carry many calls at once (multiplexing).

## Minimal example

The server's reply to a WebSocket upgrade request is computed from the client's key:

```python
import base64
import hashlib

GUID = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11"      # constant from RFC 6455


def accept_key(client_key):
    digest = hashlib.sha1((client_key + GUID).encode("ascii")).digest()
    return base64.b64encode(digest).decode("ascii")


# the example key from RFC 6455, section 1.3
key = "dGhlIHNhbXBsZSBub25jZQ=="
print(accept_key(key))
print(accept_key(key) == "s3pPLMBiTxaQ9kYGzzhZRbK+xOo=")
```

```text
s3pPLMBiTxaQ9kYGzzhZRbK+xOo=
True
```

## When to use and when not

- ✅ SSE: feeds, job progress, notifications, when the client only listens.
- ✅ WebSocket: chats, games, collaborative editing — two-way exchange with low latency.
- ✅ gRPC: communication between internal services with a clear contract.
- ❌ If data changes once a minute, ordinary polling is enough.
- ❌ gRPC does not work directly from a browser without a proxy (gRPC-Web).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | ways for the server to write first, WebSocket: handshake and frames, SSE |
| [2. Advanced](advanced.en.md) | control frames and fragmentation, reconnection, RPC: framing, Protocol Buffers, multiplexing |
| [3. Expert](expert.en.md) | reference, gotchas (mask, UTF-8, negative numbers in varint), interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 09-realtime-and-rpc level 5` |
| 6. Tests | not generated yet — `/learn networks 09-realtime-and-rpc level 6` |

## Related materials

- Prerequisites: [HTTP](../05-http/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md), [socket programming](../08-sockets/overview.en.md)
- Next: [congestion control](../10-congestion-control/overview.en.md) and the other modules of the [track](../../overview.en.md) roadmap
- In other tracks: [Python](../../../python/overview.en.md) (`asyncio`), [Linux](../../../linux/overview.en.md)
- [11 · WebSocket and streams (FastAPI)](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
- [10 · WebSocket and streaming responses (Go web)](../../../go-web/modules/10-realtime/overview.en.md)
- In API design: [REST API · Events and webhooks](../../../rest/modules/13-events-and-webhooks/overview.en.md)
