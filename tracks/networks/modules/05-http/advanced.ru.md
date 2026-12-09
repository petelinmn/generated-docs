---
title: "HTTP: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 05-http
part: 2
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Постоянные соединения (keep-alive)

Каждое новое TCP-соединение стоит рукопожатия ([TCP и UDP](../03-tcp-and-udp/overview.ru.md)). HTTP/1.0 по умолчанию закрывал соединение после ответа, HTTP/1.1 держит его открытым и пускает по нему много запросов подряд. Сервер на loopback считает, с каких клиентских портов к нему приходили запросы:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


def make(version):
    peers = set()

    class H(BaseHTTPRequestHandler):
        protocol_version = version

        def do_GET(self):
            peers.add(self.client_address[1])
            body = b"hello"
            self.send_response(200)
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            if self.command == "GET":
                self.wfile.write(body)

        do_HEAD = do_GET

        def log_message(self, *a):
            pass

    s = ThreadingHTTPServer(("127.0.0.1", 0), H)
    threading.Thread(target=s.serve_forever, daemon=True).start()
    return s, peers


for version in ("HTTP/1.0", "HTTP/1.1"):
    s, peers = make(version)
    c = http.client.HTTPConnection("127.0.0.1", s.server_address[1])
    for _ in range(3):
        c.request("GET", "/")
        c.getresponse().read()
    print(version, "TCP connections for 3 requests:", len(peers))
    c.request("HEAD", "/")
    r = c.getresponse()
    print("HEAD", r.status, r.getheader("content-LENGTH"), r.read())
    c.close()
    s.shutdown()
```

```text
HTTP/1.0 TCP connections for 3 requests: 3
HEAD 200 5 b''
HTTP/1.1 TCP connections for 3 requests: 1
HEAD 200 5 b''
```

Три запроса к серверу HTTP/1.0 потребовали три соединения, к HTTP/1.1 — одно. Ответ на `HEAD` содержит заголовок `Content-Length: 5`, но тела нет: заголовки описывают то, что вернул бы `GET`.

## Как узнать конец тела

Клиенту нужно понять, где кончается ответ, если соединение остаётся открытым. Есть три способа: `Content-Length` (длина известна заранее), **chunked** (`Transfer-Encoding: chunked`, когда длина заранее неизвестна) и закрытие соединения. Chunked-тело состоит из кусков: размер в шестнадцатеричной записи, `\r\n`, данные, `\r\n`; нулевой размер завершает тело.

```python
def parse_chunked(raw: bytes) -> bytes:
    body, pos = b"", 0
    while True:
        eol = raw.index(b"\r\n", pos)
        size = int(raw[pos:eol], 16)
        pos = eol + 2
        if size == 0:
            return body
        body += raw[pos:pos + size]
        pos += size + 2


wire = b"5\r\nhello\r\n7\r\n, world\r\n0\r\n\r\n"
print(parse_chunked(wire))

def encode_chunked(parts):
    return b"".join(f"{len(p):x}\r\n".encode() + p + b"\r\n" for p in parts) + b"0\r\n\r\n"

print(encode_chunked([b"hello", b", world"]) == wire)
```

```text
b'hello, world'
True
```

## Условные запросы и ETag

`ETag` — «отпечаток» версии ресурса. Клиент запоминает его и в следующем запросе отправляет в `If-None-Match`. Если версия не изменилась, сервер отвечает `304 Not Modified` без тела и экономит трафик:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

ETAG = '"v1"'


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        not_modified = self.headers.get("If-None-Match") == ETAG
        body = b"" if not_modified else b"payload"
        self.send_response(304 if not_modified else 200)
        self.send_header("ETag", ETAG)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/x")
r = c.getresponse()
etag = r.getheader("ETag")
print(r.status, r.read(), etag)
c.request("GET", "/x", headers={"If-None-Match": etag})
r = c.getresponse()
print(r.status, r.read())
server.shutdown()
```

```text
200 b'payload' "v1"
304 b''
```

Похожий механизм работает с датами: `Last-Modified` и `If-Modified-Since`.

## Кеширование

`Cache-Control` управляет тем, сколько клиент или промежуточный кеш (прокси, CDN) может использовать ответ без обращения к серверу:

| Директива | Смысл |
|---|---|
| `max-age=N` | ответ свеж N секунд |
| `no-cache` | можно хранить, но перед использованием надо проверить на сервере |
| `no-store` | нигде не сохранять |
| `public` / `private` | можно ли хранить в общем кеше или только в кеше пользователя |
| `immutable` | ресурс не изменится, пока свеж |

Простая модель свежести:

```python
def parse_cache_control(value):
    out = {}
    for part in value.split(","):
        k, _, v = part.strip().partition("=")
        out[k.lower()] = int(v) if v.isdigit() else (v or True)
    return out


def is_fresh(headers, age_seconds):
    cc = parse_cache_control(headers.get("Cache-Control", ""))
    if "no-store" in cc or "no-cache" in cc:
        return False
    return age_seconds < cc.get("max-age", 0)


h = {"Cache-Control": "public, max-age=60"}
print(parse_cache_control(h["Cache-Control"]))
print([is_fresh(h, t) for t in (0, 59, 60, 61)])
print(is_fresh({"Cache-Control": "no-cache, max-age=60"}, 1))
```

```text
{'public': True, 'max-age': 60}
[True, True, False, False]
False
```

`no-cache` означает «проверяй», а не «не кешируй»: чтобы запретить хранение, используют `no-store`. Для статических файлов с хешем в имени (`app.3f9a1c.js`) ставят длинный `max-age`, а для HTML — короткий или `no-cache`.

