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
updated: 2026-12-24
---

# An async scraper: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 14 · asyncio](../../modules/14-asyncio/basics.en.md), [httpx](../../libraries/httpx/overview.en.md), [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md), [tenacity](../../libraries/tenacity/overview.en.md) · **Time:** ~30 min.

## What this recipe is about

Collecting data from pages is limited not by the processor but by waiting: the request has gone out and the program idles until the answer comes. If addresses are visited one by one, the time grows as the sum of all waits. Pages do not depend on each other, so they can be requested at the same time, and the total time approaches the longest single request. The recipe assembles an asynchronous scraper from the track's libraries: [httpx](../../libraries/httpx/overview.en.md) downloads, [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md) parses, [tenacity](../../libraries/tenacity/overview.en.md) retries on failures, and `asyncio` manages parallelism.

By the end of the recipe the reader can:

- download several pages at once through one `AsyncClient`;
- limit the number of parallel requests with a semaphore;
- retry temporary failures and not lose the other pages because of one bad one;
- test the scraper without a network using a fake server.

## How an asynchronous scraper works

An analogy: waiters and a kitchen. One waiter (a thread of execution) takes orders from dozens of tables. Having sent an order to the kitchen, they do not stand and wait at the window but go to another table; when the dish is ready they return to the first. Tables are pages, the kitchen is the site. But the kitchen has a limit: if the waiter floods it with a hundred orders at once, it will not cope, so simultaneous orders to the kitchen are limited.

```mermaid
flowchart TD
    A["List of addresses"] --> B["gather: start all coroutines"]
    B --> C{"Semaphore: free ≤ limit?"}
    C -->|wait| C
    C -->|enter| D["get_html: httpx request"]
    D --> E{"Error?"}
    E -->|5xx / network| F["tenacity: retry"]
    F --> D
    E -->|4xx| G["Record error CODE"]
    E -->|success| H["Beautiful Soup: title"]
    G --> I["Results dictionary"]
    H --> I
```

New terms:

- **Coroutine** — an `async def` function that can suspend at `await`, giving way to others.
- **Semaphore (`asyncio.Semaphore`)** — a counter of permits: inside the block there are never more than the given number of coroutines at once.
- **`gather`** — starting a set of coroutines at once and collecting their results in the order of the arguments.
- **Fake server (mock)** — a function instead of a network that returns predefined responses; tests become fast and repeatable.
- **Politeness** — limiting the request rate and respecting a site's rules so as not to load someone else's server.

The examples were run on Python 3.15.2, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1.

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

## A scenario: crawling a catalogue with a limit and retries

The task is to collect the titles of all pages the home page links to. Conditions: no more than two requests at once, temporary failures (`503`) are retried up to three times, and a `404` page must not bring the crawl down — its result is recorded as an error. The fake server from `fakesite.py` (above) answers with a 50 ms delay and returns `503` twice on `/flaky`.

```python
import asyncio
from urllib.parse import urljoin

import httpx
from bs4 import BeautifulSoup
from tenacity import retry, retry_if_exception, stop_after_attempt, wait_none

from fakesite import STATS, make_client


def transient(exc: BaseException) -> bool:
    return isinstance(exc, httpx.TransportError) or (
        isinstance(exc, httpx.HTTPStatusError) and exc.response.status_code >= 500
    )


@retry(retry=retry_if_exception(transient), stop=stop_after_attempt(3), wait=wait_none(), reraise=True)
async def get_html(client: httpx.AsyncClient, path: str) -> str:
    response = await client.get(path)
    response.raise_for_status()
    return response.text


async def crawl(paths: list[str], limit: int = 2) -> dict[str, str]:
    """Return {path: title or error}; never lets one bad page break the rest."""
    sem = asyncio.Semaphore(limit)                  # at most `limit` requests at once

    async with make_client() as client:
        async def one(path: str) -> tuple[str, str]:
            async with sem:
                try:
                    html = await get_html(client, path)
                except httpx.HTTPStatusError as e:
                    return path, f"error {e.response.status_code}"
                title = BeautifulSoup(html, "html.parser").title
                return path, title.string if title else "no title"

        return dict(await asyncio.gather(*(one(p) for p in paths)))


async def main() -> None:
    async with make_client() as client:
        root = BeautifulSoup((await client.get("/")).text, "html.parser")
    paths = [urljoin("https://site.test/", a["href"]).removeprefix("https://site.test") for a in root.find_all("a", href=True)]
    results = await crawl(paths)
    for path, title in results.items():
        print(f"{path:10} {title}")
    print("max parallel requests:", STATS["max_active"], "| /flaky calls:", STATS["calls"]["/flaky"])


asyncio.run(main())
```

```text
/p1        Page 1
/p2        Page 2
/p4        Page 4
/flaky     Flaky page
/missing   error 404
max parallel requests: 2 | /flaky calls: 3
```

### Walkthrough

