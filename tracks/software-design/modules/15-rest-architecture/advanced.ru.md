---
title: "REST как архитектурный стиль: продвинутая теория"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST как архитектурный стиль: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры используют тот же маленький сервер и клиент, что в [основах](basics.ru.md):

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

## Гипермедиа и HATEOAS

**HATEOAS** (hypermedia as the engine of application state) — часть единого интерфейса: ответ содержит не только данные, но и **ссылки на допустимые сейчас действия**. Клиент не собирает адреса по документации, а идёт по ссылкам из ответа, как человек по гиперссылкам страницы. Сервер при этом решает, какие действия возможны: у нового заказа есть `pay` и `cancel`, у оплаченного — только `refund`:

```python
state = {"status": "new"}


def representation():
    links = {"self": {"href": "/orders/7"}}
    if state["status"] == "new":                      # the server decides which actions are possible now
        links["pay"] = {"href": "/orders/7/payment", "method": "POST"}
        links["cancel"] = {"href": "/orders/7", "method": "DELETE"}
    elif state["status"] == "paid":
        links["refund"] = {"href": "/orders/7/refund", "method": "POST"}
    return {"id": 7, "status": state["status"], "_links": links}


def routes(method, path, headers, body):
    if method == "GET" and path == "/orders/7":
        return 200, {}, representation()
    if method == "POST" and path == "/orders/7/payment" and state["status"] == "new":
        state["status"] = "paid"
        return 200, {}, representation()
    return 409, {}, {"error": f"not allowed in status {state['status']}"}


server = start(routes)
order = call(server, "GET", "/orders/7")[2]
print(sorted(order["_links"]))
link = order["_links"]["pay"]                        # the client follows a link, it does not build a URL
order = call(server, link["method"], link["href"])[2]
print(order["status"], sorted(order["_links"]))
print(call(server, "POST", "/orders/7/payment")[::2])   # a stale client tries to pay again
server.shutdown()
```

```text
['cancel', 'pay', 'self']
paid ['refund', 'self']
(409, {'error': 'not allowed in status paid'})
```

Клиент нашёл ссылку `pay` в ответе и выполнил её. После оплаты ссылки `pay` и `cancel` исчезли, а повторная попытка «устаревшего» клиента получила `409 Conflict`. Правила переходов остались на сервере, и клиенту не нужно их копировать.

Что это даёт и чего стоит:

- ✅ Сервер может менять адреса и добавлять переходы, клиент, который идёт по ссылкам, это переживёт.
- ✅ Логику «можно ли сейчас отменить» не нужно дублировать в клиентах.
- ❌ Клиенты всё равно должны знать **смысл** ссылок (например, `rel="pay"`), поэтому нужны согласованные имена отношений (IANA link relations, RFC 8288) и документация.
- ❌ Ответы больше, а универсальных клиентов для JSON без договорённости о формате почти нет (форматы: HAL, JSON:API, Siren).
- Разумный компромисс: ссылки на состояния и действия, доступные из текущего, плюс постоянные адреса корневых коллекций.

## Кэширование

