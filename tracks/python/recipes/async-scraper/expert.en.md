---
title: "An async scraper: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: async-scraper
part: 2
tags: [web-scraping,asyncio,httpx,semaphore,retries,crawler]
versions: "Python 3.15, httpx 0.29, beautifulsoup4 4.15, tenacity 9.2.1"
status: draft
updated: 2026-12-04
---

# An async scraper: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2.

## The crawl queue

A site crawl grows as things are found: you need a queue of addresses, a fixed number of workers and a set of addresses already seen.

```python
import asyncio
from urllib.parse import urljoin, urlsplit

import httpx
from bs4 import BeautifulSoup

from fakesite import STATS, make_client


async def worker(client: httpx.AsyncClient, queue: asyncio.Queue, seen: set[str], titles: dict[str, str]) -> None:
    while True:
        path = await queue.get()
        try:
            response = await client.get(path)
            if response.status_code == 200:
                soup = BeautifulSoup(response.text, "html.parser")
                titles[path] = soup.title.string if soup.title else "(no title)"
                for a in soup.find_all("a", href=True):
                    link = urlsplit(urljoin(str(response.url), a["href"])).path
                    if link not in seen:                    # the frontier never repeats a page
                        seen.add(link)
                        queue.put_nowait(link)
        finally:
            queue.task_done()


async def crawl(start: str, workers: int = 3) -> dict[str, str]:
    queue: asyncio.Queue[str] = asyncio.Queue()
    seen, titles = {start}, {}
    queue.put_nowait(start)
    async with make_client() as client:
        tasks = [asyncio.create_task(worker(client, queue, seen, titles)) for _ in range(workers)]
        await queue.join()                                  # wait until every queued page is processed
        for task in tasks:
            task.cancel()
    return titles


titles = asyncio.run(crawl("/"))
print(dict(sorted(titles.items())))
print("pages fetched:", sum(STATS["calls"].values()), "| max in flight:", STATS["max_active"])
```

```text
{'/': '(no title)', '/p1': 'Page 1', '/p2': 'Page 2', '/p4': 'Page 4'}
pages fetched: 6 | max in flight: 3
```

- `queue.join()` returns when all added addresses are processed; the workers are cancelled after it.
- The `seen` set stops a page from being visited twice (here `/p2` is found both on the home page and on `/p1` but requested once; without `seen` the crawl would loop on mutual links).
- `/flaky` answers 503 here — the page did not make it into the result; in a real crawl it must be put back into the queue with a retry ([tenacity](../../libraries/tenacity/overview.en.md)).
- Concurrency is limited by the number of workers (3).

Normalize addresses before `seen`: remove fragments (`#...`), lowercase the host, add/remove the trailing `/` consistently, drop tracking parameters.

## Rate limiting

```python
import asyncio


class RateLimiter:
    """Allow at most `rate` starts per second (a simple spacing limiter)."""

    def __init__(self, rate: float) -> None:
        self._interval = 1 / rate
        self._lock = asyncio.Lock()
        self._next = 0.0

    async def wait(self) -> None:
        async with self._lock:
            loop = asyncio.get_running_loop()
            now = loop.time()
            start = max(now, self._next)
            self._next = start + self._interval
        await asyncio.sleep(start - now)


async def main() -> None:
    limiter = RateLimiter(rate=50)                 # 50 requests per second -> 20 ms apart
    loop = asyncio.get_running_loop()
    started = []

    async def job() -> None:
        await limiter.wait()
        started.append(loop.time())

    begin = loop.time()
    await asyncio.gather(*(job() for _ in range(5)))
    elapsed = loop.time() - begin
    print("5 requests spread over at least 80 ms:", elapsed >= 0.08 - 0.005)


asyncio.run(main())
```

```text
5 requests spread over at least 80 ms: True
```

Concurrency (`Semaphore`) is how many requests are in flight; rate is how many start per second. Fast responses with low concurrency can still give dozens of requests per second; for a strict pace you need a limiter (an interval between starts or a "token bucket").

## Politeness and law

```python
from urllib.robotparser import RobotFileParser

rules = """
User-agent: *
Disallow: /private/
Crawl-delay: 2
""".strip().splitlines()

parser = RobotFileParser()
parser.parse(rules)
print(parser.can_fetch("learn-scraper", "https://site.test/p1"))
print(parser.can_fetch("learn-scraper", "https://site.test/private/data"))
print(parser.crawl_delay("learn-scraper"))
```

```text
True
False
2
```

- Read `robots.txt` (`urllib.robotparser`) and respect `Disallow` and `Crawl-delay`.
- Set a `User-Agent` with a contact so the owner can reach you.
- Read the site's terms of use; personal data and copyright are governed by law, not by what a library can do.
- Cache responses and use conditional requests (`ETag`, `If-Modified-Since`); do not download the same thing again.
- If there is an API or a data dump, use it.

