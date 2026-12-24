---
title: "REST как архитектурный стиль: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-24
---

# REST как архитектурный стиль: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [HTTP](../../../networks/modules/05-http/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Слово REST часто означает «любой HTTP API», но у него точный смысл: стиль с ограничениями, благодаря которым система масштабируется и десятилетиями развивается, как Веб. Модуль разбирает ограничения Филдинга, модель зрелости Ричардсона, моделирование ресурсов, методы и статус-коды; сквозной сценарий на заказах показывает создание ресурса, условный запрос с `ETag`, идемпотентность `PUT` и `DELETE` и защиту от потерянного обновления. Опирается на принцип «зависимость от абстракций» из [модуля 01](../01-solid/basics.ru.md) и на слои из [модуля 10](../10-architectural-patterns/basics.ru.md): REST-интерфейс — это внешний адаптер над сценариями использования; протокол HTTP описан в [треке «Сети»](../../../networks/modules/05-http/overview.ru.md).

К концу модуля читатель умеет:

- назвать ограничения REST и цену каждого;
- выбрать метод и статус-код для операции;
- использовать `ETag` для кэширования и защиты от потерянного обновления;
- отличить идемпотентные методы от неидемпотентных.

## Зачем это нужно

Слово «REST» используют для любого HTTP API, но у него есть точное значение: стиль, в котором ограничения выбраны так, чтобы система масштабировалась и развивалась десятилетиями, как Web. Понимание ограничений помогает принимать решения: когда кэшировать, где хранить состояние, что делать с долгой операцией и как менять API, не ломая клиентов.

## Ограничения Филдинга

Диссертация Роя Филдинга (2000) выводит REST, начиная с «пустого» стиля и добавляя ограничения по одному. Каждое что-то стоит и что-то даёт:

| Ограничение | Смысл | Что даёт | Чем платим |
|---|---|---|---|
| Клиент-сервер | интерфейс отделён от хранения и логики | клиент и сервер развиваются независимо | сетевые вызовы |
| Отсутствие состояния | каждый запрос содержит всё нужное; сервер не хранит сессию между запросами | масштабирование (любой экземпляр обслужит любой запрос), простая отказоустойчивость | повторная передача контекста (токены, параметры) |
| Кэширование | ответ помечен как кэшируемый или нет | меньше трафика и задержек | возможна устаревшая копия |
| Единый интерфейс | одинаковые правила работы со всеми ресурсами | простота, универсальные клиенты и промежуточные узлы | менее «заточенный» под задачу обмен |
| Слоистая система | клиент не знает, говорит ли он с сервером или с прокси | балансировщики, кэши, шлюзы без изменений клиента | дополнительная задержка |
| Код по требованию (необязательное) | сервер может присылать код (например, скрипты) | расширение клиента | меньше видимости для прокси |

**Единый интерфейс** раскрывается четырьмя частями: (1) идентификация ресурсов (у каждого свой адрес); (2) работа с ресурсами через **представления** (клиент получает не «сам заказ», а его JSON или XML и отправляет представление обратно); (3) самоописательные сообщения (метод, статус, заголовки и тип содержимого достаточно, чтобы понять сообщение); (4) гипермедиа как механизм состояния приложения, о ней в [продвинутой теории](advanced.ru.md).

## Модель зрелости Ричардсона

Леонард Ричардсон предложил (а Мартин Фаулер популяризировал) шкалу из четырёх уровней, по которой оценивают, насколько API использует возможности HTTP:

| Уровень | Что это | Пример |
|---|---|---|
| 0 | один адрес, один метод, действие внутри тела (HTTP как транспорт, «RPC поверх HTTP») | `POST /api` с `{"action": "getOrder"}` |
| 1 | ресурсы: у разных сущностей разные адреса | `/orders/1`, `/orders/2` |
| 2 | HTTP-методы по смыслу и статус-коды | `GET`, `PUT`, `DELETE`; `404`, `409` |
| 3 | гипермедиа: ответы содержат ссылки на допустимые действия | `_links` в ответе |

Модель описательная, а не нормативная; сам Филдинг считает, что API без гипермедиа REST называть нельзя. На практике уровень 2 используют чаще всего, а уровень 3 применяют там, где нужна независимая эволюция клиентов.

## Подготовка: сервер и клиент для опытов

Все примеры работают на крошечном HTTP-сервере из стандартной библиотеки Python. Функция `start` принимает обработчик маршрутов, а `call` делает запрос и возвращает статус, заголовки и тело:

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