## Диапазоны и перенаправления

Заголовок `Range` просит часть ресурса: сервер отвечает `206 Partial Content` и `Content-Range`. Так работают докачка и перемотка видео. Перенаправление задаётся кодом 3xx и заголовком `Location`:

| Код | Метод в следующем запросе | Кеш |
|---|---|---|
| 301 | обычно меняется на `GET` | постоянное |
| 302 | обычно меняется на `GET` | временное |
| 307 | сохраняется | временное |
| 308 | сохраняется | постоянное |

```python
import http.client
import threading
import urllib.error
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

DATA = b"0123456789"


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def _send(self, code, body=b"", headers=()):
        self.send_response(code)
        for k, v in headers:
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path == "/old":
            self._send(301, headers=[("Location", "/new")])
        elif self.path == "/new":
            self._send(200, b"new page", [("X-Method", "GET")])
        elif self.path == "/data":
            rng = self.headers.get("Range")
            if rng:
                start, end = rng.removeprefix("bytes=").split("-")
                s, e = int(start), int(end)
                self._send(206, DATA[s:e + 1], [("Content-Range", f"bytes {s}-{e}/{len(DATA)}")])
            else:
                self._send(200, DATA, [("Accept-Ranges", "bytes")])

    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path == "/form":
            self._send(302, headers=[("Location", "/new")])
        elif self.path == "/form307":
            self._send(307, headers=[("Location", "/post-target")])
        else:
            self._send(200, b"posted " + self.command.encode(), [("X-Method", "POST")])

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
base = f"http://127.0.0.1:{server.server_address[1]}"

c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/old")
r = c.getresponse(); r.read()
print(r.status, r.getheader("Location"))
c.request("GET", "/data", headers={"Range": "bytes=2-5"})
r = c.getresponse()
print(r.status, r.getheader("Content-Range"), r.read())

resp = urllib.request.urlopen(base + "/old")
print(resp.status, resp.url.removeprefix(base), resp.read())

req = urllib.request.Request(base + "/form", data=b"a=1", method="POST")
resp = urllib.request.urlopen(req)
print(resp.status, resp.url.removeprefix(base), resp.headers["X-Method"])

req = urllib.request.Request(base + "/form307", data=b"a=1", method="POST")
try:
    urllib.request.urlopen(req)
except urllib.error.HTTPError as e:
    print("HTTPError", e.code)
server.shutdown()
```

```text
301 /new
206 bytes 2-5/10 b'2345'
200 /new b'new page'
200 /new GET
HTTPError 307
```

`urllib` превратил `POST` после `302` в `GET`, а на `307` (где метод нужно сохранить) вернул ошибку, не повторив запрос. Для перенаправления формы с сохранением метода сервер должен использовать 307 или 308, а клиент — сам решать, безопасно ли повторять тело.

## CORS

Браузер по политике одного источника (same-origin policy) не даёт странице с одного источника читать ответы другого. **CORS** (Cross-Origin Resource Sharing) — способ, которым сервер разрешает это через заголовки. Для «непростых» запросов (например, `PUT` или `Authorization`) браузер сначала отправляет **preflight** — запрос `OPTIONS` с вопросом, что разрешено.

```python
ALLOWED = {"https://app.example.test"}


def cors_headers(origin, method):
    """Headers the server sends back; an empty dict means the browser will block the response."""
    if origin not in ALLOWED:
        return {}
    headers = {"Access-Control-Allow-Origin": origin, "Vary": "Origin"}
    if method == "OPTIONS":                          # preflight request
        headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE"
        headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization"
        headers["Access-Control-Max-Age"] = "600"
    return headers


print(cors_headers("https://app.example.test", "GET"))
print(cors_headers("https://evil.example.test", "GET"))
print(sorted(cors_headers("https://app.example.test", "OPTIONS")))
```

```text
{'Access-Control-Allow-Origin': 'https://app.example.test', 'Vary': 'Origin'}
{}
['Access-Control-Allow-Headers', 'Access-Control-Allow-Methods', 'Access-Control-Allow-Origin', 'Access-Control-Max-Age', 'Vary']
```

CORS защищает пользователя в браузере, а не сервер: запрос `curl` ему не подчиняется. Не отражай любой `Origin` без проверки и не сочетай `Access-Control-Allow-Origin: *` с учётными данными.

## Лучшие практики

- Повторяй автоматически только идемпотентные запросы; для `POST` используй ключ идемпотентности.
- Всегда задавай `Content-Type`, а в ответах API — корректные коды статуса.
- Кешируй статику долго, версионируя имена файлов, а динамику — коротко или с `ETag`.
- Ставь таймауты на соединение и чтение; не полагайся на бесконечное ожидание.
- Переиспользуй соединения (пул) вместо открытия нового на каждый запрос.

## Частые ошибки

- ❌ Путать `no-cache` и `no-store` → ✅ `no-cache` разрешает хранить, но требует проверки.
- ❌ Отдавать `200` с сообщением об ошибке в теле → ✅ использовать 4xx и 5xx.
- ❌ Открывать соединение на каждый запрос → ✅ пул keep-alive соединений.
- ❌ Разрешать CORS для всех источников вместе с cookie → ✅ явный список источников.

## Сравнение с другими треками

- В [Python](../../../python/overview.ru.md) клиент `http.client` из примеров работает на низком уровне; прикладной код обычно использует библиотеки вроде `httpx` с пулом соединений.
- В [system design](../../../system-design/overview.ru.md) кеширование по `Cache-Control` и `ETag` — основа работы CDN и обратных прокси.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/CORS)
- [Python: urllib.request](https://docs.python.org/3/library/urllib.request.html)
