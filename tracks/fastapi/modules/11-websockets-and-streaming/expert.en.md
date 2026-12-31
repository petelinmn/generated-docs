---
title: "11 · WebSocket and streams: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · WebSocket and streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## A stream of data

A generator without a `response_class` gives **JSON Lines**: an object per line. A client processes the lines as they come, the server does not keep the whole list in memory:

```python
from collections.abc import Iterable

from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Order(BaseModel):
    id: int
    total: int


@app.get("/export")
def export() -> Iterable[Order]:
    for number in range(1, 4):  # in a project: rows of a server-side cursor
        yield Order(id=number, total=number * 100)


response = TestClient(app).get("/export")
print(response.headers["content-type"])
print(response.text)
```

```text
application/jsonl
{"id":1,"total":100}
{"id":2,"total":200}
{"id":3,"total":300}
```

An error in the middle of a stream does not become a `500` any more: the status is sent. The client sees a broken response, so the end is marked with an explicit last line.

## Several processes

The dictionary of connections is visible to one process. A customer on the first does not get a message published on the second. Processes are linked through [Redis Pub/Sub or Streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md): each is subscribed and broadcasts to its own.

## A proxy and limits

| What | Why |
|---|---|
| switch buffering off (`X-Accel-Buffering: no`) | otherwise nginx accumulates SSE events |
| `proxy_read_timeout` longer than the pause between events | a silent connection is closed |
| a periodic comment event or a ping | keeps the connection and finds dead ones |
| `Upgrade`, `Connection` for WebSocket | a proxy does not pass them by itself |
| HTTP/2 for SSE | in HTTP/1.1 a browser opens at most 6 connections per domain |

Uvicorn itself sends a WebSocket ping every 20 seconds (`--ws-ping-interval`) and limits a message to 16 MB (`--ws-max-size`): reduce it.

> ⚠️ Verify: behaviour behind nginx and work through Redis were not run in the module.

## Gotchas

- A dependency with `yield` lives as long as the stream: a database session is busy for hours. Take it inside the loop for a short time.
- A token in WebSocket is checked once: rights taken away are valid until closing. Check periodically.
- Two tasks must not call `receive` of one connection at the same time.
- At a release all connections close at once, and clients return simultaneously: the pause before reconnecting must be random.
- `BaseHTTPMiddleware` hinders streams and cancellation; pure ASGI middleware is written for them.
- `EventSource` knows only `GET` and does not set headers: the login is by a cookie.

## Interview questions

<details>
<summary>SSE or WebSocket?</summary>


SSE if only the server speaks; WebSocket if both directions are needed.


</details>

<details>
<summary>How does SSE resume after a break?</summary>


By `Last-Event-ID` and a journal of events.


</details>

<details>
<summary>Does CORS act on WebSocket?</summary>


No, the server checks `Origin`.


</details>

<details>
<summary>How to pass a token?</summary>


With a one-time ticket, a cookie or the first message.


</details>

<details>
<summary>What is backpressure?</summary>


A signal to the sender that the receiver cannot keep up: a limited queue.


</details>

<details>
<summary>How to broadcast with several processes?</summary>


Through a broker to which every process is subscribed.


</details>

<details>
<summary>What to do with a dead connection?</summary>


A ping and a limit of waiting for the reply.


</details>

<details>
<summary>Why can the status of a response not be changed in the middle of a stream?</summary>


The headers are already sent.


</details>

<details>
<summary>Does WebSocket guarantee delivery?</summary>


The order within a connection, yes; after a break you have to resend the lost part yourself.


</details>

<details>
<summary>How many connections can a server hold?</summary>


Memory, file descriptor limits and the work per message determine it: measure.


</details>

## Code review checklist

- `Origin` and the login are checked.
- Queues are limited, the policy is chosen.
- A connection is removed in `finally`.
- What was lost can be read later.
- A database session is not held in a stream.

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Authentication and authorization](../08-security/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
- [Redis Pub/Sub and streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md)

## Sources

- [FastAPI: stream JSON Lines](https://fastapi.tiangolo.com/tutorial/stream-json-lines/)
- [Uvicorn: settings](https://www.uvicorn.org/settings/)
