---
title: "11 · WebSocket and streams: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · WebSocket and streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [the login](../08-security/basics.en.md) · **Time:** ~1 h

## Resuming after a break

If an event has an `id`, on reconnecting the browser sends the last number received in the header `Last-Event-ID`:

```python
from collections.abc import Iterable
from typing import Annotated

from fastapi import FastAPI, Header
from fastapi.sse import EventSourceResponse, ServerSentEvent
from fastapi.testclient import TestClient

app = FastAPI()
JOURNAL = ["accepted", "packed", "sent"]


@app.get("/events", response_class=EventSourceResponse)
def events(last_event_id: Annotated[int, Header()] = 0) -> Iterable[ServerSentEvent]:
    for number, status in enumerate(JOURNAL, start=1):
        if number > last_event_id:
            yield ServerSentEvent(data=status, id=str(number), event="status", retry=3000)


client = TestClient(app)
text = client.get("/events", headers={"Last-Event-ID": "2"}).text
print(text)
```

```bash
python resume.py
```

```text
event: status
data: "sent"
id: 3
retry: 3000
```

Only what was missed is sent. For this the events must be **stored**: in a table or a Redis stream. `retry` gives the pause before reconnecting in milliseconds.

## A login over WebSocket

A browser does not let one set the `Authorization` header for WebSocket, and the CORS policy does not act on it: any page may open a connection, and the cookies are attached by themselves.

```python
from typing import Annotated

from fastapi import Depends, FastAPI, Query, WebSocket, WebSocketException, status
from fastapi.testclient import TestClient
from starlette.websockets import WebSocketDisconnect

app = FastAPI()
TICKETS = {"one-time-7f3a": "anna"}
ORIGINS = {"https://shop.example"}


def visitor(socket: WebSocket, ticket: Annotated[str, Query()] = "") -> str:
    if socket.headers.get("origin") not in ORIGINS:
        raise WebSocketException(status.WS_1008_POLICY_VIOLATION, "foreign page")
    name = TICKETS.pop(ticket, None)  # works once
    if name is None:
        raise WebSocketException(status.WS_1008_POLICY_VIOLATION, "bad ticket")
    return name


@app.websocket("/chat")
async def chat(socket: WebSocket, name: Annotated[str, Depends(visitor)]):
    await socket.accept()
    await socket.send_text(f"hello, {name}")
    await socket.close()


client = TestClient(app)
ours = {"origin": "https://shop.example"}
for title, ticket, headers in (
    ("foreign page", "one-time-7f3a", {"origin": "https://evil.example"}),
    ("our page", "one-time-7f3a", ours),
    ("the same ticket", "one-time-7f3a", ours),
):
    try:
        with client.websocket_connect(f"/chat?ticket={ticket}", headers=headers) as socket:
            print(f"{title}: {socket.receive_text()}")
    except WebSocketDisconnect as error:
        print(f"{title}: closed, {error.code} {error.reason}")
```

```bash
python login.py
```

```text
foreign page: closed, 1008 foreign page
our page: hello, anna
the same ticket: closed, 1008 bad ticket
```

- `Origin` is checked by hand: the foreign page is rejected.
- A **one-time ticket** is received with an ordinary protected request and exchanged for a connection. A long-lived token in an address is dangerous: addresses get into logs.
- A `WebSocketException` before `accept()` rejects the handshake. The code 1008 is "policy violation". A real server answers `403` in this case, and the page sees only a failed connection.

## A slow client

Broadcasting in a loop of `await socket.send_json(...)` goes in turn: a phone in the underground delays everyone. The solution is a queue for each:

```python
import asyncio


class Room:
    """Every listener has a queue of its own, and the queue is limited."""

    def __init__(self, limit=3):
        self.limit = limit
        self.queues = {}

    def join(self, name):
        self.queues[name] = asyncio.Queue(self.limit)

    def publish(self, message):  # never waits for anyone
        for name, queue in list(self.queues.items()):
            try:
                queue.put_nowait(message)
            except asyncio.QueueFull:
                print(f"{name} is too slow, disconnect")
                del self.queues[name]


async def listen(room, name, pause, seen):
    queue = room.queues[name]
    while True:
        seen.append(await queue.get())  # in a project: await socket.send_json(...)
        await asyncio.sleep(pause)


async def main():
    room, seen = Room(), {"fast": [], "slow": []}
    for name, pause in (("fast", 0), ("slow", 10)):
        room.join(name)
        asyncio.create_task(listen(room, name, pause, seen[name]))
    for number in range(1, 9):
        room.publish(number)
        await asyncio.sleep(0.01)
    print("fast got", seen["fast"])
    print("slow got", seen["slow"])


asyncio.run(main())
```

```text
slow is too slow, disconnect
fast got [1, 2, 3, 4, 5, 6, 7, 8]
slow got [1]
```

Publishing waits for no one, and the lagging one is disconnected: it reconnects and reads the rest of the journal. Without a limit the queue would grow until memory ends. Other policies are to throw the old away or keep only the last value.

## Related materials

- [Asynchrony and concurrency](../06-async-and-concurrency/overview.en.md)
- [Authentication and authorization](../08-security/overview.en.md)
- [Realtime and RPC](../../../networks/modules/09-realtime-and-rpc/overview.en.md)
- [Redis Pub/Sub and streams](../../../redis/modules/08-pubsub-and-streams/overview.en.md)

## Sources

- [HTML: server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [Starlette: WebSockets](https://www.starlette.io/websockets/)
