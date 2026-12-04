---
title: "Exercises: httpx"
lang: en
track: python
kind: library
doc: exercises
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# Exercises: httpx

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 An API client

**Task:** a class `UsersAPI(client)` with a `get_user(id)` method: returns a dict, `None` for 404; other errors propagate. Check with `MockTransport`.

**Expected result:** `{'id': 1}`, `None`, `HTTPStatusError 500`.

<details><summary>Hint</summary>

Check `status_code == 404` before `raise_for_status()`.

</details>

<details><summary>Solution</summary>

```python
import httpx


class UsersAPI:
    def __init__(self, client: httpx.Client) -> None:
        self.client = client

    def get_user(self, user_id: int) -> dict | None:
        r = self.client.get(f"/users/{user_id}")
        if r.status_code == 404:
            return None
        r.raise_for_status()
        return r.json()


def server(request: httpx.Request) -> httpx.Response:
    user_id = int(request.url.path.rsplit("/", 1)[1])
    if user_id == 1:
        return httpx.Response(200, json={"id": 1})
    return httpx.Response(404 if user_id == 2 else 500)


api = UsersAPI(httpx.Client(base_url="https://api", transport=httpx.MockTransport(server)))
print(api.get_user(1), api.get_user(2))
try:
    api.get_user(3)
except httpx.HTTPStatusError as e:
    print(type(e).__name__, e.response.status_code)
```

```text
{'id': 1} None
HTTPStatusError 500
```

</details>

## 2. 🟡 Concurrent download

**Task:** a function `fetch_all(urls, limit)` on `AsyncClient` downloads all pages with a concurrency limit and returns a dict url → body length; failed requests get `-1`.

**Expected result:** `{'https://s/a': 1, 'https://s/bb': 2, 'https://s/fail': -1}`.

<details><summary>Hint</summary>

`Semaphore`, `gather`, `try/except httpx.HTTPError`.

</details>

<details><summary>Solution</summary>

```python
import asyncio

import httpx


async def fetch_all(client: httpx.AsyncClient, urls: list[str], limit: int) -> dict[str, int]:
    sem = asyncio.Semaphore(limit)

    async def one(url: str) -> int:
        async with sem:
            try:
                r = await client.get(url)
                r.raise_for_status()
                return len(r.content)
            except httpx.HTTPError:
                return -1

    return dict(zip(urls, await asyncio.gather(*(one(u) for u in urls))))


def server(request: httpx.Request) -> httpx.Response:
    path = request.url.path.strip("/")
    return httpx.Response(500) if path == "fail" else httpx.Response(200, content=path.encode())


async def main() -> None:
    async with httpx.AsyncClient(transport=httpx.MockTransport(server)) as client:
        print(await fetch_all(client, ["https://s/a", "https://s/bb", "https://s/fail"], limit=2))


asyncio.run(main())
```

```text
{'https://s/a': 1, 'https://s/bb': 2, 'https://s/fail': -1}
```

</details>

## 3. 🔴 Token refresh

**Task:** an `httpx.Auth` subclass that adds a token and, on a 401 response, gets a new token from a `refresh()` function and retries the request once.

**Expected result:** `200 refreshed: 1`.

<details><summary>Hint</summary>

In `auth_flow`, after `response = yield request`, check the code and do a second `yield`.

</details>

<details><summary>Solution</summary>

```python
import httpx


class RefreshingAuth(httpx.Auth):
    def __init__(self, token: str, refresh) -> None:
        self.token, self.refresh, self.refreshes = token, refresh, 0

    def auth_flow(self, request: httpx.Request):
        request.headers["Authorization"] = f"Bearer {self.token}"
        response = yield request
        if response.status_code == 401:
            self.token = self.refresh()
            self.refreshes += 1
            request.headers["Authorization"] = f"Bearer {self.token}"
            yield request


def server(request: httpx.Request) -> httpx.Response:
    ok = request.headers["Authorization"] == "Bearer fresh"
    return httpx.Response(200 if ok else 401)


auth = RefreshingAuth("expired", refresh=lambda: "fresh")
with httpx.Client(transport=httpx.MockTransport(server), auth=auth) as c:
    print(c.get("https://api/data").status_code, "refreshed:", auth.refreshes)
```

```text
200 refreshed: 1
```

</details>
