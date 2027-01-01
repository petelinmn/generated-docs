---
title: "11 · WebSocket и потоки: базовая теория"
lang: ru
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

# 11 · WebSocket и потоки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асинхронность](../06-async-and-concurrency/basics.ru.md), [первое API](../01-first-api/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель «Лавки чая» обновляет страницу каждые пять секунд: не отправлен ли заказ? А ещё он хочет спросить продавца. Обычный HTTP отвечает только на вопрос. К концу модуля читатель умеет:

- присылать события без вопроса;
- вести двусторонний разговор.

## Модель: радио и телефон

**Server-Sent Events** (SSE) — радио: станция говорит, слушатель слушает; пропал сигнал — приёмник настроится сам. **WebSocket** — телефон: говорят оба, но линию держат оба, и при обрыве перезванивать нужно самому.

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

## Подготовка

```bash
python -m pip install "fastapi[standard]" httpx
```

## События сервера

Файл `sse.py`:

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

Разбор:

- Обработчик стал **генератором**: каждый `yield` отправляет событие сразу, ответ не копится.
- `response_class=EventSourceResponse` включает формат SSE (FastAPI 0.135 и новее): строка `data:` с JSON и пустая строка в конце события.
- Аннотация `AsyncIterable[Step]` проверяет каждое событие и попадает в документацию.

В браузере достаточно трёх строк:

```javascript
const source = new EventSource("/orders/17/progress");
source.onmessage = (event) => console.log(JSON.parse(event.data));
source.onerror = () => console.log("reconnecting"); // the browser does it itself
```

## Чат

Файл `chat.py`:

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

Разбор:

- `accept()` завершает рукопожатие. До него соединение можно отклонить.
- Цикл живёт, пока соединение открыто. Уход собеседника приходит как исключение `WebSocketDisconnect`.
- `finally` убирает соединение из списка. Без этого рассылка писала бы в закрытые.
- Анна увидела и своё сообщение: рассылка идёт всем.

## Когда использовать

| Критерий | Опрос | SSE | WebSocket |
|---|---|---|---|
| направление | запрос — ответ | сервер → клиент | оба |
| переподключение | не нужно | само | вручную |
| обычный HTTP, прокси | да | да | нужна поддержка |
| двоичные данные | да | нет | да |

## Попробуйте сами

<details>
<summary>Уберите `finally`. Что случится после ухода Анны, когда продавец напишет?</summary>


Отправка в закрытое соединение даст исключение, и цикл продавца оборвётся.


</details>

<details>
<summary>Закройте вкладку посреди SSE. Что произойдёт на сервере?</summary>


FastAPI отменит генератор на ближайшем `await`: код в `finally` выполнится, и ресурсы освободятся.


</details>

## Ошибки новичка

- ❌ WebSocket ради уведомлений → ✅ SSE проще.
- ❌ `time.sleep` в асинхронном генераторе → ✅ `asyncio.sleep`.
- ❌ Соединения без `finally` → ✅ уборка всегда.

## Итоги

- SSE — поток событий через `yield`.
- WebSocket — цикл приёма и отправки.
- Обрыв связи — обычное событие, а не авария.

**Дальше:** что происходит под этими функциями — [модуль 12](../12-asgi-internals/overview.ru.md).

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Аутентификация и авторизация](../08-security/overview.ru.md)
- [Связь в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)
- [Pub/Sub и потоки Redis](../../../redis/modules/08-pubsub-and-streams/overview.ru.md)

## Источники

- [FastAPI: server-sent events](https://fastapi.tiangolo.com/tutorial/server-sent-events/)
- [FastAPI: WebSockets](https://fastapi.tiangolo.com/advanced/websockets/)