## Edges and gotchas

- **Blocking code in a coroutine** (`requests`, heavy HTML parsing, `time.sleep`) freezes all the requests: parsing of big pages goes to `asyncio.to_thread` or a process pool.
- **Task leaks.** Workers that were not cancelled keep the event loop alive; always cancel and await.
- **Memory.** `gather` over a million addresses creates a million coroutines at once; use a queue or batches.
- **Cancellation and `finally`.** When a task is cancelled call `task_done()` in `finally`, otherwise `queue.join()` hangs.
- **Encodings and broken HTML.** For parsing use `response.text` and an explicit parser ([Beautiful Soup](../../libraries/beautifulsoup/expert.en.md)).
- **Redirects and relative links.** The base for `urljoin` is the address *after* the redirect (`response.url`).
- **Site protection.** Captchas, IP limits and dynamic content are not solved by "one more retry".

## Alternatives

- **Scrapy**: a framework with a queue, pipelines, scheduling, politeness out of the box.
- **Playwright/Selenium**: a browser for JavaScript pages.
- **requests + threads**: simpler but scales worse to thousands of connections.
- **The site's API**: more stable and permitted.

## Interview questions

<details><summary>1. Why asyncio rather than threads for scraping?</summary>

The task is bound by waiting on the network, not by the CPU: thousands of requests in flight on one thread are cheaper than thousands of threads; asyncio makes the waiting points explicit.

→ [basics](basics.en.md#the-task)

</details>

<details><summary>2. How do you limit the number of simultaneous requests?</summary>

`asyncio.Semaphore(N)` around the request (or `httpx.Limits`); without a limit `gather` over a thousand addresses opens a thousand connections.

→ [advanced](advanced.en.md#limiting-concurrency)

</details>

<details><summary>3. Which errors are worth retrying?</summary>

Temporary ones: network errors and timeouts, `5xx`, `429` (respecting `Retry-After`). `404`, `401`, `403` and parsing errors are not retried — a retry will not help.

→ [advanced](advanced.en.md#retries)

</details>

<details><summary>4. How does `asyncio.gather` differ from `TaskGroup`?</summary>

By default `gather` raises the first error while the other tasks keep running; `TaskGroup` cancels the others on an error and collects the exceptions into an `ExceptionGroup`. For "one page must not bring down the rest" catch errors inside the task.

→ [advanced](advanced.en.md#errors-and-taskgroup)

</details>

<details><summary>5. Why timeouts?</summary>

Without them a hung server hangs the task forever; set an overall and network timeouts (`httpx.Timeout`, `asyncio.timeout`).

→ [advanced](advanced.en.md#timeouts-and-headers)

</details>

<details><summary>6. What is a polite scraper?</summary>

It introduces itself with a `User-Agent`, respects `robots.txt` and `Crawl-delay`, limits the rate, caches and does not overload the site; the site's terms and the law matter more than technical possibility.

→ [expert](expert.en.md#politeness-and-law)

</details>

<details><summary>7. How do you avoid visiting a page twice?</summary>

A set of seen addresses (a frontier + `seen`), URL normalization (no fragments, consistent case and slash).

→ [expert](expert.en.md#the-crawl-queue)

</details>

<details><summary>8. Why a queue and workers?</summary>

The crawl grows as links are found: a queue (`asyncio.Queue`) with a fixed number of workers limits concurrency and memory; `queue.join()` waits for completion.

→ [expert](expert.en.md#the-crawl-queue)

</details>

<details><summary>9. How does a rate limit differ from a concurrency limit?</summary>

Concurrency — how many requests at once; rate — how many start per second. Fast responses with low concurrency can still exceed the allowed pace.

→ [expert](expert.en.md#rate-limiting)

</details>

<details><summary>10. When is an asyncio scraper not suitable?</summary>

The page is built by JavaScript (a browser is needed), the site is protected against bots, or there is an API; for a large crawl — Scrapy.

→ [expert](expert.en.md#alternatives)

</details>


## Related materials

- [Production](advanced.en.md)
- [15 · Concurrency](../../modules/15-concurrency/overview.en.md)
- [httpx](../../libraries/httpx/overview.en.md) · [tenacity](../../libraries/tenacity/overview.en.md)

## Sources

- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [urllib.robotparser](https://docs.python.org/3/library/urllib.robotparser.html)
- [RFC 9309: Robots Exclusion Protocol](https://www.rfc-editor.org/rfc/rfc9309)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
- [Scrapy](https://docs.scrapy.org/en/latest/)