Теперь сравним уровни 0 и 2. В первом случае ошибка «не найдено» едет внутри ответа `200 OK`, и кэш, прокси или мониторинг этого не увидят; во втором статус-код сообщает о результате сам:

```python
orders = {1: {"id": 1, "total": 40}}


def level0(method, path, headers, body):
    # one URL, one verb; the real operation and even errors travel inside the body
    if body["action"] == "getOrder":
        order = orders.get(body["id"])
        return 200, {}, {"ok": bool(order), "order": order, "error": None if order else "not found"}
    return 200, {}, {"ok": False, "error": "unknown action"}


def level2(method, path, headers, body):
    # resources in the URL, the method says what to do, the status code says what happened
    if method == "GET" and path.startswith("/orders/"):
        order = orders.get(int(path.rsplit("/", 1)[1]))
        return (200, {}, order) if order else (404, {}, {"error": "not found"})
    return 405, {"Allow": "GET"}, None


rpc, rest = start(level0), start(level2)
print(call(rpc, "POST", "/api", {"action": "getOrder", "id": 99})[::2])
print(call(rest, "GET", "/orders/99")[::2])
print(call(rest, "GET", "/orders/1")[::2])
rpc.shutdown(); rest.shutdown()
```

```text
(200, {'ok': False, 'order': None, 'error': 'not found'})
(404, {'error': 'not found'})
(200, {'id': 1, 'total': 40})
```

## Моделирование ресурсов

Ресурс — это понятие предметной области, у которого есть адрес. Правила, которые чаще всего работают:

- **Существительные во множественном числе** для коллекций: `/orders`, `/orders/42`, а не `/getOrder` и не `/createOrder`.
- Вложенность выражает принадлежность, но недолгую: `/orders/42/items` допустимо, а глубже двух уровней неудобно; для отдельных сущностей даём собственный адрес.
- **Метод говорит, что делать, адрес — над чем:** `GET` читает, `POST` создаёт в коллекции, `PUT` заменяет ресурс целиком, `DELETE` удаляет.
- Действия, не сводящиеся к CRUD, выражают подресурсом или состоянием: `POST /orders/42/payment`, `POST /orders/42/cancellation`.
- Идентификатор не зависит от представления: `/orders/42`, а не `/orders/42.json`; формат выбирают заголовком `Accept`.

Небольшой «заказный» API из этих правил. Создание отвечает `201 Created` с заголовком `Location`, неподдерживаемый метод — `405 Method Not Allowed` с заголовком `Allow`, а удаление — `204 No Content`:

```python
orders, next_id = {}, 1


def routes(method, path, headers, body):
    global next_id
    parts = path.strip("/").split("/")
    if parts[0] != "orders" or len(parts) > 2:
        return 404, {}, {"error": "no such resource"}
    if len(parts) == 1:                                           # the collection /orders
        if method == "POST":
            order = {"id": next_id, **body}
            orders[next_id] = order
            next_id += 1
            return 201, {"Location": f"/orders/{order['id']}"}, order   # 201 + Location of the new resource
        if method == "GET":
            return 200, {}, list(orders.values())
        return 405, {"Allow": "GET, POST"}, None
    order = orders.get(int(parts[1]))                              # an item /orders/{id}
    if order is None:
        return 404, {}, {"error": "order not found"}
    if method == "GET":
        return 200, {}, order
    if method == "PUT":
        orders[order["id"]] = {"id": order["id"], **body}          # full replacement
        return 200, {}, orders[order["id"]]
    if method == "DELETE":
        del orders[order["id"]]
        return 204, {}, None
    return 405, {"Allow": "GET, PUT, DELETE"}, None


server = start(routes)
status, headers, body = call(server, "POST", "/orders", {"item": "book", "qty": 2})
print(status, headers["location"], body)
print(call(server, "GET", headers["location"])[::2])
print(call(server, "PUT", "/orders/1", {"item": "book", "qty": 3})[::2])
status, headers, _ = call(server, "PATCH", "/orders/1", {"qty": 1})
print(status, headers["allow"])
print(call(server, "DELETE", "/orders/1")[0])
print(call(server, "GET", "/orders/1")[::2])
server.shutdown()
```

```text
201 /orders/1 {'id': 1, 'item': 'book', 'qty': 2}
(200, {'id': 1, 'item': 'book', 'qty': 2})
(200, {'id': 1, 'item': 'book', 'qty': 3})
405 GET, PUT, DELETE
204
(404, {'error': 'order not found'})
```