Ограничение «кэшируемость» работает через заголовки ответа ([RFC 9111](https://www.rfc-editor.org/rfc/rfc9111)). Главное в `Cache-Control`: `max-age=N` (ответ свежий N секунд), `no-cache` (хранить можно, но перед каждым использованием спрашивать сервер), `no-store` (не хранить вообще), `private` / `public` (можно ли хранить в общем кэше). Упрощённая модель решения кэша:

```python
def cache_decision(response_headers, age_seconds):
    """What a cache may do with a stored response (simplified from RFC 9111)."""
    directives = {d.strip().split("=")[0]: d.strip().partition("=")[2]
                  for d in response_headers.get("Cache-Control", "").split(",") if d.strip()}
    if "no-store" in directives:
        return "do not store"
    if "no-cache" in directives:
        return "store, but revalidate before every use"
    if "max-age" in directives:
        lifetime = int(directives["max-age"])
        if age_seconds < lifetime:
            return f"fresh: serve from cache ({lifetime - age_seconds} s left)"
        return "stale: revalidate with If-None-Match" if "ETag" in response_headers else "stale: fetch again"
    return "no explicit lifetime: heuristics may apply"


h = {"Cache-Control": "max-age=60", "ETag": '"v1"'}
print(cache_decision(h, 10))
print(cache_decision(h, 90))
print(cache_decision({"Cache-Control": "no-cache", "ETag": '"v1"'}, 5))
print(cache_decision({"Cache-Control": "no-store"}, 5))
print(cache_decision({"Cache-Control": "max-age=60"}, 90))
```

```text
fresh: serve from cache (50 s left)
stale: revalidate with If-None-Match
store, but revalidate before every use
do not store
stale: fetch again
```

Свежий ответ отдаётся без обращения к серверу; устаревший с `ETag` можно **проверить** дешёвым условным запросом. Разница между `no-cache` и `no-store` часто путается: первое про проверку перед использованием, второе про запрет хранения.

## Условные запросы: ETag

`ETag` — «отпечаток» версии представления. Клиент возвращает его в заголовках:

- `If-None-Match: "tag"` в `GET`: если версия не изменилась, сервер отвечает `304 Not Modified` без тела, и клиент берёт копию из кэша;
- `If-Match: "tag"` в `PUT`/`DELETE`: операция выполняется, только если ресурс не менялся с момента чтения. Это **оптимистичная конкурентность**: если версия устарела, сервер отвечает `412 Precondition Failed`, а если заголовка нет вообще и сервер его требует, `428 Precondition Required`.

```python
import hashlib

doc = {"id": 1, "title": "draft"}


def etag(obj):
    canonical = json.dumps(obj, sort_keys=True, separators=(",", ":"))     # same content, same bytes
    return '"' + hashlib.sha256(canonical.encode()).hexdigest()[:12] + '"'


def routes(method, path, headers, body):
    global doc
    if method == "GET":
        if headers.get("If-None-Match") == etag(doc):
            return 304, {"ETag": etag(doc)}, None                      # nothing changed: no body
        return 200, {"ETag": etag(doc), "Cache-Control": "no-cache"}, doc
    if method == "PUT":
        match = headers.get("If-Match")
        if match is None:
            return 428, {}, {"error": "If-Match is required"}          # Precondition Required
        if match != etag(doc):
            return 412, {"ETag": etag(doc)}, {"error": "the document changed"}   # Precondition Failed
        doc = {"id": 1, **body}
        return 200, {"ETag": etag(doc)}, doc


server = start(routes)
status, headers, body = call(server, "GET", "/doc")
tag = headers["etag"]
print(status, tag, headers["cache-control"])
print(call(server, "GET", "/doc", headers={"If-None-Match": tag})[::2])
print(call(server, "PUT", "/doc", {"title": "mine"})[::2])
print(call(server, "PUT", "/doc", {"title": "mine"}, {"If-Match": tag})[0])
print(call(server, "PUT", "/doc", {"title": "stale writer"}, {"If-Match": tag})[::2])   # old tag
server.shutdown()
```

```text
200 "fd8630ae4935" no-cache
(304, None)
(428, {'error': 'If-Match is required'})
200
(412, {'error': 'the document changed'})
```

Первый `PUT` без `If-Match` отклонён (428), второй с актуальным тегом принят, а третий с уже устаревшим тегом получил `412`: конкурирующий писатель не перезаписал чужое изменение. Тот же приём решает проблему «потерянного обновления» без блокировок (сравните с оптимистичной блокировкой в [паттернах доступа к данным](../09-data-access-patterns/overview.ru.md)). Подробнее о конкурентности API и идемпотентности — в [проектировании API](../../../system-design/modules/05-api-design/advanced.ru.md).

## Долгие операции

Если операция не укладывается в время обычного запроса (отчёт, обработка видео, платёж с внешней системой), её не держат открытым соединением. Сервер **принимает** работу и сразу отвечает `202 Accepted` с адресом **ресурса-операции**; клиент опрашивает его, подчиняясь `Retry-After`, а по завершении получает перенаправление `303 See Other` на результат:

```mermaid
sequenceDiagram
    participant C as Клиент
    participant S as Сервер
    C->>S: POST /reports
    S-->>C: 202 Accepted, Location: /operations/1, Retry-After: 1
    C->>S: GET /operations/1
    S-->>C: 200 running, 40%
    C->>S: GET /operations/1
    S-->>C: 303 See Other, Location: /reports/1
    C->>S: GET /reports/1
    S-->>C: 200 готовый отчёт
```

```python
jobs = {}


def routes(method, path, headers, body):
    if method == "POST" and path == "/reports":
        job_id = len(jobs) + 1
        jobs[job_id] = {"polls": 0}
        # the work was accepted, not done: point the client to a status resource
        return 202, {"Location": f"/operations/{job_id}", "Retry-After": "1"}, None
    if method == "GET" and path.startswith("/operations/"):
        job = jobs[int(path.rsplit("/", 1)[1])]
        job["polls"] += 1
        if job["polls"] < 3:                                           # still running
            return 200, {"Retry-After": "1"}, {"status": "running", "percent": job["polls"] * 40}
        return 303, {"Location": "/reports/1"}, None                  # done: See Other -> the result
    if method == "GET" and path == "/reports/1":
        return 200, {}, {"id": 1, "rows": 1204}
    return 404, {}, None


server = start(routes)
status, headers, _ = call(server, "POST", "/reports", {"year": 2026})
print(status, headers["location"], headers["retry-after"])
location = headers["location"]
while True:
    status, headers, body = call(server, "GET", location)
    print(status, body)
    if status != 200:
        break
print(call(server, "GET", headers["location"])[::2])
server.shutdown()
```

```text
202 /operations/1 1
200 {'status': 'running', 'percent': 40}
200 {'status': 'running', 'percent': 80}
303 None
(200, {'id': 1, 'rows': 1204})
```

Дополнительно операцию можно отменять (`DELETE /operations/1`) и возвращать в статусе ссылку на результат вместо `303`, если клиентам неудобны перенаправления. Результат нужно хранить, пока клиент его не заберёт, и ограничивать срок жизни операций. Если клиенту важно не опрашивать, используют вебхуки или события (см. [обмен сообщениями](../../../system-design/modules/08-messaging-and-events/overview.ru.md)).

## Версионирование и эволюция

Лучший способ версионирования — **не ломать контракт**. Совместимыми считаются добавление необязательных полей и новых ресурсов; несовместимыми — удаление или переименование поля, смена типа, ужесточение проверок. Клиенты должны быть «терпимыми читателями» (tolerant reader): брать только нужные поля и игнорировать лишнее:

```python
def breaking_changes(old, new):
    """Compare two response schemas {field: (type, required)}; return what breaks existing clients."""
    problems = []
    for field, (type_, required) in old.items():
        if field not in new:
            problems.append(f"removed field '{field}'")
        elif new[field][0] != type_:
            problems.append(f"'{field}' changed type {type_} -> {new[field][0]}")
    return problems


v1 = {"id": ("int", True), "price": ("number", True), "note": ("string", False)}
v2_additive = {**v1, "currency": ("string", False)}                  # a new optional field
v2_breaking = {"id": ("int", True), "price": ("object", True)}       # a field removed, a type changed
print(breaking_changes(v1, v2_additive))
print(breaking_changes(v1, v2_breaking))


def tolerant_reader(payload):
    """Take only what you need; ignore the rest, so additive changes do not break you."""
    return payload["id"], payload["price"]


print(tolerant_reader({"id": 1, "price": 40, "currency": "EUR", "new_field": [1, 2]}))
```

```text
[]
["'price' changed type number -> object", "removed field 'note'"]
(1, 40)
```

Когда сломать всё же приходится, версию выражают:

- **в адресе** (`/v2/orders`): просто и видимо, но формально это разные ресурсы;
- **в типе содержимого** (`Accept: application/vnd.shop.v2+json`): адрес ресурса постоянен, версия — свойство представления; сервер выбирает представление (**согласование содержимого**), а кэши должны учитывать заголовок `Vary: Accept`;
- **параметром или заголовком**: проще для клиентов, хуже для кэшей.

Устаревание объявляют заранее: заголовок `Deprecation` ([RFC 9745](https://www.rfc-editor.org/rfc/rfc9745)) сообщает, что ресурс объявлен устаревшим, а `Sunset` ([RFC 8594](https://www.rfc-editor.org/rfc/rfc8594)) — когда он будет отключён:

```python
import calendar
import time
from email.utils import formatdate

V1 = "application/vnd.shop.v1+json"
V2 = "application/vnd.shop.v2+json"
SUNSET = calendar.timegm((2027, 6, 30, 0, 0, 0))             # when v1 will be switched off


def routes(method, path, headers, body):
    accept = headers.get("Accept", V2)
    common = {"Vary": "Accept"}                               # caches must key the response by Accept
    if accept == V2:
        return 200, {**common, "Content-Type": V2}, {"id": 1, "price": {"amount": 40, "currency": "EUR"}}
    if accept == V1:
        return 200, {**common, "Content-Type": V1,
                     "Deprecation": f"@{calendar.timegm((2026, 6, 30, 0, 0, 0))}",      # RFC 9745
                     "Sunset": formatdate(SUNSET, usegmt=True)}, {"id": 1, "price": 40}  # RFC 8594
    return 406, {}, {"error": "supported: " + ", ".join((V1, V2))}


server = start(routes)
for accept in (V2, V1, "application/xml"):
    status, headers, body = call(server, "GET", "/orders/1", headers={"Accept": accept})
    print(status, headers.get("content-type"), body)
status, headers, _ = call(server, "GET", "/orders/1", headers={"Accept": V1})
print(headers["deprecation"], "|", headers["sunset"])
server.shutdown()
```

```text
200 application/vnd.shop.v2+json {'id': 1, 'price': {'amount': 40, 'currency': 'EUR'}}
200 application/vnd.shop.v1+json {'id': 1, 'price': 40}
406 None {'error': 'supported: application/vnd.shop.v1+json, application/vnd.shop.v2+json'}
@1782777600 | Wed, 30 Jun 2027 00:00:00 GMT
```

Значение `Deprecation` — дата в формате structured fields (`@` и секунды Unix), `Sunset` — обычная HTTP-дата; срок отключения не может быть раньше срока объявления устаревшим. Запрос на неподдерживаемый тип получил `406 Not Acceptable` со списком поддерживаемых.

## Лучшие практики

- Проектируйте ресурсы по предметной области, а не по таблицам БД; [DTO](../09-data-access-patterns/overview.ru.md) отделяют представление от модели.
- Разрешайте кэширование явно: для изменяемых данных `no-cache` с `ETag`, для неизменяемых (версионированные файлы) — долгий `max-age`.
- Требуйте `If-Match` для изменений там, где возможны конкурирующие правки.
- Для долгих операций `202` + ресурс-операция вместо долгого запроса.
- Меняйте контракт только добавлением; для несовместимых изменений заранее объявляйте `Deprecation` и `Sunset` и измеряйте, кто ещё пользуется старой версией.

## Частые ошибки

- ❌ `Cache-Control: no-cache` как «не кэшировать» → ✅ `no-store` запрещает хранение, `no-cache` требует проверки.
- ❌ Ответ зависит от заголовка (`Accept`, `Accept-Language`), а `Vary` не указан → ✅ общий кэш выдаст чужое представление.
- ❌ Удалять поле «потому что его никто не использует» → ✅ сначала измерить использование и объявить устаревание.
- ❌ Держать соединение 30 секунд до завершения операции → ✅ `202` и опрос.
- ❌ Строить гипермедиа, но требовать от клиентов жёстко заданные адреса → ✅ либо настоящие ссылки, либо честный уровень 2.

## Сравнение с другими технологиями

- [ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md) умеет условные запросы и кэширование ответов через заголовки и промежуточное ПО, но семантика `ETag`/`If-Match`, `202`/`Location` и версионирование остаются решениями проектировщика.
- gRPC и GraphQL отказываются от части единого интерфейса (кэширование по `GET`, ресурсы в адресе) ради строгих схем и гибких выборок.

## Связанные материалы

- [Основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [HTTP](../../../networks/modules/05-http/overview.ru.md), [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 9110: HTTP Semantics (условные запросы, раздел 13)](https://www.rfc-editor.org/rfc/rfc9110#name-conditional-requests)
- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288)
- [RFC 9745: Deprecation HTTP Response Header Field](https://www.rfc-editor.org/rfc/rfc9745)
- [RFC 8594: The Sunset HTTP Header Field](https://www.rfc-editor.org/rfc/rfc8594)
- [RFC 6585: Additional HTTP Status Codes (428)](https://www.rfc-editor.org/rfc/rfc6585)
