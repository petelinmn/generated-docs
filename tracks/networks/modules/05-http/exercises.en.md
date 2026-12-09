---
title: "Exercises: HTTP"
lang: en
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

# Exercises: HTTP

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Build a request by hand

**Task:** write `build_request(method, host, path, headers=None, body=b"")` that returns the bytes of an HTTP/1.1 request: the request line, `Host`, the given headers, `Content-Length` (in bytes) for a non-empty body, an empty line and the body.

**Expected result** (for a `GET` with `Accept` and a `POST` with the body `héllo`):

```text
b'GET /a?x=1 HTTP/1.1\r\nHost: example.test\r\nAccept: text/html\r\n\r\n'
b'POST /orders HTTP/1.1\r\nHost: example.test\r\nContent-Type: text/plain\r\nContent-Length: 6\r\n\r\nh\xc3\xa9llo'
```

<details><summary>Hint</summary>

Collect a list of lines, join them with `\r\n`, append one more `\r\n\r\n` at the end and encode. Count the length on the encoded body.

</details>

<details><summary>Solution</summary>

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

The body length is counted in bytes: `é` takes two bytes in UTF-8, hence `Content-Length: 6`.

</details>

## 2. 🟡 Parse a response

**Task:** write `parse_response(raw)` that returns a tuple `(code, reason, headers, body)`. Lowercase the header names and cut the body by `Content-Length`.

**Expected result:**

```text
(404, 'Not Found', {'content-type': 'text/plain', 'content-length': '4'}, b'nope')
```

<details><summary>Hint</summary>

Split the bytes at the first empty line (`partition`), split the first line into three parts (`split(" ", 2)`), and the rest at the first colon.

</details>

<details><summary>Solution</summary>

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

The extra bytes after the declared length (`-extra`) do not belong to this response: on a live connection they would be the start of the next one.

</details>

## 3. 🔴 A client with conditional requests

**Task:** implement a class `CachingClient(fetch)`: on the first request it saves the `ETag` and the body, on later ones sends `If-None-Match`, and on `304` returns the stored body. Check it against a "fake" server and make sure the conditional headers really go out.

**Expected result:**

```text
b'payload' b'payload' b'payload'
[{}, {'If-None-Match': '"v1"'}, {'If-None-Match': '"v1"'}]
```

<details><summary>Hint</summary>

The store is a dictionary `url → (etag, body)`. Add the header only if an entry already exists. On `304` the response body is empty, so return the stored one.

</details>

<details><summary>Solution</summary>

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

The first request went without a conditional header (`{}`), the rest with `If-None-Match`; the server answered `304` and the client returned the copy from its store.

</details>