## Методы и статус-коды: минимум

- `GET` безопасен (не меняет состояние) и идемпотентен; `PUT` и `DELETE` идемпотентны (повтор даёт то же состояние); `POST` — нет.
- Успех: `200 OK`, `201 Created` (+ `Location`), `204 No Content`.
- Ошибка клиента: `400` (запрос непонятен), `401` (нет аутентификации), `403` (нет прав), `404` (не найдено), `409` (конфликт состояния), `422` (данные синтаксически верны, но не принимаются).
- Ошибка сервера: `500`, `503`.
- Статус должен отражать результат, а не «всё равно 200 и поле `ok` в теле» (уровень 0).

## Ошибки новичков

- ❌ Глаголы в адресах (`/getUsers`, `/deleteOrder`) → ✅ существительные и методы.
- ❌ `200 OK` на любую ошибку с кодом внутри тела → ✅ настоящие статус-коды.
- ❌ Хранить сессию на сервере и требовать «липкую» маршрутизацию → ✅ состояние в запросе (токен) или в общем хранилище.
- ❌ `GET`, который меняет данные → ✅ изменения только через `POST`, `PUT`, `PATCH`, `DELETE`.
- ❌ Выдумывать нестандартные методы и коды → ✅ использовать стандартные и описывать детали в теле ошибки.

## Аналогия: почтовые ящики

Каждый ящик имеет адрес (ресурс), письмо внутри — представление ресурса, а набор действий у всех ящиков одинаков: посмотреть, положить, заменить, убрать (единый интерфейс). Почтальону не нужно помнить прошлых посетителей — всё нужное написано на конверте (отсутствие состояния). Штамп «не менялось с прошлого раза» позволяет не перечитывать письмо (кэш и `ETag`).

```mermaid
sequenceDiagram
    participant C as client
    participant S as server
    C->>S: GET /orders/1
    S-->>C: 200 + ETag "ee00cd5d"
    C->>S: GET /orders/1 (If-None-Match)
    S-->>C: 304 Not Modified
    C->>S: PUT /orders/1 (If-Match stale)
    S-->>C: 412 Precondition Failed
```

## Сценарий: ресурс «заказ»

Функция `routes(method, path, headers, body)` — обработчик в чистом виде: принимает запрос и возвращает статус, заголовки и тело. Её можно вызвать напрямую или подключить к серверу `start` из раздела «Подготовка». `POST /orders` создаёт заказ и возвращает `201` с `Location`, `GET` выдаёт `ETag` и отвечает `304` на условный запрос, `PUT` заменяет ресурс целиком и проверяет `If-Match`, `DELETE` удаляет. Скрипт `rest.py` использует только стандартную библиотеку (Python 3.13):

```python
import hashlib
import json

orders = {1: {"id": 1, "total": 40, "status": "new"}}
next_id = [2]

def etag(order):
    return '"' + hashlib.sha256(json.dumps(order, sort_keys=True).encode()).hexdigest()[:8] + '"'

def routes(method, path, headers, body):
    """Pure handler: (method, path, headers, body) -> (status, headers, payload)."""
    if path == "/orders" and method == "POST":
        order = {"id": next_id[0], **body, "status": "new"}
        orders[order["id"]] = order
        next_id[0] += 1
        return 201, {"Location": f"/orders/{order['id']}"}, order
    if path.startswith("/orders/"):
        oid = int(path.rsplit("/", 1)[1])
        order = orders.get(oid)
        if order is None:
            return 404, {}, {"error": "order not found"}
        if method == "GET":
            tag = etag(order)
            if headers.get("If-None-Match") == tag:
                return 304, {"ETag": tag}, None          # cache is still valid
            return 200, {"ETag": tag, "Cache-Control": "max-age=60"}, order
        if method == "PUT":
            if headers.get("If-Match") not in (None, etag(order)):
                return 412, {}, {"error": "changed by someone else"}
            orders[oid] = {"id": oid, **body}            # replace: repeat gives same state
            return 200, {"ETag": etag(orders[oid])}, orders[oid]
        if method == "DELETE":
            del orders[oid]
            return 204, {}, None
    return 405, {"Allow": "GET, POST, PUT, DELETE"}, None

s, h, b = routes("POST", "/orders", {}, {"total": 25})
print("create:", s, h["Location"])
s, h1, b = routes("GET", "/orders/1", {}, None)
print("get:", s, h1)
s, _, _ = routes("GET", "/orders/1", {"If-None-Match": h1["ETag"]}, None)
print("revalidate:", s)
s1 = routes("PUT", "/orders/1", {}, {"total": 50, "status": "paid"})[0]
s2 = routes("PUT", "/orders/1", {}, {"total": 50, "status": "paid"})[0]
print("put twice:", s1, s2, "| orders:", len(orders))
print("stale put:", routes("PUT", "/orders/1", {"If-Match": h1["ETag"]}, {"total": 1})[0])
print("delete twice:", routes("DELETE", "/orders/1", {}, None)[0], routes("DELETE", "/orders/1", {}, None)[0])
print("bad method:", routes("PATCH", "/orders", {}, {})[0])
```

