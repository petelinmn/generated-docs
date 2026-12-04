---
title: "Асинхронный скрейпер: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Асинхронный скрейпер: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1. **Время:** ~30 мин.

## Задача

Достать заголовки нескольких страниц. Запросы к сети медленные, но независимые — их можно выполнять одновременно. Чтобы примеры работали без сети и давали одинаковый результат, используется поддельный сервер на `httpx.MockTransport`: он отвечает с задержкой 50 мс, на `/flaky` два раза возвращает 503, а неизвестные адреса — 404.

`fakesite.py`:

```python
import asyncio

import httpx

PAGES = {
    "/": '<a href="/p1">One</a> <a href="/p2">Two</a> <a href="/p4">Four</a> <a href="/flaky">Flaky</a> <a href="/missing">Gone</a>',
    "/p1": "<html><head><title>Page 1</title></head><body><a href='/p2'>next</a></body></html>",
    "/p2": "<html><head><title>Page 2</title></head><body><a href='/p4'>next</a></body></html>",
    "/p4": "<html><head><title>Page 4</title></head><body></body></html>",
    "/flaky": "<html><head><title>Flaky page</title></head></html>",
}
STATS = {"active": 0, "max_active": 0, "calls": {}}


async def handler(request: httpx.Request) -> httpx.Response:
    """A fake server: 50 ms latency, /flaky answers 503 twice, unknown paths give 404."""
    path = request.url.path
    STATS["calls"][path] = STATS["calls"].get(path, 0) + 1
    STATS["active"] += 1
    STATS["max_active"] = max(STATS["max_active"], STATS["active"])
    try:
        await asyncio.sleep(0.05)
        if path == "/flaky" and STATS["calls"][path] <= 2:
            return httpx.Response(503)
        if path in PAGES:
            return httpx.Response(200, text=PAGES[path])
        return httpx.Response(404)
    finally:
        STATS["active"] -= 1


def make_client() -> httpx.AsyncClient:
    return httpx.AsyncClient(transport=httpx.MockTransport(handler), base_url="https://site.test", timeout=5.0)
```

## Минимальное решение

```python
import asyncio

from bs4 import BeautifulSoup

from fakesite import make_client


async def fetch_title(client, path: str) -> tuple[str, str]:
    response = await client.get(path)
    soup = BeautifulSoup(response.text, "html.parser")
    return path, soup.title.string


async def main() -> None:
    async with make_client() as client:
        results = await asyncio.gather(*(fetch_title(client, p) for p in ["/p1", "/p2", "/p4"]))
    for path, title in results:
        print(path, "->", title)


asyncio.run(main())
```

```text
/p1 -> Page 1
/p2 -> Page 2
/p4 -> Page 4
```

- `make_client()` — один `AsyncClient` на всё приложение; `async with` закрывает соединения.
- `fetch_title` — корутина: запрос, разбор, заголовок.
- `asyncio.gather(*...)` запускает все корутины одновременно и возвращает результаты в порядке аргументов.

## Зачем параллельно

```python
import asyncio
import time

from fakesite import make_client


async def main() -> None:
    paths = ["/p1", "/p2", "/p4"]
    async with make_client() as client:
        start = time.perf_counter()
        for path in paths:                                   # one after another
            await client.get(path)
        sequential = time.perf_counter() - start

        start = time.perf_counter()
        await asyncio.gather(*(client.get(p) for p in paths))   # all at once
        concurrent = time.perf_counter() - start
    print("sequential is slower:", sequential > concurrent * 2)


asyncio.run(main())
```

```text
sequential is slower: True
```

Пока один запрос ждёт ответ, другие уже в пути; общее время — по самому долгому, а не сумма. С реальными сайтами выигрыш во много раз.

## Ссылки со страницы

```python
import asyncio
from urllib.parse import urljoin

from bs4 import BeautifulSoup

from fakesite import make_client


async def main() -> None:
    async with make_client() as client:
        response = await client.get("/")
        soup = BeautifulSoup(response.text, "html.parser")
        links = [urljoin(str(response.url), a["href"]) for a in soup.find_all("a", href=True)]
    print(links)


asyncio.run(main())
```

```text
['https://site.test/p1', 'https://site.test/p2', 'https://site.test/p4', 'https://site.test/flaky', 'https://site.test/missing']
```

`urljoin` превращает относительные ссылки в абсолютные (см. [Beautiful Soup](../../libraries/beautifulsoup/advanced.ru.md)).

## Ошибки новичка

- Создавать `AsyncClient` на каждый запрос: нет повторного использования соединений.
- `gather` по тысяче адресов без ограничения: тысяча соединений и бан от сайта.
- Блокирующий код (`requests`, `time.sleep`) внутри корутины: останавливает весь event loop.
- Игнорировать коды ответов: страница `404` разбирается как «пустая».
- Нет `User-Agent` и тайм-аутов.

## Связанные материалы

- [Production](advanced.ru.md)
- [httpx](../../libraries/httpx/overview.ru.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.ru.md)

## Источники

- [asyncio: gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: MockTransport](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Beautiful Soup: документация](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
