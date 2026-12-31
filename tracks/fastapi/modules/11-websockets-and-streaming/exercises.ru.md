---
title: "Упражнения: 11 · WebSocket и потоки"
lang: ru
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

# Упражнения: 11 · WebSocket и потоки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Личное сообщение

**Задача:** если в сообщении есть поле `to`, отправьте его только адресату и отправителю.

<details>
<summary>Решение</summary>


```python
targets = online if "to" not in message else {n: online[n] for n in (name, message["to"]) if n in online}
for other in list(targets.values()):
    await other.send_json({"from": name, "text": message["text"]})
```

`list(...)` защищает от изменения словаря во время ожидания.


</details>

## 2. Проверка сообщений

**Задача:** клиент присылает `{"txt": 1}`. Не обрывайте соединение, а верните ошибку.

<details>
<summary>Подсказка</summary>


Модель Pydantic проверяет и сообщения WebSocket, но вызвать её нужно самому.


</details>

<details>
<summary>Решение</summary>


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

## 3. Поток с опросом базы

**Задача:** присылайте новые события заказа из таблицы раз в секунду, не занимая соединение с базой.

<details>
<summary>Решение</summary>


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

Отмена при уходе клиента придёт в `asyncio.sleep`.


</details>
