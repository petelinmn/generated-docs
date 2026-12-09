---
title: "Упражнения: REST как архитектурный стиль"
lang: ru
track: software-design
kind: module
doc: exercises
slug: 15-rest-architecture
part: 4
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# Упражнения: REST как архитектурный стиль

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

Для упражнений 2 и 3 нужны сервер и клиент из [основ](basics.ru.md):

```python
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


def start(routes):
    """Run a tiny HTTP server; routes(method, path, headers, body) -> (status, headers, payload)."""
    class Handler(BaseHTTPRequestHandler):
        protocol_version = "HTTP/1.1"

        def handle_any(self):
            length = int(self.headers.get("Content-Length") or 0)
            body = json.loads(self.rfile.read(length)) if length else None
            status, headers, payload = routes(self.command, self.path, self.headers, body)
            data = b"" if payload is None else json.dumps(payload).encode()
            self.send_response(status)
            for name, value in headers.items():
                self.send_header(name, value)
            if status not in (204, 304):                   # these responses have no body
                self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            if status not in (204, 304):
                self.wfile.write(data)

        do_GET = do_POST = do_PUT = do_PATCH = do_DELETE = handle_any

        def log_message(self, *args):
            pass

    server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server


def call(server, method, path, body=None, headers=None):
    """Return (status, response headers with lower-case names, parsed JSON or None)."""
    conn = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
    data = None if body is None else json.dumps(body)
    sent = dict(headers or {})
    if data is not None:
        sent["Content-Type"] = "application/json"
    conn.request(method, path, body=data, headers=sent)
    resp = conn.getresponse()
    raw = resp.read()
    result = (resp.status, {k.lower(): v for k, v in resp.getheaders()}, json.loads(raw) if raw else None)
    conn.close()
    return result
```

## 1. 🟢 Маршрутизатор с `405` и `Allow`

**Задача:** для таблицы ресурсов `/orders` (`GET`, `POST`), `/orders/{id}` (`GET`, `PUT`, `DELETE`) и `/orders/{id}/payment` (`POST`) напиши `dispatch(method, path)`, который возвращает `404` для неизвестного адреса, `405` с заголовком `Allow` для неподдерживаемого метода и `200` в остальных случаях.

**Ожидаемый результат:**

```text
GET /orders/5 (200, {})
PATCH /orders/5 (405, {'Allow': 'DELETE, GET, PUT'})
GET /orders/5/payment (405, {'Allow': 'POST'})
GET /users (404, {})
```

<details><summary>Подсказка</summary>

Сначала найди шаблон по адресу (часть `{id}` подходит любому сегменту), и только потом проверяй метод: если шаблон найден, но метода в нём нет, это `405`, а не `404`.

</details>

<details><summary>Решение</summary>

```python
ROUTES = {                                   # path pattern -> allowed methods
    "/orders": {"GET", "POST"},
    "/orders/{id}": {"GET", "PUT", "DELETE"},
    "/orders/{id}/payment": {"POST"},
}


def match(path):
    parts = path.strip("/").split("/")
    for pattern in ROUTES:
        pparts = pattern.strip("/").split("/")
        if len(parts) == len(pparts) and all(p == q or q == "{id}" for p, q in zip(parts, pparts)):
            return pattern
    return None


def dispatch(method, path):
    pattern = match(path)
    if pattern is None:
        return 404, {}
    allowed = ROUTES[pattern]
    if method not in allowed:                # the resource exists, the method does not: 405, not 404
        return 405, {"Allow": ", ".join(sorted(allowed))}
    return 200, {}


for method, path in [("GET", "/orders/5"), ("PATCH", "/orders/5"), ("GET", "/orders/5/payment"), ("GET", "/users")]:
    print(method, path, dispatch(method, path))
```

```text
GET /orders/5 (200, {})
PATCH /orders/5 (405, {'Allow': 'DELETE, GET, PUT'})
GET /orders/5/payment (405, {'Allow': 'POST'})
GET /users (404, {})
```