- Five addresses are processed in one `crawl` call; the result is a dictionary `{address: title or error}` in the order of the input list.
- `/flaky` got `503` twice and `200` the third time: `tenacity` repeated the request inside `get_html` (the counter shows 3 calls), and the page was finally parsed like an ordinary one.
- `/missing` returned `404`: `raise_for_status()` threw `HTTPStatusError`, the `transient` predicate did not count it as temporary, there was no retry, and the entry `error 404` went into the result. The other pages did not suffer because the error is caught inside `one`.
- `Semaphore(2)` kept no more than two requests at once: `max parallel requests: 2` is a value the fake server itself counted in `STATS["max_active"]`.
- Five addresses of 50 ms each with two parallel requests give three "waves" instead of five sequential ones, and the gain grows with the number of pages.
- `title.string if title else "no title"` protects against a page without a title: `soup.title` would return `None`.

## Politeness and resilience

Parallelism is a double-edged weapon. A hundred simultaneous requests to one site look like an attack, and the site is entitled to block the client. So the parallelism limit is not an optimisation but a mandatory part of a scraper: a check with `limit=10` showed that all five requests go out at once (`max_active == 5`), while `limit=2` holds two. For real sites the limit is chosen small (units), a pause between requests is added, `robots.txt` and the terms of use are respected, and a `User-Agent` with a contact is given.

Resilience is the second task. In a crawl of a thousand pages at least one will fail, so the error of one page must be localised, as here: an error result is a result too. The retry limit matters: a check with `stop_after_attempt(2)` left `/flaky` with the result `error 503` — the scraper honestly reported that the page could not be obtained instead of endless attempts. All errors should be written to a log ([the logging recipe](../logging-setup/overview.en.md)) and a final summary given: how many pages were collected, how many not and why.

Blocking code in a coroutine is the main enemy of an asynchronous scraper. A call to `requests.get` or `time.sleep` inside `async def` stops the event loop, and all "parallel" requests line up in a queue. For heavy synchronous work (parsing huge documents) `asyncio.to_thread` is used ([the background tasks recipe](../background-tasks/overview.en.md)).

## What to do with the collected data

Titles in a dictionary are only an intermediate result. Usually a scraper goes on: the data is validated (for example, with [Pydantic](../../libraries/pydantic/overview.en.md) models: a page without a title or with an empty price is a reason for a warning), saved to a database ([module 20](../../modules/20-databases/basics.en.md)) and compared with the previous crawl to find changes. It is better to save in portions as data arrives rather than all at the end: then a failure at the thousandth page does not cost the loss of the previous nine hundred ninety-nine.

A separate question is repeated runs. If a crawl is interrupted, repeating it entirely is wasteful and impolite to the site. Remember the addresses already processed successfully and skip them; for pages that link to each other keep a set of visited addresses so as not to go in circles. These techniques are the next level of the recipe, and the basic scheme stays the same: limited parallelism, retries of temporary failures and localisation of errors.

## When to use what

| Task | Solution | Why |
|---|---|---|
| dozens and hundreds of pages, waiting for the network | `asyncio` + `AsyncClient` | simultaneous requests in one thread |
| a few pages, a one-off run | an ordinary `httpx.Client` in a loop | simpler code |
| thousands of pages, a queue, retries, storage | Scrapy | a ready crawler with a scheduler |
| data is available through an API | [httpx](../../libraries/httpx/overview.en.md) + JSON | more stable and permitted |
| the page is built by JavaScript | browser automation | there is no data in the HTML |
| heavy CPU parsing of documents | processes ([module 15](../../modules/15-concurrency/basics.en.md)) | asynchrony does not speed up the processor |

Comparison: in C# the analogue is `HttpClient` with `Task.WhenAll` and `SemaphoreSlim`; in JavaScript — `Promise.all` with a pool. The constructs are the same: start a set of tasks and limit parallelism with a counter.

## Try it yourself

1. Run `crawl(paths, limit=10)`. How many requests will be in flight at once?
2. Reduce the number of attempts to two. What becomes of `/flaky`?
3. What happens if the `try/except` around `get_html` in the `one` function is removed?
4. Why can `await client.get(...)` not be replaced here with `requests.get(...)`?

<details>
<summary>Answers</summary>

1. Five: all addresses start at once (`max_active == 5`), the semaphore no longer holds back.
2. The result is `error 503`: after the second failed attempt `tenacity` re-raises the original exception (`reraise=True`), and `one` records the error code.
3. The `HTTPStatusError` from `/missing` would come out of `gather` and interrupt the whole crawl: the other results would be lost.
4. `requests.get` blocks the thread and the event loop: the requests would line up in a queue, and there would be no parallelism.

</details>

## Summary

- Waiting for the network is a reason for asynchrony: `gather` starts requests at once, the total time is close to the longest one.
- One `AsyncClient` for the whole crawl; blocking code in coroutines is unacceptable.
- Parallelism is limited with a semaphore: a matter of politeness and protection against blocking.
- Temporary failures are retried by tenacity, permanent ones (4xx) are recorded as an error result.
- One page's error must not bring the crawl down; the scraper is tested on a fake server without a network.

**Next:** the [production level](advanced.en.md) adds pauses between requests, address deduplication and saving results.

## Related materials

- [Production](advanced.en.md)
- [httpx](../../libraries/httpx/overview.en.md) · [Beautiful Soup](../../libraries/beautifulsoup/overview.en.md)

## Sources

- [asyncio: gather](https://docs.python.org/3/library/asyncio-task.html#asyncio.gather)
- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: MockTransport](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Beautiful Soup: documentation](https://www.crummy.com/software/BeautifulSoup/bs4/doc/)
