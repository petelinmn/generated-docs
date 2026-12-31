---
title: "11 · WebSocket and streams"
lang: en
track: fastapi
kind: module
doc: overview
slug: 11-websockets-and-streaming
part: 3
levels: [1, 2, 3, 4]
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · WebSocket and streams

🌐 [Русский](overview.ru.md) · **English**

> SSE is a one-way stream of events from the server over ordinary HTTP. WebSocket is a permanent two-way channel. Both need a login, a limit for slow clients and a plan for a break.

## In short

The module shows the status of an order through SSE, a chat over WebSocket, resuming after a break, a one-time ticket for the login and a queue that does not let a slow client stop the others.

## Key ideas

- If only the server speaks, SSE is enough.
- A browser reconnects SSE by itself and reports the last event number.
- WebSocket does not check the origin of a page: your code does.
- Broadcasting must not wait for the slowest.
- The list of connections lives in one process; a broker is needed between processes.

## Minimal example

```python
import asyncio
from collections.abc import AsyncIterable

from fastapi import FastAPI
from fastapi.sse import EventSourceResponse
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Step(BaseModel):
    order: int
    status: str


@app.get("/orders/{number}/progress", response_class=EventSourceResponse)
async def progress(number: int) -> AsyncIterable[Step]:
    for status in ("accepted", "packed", "sent"):
        yield Step(order=number, status=status)
        await asyncio.sleep(0.05)  # stands for waiting for the next event


if __name__ == "__main__":
    with TestClient(app).stream("GET", "/orders/17/progress") as response:
        print(response.headers["content-type"])
        for line in response.iter_lines():
            print(repr(line))
```

## When to use it and when not

| Task | Choice |
|---|---|
| the status of an order, notifications, a language model's answer | SSE |
| a chat, joint editing, a game | WebSocket |
| data changes once a minute | ordinary polling |
| exporting a million rows | a JSON Lines stream |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | server-sent events (SSE) and a chat over WebSocket |
| [2. Advanced](advanced.en.md) | resuming after a break, a login, a slow client |
| [3. Expert](expert.en.md) | several processes, a proxy, JSON Lines, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 11-websockets-and-streaming level 5` |
| 6. Tests | not created yet — `/learn fastapi 11-websockets-and-streaming level 6` |

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Authentication and authorization](../08-security/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
- [Redis Pub/Sub and streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md)
- [10 · WebSocket and streaming responses (Go web)](../../../go-web/modules/10-realtime/overview.en.md)