</details>

## 2. 🟡 Клиент с условными запросами

**Задача:** напиши `ETagClient.get(path)`: он запоминает `ETag` и тело ответа, при повторном запросе отправляет `If-None-Match` и на `304` возвращает сохранённую копию. Проверь на сервере, где после второго запроса данные меняются; посчитай, сколько тел сервер реально отправил.

**Ожидаемый результат:**

```text
({'v': 1}, 'downloaded')
({'v': 1}, 'from cache')
({'v': 2}, 'downloaded')
2 bodies sent over the network
```

<details><summary>Подсказка</summary>

Храни в словаре `путь → (etag, тело)`. Если ответ `304`, тела в ответе нет: верни то, что сохранено. Если `200`, обнови запись.

</details>

<details><summary>Решение</summary>

```python
import hashlib

data = {"v": 1}
network_bodies = []                             # bodies the server really sent


def etag():
    return '"' + hashlib.sha256(json.dumps(data, sort_keys=True).encode()).hexdigest()[:8] + '"'


def routes(method, path, headers, body):
    if headers.get("If-None-Match") == etag():
        return 304, {"ETag": etag()}, None
    network_bodies.append(dict(data))
    return 200, {"ETag": etag()}, data


class ETagClient:
    def __init__(self, server):
        self.server, self.cache = server, {}

    def get(self, path):
        headers = {}
        if path in self.cache:
            headers["If-None-Match"] = self.cache[path][0]     # revalidate instead of downloading again
        status, response_headers, body = call(self.server, "GET", path, headers=headers)
        if status == 304:
            return self.cache[path][1], "from cache"
        self.cache[path] = (response_headers["etag"], body)
        return body, "downloaded"


server = start(routes)
client = ETagClient(server)
print(client.get("/data"))
print(client.get("/data"))
data["v"] = 2
print(client.get("/data"))
print(len(network_bodies), "bodies sent over the network")
server.shutdown()
```

```text
({'v': 1}, 'downloaded')
({'v': 1}, 'from cache')
({'v': 2}, 'downloaded')
2 bodies sent over the network
```

</details>

## 3. 🔴 Опрос долгой операции с `Retry-After`

**Задача:** напиши `wait_for(server, path, sleep, max_attempts)`, которая опрашивает ресурс-операцию, ждёт столько секунд, сколько просит сервер в `Retry-After`, и возвращает результат, когда статус `done`. Ожидание выполняется переданной функцией `sleep`, чтобы тест не ждал по-настоящему. Проверь на сервере, который два раза просит подождать 1 и 2 секунды.

**Ожидаемый результат:**

```text
42 [1, 2]
```

<details><summary>Подсказка</summary>

Читай заголовок `retry-after` из ответа (по умолчанию 1), вызывай `sleep(секунды)` между опросами и ограничь число попыток, чтобы не опрашивать вечно.

</details>

<details><summary>Решение</summary>

```python
replies = [(200, {"Retry-After": "1"}, {"status": "running"}),
           (200, {"Retry-After": "2"}, {"status": "running"}),
           (200, {}, {"status": "done", "result": 42})]


def routes(method, path, headers, body):
    return replies.pop(0)


def wait_for(server, path, sleep, max_attempts=10):
    for _ in range(max_attempts):
        status, headers, body = call(server, "GET", path)
        if body["status"] == "done":
            return body["result"]
        sleep(int(headers.get("retry-after", 1)))       # obey the server's hint, never poll in a tight loop
    raise TimeoutError("operation did not finish")


server = start(routes)
slept = []                                      # a fake sleep: the test stays fast and deterministic
print(wait_for(server, "/operations/1", slept.append), slept)
server.shutdown()
```

```text
42 [1, 2]
```

Для настоящего клиента передайте `time.sleep`, добавьте верхнюю границу общего времени и экспоненциальную паузу, если сервер не прислал `Retry-After`.

</details>
