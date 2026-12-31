---
title: "02 · Ограничения REST: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 02 · Ограничения REST: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [01 · HTTP для API](../01-http-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Прошлый модуль](../01-http-basics/basics.ru.md) дал слова HTTP: методы, коды, заголовки. Из них можно построить и удобный API, и такой, где всё идёт одним `POST`, а сервер помнит, на каком шаге находится каждый клиент. Модуль разбирает ограничения REST на примере заказа в «Лавке чая»: что каждое требует и что за это даёт.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import hashlib
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"id": 1, "name": "Sencha", "price": 450}}
orders = {7: {"id": 7, "status": "new", "total": 900}}


def etag_of(data):
    return '"' + hashlib.sha256(data).hexdigest()[:12] + '"'


def order_view(order):
    links = {"self": {"href": f"/orders/{order['id']}"}}
    if order["status"] == "new":
        links["payment"] = {"href": f"/orders/{order['id']}/payment"}
        links["cancel"] = {"href": f"/orders/{order['id']}/cancellation"}
    return {**order, "_links": links}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_json(self, status, body, headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        for name, value in headers:
            self.send_header(name, value)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def send_cacheable(self, body, cache_control):
        etag = etag_of(json.dumps(body).encode())
        headers = [("Cache-Control", cache_control), ("ETag", etag)]
        if self.headers.get("If-None-Match") == etag:
            self.send_response(304)
            for name, value in headers:
                self.send_header(name, value)
            self.end_headers()
        else:
            self.send_json(200, body, headers)

    def do_GET(self):
        if self.path == "/products/1":
            self.send_cacheable(products[1], "max-age=60")
        elif self.path == "/orders/7":
            self.send_cacheable(order_view(orders[7]), "private, no-cache")
        else:
            self.send_json(404, {"error": "not found"})

    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/orders/7/payment":
            return self.send_json(404, {"error": "not found"})
        if orders[7]["status"] != "new":
            return self.send_json(409, {"error": "order is already " + orders[7]["status"]})
        orders[7]["status"] = "paid"
        self.send_json(200, order_view(orders[7]))


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

## Модель: что запрещено и что за это получено

**Архитектурный стиль** (architectural style) — набор ограничений, которым следует система. **REST** (Representational State Transfer) — стиль, по которому устроен Web.

| Ограничение | Требование | Что даёт |
|---|---|---|
| Клиент-сервер | интерфейс отделён от хранения | части развиваются независимо |
| Без состояния | запрос понятен без памяти о прошлых | любой сервер из группы обработает любой запрос |
| Кэш | ответ помечен как кэшируемый или нет | меньше запросов и задержек |
| Единый интерфейс | одни правила для всех ресурсов | общие клиенты, прокси, инструменты |
| Слои | клиент не знает, сколько посредников на пути | можно добавить кэш, шлюз, балансировщик |
| Код по требованию | сервер может прислать исполняемый код | необязательное; так работает JavaScript в браузере |

```mermaid
flowchart LR
  C["client"] --> P["cache / gateway"] --> S1["server 1"]
  P --> S2["server 2"]
  S1 --> D[("database")]
  S2 --> D
```

## Отсутствие состояния

**Состояние сеанса** (session state) — то, что сервер помнит о разговоре с конкретным клиентом: «он уже выбрал товары и сейчас на оплате». REST требует, чтобы такого не было: запрос `POST /orders/7/payment` сам называет заказ, а учётные данные приходят в заголовке.

Это не значит, что сервер ничего не хранит. Заказ и его статус — **состояние ресурса** (resource state), оно лежит в базе и доступно всем серверам. Без сеанса сервер можно перезапустить или добавить ещё один, и клиент этого не заметит.

## Кэш

```bash
curl -i http://127.0.0.1:8765/products/1
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: max-age=60
ETag: "e0189dc13bfd"
Content-Type: application/json
Content-Length: 41

{"id": 1, "name": "Sencha", "price": 450}
```

`Cache-Control: max-age=60` разрешает 60 секунд пользоваться копией без обращения к серверу. `ETag` — метка версии представления. Когда копия устарела, клиент спрашивает, изменилось ли что-нибудь:

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "e0189dc13bfd"'
```

```text
HTTP/1.1 304 Not Modified
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: max-age=60
ETag: "e0189dc13bfd"
```

`304` приходит без тела: копия клиента годится. Сервер всё ещё выполнил запрос, но не передавал данные.

## Единый интерфейс и ссылки

Единый интерфейс складывается из четырёх правил: у ресурса есть URI; клиент работает с ним через представления; сообщение описывает себя само (метод, тип, правила кэша); следующие шаги подсказывает сервер ссылками. Последнее называется **HATEOAS** (hypermedia as the engine of application state).

```bash
curl -i http://127.0.0.1:8765/orders/7
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: private, no-cache
ETag: "ef34a0904b66"
Content-Type: application/json
Content-Length: 171

{"id": 7, "status": "new", "total": 900, "_links": {"self": {"href": "/orders/7"}, "payment": {"href": "/orders/7/payment"}, "cancel": {"href": "/orders/7/cancellation"}}}
```

Новый заказ можно оплатить или отменить — ссылки это говорят. После оплаты:

```bash
curl -i -X POST http://127.0.0.1:8765/orders/7/payment
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Content-Type: application/json
Content-Length: 84

{"id": 7, "status": "paid", "total": 900, "_links": {"self": {"href": "/orders/7"}}}
```

Ссылки `payment` и `cancel` исчезли. Клиенту не нужно повторять у себя правило «платить можно только новый заказ»: он показывает кнопку, если есть ссылка. Повторная оплата всё равно проверяется сервером и даёт `409 Conflict`.

## Когда использовать

| Подход | Что сохраняет | Когда брать |
|---|---|---|
| REST целиком, со ссылками | независимую эволюцию клиента и сервера | публичные долгоживущие API |
| HTTP API с ресурсами без ссылок | кэш, понятные методы и коды | большинство прикладных API |
| RPC поверх HTTP ([gRPC](../../../grpc-and-protobuf/overview.ru.md)) | строгий контракт, скорость | внутренние вызовы |
| [GraphQL](../../../graphql/overview.ru.md) | гибкую выборку | сложные клиентские экраны |

Многие API, называющие себя REST, ссылок не отдают. Это рабочий выбор, но независимости клиента от структуры адресов он не даёт.

## Попробуйте сами

<details>
<summary>Перезапустите сервер после оплаты и снова запросите заказ — что изменится?</summary>

Заказ опять `new`: состояние ресурса хранится в памяти. Отсутствие состояния сеанса не заменяет базу данных.

</details>

<details>
<summary>Отправьте If-None-Match со старой меткой заказа после оплаты — какой будет ответ?</summary>

`200` с новым телом и новым `ETag`: представление изменилось.

</details>

<details>
<summary>Что изменится для клиента, если поставить второй такой сервер за балансировщиком?</summary>

Запросы без сеанса пойдут на любой сервер. Но у этого учебного сервера данные в памяти, поэтому копии разойдутся: состояние ресурсов нужно вынести в общее хранилище.

</details>

## Ошибки новичка

- ❌ Называть REST любой JSON по HTTP → ✅ называть вещи точно: HTTP API, REST.
- ❌ Хранить в памяти сервера «текущий шаг» клиента → ✅ передавать идентификаторы в запросе, а статус держать в ресурсе.
- ❌ Не задавать `Cache-Control` → ✅ указывать явно: иначе кэши применяют собственные эвристики.
- ❌ Считать `no-cache` запретом кэширования → ✅ запрет — `no-store`.

## Итоги

- REST — ограничения, каждое из которых покупает свойство системы.
- Сеанс на сервере не хранится; состояние ресурсов — хранится.
- `Cache-Control` управляет свежестью, `ETag` — повторной проверкой.
- Ссылки в ответе говорят клиенту, что можно сделать сейчас.

**Дальше:** единый интерфейс требует ресурсов с адресами. Как их выбрать — в [03 · Ресурсы и URI](../03-resource-modeling/basics.ru.md).

## Связанные материалы

- [Архитектура REST](../../../software-design/modules/15-rest-architecture/basics.ru.md)
- [Кэширование в HTTP](../../../networks/modules/05-http/overview.ru.md)

## Источники

- [R. Fielding, глава 5: REST](https://roy.gbiv.com/pubs/dissertation/rest_arch_style.htm)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111.html)
