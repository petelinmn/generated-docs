---
title: "An async scraper: production"
lang: en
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

# An async scraper: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) (the `fakesite.py` module from there). The examples were run on Python 3.15.2.

## Limiting concurrency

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

15 requests, but no more than two in flight at once: `Semaphore(2)` lets only two coroutines into `async with`, the rest wait. Choose the number by the site's capacity (usually 2–10), not by your machine's. The same effect at the client level is `httpx.Limits(max_connections=...)`.

## Retries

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

Temporary errors (`5xx`, network, timeout) are retried with a growing wait, `404` is not: a retry will not bring the page back. The `is_transient` condition is the whole retry policy in one place. Take `429 Too Many Requests` and the `Retry-After` header into account: a wait dictated by the server is better than a guessed one.

## Errors and TaskGroup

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

A `TaskGroup` waits for all tasks and on an unhandled error cancels the others. So that one bad page does not bring down the crawl, errors are caught inside the task and an error result is returned. `gather(..., return_exceptions=True)` gives a similar effect without a group.

## Timeouts and headers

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

The client has network timeouts (`httpx.Timeout`: connect, read, write, pool), and `asyncio.timeout(...)` sets an overall deadline on a whole operation. You need both: network ones will not protect from a server that answers one byte per minute.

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

Introduce yourself: a `User-Agent` with a name and contact; common headers are set on the client once.

## Best practices

- One `AsyncClient` per application; close it with `async with`.
- Limit concurrency and rate; respect `robots.txt` and `Retry-After`.
- Tell temporary errors from permanent ones; retry only temporary ones.
- Do not lose the result because of one error; log failures ([logging](../logging-setup/overview.en.md)).
- Save the result as it arrives (to a file/DB), not only at the end.
- Test on `MockTransport`, not on a real site.

## Related materials

- [Basics](basics.en.md) · [Scale and edges](expert.en.md)
- [tenacity](../../libraries/tenacity/overview.en.md) · [httpx](../../libraries/httpx/overview.en.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)

## Sources

- [asyncio: Semaphore](https://docs.python.org/3/library/asyncio-sync.html#asyncio.Semaphore)
- [asyncio: TaskGroup](https://docs.python.org/3/library/asyncio-task.html#task-groups)
- [asyncio: timeout](https://docs.python.org/3/library/asyncio-task.html#asyncio.timeout)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
- [HTTPX: Resource Limits](https://www.python-httpx.org/advanced/resource-limits/)
- [MDN: Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Retry-After)
