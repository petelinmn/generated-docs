---
title: "11 · WebSocket и потоки"
lang: ru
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

# 11 · WebSocket и потоки

🌐 **Русский** · [English](overview.en.md)

> SSE — односторонний поток событий от сервера поверх обычного HTTP. WebSocket — постоянный двусторонний канал. Обоим нужны вход, предел медленным клиентам и план на обрыв.

## Коротко

Модуль показывает статус заказа через SSE, чат на WebSocket, продолжение после обрыва, одноразовый билет для входа и очередь, которая не даёт медленному клиенту остановить остальных.

## Ключевые идеи

- Если говорит только сервер, достаточно SSE.
- Браузер сам переподключает SSE и сообщает последний номер события.
- WebSocket не проверяет источник страницы: это делает ваш код.
- Рассылка не должна ждать самого медленного.
- Список соединений живёт в одном процессе; между процессами нужен посредник.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| статус заказа, уведомления, ответ языковой модели | SSE |
| чат, совместное редактирование, игра | WebSocket |
| данные меняются раз в минуту | обычный опрос |
| выгрузка миллиона строк | поток JSON Lines |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | события сервера (SSE) и чат на WebSocket |
| [2. Продвинутая теория](advanced.ru.md) | продолжение после обрыва, вход, медленный клиент |
| [3. Экспертная теория](expert.ru.md) | несколько процессов, прокси, JSON Lines, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 11-websockets-and-streaming level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 11-websockets-and-streaming level 6` |

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Аутентификация и авторизация](../08-security/overview.ru.md)
- [Связь в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)
- [Pub/Sub и потоки Redis](../../../redis/modules/08-pubsub-and-streams/overview.ru.md)
- [10 · WebSocket и потоковые ответы (Go web)](../../../go-web/modules/10-realtime/overview.ru.md)
