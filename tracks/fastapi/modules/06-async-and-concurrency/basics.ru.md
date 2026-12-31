---
title: "06 · Асинхронность: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Асинхронность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-errors-and-middleware/basics.ru.md), [asyncio](../../../python/modules/14-asyncio/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Витрина «Лавки чая» открывает товар и ждёт цену из одной службы и остаток из другой. Почти всё время сервер не считает, а ждёт. Если во время ожидания он не берёт другие запросы, десять покупателей выстраиваются в очередь. К концу модуля читатель умеет:

- выбирать между `def` и `async def`;
- находить блокирующий код;
- ждать несколько ответов одновременно.

## Модель: один официант и помощники

**Цикл событий** (event loop) — один исполнитель, который по очереди продвигает много задач. Встретив `await`, задача говорит «жду» и отдаёт управление; цикл берёт следующую. Это официант, который не стоит у кухни, пока готовится блюдо.

**Блокирующий вызов** — тот, что ждёт без `await`: `time.sleep`, обычный драйвер базы, `requests`. Официант застыл у кухни, и весь зал ждёт.

Для блокирующего кода у FastAPI есть помощники — **пул потоков**: обработчик, объявленный через `def`, уходит в отдельный поток.

```mermaid
flowchart TD
  R[request] --> K{handler}
  K -- "async def" --> L["event loop<br/>one thread"]
  K -- "def" --> P["thread pool"]
```

## Сравнение на пяти запросах

Файл `main.py`:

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

Пять одновременных запросов к каждому маршруту, файл `load.py`:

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

Разбор:

- `/blocking`: `time.sleep` внутри `async def` останавливает цикл. Запросы выполнились один за другим: 5 × 0,2 с.
- `/threaded`: тот же `time.sleep`, но в потоках пула; запросы ждали одновременно.
- `/awaiting`: ожидания перекрылись в одном потоке.
- Обработчик `def` работает не в главном потоке, `async def` — в нём: цикл событий в этой программе идёт в главном потоке.

`ASGITransport` отправляет запросы прямо в приложение без сети, а `AsyncClient` позволяет держать несколько одновременно.

## Параллельные ожидания

`await` по очереди складывает времена. Независимые вызовы запускают вместе:

```python
import asyncio
import time

from fastapi import FastAPI, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()


async def price(product: str) -> int:
    await asyncio.sleep(0.2)
    return {"sencha": 450, "assam": 300}[product]


async def stock(product: str) -> int:
    await asyncio.sleep(0.2)
    return 3


@app.get("/sequential/{product}")
async def sequential(product: str):
    return [await price(product), await stock(product)]


@app.get("/parallel/{product}")
async def parallel(product: str):
    async with asyncio.TaskGroup() as group:
        cost = group.create_task(price(product))
        left = group.create_task(stock(product))
    return [cost.result(), left.result()]


@app.get("/limited/{product}")
async def limited(product: str):
    try:
        async with asyncio.timeout(0.05):
            return await price(product)
    except TimeoutError:
        raise HTTPException(504, "price service is too slow")


with TestClient(app) as client:
    for url in ("/sequential/sencha", "/parallel/sencha"):
        start = time.perf_counter()
        print(url, client.get(url).json(), f"{time.perf_counter() - start:.1f} s")
    response = client.get("/limited/sencha")
    print(response.status_code, response.json())
```

```text
/sequential/sencha [450, 3] 0.4 s
/parallel/sencha [450, 3] 0.2 s
504 {'detail': 'price service is too slow'}
```

- Последовательно — сумма задержек, вместе — наибольшая из них.
- `TaskGroup` дожидается всех задач; если одна упала, остальные отменяются.
- `asyncio.timeout` ограничивает ожидание: медленная чужая служба не должна держать запрос бесконечно. Статус 504 сообщает, что не ответил внешний источник.

## Когда использовать

**`async def`** — когда все ожидания внутри сделаны через `await`: асинхронный HTTP-клиент, асинхронный драйвер.

**`def`** — когда библиотека блокирующая. Это безопасный выбор по умолчанию при сомнениях.

| Ситуация | Что выбрать | Чем плох другой вариант |
|---|---|---|
| `httpx.AsyncClient` | `async def` | из `def` нельзя писать `await` |
| обычный драйвер базы | `def` | `async def` остановит цикл |
| одно блокирующее действие в асинхронном обработчике | `run_in_threadpool` | прямой вызов блокирует |
| тяжёлый расчёт | процесс или очередь | потоки не дают параллельных вычислений при GIL |

## Попробуйте сами

<details>
<summary>Замените в `/blocking` объявление на `def`. Что покажет замер?</summary>


Около 0,2 с: функция уйдёт в пул потоков.


</details>

<details>
<summary>Что выведет `/parallel`, если `stock` бросит исключение?</summary>


Исключение выйдет из `TaskGroup` в виде `ExceptionGroup`, а задача `price` будет отменена; клиент получит 500.


</details>

## Ошибки новичка

- ❌ `async def` «потому что быстрее» с блокирующими вызовами → ✅ `def`.
- ❌ `time.sleep` в `async def` → ✅ `await asyncio.sleep`.
- ❌ Корутина без `await` → ✅ `await` или задача.
- ❌ Ожидание без таймаута → ✅ `asyncio.timeout` или таймаут клиента.

## Итоги

- `async def` выполняется в цикле событий, `def` — в пуле потоков.
- Один блокирующий вызов в цикле задерживает все запросы.
- Независимые ожидания запускают вместе и ограничивают по времени.

**Дальше:** главный источник ожиданий — база данных. О сессиях и транзакциях в FastAPI — [модуль 07 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [Coroutines and tasks](https://docs.python.org/3/library/asyncio-task.html)
- [HTTPX: async support](https://www.python-httpx.org/async/)
