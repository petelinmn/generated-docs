---
title: "06 · Асинхронность"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 06-async-and-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Асинхронность

🌐 **Русский** · [English](overview.en.md)

> FastAPI выполняет `async def` в цикле событий, а `def` — в пуле потоков. От выбора зависит, будет ли один медленный запрос задерживать все остальные.

## Коротко

Модуль разбирает два вида обработчиков, блокирующий код, параллельные вызовы, пул потоков и фоновые задачи.

## Ключевые идеи

- Цикл событий один: пока он занят, остальные запросы ждут.
- Внутри `async def` нельзя вызывать блокирующие функции.
- Обработчик `def` выполняется в отдельном потоке.
- Независимые ожидания запускают одновременно.
- Пул потоков ограничен.

## Минимальный пример

```python
import asyncio
import threading
import time

from fastapi import FastAPI

app = FastAPI()


@app.get("/blocking")
async def blocking():
    time.sleep(0.2)  # wrong: stops the event loop
    return "ok"


@app.get("/threaded")
def threaded():
    time.sleep(0.2)
    return "ok"


@app.get("/awaiting")
async def awaiting():
    await asyncio.sleep(0.2)
    return "ok"


@app.get("/thread/sync")
def sync_thread():
    return threading.current_thread() is threading.main_thread()


@app.get("/thread/async")
async def async_thread():
    return threading.current_thread() is threading.main_thread()
```

```python
import asyncio
import time

from httpx import ASGITransport, AsyncClient

from main import app


async def main():
    transport = ASGITransport(app=app)
    async with AsyncClient(transport=transport, base_url="http://test") as client:
        for url in ("/blocking", "/threaded", "/awaiting"):
            start = time.perf_counter()
            await asyncio.gather(*(client.get(url) for _ in range(5)))
            print(f"{url:10} {time.perf_counter() - start:.1f} s")
        print("def on main thread:", (await client.get("/thread/sync")).json())
        print("async def on main thread:", (await client.get("/thread/async")).json())


asyncio.run(main())
```

```bash
python load.py
```

```text
/blocking  1.0 s
/threaded  0.3 s
/awaiting  0.2 s
def on main thread: False
async def on main thread: True
```

## Когда использовать и когда нет

| Код обработчика | Объявление |
|---|---|
| Асинхронные библиотеки (`await`) | `async def` |
| Блокирующие библиотеки | `def` |
| Долгие вычисления | отдельный процесс или очередь задач |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `def` и `async def`, цикл событий, блокирующий код |
| [2. Продвинутая теория](advanced.ru.md) | параллельные вызовы, пул потоков, фоновые задачи, таймауты |
| [3. Экспертная теория](expert.ru.md) | процессы и потоки сервера, отмена, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 06-async-and-concurrency level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 06-async-and-concurrency level 6` |

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [12 · Асинхронность и фоновые задачи (Django)](../../../django/modules/12-async-and-tasks/overview.ru.md)
- [11 · WebSocket и потоки (FastAPI)](../11-websockets-and-streaming/overview.ru.md)
- [13 · Эксплуатация (FastAPI)](../13-production/overview.ru.md)
