---
title: "Exercises: 11 · WebSocket and streams"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 11-websockets-and-streaming
part: 3
tags: [fastapi, websocket, server-sent-events, streaming, backpressure]
versions: "FastAPI 0.170, websockets 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 11 · WebSocket and streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A private message

**Task:** if a message has the field `to`, send it only to the addressee and the sender.

<details>
<summary>Solution</summary>


```python
targets = online if "to" not in message else {n: online[n] for n in (name, message["to"]) if n in online}
for other in list(targets.values()):
    await other.send_json({"from": name, "text": message["text"]})
```

`list(...)` protects from the dictionary changing while waiting.


</details>

## 2. Validating messages

**Task:** a client sends `{"txt": 1}`. Do not break the connection but return an error.

<details>
<summary>Hint</summary>


A Pydantic model validates WebSocket messages too, but you have to call it yourself.


</details>

<details>
<summary>Solution</summary>


```python
class Message(BaseModel):
    text: str = Field(min_length=1, max_length=500)


try:
    message = Message.model_validate(await socket.receive_json())
except (ValidationError, ValueError):  # ValueError: not JSON at all
    await socket.send_json({"error": "bad message"})
    continue
```


</details>

## 3. A stream polling a database

**Task:** send new events of an order from a table once a second without holding a database connection.

<details>
<summary>Solution</summary>


```python
@app.get("/orders/{number}/events", response_class=EventSourceResponse)
async def events(number: int, last_event_id: Annotated[int, Header()] = 0):
    seen = last_event_id
    while True:
        async with SessionLocal() as db:  # a short session for every step
            rows = (await db.scalars(
                select(Event).where(Event.order_id == number, Event.id > seen).order_by(Event.id)
            )).all()
        for row in rows:
            seen = row.id
            yield ServerSentEvent(data=row.status, id=str(row.id))
        await asyncio.sleep(1)
```

Cancellation when the client leaves comes at `asyncio.sleep`.


</details>
