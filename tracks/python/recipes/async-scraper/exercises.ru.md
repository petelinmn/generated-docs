---
title: "Упражнения: Асинхронный скрейпер"
lang: ru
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

# Упражнения: Асинхронный скрейпер

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Все заголовки

**Задача:** соберите заголовки `/p1`, `/p2`, `/p4`, `/flaky` параллельно; для не-200 кладите `None`.

**Ожидаемый результат:** `{'/flaky': None, '/p1': 'Page 1', '/p2': 'Page 2', '/p4': 'Page 4'}`.

<details><summary>Подсказка</summary>

`gather`, `response.status_code`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Не больше двух

**Задача:** скачайте 8 адресов, не допуская более двух запросов в пути; убедитесь по `STATS["max_active"]` и что все 8 ответов получены.

**Ожидаемый результат:** `8 responses, max in flight: 2`.

<details><summary>Подсказка</summary>

`Semaphore(2)`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Отчёт об обходе

**Задача:** сделайте обход с повторами: `/flaky` повторяется до 4 раз (временные 503), `/missing` не повторяется. Верните словарь `{путь: "ok" | "HTTP 404"}` и число обращений к каждому пути.

**Ожидаемый результат:** `{'/flaky': 'ok', '/missing': 'HTTP 404', '/p1': 'ok'}` и вызовы `{'/flaky': 3, '/missing': 1, '/p1': 1}`.

<details><summary>Подсказка</summary>

`tenacity` с условием на `HTTPStatusError` и коды `>= 500`.

</details>

<details><summary>Решение</summary>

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
