---
title: "An async scraper"
lang: en
track: python
kind: recipe
doc: overview
slug: async-scraper
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-11
---

# An async scraper

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to write an asynchronous page scraper — fast but polite: with a concurrency limit, retries and error handling.

## In short

A scraper spends most of its time waiting for network responses. [asyncio](../../modules/14-asyncio/overview.en.md) lets many requests be in flight on one thread, [httpx](../../libraries/httpx/overview.en.md) makes the requests, [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md) parses the HTML, [tenacity](../../libraries/tenacity/overview.en.md) retries temporary failures. The main thing is not to overload the site: limit concurrency and rate. All the examples work without a network: a fake server (`httpx.MockTransport`).

## Key ideas

- One `AsyncClient` for the whole application (it reuses connections).
- `asyncio.gather`/`TaskGroup` run the requests in parallel.
- A `Semaphore` limits the number of simultaneous requests.
- Retry only temporary errors (network, `5xx`, `429`), with exponential backoff.
- One bad page must not bring down the rest.
- A queue with workers and a set of seen addresses — for crawling a site.
- `User-Agent`, `robots.txt`, a rate limit — politeness.

## Minimal example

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

## When to use and when not

| Situation | Choice |
|---|---|
| Hundreds to thousands of static pages, network waiting | this recipe |
| Pages built by JavaScript | Playwright |
| The site has an API | the API, not HTML |
| A large regular crawl with storage and a schedule | Scrapy |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | async `httpx` requests, `BeautifulSoup` parsing, `asyncio.gather`, page titles |
| [2. Advanced theory](advanced.en.md) | limiting concurrency with `Semaphore`, `tenacity` retries, timeouts, error handling, politeness to the server |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [httpx](../../libraries/httpx/overview.en.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md) · [tenacity](../../libraries/tenacity/overview.en.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)
- Recipe: background tasks
- Analogues: [C#: a resilient HTTP client](../../../csharp/recipes/http-client-resilience/overview.en.md)
