---
title: "10 · WebSocket and streaming responses: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 10-realtime
part: 3
tags: [go, sse, websocket, streaming, realtime]
versions: "Go 1.27, coder/websocket 1.8"
status: draft
updated: 2026-12-31
---

# 10 · WebSocket and streaming responses: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## SSE fields

| Field | Meaning |
|---|---|
| `data:` | text; several lines are several `data:` |
| `event:` | the name of an event, `message` by default |
| `id:` | a number, comes back in `Last-Event-ID` |
| `retry:` | a pause before reconnecting, ms |
| `:` | a comment |

A line break inside the data breaks the format: send JSON. The code 204 tells a browser not to connect any more.

## How WebSocket works

- A `GET` request with `Upgrade: websocket`, the answer 101, then the connection leaves HTTP (`Hijack`).
- Messages consist of frames; frames from a browser are masked.
- Service frames: `ping`, `pong`, `close` with a code and a reason.
- `coder/websocket` answers a `ping` only while somebody is reading. If there is nothing to read, use `CloseRead`.
- The compression `permessage-deflate` saves traffic and spends memory on every connection.

| Close code | Reason |
|---|---|
| 1000 | a normal end |
| 1001 | the server is going away, the page is closed |
| 1006 | a break without a `close` frame |
| 1008 | rules are violated |
| 1009 | the message is too big |
| 1011 | a server error |

## Authentication

A browser adds `Authorization` neither to `EventSource` nor to `WebSocket`. The options: a cookie with an `Origin` check; a one-time ticket received with an ordinary request and passed in the address; a first message with a token. A permanent token in an address gets into logs. Rights are checked during the connection too: the session might have expired.

## Gotchas

- HTTP/1.1: a browser keeps no more than six connections per address, and SSE in six tabs takes them all. HTTP/2 removes the limit.
- A proxy accumulates the answer: for nginx use `X-Accel-Buffering: no`.
- `Shutdown` does not close WebSockets: the connection no longer belongs to the HTTP server.
- `http.TimeoutHandler` does not support streams.
- A thousand connections is memory, descriptors and timers and not the processor.
- Mass reconnection after a restart: add a random pause.

## Interview questions

<details>
<summary>SSE or WebSocket?</summary>


SSE if the server speaks; WebSocket if a frequent two-way stream is needed.


</details>

<details>
<summary>What is `Flush` for?</summary>


To send the buffer without waiting for the end of the answer.


</details>

<details>
<summary>How does a server learn that a client has left?</summary>


From `r.Context()` or a write error; without traffic, from a `ping`.


</details>

<details>
<summary>What do you do with a slow client?</summary>


A bounded queue: skip, merge or disconnect.


</details>

<details>
<summary>Does CORS apply to WebSocket?</summary>


No; the server checks `Origin` itself.


</details>

<details>
<summary>How do you not lose events on a break?</summary>


Numbers, a log of the latest events and `Last-Event-ID`.


</details>

<details>
<summary>How do you scale to several copies?</summary>


A common publishing channel; binding a client to a copy is not needed.


</details>

<details>
<summary>Why does one goroutine write?</summary>


The order of messages and one owner of the connection.


</details>

<details>
<summary>How do you get along with `WriteTimeout`?</summary>


Extend the deadline through `ResponseController`.


</details>

<details>
<summary>How do you pass a token?</summary>


A cookie, a one-time ticket or a first message.


</details>

## Code review checklist

- A subscription is always deleted.
- Queues are bounded, the behaviour on overflow is chosen.
- There is a write deadline and a `ping`.
- `Origin` and rights are checked.
- The size of incoming messages is limited.
- It is described what a client does after a break.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [WebSocket and streams in FastAPI](../../../fastapi/modules/11-websockets-and-streaming/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)

## Sources

- [RFC 6455: WebSocket](https://www.rfc-editor.org/rfc/rfc6455)
- [EventSource: connection limit](https://developer.mozilla.org/en-US/docs/Web/API/EventSource)