```text
create: 201 /orders/2
get: 200 {'ETag': '"ee00cd5d"', 'Cache-Control': 'max-age=60'}
revalidate: 304
put twice: 200 200 | orders: 2
stale put: 412
delete twice: 204 404
bad method: 405
```

### Разбор

- Создание: `POST` вернул `201` и адрес нового ресурса в `Location` (`/orders/2`). Повтор `POST` создал бы ещё один заказ: метод не идемпотентен.
- Кэш: первый `GET` вернул `200` с `ETag` и `Cache-Control: max-age=60`; повторный запрос с `If-None-Match` получил `304` без тела — клиент использует копию. Тело не передаётся повторно, экономя трафик.
- Идемпотентность: два одинаковых `PUT` дают `200` и `200` и одинаковое состояние; два `DELETE` — `204` и `404`, но состояние тоже одинаково (ресурса нет). Идемпотентность — свойство итогового состояния, а не кода ответа, поэтому повторять такие запросы после сбоя безопасно.
- Потерянное обновление: `PUT` с устаревшим `If-Match` отвергнут с `412` — клиент видит, что ресурс изменился, и должен перечитать его. Запрещённый метод даёт `405` с заголовком `Allow`.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| REST (ресурсы и HTTP) | публичный API, кэширование, много клиентов | действия-команды без ресурса: RPC |
| RPC (gRPC, JSON-RPC) | внутренние вызовы между сервисами, строгие схемы | публичный API для браузеров и кэшей |
| GraphQL | клиенту нужны разные срезы данных | простые ресурсы, важно кэширование на HTTP |
| события и очередь | асинхронные процессы | немедленный ответ на запрос |

Сравнение: на уровне 2 по Ричардсону (ресурсы, методы, коды) работает большинство «REST» API; уровень 3 (гипермедиа) встречается редко. Проектирование API с точки зрения системы — [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md).

## Попробуйте сами

1. Вызовите `POST /orders` дважды с одним телом. Какие идентификаторы получатся?
2. Отправьте `GET` с `If-None-Match: "x"` (чужой тег). Что вернётся?
3. Почему `DELETE` второй раз возвращает `404`, но метод всё равно считается идемпотентным?

<details>
<summary>Ответы</summary>

1. `2` и `3`: каждый `POST` создаёт новый заказ. Для защиты от дублей при повторе клиент присылает ключ идемпотентности.
2. `200` с телом: тег не совпал, поэтому сервер считает копию устаревшей и отдаёт ресурс полностью.
3. Идемпотентность определяется состоянием сервера после запроса, а не кодом ответа: после первого и второго `DELETE` ресурса нет.

</details>

## Итоги

- REST — набор ограничений, а не просто «JSON по HTTP»: единый интерфейс, отсутствие состояния, кэш, слои.
- Метод и статус-код несут смысл: ошибку в теле при `200` не видят кэши и мониторинг.
- `GET`, `PUT` и `DELETE` идемпотентны, `POST` — нет.
- `ETag` с `If-None-Match` и `If-Match` даёт кэширование и защиту от потерянного обновления.

**Дальше:** основы REST разобраны; гипермедиа, версионирование API и длительные операции — в [продвинутой теории модуля](advanced.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [HTTP](../../../networks/modules/05-http/overview.ru.md), [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md), [архитектурные шаблоны](../10-architectural-patterns/overview.ru.md)

## Источники

- [Fielding, Architectural Styles and the Design of Network-based Software Architectures, глава 5: REST](https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm)
- [Fielding, REST APIs must be hypertext-driven](https://roy.gbiv.com/untangled/2008/rest-apis-must-be-hypertext-driven)
- [Fowler, Richardson Maturity Model](https://martinfowler.com/articles/richardsonMaturityModel.html)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
