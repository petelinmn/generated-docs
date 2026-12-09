---
title: "Упражнения: HTTP"
lang: ru
track: networks
kind: module
doc: exercises
slug: 05-http
part: 4
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: HTTP

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Собрать запрос вручную

**Задача:** напиши `build_request(method, host, path, headers=None, body=b"")`, которая возвращает байты запроса HTTP/1.1: строка запроса, `Host`, переданные заголовки, при непустом теле — `Content-Length` (в байтах), пустая строка и тело.

**Ожидаемый результат** (для `GET` с `Accept` и для `POST` с телом `héllo`):

```text
b'GET /a?x=1 HTTP/1.1\r\nHost: example.test\r\nAccept: text/html\r\n\r\n'
b'POST /orders HTTP/1.1\r\nHost: example.test\r\nContent-Type: text/plain\r\nContent-Length: 6\r\n\r\nh\xc3\xa9llo'
```

<details><summary>Подсказка</summary>

Собери список строк, склей их через `\r\n`, добавь ещё один `\r\n\r\n` в конец и закодируй. Длину считай по закодированному телу.

</details>

<details><summary>Решение</summary>

```python
def build_request(method, host, path, headers=None, body=b""):
    lines = [f"{method} {path} HTTP/1.1", f"Host: {host}"]
    for name, value in (headers or {}).items():
        lines.append(f"{name}: {value}")
    if body:
        lines.append(f"Content-Length: {len(body)}")
    return ("\r\n".join(lines) + "\r\n\r\n").encode() + body


print(build_request("GET", "example.test", "/a?x=1", {"Accept": "text/html"}))
print(build_request("POST", "example.test", "/orders", {"Content-Type": "text/plain"}, "héllo".encode()))
```

```text
b'GET /a?x=1 HTTP/1.1\r\nHost: example.test\r\nAccept: text/html\r\n\r\n'
b'POST /orders HTTP/1.1\r\nHost: example.test\r\nContent-Type: text/plain\r\nContent-Length: 6\r\n\r\nh\xc3\xa9llo'
```

Длина тела считается в байтах: `é` занимает два байта в UTF-8, поэтому `Content-Length: 6`.

</details>

## 2. 🟡 Разобрать ответ

**Задача:** напиши `parse_response(raw)`, которая возвращает кортеж `(код, причина, заголовки, тело)`. Имена заголовков приведи к нижнему регистру, а тело обрежь по `Content-Length`.

**Ожидаемый результат:**

```text
(404, 'Not Found', {'content-type': 'text/plain', 'content-length': '4'}, b'nope')
```

<details><summary>Подсказка</summary>

Раздели байты по первой пустой строке (`partition`), первую строку разбей на три части (`split(" ", 2)`), остальные — по первому двоеточию.

</details>

<details><summary>Решение</summary>

```python
def parse_response(raw):
    head, _, body = raw.partition(b"\r\n\r\n")
    status_line, *header_lines = head.decode("iso-8859-1").split("\r\n")
    version, code, reason = status_line.split(" ", 2)
    headers = {}
    for line in header_lines:
        name, _, value = line.partition(":")
        headers[name.strip().lower()] = value.strip()
    length = int(headers.get("content-length", len(body)))
    return int(code), reason, headers, body[:length]


raw = b"HTTP/1.1 404 Not Found\r\nContent-Type: text/plain\r\nContent-Length: 4\r\n\r\nnope-extra"
print(parse_response(raw))
```

```text
(404, 'Not Found', {'content-type': 'text/plain', 'content-length': '4'}, b'nope')
```

Лишние байты после заявленной длины (`-extra`) не относятся к этому ответу: на живом соединении они были бы началом следующего.

</details>

## 3. 🔴 Клиент с условными запросами

**Задача:** реализуй класс `CachingClient(fetch)`: при первом запросе он сохраняет `ETag` и тело, при следующих отправляет `If-None-Match`, а на `304` возвращает сохранённое тело. Проверь на «поддельном» сервере и убедись, что условные заголовки действительно уходят.

**Ожидаемый результат:**

```text
b'payload' b'payload' b'payload'
[{}, {'If-None-Match': '"v1"'}, {'If-None-Match': '"v1"'}]
```

<details><summary>Подсказка</summary>

Хранилище — словарь `url → (etag, body)`. Заголовок добавляй только если запись уже есть. На `304` тело ответа пусто, поэтому возвращай сохранённое.

</details>

<details><summary>Решение</summary>

```python
class CachingClient:
    """Conditional-GET client: keeps (etag, body) per URL and revalidates with If-None-Match."""

    def __init__(self, fetch):
        self.fetch, self.store = fetch, {}        # fetch(url, headers) -> (status, headers, body)

    def get(self, url):
        headers = {}
        if url in self.store:
            headers["If-None-Match"] = self.store[url][0]
        status, resp_headers, body = self.fetch(url, headers)
        if status == 304:
            return self.store[url][1]
        if "ETag" in resp_headers:
            self.store[url] = (resp_headers["ETag"], body)
        return body


calls = []


def fake_server(url, headers):
    calls.append(dict(headers))
    if headers.get("If-None-Match") == '"v1"':
        return 304, {}, b""
    return 200, {"ETag": '"v1"'}, b"payload"


client = CachingClient(fake_server)
print(client.get("/x"), client.get("/x"), client.get("/x"))
print(calls)
```

```text
b'payload' b'payload' b'payload'
[{}, {'If-None-Match': '"v1"'}, {'If-None-Match': '"v1"'}]
```

Первый запрос ушёл без условного заголовка (`{}`), остальные — с `If-None-Match`; сервер ответил `304`, а клиент отдал копию из хранилища.

</details>
