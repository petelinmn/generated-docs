---
title: "Exercises: An async scraper"
lang: en
track: python
kind: recipe
doc: exercises
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# Exercises: An async scraper

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 All titles

**Task:** collect the titles of `/p1`, `/p2`, `/p4`, `/flaky` in parallel; for non-200 put `None`.

**Expected result:** `{'/flaky': None, '/p1': 'Page 1', '/p2': 'Page 2', '/p4': 'Page 4'}`.

<details><summary>Hint</summary>

`gather`, `response.status_code`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

from bs4 import BeautifulSoup

from fakesite import make_client


async def title(client, path: str) -> tuple[str, str | None]:
    response = await client.get(path)
    if response.status_code != 200:
        return path, None
    return path, BeautifulSoup(response.text, "html.parser").title.string


async def main() -> None:
    async with make_client() as client:
        pairs = await asyncio.gather(*(title(client, p) for p in ["/p1", "/p2", "/p4", "/flaky"]))
    print(dict(sorted(pairs)))


asyncio.run(main())
```

```text
{'/flaky': None, '/p1': 'Page 1', '/p2': 'Page 2', '/p4': 'Page 4'}
```

</details>

## 2. 🟡 No more than two

**Task:** fetch 8 addresses without more than two requests in flight; verify through `STATS["max_active"]` and that all 8 responses arrived.

**Expected result:** `8 responses, max in flight: 2`.

<details><summary>Hint</summary>

`Semaphore(2)`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

from fakesite import STATS, make_client


async def main() -> None:
    semaphore = asyncio.Semaphore(2)
    async with make_client() as client:

        async def fetch(path: str) -> int:
            async with semaphore:
                return (await client.get(path)).status_code

        statuses = await asyncio.gather(*(fetch(p) for p in ["/p1", "/p2", "/p4", "/missing"] * 2))
    print(f"{len(statuses)} responses, max in flight: {STATS['max_active']}")


asyncio.run(main())
```

```text
8 responses, max in flight: 2
```

</details>

## 3. 🔴 A crawl report

**Task:** make a crawl with retries: `/flaky` is retried up to 4 times (temporary 503), `/missing` is not retried. Return a dict `{path: "ok" | "HTTP 404"}` and the number of calls to each path.

**Expected result:** `{'/flaky': 'ok', '/missing': 'HTTP 404', '/p1': 'ok'}` and calls `{'/flaky': 3, '/missing': 1, '/p1': 1}`.

<details><summary>Hint</summary>

`tenacity` with a condition on `HTTPStatusError` and codes `>= 500`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

import httpx
from tenacity import retry, retry_if_exception, stop_after_attempt, wait_none

from fakesite import STATS, make_client


def transient(error: BaseException) -> bool:
    return isinstance(error, httpx.HTTPStatusError) and error.response.status_code >= 500


@retry(retry=retry_if_exception(transient), stop=stop_after_attempt(4), wait=wait_none(), reraise=True)
async def get(client: httpx.AsyncClient, path: str) -> None:
    (await client.get(path)).raise_for_status()


async def check(client: httpx.AsyncClient, path: str) -> tuple[str, str]:
    try:
        await get(client, path)
        return path, "ok"
    except httpx.HTTPStatusError as e:
        return path, f"HTTP {e.response.status_code}"


async def main() -> None:
    async with make_client() as client:
        report = dict(sorted(await asyncio.gather(*(check(client, p) for p in ["/p1", "/flaky", "/missing"]))))
    print(report)
    print(dict(sorted(STATS["calls"].items())))


asyncio.run(main())
```

```text
{'/flaky': 'ok', '/missing': 'HTTP 404', '/p1': 'ok'}
{'/flaky': 3, '/missing': 1, '/p1': 1}
```

</details>
