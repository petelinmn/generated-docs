---
title: "HTTP: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 05-http
part: 1
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Почти всё, что ты открываешь в браузере или вызываешь из кода как «API», работает по HTTP. Понимание сообщений, методов и статусов позволяет читать трафик, отлаживать интеграции и проектировать API, которые ведут себя предсказуемо.

## Запрос и ответ

HTTP/1.1 — текстовый протокол. Запрос состоит из строки запроса, заголовков, пустой строки и необязательного тела; строки разделяет пара символов `\r\n`. Ответ устроен так же, но начинается со строки статуса. Ниже — настоящий сервер на loopback и запрос, написанный руками поверх сокета:

```python
import socket
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        body = b"hello"
        self.send_response(200)
        self.send_header("Content-Type", "text/plain")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


server = HTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
port = server.server_address[1]

with socket.create_connection(("127.0.0.1", port)) as s:
    s.sendall(b"GET /hello HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n")
    raw = b""
    while chunk := s.recv(4096):
        raw += chunk
head, _, body = raw.partition(b"\r\n\r\n")
lines = head.decode().split("\r\n")
print(lines[0])
print([l for l in lines[1:] if not l.startswith(("Date", "Server"))])
print(body)
server.shutdown()
```

```text
HTTP/1.1 200 OK
['Content-Type: text/plain', 'Content-Length: 5']
b'hello'
```

Заголовок `Host` обязателен в HTTP/1.1: на одном адресе может жить много сайтов, и сервер выбирает нужный по этому заголовку. `Content-Length` говорит, сколько байт тела читать. Заголовки `Date` и `Server` в выводе отфильтрованы, потому что они меняются от запуска к запуску.

## Методы

| Метод | Смысл | Безопасный | Идемпотентный |
|---|---|---|---|
| `GET` | прочитать ресурс | да | да |
| `HEAD` | как `GET`, но только заголовки | да | да |
| `POST` | создать ресурс или запустить действие | нет | нет |
| `PUT` | заменить ресурс целиком | нет | да |
| `PATCH` | изменить часть ресурса | нет | нет (зависит от формата) |
| `DELETE` | удалить ресурс | нет | да |
| `OPTIONS` | узнать, что разрешено | да | да |

**Безопасный** метод не меняет состояние сервера. **Идемпотентный** метод при повторе даёт то же состояние, что и после первого вызова. Это важно для повторов при сбоях сети: `PUT` можно безопасно повторить, а повтор `POST` может создать дубликат.

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = []          # POST appends a new order each time
profile = {}         # PUT replaces the same resource


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def _reply(self, code, body):
        self.send_response(code)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_POST(self):
        orders.append(self.rfile.read(int(self.headers["Content-Length"])))
        self._reply(201, b"created")

    def do_PUT(self):
        profile["name"] = self.rfile.read(int(self.headers["Content-Length"]))
        self._reply(200, b"stored")

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
for method, path in (("POST", "/orders"), ("POST", "/orders"), ("PUT", "/profile"), ("PUT", "/profile")):
    c.request(method, path, body=b"x")
    c.getresponse().read()
print(len(orders), len(profile))
server.shutdown()
```

```text
2 1
```

Два `POST` дали два заказа, два `PUT` — одно значение профиля.

## Коды статуса

Первая цифра задаёт класс:

```python
import base64


def status_class(code):
    return {1: "informational", 2: "success", 3: "redirect", 4: "client error", 5: "server error"}[code // 100]


print([(c, status_class(c)) for c in (101, 200, 204, 301, 304, 404, 429, 503)])

token = "Basic " + base64.b64encode(b"alice:s3cret").decode()
print(token)
print(base64.b64decode(token.removeprefix("Basic ")))
```

```text
[(101, 'informational'), (200, 'success'), (204, 'success'), (301, 'redirect'), (304, 'redirect'), (404, 'client error'), (429, 'client error'), (503, 'server error')]
Basic YWxpY2U6czNjcmV0
b'alice:s3cret'
```

Самые частые коды:

| Код | Название | Когда |
|---|---|---|
| 200 | OK | успех |
| 201 | Created | ресурс создан |
| 204 | No Content | успех без тела |
| 301 / 302 | Moved Permanently / Found | перенаправление |
| 304 | Not Modified | кеш клиента актуален |
| 400 | Bad Request | запрос некорректен |
| 401 | Unauthorized | нужна аутентификация |
| 403 | Forbidden | доступ запрещён |
| 404 | Not Found | ресурса нет |
| 429 | Too Many Requests | превышен лимит |
| 500 | Internal Server Error | ошибка сервера |
| 503 | Service Unavailable | сервер временно недоступен |

Схема `Basic` в примере только кодирует пару `логин:пароль` в base64 — это не шифрование, поэтому без [TLS](../06-tls/overview.ru.md) такой заголовок читается любым наблюдателем на пути.

## Заголовки

Заголовок — строка `Имя: значение`; имена не зависят от регистра. Основные:

- `Host` — имя сервера, к которому обращаются;
- `Content-Type` и `Content-Length` — формат и размер тела;
- `Accept` — какие форматы клиент готов принять;
- `Authorization` — учётные данные;
- `User-Agent` — программа клиента;
- `Location` — адрес для перенаправления;
- `Cache-Control`, `ETag` — кеширование ([продвинутая теория](advanced.ru.md)).

## URL и cookie

Адрес ресурса разбирается на части; параметры запроса идут после `?`, фрагмент (`#top`) браузер на сервер не отправляет. Состояние между запросами переносят **cookie**: сервер присылает заголовок `Set-Cookie`, клиент возвращает значение в заголовке `Cookie`.

```python
from http.cookies import SimpleCookie
from urllib.parse import parse_qs, urlsplit

u = urlsplit("https://user@example.test:8443/a/b?q=dns&q=ttl&page=2#top")
print(u.scheme, u.hostname, u.port, u.path, parse_qs(u.query), u.fragment)

c = SimpleCookie()
c["sid"] = "abc123"
c["sid"]["path"] = "/"
c["sid"]["httponly"] = True
c["sid"]["samesite"] = "Lax"
c["sid"]["max-age"] = 3600
print(c.output())

req = SimpleCookie("sid=abc123; theme=dark")
print({k: m.value for k, m in req.items()})
```

```text
https example.test 8443 /a/b {'q': ['dns', 'ttl'], 'page': ['2']} top
Set-Cookie: sid=abc123; HttpOnly; Max-Age=3600; Path=/; SameSite=Lax
{'sid': 'abc123', 'theme': 'dark'}
```

Атрибуты cookie: `HttpOnly` скрывает её от JavaScript, `SameSite` ограничивает отправку с чужих сайтов, `Max-Age` задаёт срок жизни, `Secure` разрешает отправку только по HTTPS.

## Ошибки новичков

- ❌ Использовать `GET` для действий, меняющих данные → ✅ менять состояние через `POST`, `PUT`, `DELETE`.
- ❌ Считать `401` и `403` одним и тем же → ✅ `401` — «не представился», `403` — «известен, но нельзя».
- ❌ Хранить секреты в URL → ✅ URL попадают в журналы и историю; секреты передают в заголовках или теле.
- ❌ Повторять `POST` после таймаута без защиты → ✅ ключ идемпотентности или `PUT`.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [Python: http.server](https://docs.python.org/3/library/http.server.html)
- [Python: http.cookies](https://docs.python.org/3/library/http.cookies.html)
