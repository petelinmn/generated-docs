---
title: "11 · WebSocket и потоки: продвинутая теория"
lang: ru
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

# 11 · WebSocket и потоки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md), [вход](../08-security/basics.ru.md) · **Время:** ~1 ч

## Продолжение после обрыва

Если у события есть `id`, браузер при переподключении присылает последний полученный номер в заголовке `Last-Event-ID`:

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

Отправлено только пропущенное. Для этого события нужно **хранить**: в таблице или потоке Redis. `retry` задаёт паузу перед переподключением в миллисекундах.

## Вход по WebSocket

Браузер не даёт задать заголовок `Authorization` для WebSocket, а политика CORS на него не действует: любая страница может открыть соединение, и cookie приложатся сами.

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

- `Origin` проверяется вручную: чужая страница отклонена.
- **Одноразовый билет** получают обычным защищённым запросом и меняют на соединение. Долгий токен в адресе опасен: адреса попадают в журналы.
- `WebSocketException` до `accept()` отклоняет рукопожатие. Код 1008 — «нарушение правил». Настоящий сервер в этом случае отвечает `403`, и страница видит лишь неудачное подключение.

## Медленный клиент

Рассылка в цикле `await socket.send_json(...)` идёт по очереди: телефон в метро задержит всех. Решение — очередь на каждого:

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

Публикация никого не ждёт, а отстающего отключают: он переподключится и дочитает журнал. Без предела очередь росла бы, пока не кончится память. Другие политики — выбросить старое или оставить только последнее значение.

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Аутентификация и авторизация](../08-security/overview.ru.md)
- [Связь в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)
- [Pub/Sub и потоки Redis](../../../redis/modules/08-pubsub-and-streams/overview.ru.md)

## Источники

- [HTML: server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [Starlette: WebSockets](https://www.starlette.io/websockets/)
