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
updated: 2026-12-24
---

# HTTP: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 03](../03-tcp-and-udp/basics.ru.md) дал надёжный поток байтов, [модуль 04](../04-dns/basics.ru.md) — адрес сервера по имени. HTTP — протокол прикладного уровня, который задаёт, что именно пересылать по этому потоку. К концу модуля читатель умеет:

- разобрать структуру запроса и ответа HTTP/1.1;
- выбирать метод и код статуса и понимать идемпотентность;
- пользоваться заголовками кэширования и условными запросами;
- читать URL и cookie.

## Модель: заказ в ресторане по бланку

**HTTP** — текстовый протокол «запрос — ответ». Аналогия — бланк заказа: в запросе указано **что сделать** (метод: `GET` — получить, `POST` — создать, `PUT` — заменить, `DELETE` — удалить), **над чем** (путь в URL) и дополнительные сведения (**заголовки**: тип содержимого, язык, авторизация); в ответе — **код статуса** (`2xx` — успех, `3xx` — перенаправление, `4xx` — ошибка клиента, `5xx` — ошибка сервера), заголовки и тело. Сервер не помнит предыдущие запросы (протокол **без состояния**): состояние передаётся явно, например через **cookie**. Метод называется **идемпотентным**, если повтор даёт тот же результат, что одно выполнение: `GET`, `PUT`, `DELETE` — да, `POST` — нет, и это определяет, что можно безопасно повторять после таймаута.

```mermaid
sequenceDiagram
  participant C as Клиент
  participant S as Сервер
  C->>S: GET /orders/1
  S-->>C: 200 OK + ETag "a1b2" + тело
  C->>S: GET /orders/1 + If-None-Match "a1b2"
  S-->>C: 304 Not Modified (без тела)
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`http.server`, `http.client`). Запуск: `python app.py`. Порт выбирает ядро; соединение клиента закрывается перед остановкой сервера.

## Сценарий: API заказов с кэшированием и повтором запросов

Небольшой HTTP-сервер хранит заказы в памяти и поддерживает `GET`, `POST`, `PUT`, `DELETE`. Клиент проверяет два свойства протокола, важных для надёжных интеграций: условные запросы с `ETag` (клиент не скачивает заново неизменившийся ответ) и поведение методов при повторе после таймаута (`POST` создаёт дубликаты, `PUT` — нет). Сервер и клиент работают в одном процессе на loopback.

`app.py`:

```python
import hashlib
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer

ORDERS = {1: {"item": "book", "qty": 1}}
NEXT_ID = [2]

class Api(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=b"", headers=()):
        self.send_response(status)
        for k, v in headers:
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        if body and self.command != "HEAD":
            self.wfile.write(body)

    def order_id(self):
        try:
            return int(self.path.rsplit("/", 1)[1])
        except ValueError:
            return None

    def read_json(self):
        return json.loads(self.rfile.read(int(self.headers.get("Content-Length", 0))))

    def do_GET(self):
        oid = self.order_id()
        if self.path.startswith("/orders/") and oid in ORDERS:
            body = json.dumps(ORDERS[oid], sort_keys=True).encode()
            etag = '"' + hashlib.sha256(body).hexdigest()[:8] + '"'
            if self.headers.get("If-None-Match") == etag:
                return self.reply(304, headers=[("ETag", etag)])
            return self.reply(200, body, [("Content-Type", "application/json"),
                                          ("ETag", etag), ("Cache-Control", "max-age=60")])
        self.reply(404)

    def do_POST(self):                      # not idempotent: every call creates
        if self.path != "/orders":
            return self.reply(404)
        oid = NEXT_ID[0]
        NEXT_ID[0] += 1
        ORDERS[oid] = self.read_json()
        self.reply(201, headers=[("Location", f"/orders/{oid}")])

    def do_PUT(self):                       # idempotent: same call, same result
        oid = self.order_id()
        existed = oid in ORDERS
        ORDERS[oid] = self.read_json()
        self.reply(204 if existed else 201)

    def do_DELETE(self):
        self.reply(204 if ORDERS.pop(self.order_id(), None) is not None else 404)

    def log_message(self, *args):
        pass

server = HTTPServer(("127.0.0.1", 0), Api)
threading.Thread(target=server.serve_forever, daemon=True).start()
conn = http.client.HTTPConnection("127.0.0.1", server.server_port)

def call(method, path, body=None, headers=None):
    data = json.dumps(body) if body is not None else None
    conn.request(method, path, data, headers or {})
    r = conn.getresponse()
    return r.status, r.read(), r

status, body, r = call("GET", "/orders/1")
etag = r.getheader("ETag")
print("GET:", status, body.decode(), "| Cache-Control:", r.getheader("Cache-Control"))
status, body, _ = call("GET", "/orders/1", headers={"If-None-Match": etag})
print("GET with If-None-Match:", status, "body bytes:", len(body))
print("GET unknown:", call("GET", "/orders/99")[0])

# a client retries after a timeout: POST duplicates, PUT does not
for _ in range(2):
    call("POST", "/orders", {"item": "pen", "qty": 3})
