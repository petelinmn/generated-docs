---
title: "Асинхронный скрейпер: production"
lang: ru
track: python
kind: recipe
doc: advanced
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Асинхронный скрейпер: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) (модуль `fakesite.py` оттуда). Примеры запускались на Python 3.15.2.

## Ограничение параллелизма

```python
import asyncio

from fakesite import STATS, make_client


async def fetch(client, semaphore: asyncio.Semaphore, path: str) -> int:
    async with semaphore:                      # at most N requests are in flight
        response = await client.get(path)
        return response.status_code


async def main() -> None:
    paths = ["/p1", "/p2", "/p4", "/flaky", "/missing"] * 3
    semaphore = asyncio.Semaphore(2)
    async with make_client() as client:
        statuses = await asyncio.gather(*(fetch(client, semaphore, p) for p in paths))
    print(len(statuses), "requests, max in flight:", STATS["max_active"])


asyncio.run(main())
```

```text
15 requests, max in flight: 2
```

15 запросов, но одновременно в пути не больше двух: `Semaphore(2)` пропускает внутрь `async with` только два корутины, остальные ждут. Подберите число по возможностям сайта (обычно 2–10), а не по возможностям вашей машины. Тот же эффект на уровне клиента — `httpx.Limits(max_connections=...)`.

## Повторы

```python
import asyncio

import httpx
from tenacity import retry, retry_if_exception, stop_after_attempt, wait_exponential

from fakesite import STATS, make_client


def is_transient(error: BaseException) -> bool:
    if isinstance(error, httpx.HTTPStatusError):
        return error.response.status_code >= 500           # retry server errors only
    return isinstance(error, (httpx.TransportError, httpx.TimeoutException))


@retry(retry=retry_if_exception(is_transient), stop=stop_after_attempt(4),
       wait=wait_exponential(multiplier=0.01), reraise=True)
async def get_text(client: httpx.AsyncClient, path: str) -> str:
    response = await client.get(path)
    response.raise_for_status()
    return response.text


async def main() -> None:
    async with make_client() as client:
        print(len(await get_text(client, "/flaky")), "bytes; calls:", STATS["calls"]["/flaky"])
        try:
            await get_text(client, "/missing")
        except httpx.HTTPStatusError as e:
            print("404 is not retried; calls:", STATS["calls"]["/missing"], "|", e.response.status_code)


asyncio.run(main())
```

```text
51 bytes; calls: 3
404 is not retried; calls: 1 | 404
```

Временные ошибки (`5xx`, сеть, тайм-аут) повторяются с растущей паузой, `404` — нет: повтор не вернёт страницу. Условие `is_transient` — вся политика повторов в одном месте. Учитывайте `429 Too Many Requests` и заголовок `Retry-After`: пауза по указанию сервера лучше угаданной.

## Ошибки и TaskGroup

```python
import asyncio

import httpx

from fakesite import make_client


async def fetch(client: httpx.AsyncClient, path: str) -> tuple[str, int | str]:
    try:
        response = await client.get(path)
        response.raise_for_status()
        return path, len(response.text)
    except httpx.HTTPStatusError as e:
        return path, f"HTTP {e.response.status_code}"      # one bad page must not stop the rest


async def main() -> None:
    paths = ["/p1", "/missing", "/p2"]
    async with make_client() as client, asyncio.TaskGroup() as group:
        tasks = [group.create_task(fetch(client, p)) for p in paths]
    for task in tasks:
        print(task.result())


asyncio.run(main())
```

```text
('/p1', 82)
('/missing', 'HTTP 404')
('/p2', 82)
```

`TaskGroup` ждёт все задачи и при необработанной ошибке отменяет остальные. Чтобы одна плохая страница не роняла обход, ошибки ловят внутри задачи и возвращают результат-ошибку. `gather(..., return_exceptions=True)` даёт похожий эффект без группы.

## Тайм-ауты и заголовки

```python
import asyncio

import httpx

from fakesite import handler


async def main() -> None:
    slow = httpx.AsyncClient(transport=httpx.MockTransport(handler), base_url="https://site.test",
                             timeout=httpx.Timeout(5.0, connect=1.0))
    async with slow:
        try:
            async with asyncio.timeout(0.01):                 # an overall deadline for one operation
                await slow.get("/p1")
        except TimeoutError:
            print("operation timed out")
    print(slow.timeout)


asyncio.run(main())
```

```text
operation timed out
Timeout(connect=1.0, read=5.0, write=5.0, pool=5.0)
```

У клиента есть сетевые тайм-ауты (`httpx.Timeout`: подключение, чтение, запись, ожидание соединения), а `asyncio.timeout(...)` ставит общий срок на целую операцию. Нужны оба: сетевые не защитят от сервера, который отвечает по байту в минуту.

```python
import asyncio

import httpx

from fakesite import handler


async def main() -> None:
    seen = {}

    async def spy(request: httpx.Request) -> httpx.Response:
        seen.update(request.headers)
        return await handler(request)

    headers = {"User-Agent": "learn-scraper/1.0 (+https://example.org/bot)", "Accept-Language": "en"}
    async with httpx.AsyncClient(transport=httpx.MockTransport(spy), base_url="https://site.test", headers=headers) as client:
        await client.get("/p1")
    print(seen["user-agent"], "|", seen["accept-language"])


asyncio.run(main())
```

```text
learn-scraper/1.0 (+https://example.org/bot) | en
```

Представляйтесь: `User-Agent` с названием и контактом; общие заголовки задают на клиенте один раз.

## Лучшие практики

- Один `AsyncClient` на приложение; закрывать через `async with`.
- Ограничивать параллелизм и частоту; уважать `robots.txt` и `Retry-After`.
- Различать временные и постоянные ошибки; повторять только временные.
- Не терять результат из-за одной ошибки; логировать неудачи ([логирование](../logging-setup/overview.ru.md)).
- Сохранять результат по мере получения (в файл/БД), а не только в конце.
- Тестировать на `MockTransport`, а не на настоящем сайте.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [tenacity](../../libraries/tenacity/overview.ru.md) · [httpx](../../libraries/httpx/overview.ru.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.ru.md)

## Источники

- [asyncio: Semaphore](https://docs.python.org/3/library/asyncio-sync.html#asyncio.Semaphore)
- [asyncio: TaskGroup](https://docs.python.org/3/library/asyncio-task.html#task-groups)
- [asyncio: timeout](https://docs.python.org/3/library/asyncio-task.html#asyncio.timeout)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
- [HTTPX: Resource Limits](https://www.python-httpx.org/advanced/resource-limits/)
- [MDN: Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Retry-After)
