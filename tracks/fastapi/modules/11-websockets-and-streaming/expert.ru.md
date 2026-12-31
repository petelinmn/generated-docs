---
title: "11 · WebSocket и потоки: экспертная теория"
lang: ru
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

# 11 · WebSocket и потоки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Поток данных

Генератор без `response_class` отдаёт **JSON Lines**: по объекту на строку. Клиент обрабатывает строки по мере прихода, сервер не держит весь список в памяти:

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

Ошибка в середине потока уже не станет `500`: статус отправлен. Клиент увидит оборванный ответ, поэтому конец помечают явной последней строкой.

## Несколько процессов

Словарь соединений виден одному процессу. Покупатель на первом не получит сообщение, опубликованное на втором. Процессы связывают через [Redis Pub/Sub или Streams](../../../redis/modules/08-pubsub-and-streams/overview.ru.md): каждый подписан и рассылает своим.

## Прокси и пределы

| Что | Почему |
|---|---|
| отключить буферизацию (`X-Accel-Buffering: no`) | иначе nginx копит события SSE |
| `proxy_read_timeout` больше паузы между событиями | молчащее соединение закроют |
| периодическое событие-комментарий или ping | держит соединение и находит мёртвые |
| `Upgrade`, `Connection` для WebSocket | прокси их не передаёт сам |
| HTTP/2 для SSE | в HTTP/1.1 браузер открывает не больше 6 соединений на домен |

Uvicorn сам посылает ping по WebSocket каждые 20 секунд (`--ws-ping-interval`) и ограничивает размер сообщения 16 МБ (`--ws-max-size`): уменьшите его.

> ⚠️ Проверить: поведение за nginx и работа через Redis в модуле не запускались.

## Подвохи

- Зависимость с `yield` живёт столько же, сколько поток: сессия базы будет занята часами. Берите её внутри цикла на короткое время.
- Token в WebSocket проверен один раз: отнятые права действуют до закрытия. Проверяйте периодически.
- Две задачи не должны одновременно вызывать `receive` одного соединения.
- При выпуске закрываются все соединения сразу, и клиенты возвращаются одновременно: пауза перед переподключением должна быть случайной.
- `BaseHTTPMiddleware` мешает потокам и отмене; для них пишут чистую ASGI middleware.
- `EventSource` умеет только `GET` и не задаёт заголовки: вход — по cookie.

## Вопросы с собеседований

<details>
<summary>SSE или WebSocket?</summary>


SSE, если говорит только сервер; WebSocket — если нужны оба направления.


</details>

<details>
<summary>Как SSE продолжает после обрыва?</summary>


По `Last-Event-ID` и журналу событий.


</details>

<details>
<summary>Действует ли CORS на WebSocket?</summary>


Нет, `Origin` проверяет сервер.


</details>

<details>
<summary>Как передать токен?</summary>


Одноразовым билетом, cookie или первым сообщением.


</details>

<details>
<summary>Что такое обратное давление?</summary>


Сигнал отправителю, что получатель не успевает: ограниченная очередь.


</details>

<details>
<summary>Как рассылать при нескольких процессах?</summary>


Через посредника, на который подписан каждый процесс.


</details>

<details>
<summary>Что делать с мёртвым соединением?</summary>


Ping и предел ожидания ответа.


</details>

<details>
<summary>Почему статус ответа не изменить посреди потока?</summary>


Заголовки уже отправлены.


</details>

<details>
<summary>Гарантирует ли WebSocket доставку?</summary>


Порядок в пределах соединения — да; после обрыва потерянное нужно досылать самому.


</details>

<details>
<summary>Сколько соединений выдержит сервер?</summary>


Определяют память, пределы файловых дескрипторов и работа на каждое сообщение: измеряют.


</details>

## Чек-лист code review

- Проверены `Origin` и вход.
- Очереди ограничены, политика выбрана.
- Соединение убирается в `finally`.
- Потерянное можно дочитать.
- В потоке не держат сессию базы.

## Связанные материалы

- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Аутентификация и авторизация](../08-security/overview.ru.md)
- [Связь в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md)
- [Pub/Sub и потоки Redis](../../../redis/modules/08-pubsub-and-streams/overview.ru.md)

## Источники

- [FastAPI: stream JSON Lines](https://fastapi.tiangolo.com/tutorial/stream-json-lines/)
- [Uvicorn: settings](https://www.uvicorn.org/settings/)