posted = [k for k, v in ORDERS.items() if v["item"] == "pen"]
print("two POST retries created", len(posted), "orders")
for _ in range(2):
    print("PUT retry:", call("PUT", "/orders/50", {"item": "ink", "qty": 1})[0])
print("orders with item ink:", sum(1 for v in ORDERS.values() if v["item"] == "ink"))

# the cached copy becomes stale when the resource changes
call("PUT", "/orders/1", {"item": "book", "qty": 2})
status, body, _ = call("GET", "/orders/1", headers={"If-None-Match": etag})
print("after update, old ETag:", status, body.decode())
print("DELETE twice:", call("DELETE", "/orders/50")[0], call("DELETE", "/orders/50")[0])
conn.close()
server.shutdown()
```

```text
GET: 200 {"item": "book", "qty": 1} | Cache-Control: max-age=60
GET with If-None-Match: 304 body bytes: 0
GET unknown: 404
two POST retries created 2 orders
PUT retry: 201
PUT retry: 204
orders with item ink: 1
after update, old ETag: 200 {"item": "book", "qty": 2}
DELETE twice: 204 404
```

### Разбор

- Первый `GET` возвращает `200`, тело JSON и два заголовка: `ETag` — отпечаток версии ресурса, `Cache-Control: max-age=60` — разрешение хранить ответ минуту без обращения к серверу.
- Повторный `GET` с `If-None-Match: <ETag>` получает `304 Not Modified` без тела (`body bytes: 0`): клиент использует свою копию, сеть экономит передачу данных. Неизвестный заказ — `404`.
- Два повтора `POST /orders` создали два заказа: метод не идемпотентен, и клиент, не получивший ответ, не знает, выполнилось ли первое обращение. Два повтора `PUT /orders/50` дали `201` (создан) и `204` (уже был, заменён) и один заказ `ink`: идемпотентный метод безопасно повторять. Для `POST` тот же эффект даёт ключ идемпотентности, который клиент присылает в заголовке.
- После изменения заказа старый `ETag` перестал совпадать, поэтому сервер ответил `200` с новым телом: условный запрос не вернёт устаревшее. Повтор `DELETE` даёт `204`, затем `404`: метод идемпотентен по состоянию (заказа нет), но статус ответа различается.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| публичный API, веб-страницы | HTTP: универсальный и поддерживается везде | собственный протокол |
| неизменяемые данные, часто читаемые | `Cache-Control` и `ETag`, [CDN](../11-load-balancing-and-cdn/overview.ru.md) | запрос полного ответа каждый раз |
| повтор запроса после таймаута | идемпотентные методы (`PUT`, `DELETE`) или ключ идемпотентности для `POST` | слепой повтор `POST` |
| постоянный двусторонний поток событий | WebSocket, SSE ([модуль 09](../09-realtime-and-rpc/overview.ru.md)) | опрос раз в секунду |
| много мелких запросов | HTTP/2 и HTTP/3 ([модуль 07](../07-http2-http3/overview.ru.md)) | HTTP/1.1 без keep-alive |
| защита передачи | HTTPS ([модуль 06](../06-tls/overview.ru.md)) | HTTP по открытой сети |

Сравнение с аналогами: HTTP/1.1 — текст, одно соединение обслуживает запросы по очереди; HTTP/2 мультиплексирует запросы бинарно, HTTP/3 переносит их на QUIC. REST-API — договорённость о том, как использовать методы и статусы; gRPC и GraphQL используют HTTP как транспорт, но задают свои форматы ([модуль 09](../09-realtime-and-rpc/overview.ru.md)). Для проверки безопасности веб-приложений см. [безопасность приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Отправьте `GET /orders/1` без `If-None-Match`. Какой статус и сколько байт тела?
2. Выполните `PUT /orders/1` с тем же содержимым, что уже хранится, и повторите `GET` со старым `ETag`. Какой статус?
3. Замените в повторах `PUT /orders/50` на `POST /orders`. Сколько заказов `ink` будет?

<details>
<summary>Ответы</summary>

1. `200` и полное тело (26 байт): без условного заголовка сервер не знает, что у клиента уже есть копия.
2. `304`: `ETag` вычисляется от содержимого, а оно не изменилось, поэтому отпечаток тот же. Запись без изменений не обесценивает кэш.
3. Два: каждый `POST` создаёт новый заказ. Идемпотентность — свойство метода и реализации сервера, а не клиента.

</details>

## Итоги

- Запрос состоит из метода, пути, заголовков и необязательного тела; ответ — из кода статуса, заголовков и тела.
- Метод определяет смысл и идемпотентность: повторять безопасно `GET`, `PUT`, `DELETE`.
- Класс статуса сообщает, кто виноват: 4xx — клиент, 5xx — сервер.
- `ETag` и `If-None-Match` позволяют не скачивать неизменившийся ответ (`304`); `Cache-Control` разрешает хранить ответ.
- HTTP не хранит состояние: сессия передаётся cookie или токеном.

**Дальше:** как защитить этот обмен шифрованием — TLS в [модуле 06](../06-tls/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md), [DNS](../04-dns/overview.ru.md)

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [Python: http.server](https://docs.python.org/3/library/http.server.html)
- [Python: http.cookies](https://docs.python.org/3/library/http.cookies.html)
