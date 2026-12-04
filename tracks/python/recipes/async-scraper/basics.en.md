---
title: "An async scraper: the minimal solution"
lang: en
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

# An async scraper: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1. **Time:** ~30 min.

## The task

Get the titles of several pages. Network requests are slow but independent — they can run at the same time. So that the examples work without a network and give the same result, a fake server on `httpx.MockTransport` is used: it answers with a 50 ms delay, returns 503 twice on `/flaky`, and 404 for unknown addresses.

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

## The minimal solution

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

- `make_client()` — one `AsyncClient` for the whole application; `async with` closes the connections.
- `fetch_title` is a coroutine: request, parse, title.
- `asyncio.gather(*...)` runs all the coroutines at once and returns results in the order of the arguments.

## Why in parallel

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

While one request waits for a response, the others are already on their way; the total time is the longest one, not the sum. With real sites the gain is many times over.

## Links from a page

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

`urljoin` turns relative links into absolute ones (see [Beautiful Soup](../../libraries/beautifulsoup/advanced.en.md)).

## Beginner mistakes

- Creating an `AsyncClient` per request: no connection reuse.
- `gather` over a thousand addresses with no limit: a thousand connections and a ban from the site.
- Blocking code (`requests`, `time.sleep`) inside a coroutine: it stops the whole event loop.
- Ignoring response codes: a `404` page is parsed as "empty".
- No `User-Agent` and no timeouts.

## Related materials

- [Production](advanced.en.md)
- [httpx](../../libraries/httpx/overview.en.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md)

## Sources

- [asyncio: gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: MockTransport](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Beautiful Soup: documentation](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
