---
title: "11 · WebSocket and streams: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · WebSocket and streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [asynchrony](../06-async-and-concurrency/basics.en.md), [the first API](../01-first-api/basics.en.md) · **Time:** ~1 h

## What this module is about

A customer of the "Tea Stall" refreshes the page every five seconds: has the order been sent? And they also want to ask the seller. Ordinary HTTP only answers a question. By the end of the module the reader can:

- send events without a question;
- hold a two-way conversation.

## Model: a radio and a telephone

**Server-Sent Events** (SSE) are a radio: the station speaks, the listener listens; if the signal is lost, the receiver tunes in by itself. **WebSocket** is a telephone: both speak, but both hold the line, and after a break one has to call again oneself.

```mermaid
sequenceDiagram
  participant B as browser
  participant S as server
  Note over B,S: SSE
  B->>S: GET /progress
  S-->>B: data: accepted
  S-->>B: data: sent
  Note over B,S: WebSocket
  B->>S: upgrade
  B->>S: question
  S->>B: answer
```

## Setup

```bash
python -m pip install "fastapi[standard]" httpx
```

## Server events

The file `sse.py`:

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

Walkthrough:

- The handler became a **generator**: every `yield` sends an event at once, the response does not accumulate.
- `response_class=EventSourceResponse` switches the SSE format on (FastAPI 0.135 and newer): a `data:` line with JSON and an empty line at the end of an event.
- The annotation `AsyncIterable[Step]` validates every event and gets into the documentation.

Three lines are enough in a browser:

```javascript
const source = new EventSource("/orders/17/progress");
source.onmessage = (event) => console.log(JSON.parse(event.data));
source.onerror = () => console.log("reconnecting"); // the browser does it itself
```

## A chat

The file `chat.py`:

```python
from fastapi import FastAPI, WebSocket, WebSocketDisconnect
from fastapi.testclient import TestClient

app = FastAPI()
online: dict[str, WebSocket] = {}


@app.websocket("/chat/{name}")
async def chat(socket: WebSocket, name: str):
    await socket.accept()
    online[name] = socket
    try:
        while True:
            message = await socket.receive_json()
            for other in online.values():
                await other.send_json({"from": name, "text": message["text"]})
    except WebSocketDisconnect:
        print(name, "left")
    finally:
        del online[name]


if __name__ == "__main__":
    with TestClient(app) as client:
        with client.websocket_connect("/chat/seller") as seller:
            with client.websocket_connect("/chat/anna") as anna:
                anna.send_json({"text": "Is Sencha in stock?"})
                print("seller sees:", seller.receive_json())
                seller.send_json({"text": "Yes, 5 packs"})
                print("anna sees:", anna.receive_json(), anna.receive_json())
```

```bash
python chat.py
```

```text
seller sees: {'from': 'anna', 'text': 'Is Sencha in stock?'}
anna sees: {'from': 'anna', 'text': 'Is Sencha in stock?'} {'from': 'seller', 'text': 'Yes, 5 packs'}
anna left
seller left
```

Walkthrough:

- `accept()` finishes the handshake. Before it a connection can be rejected.
- The loop lives while the connection is open. The other party's leaving comes as the exception `WebSocketDisconnect`.
- `finally` removes the connection from the list. Without it broadcasting would write to closed ones.
- Anna saw her own message too: broadcasting goes to everyone.

## When to use

| Criterion | Polling | SSE | WebSocket |
|---|---|---|---|
| direction | request and response | server → client | both |
| reconnecting | not needed | by itself | by hand |
| ordinary HTTP, a proxy | yes | yes | support is needed |
| binary data | yes | no | yes |

## Try it yourself

<details>
<summary>Remove `finally`. What happens after Anna leaves, when the seller writes?</summary>


Sending to a closed connection gives an exception, and the seller's loop breaks.


</details>

<details>
<summary>Close the tab in the middle of SSE. What happens on the server?</summary>


FastAPI cancels the generator at the nearest `await`: the code in `finally` runs, and the resources are freed.


</details>

## Beginner mistakes

- ❌ WebSocket for the sake of notifications → ✅ SSE is simpler.
- ❌ `time.sleep` in an asynchronous generator → ✅ `asyncio.sleep`.
- ❌ Connections without `finally` → ✅ always clean up.

## Summary

- SSE is a stream of events through `yield`.
- WebSocket is a loop of receiving and sending.
- A broken connection is an ordinary event and not an accident.

**Next:** what happens beneath these functions: [module 12](../12-asgi-internals/overview.en.md).

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Authentication and authorization](../08-security/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
- [Redis Pub/Sub and streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md)

## Sources

- [FastAPI: server-sent events](https://fastapi.tiangolo.com/tutorial/server-sent-events/)
- [FastAPI: WebSockets](https://fastapi.tiangolo.com/advanced/websockets/)
