---
title: "Упражнения: httpx"
lang: ru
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

# Упражнения: httpx

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Клиент API

**Задача:** класс `UsersAPI(client)` с методом `get_user(id)`: возвращает словарь, а для 404 — `None`; другие ошибки пробрасывает. Проверьте с `MockTransport`.

**Ожидаемый результат:** `{'id': 1}`, `None`, `HTTPStatusError 500`.

<details><summary>Подсказка</summary>

Проверьте `status_code == 404` до `raise_for_status()`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Параллельная загрузка

**Задача:** функция `fetch_all(urls, limit)` на `AsyncClient` скачивает все страницы с ограничением параллелизма и возвращает словарь url → длина тела; упавшие запросы — значение `-1`.

**Ожидаемый результат:** `{'https://s/a': 1, 'https://s/bb': 2, 'https://s/fail': -1}`.

<details><summary>Подсказка</summary>

`Semaphore`, `gather`, `try/except httpx.HTTPError`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Обновление токена

**Задача:** подкласс `httpx.Auth`, который добавляет токен, а при ответе 401 получает новый токен функцией `refresh()` и повторяет запрос один раз.

**Ожидаемый результат:** `200 refreshed: 1`.

<details><summary>Подсказка</summary>

В `auth_flow` после `response = yield request` проверьте код и сделайте второй `yield`.

</details>

<details><summary>Решение</summary>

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
