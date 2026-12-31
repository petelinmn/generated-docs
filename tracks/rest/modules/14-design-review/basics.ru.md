---
title: "14 · Ревью дизайна и альтернативы: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 14-design-review
part: 3
tags: [rest, api-design, code-review, grpc, graphql]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 14 · Ревью дизайна и альтернативы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [04 · Методы и коды ответа](../04-methods-and-status-codes/basics.ru.md), [10 · Безопасность](../10-security/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавку чая» пришёл запрос на слияние: «добавил получение и удаление заказов». Код работает, тесты проходят. К концу модуля читатель умеет найти в таком изменении проблемы, расставить их по важности и решить, нужен ли здесь вообще REST.

## Подготовка

Присланный сервер сохраните в `shop.py` и запустите `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = [{"id": 1, "owner": "alice", "total": 1400}, {"id": 2, "owner": "bob", "total": 500}]


class Handler(BaseHTTPRequestHandler):
    def do_GET(self):
        # "Get orders" endpoint from a pull request
        if self.path.startswith("/getOrders"):
            owner = self.path.partition("?user=")[2]
            found = [o for o in orders if not owner or o["owner"] == owner]
            body = {"success": True, "data": found}
        elif self.path.startswith("/deleteOrder?id="):
            orders[:] = [o for o in orders if str(o["id"]) != self.path.partition("=")[2]]
            body = {"success": True}
        else:
            body = {"success": False, "error": "not found"}
        self.send_response(200)
        self.end_headers()
        self.wfile.write(json.dumps(body).encode())


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: приёмка дома

Дом принимают не по цвету стен: сначала несущие конструкции и проводка, потом двери, потом отделка. В API так же: сначала то, что приведёт к утечке или потере данных.

```mermaid
flowchart TD
  A["1. access and data loss"] --> B["2. HTTP semantics"] --> C["3. growth: pages, limits"] --> D["4. evolution"] --> E["5. naming"]
```

## Что делает присланный код

```bash
curl -i http://127.0.0.1:8765/getOrders
curl -i "http://127.0.0.1:8765/deleteOrder?id=2"
curl -i http://127.0.0.1:8765/nothing
```

```text
HTTP/1.0 200 OK

{"success": true, "data": [{"id": 1, "owner": "alice", "total": 1400}, {"id": 2, "owner": "bob", "total": 500}]}
```

```text
HTTP/1.0 200 OK

{"success": true}
```

```text
HTTP/1.0 200 OK

{"success": false, "error": "not found"}
```

## Замечания по важности

| № | Что | Последствие | Важность |
|---|---|---|---|
| 1 | нет аутентификации | любой видит и удаляет всё | блокирует |
| 2 | `?user=` задаёт, чьи заказы показать | чужие данные подменой параметра | блокирует |
| 3 | удаление через `GET` | переход по ссылке или обход роботом удаляет заказ | блокирует |
| 4 | всегда `200` | клиенты, кэш и мониторинг считают ошибку успехом | высокая |
| 5 | нет `Content-Type` | клиент угадывает формат | средняя |
| 6 | весь список без страниц | ответ растёт без предела | средняя |
| 7 | глаголы в адресах | адреса расходятся с остальным API | низкая |
| 8 | `HTTP/1.0` | каждое соединение на один запрос | низкая |

Замечание, полезное автору, называет место, последствие и исправление: «`GET /deleteOrder` изменяет данные; предзагрузка ссылки удалит заказ. Сделайте `DELETE /orders/{id}`».

## Исправленный вариант

Сохраните в `fixed.py` и запустите вместо `shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = {1: {"id": 1, "owner": "alice", "total": 1400}, 2: {"id": 2, "owner": "bob", "total": 500}}
TOKENS = {"Bearer alice-token": "alice", "Bearer bob-token": "bob"}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            self.send_header("Content-Type", "application/problem+json" if status >= 400 else "application/json")
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def user(self):
        name = TOKENS.get(self.headers.get("Authorization"))
        if name is None:
            self.problem(401, "Unauthorized", [("WWW-Authenticate", "Bearer")])
        return name

    def own_order(self, user):
        number = self.path.removeprefix("/orders/")
        order = orders.get(int(number)) if number.isdecimal() else None
        return order if order and order["owner"] == user else None

    def do_GET(self):
        user = self.user()
        if user is None:
            return
        if self.path == "/orders":
            return self.reply(200, {"items": [o for o in orders.values() if o["owner"] == user]})
        order = self.own_order(user)
        return self.reply(200, order) if order else self.problem(404, "Not Found")

    def do_DELETE(self):
        user = self.user()
        if user is None:
            return
        order = self.own_order(user)
        if order is None:
            return self.problem(404, "Not Found")
        del orders[order["id"]]
        self.reply(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

```bash
curl -i http://127.0.0.1:8765/orders
curl -i http://127.0.0.1:8765/orders -H 'Authorization: Bearer alice-token'
curl -i -X DELETE http://127.0.0.1:8765/orders/2 -H 'Authorization: Bearer alice-token'
curl -i -X DELETE http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token'
```

Ответы по порядку (без тел ошибок):

```text
HTTP/1.1 401 Unauthorized
HTTP/1.1 200 OK            {"items": [{"id": 1, "owner": "alice", "total": 1400}]}
HTTP/1.1 404 Not Found
HTTP/1.1 204 No Content
```

Владелец берётся из токена, а не из параметра; чужой заказ неотличим от отсутствующего. Страницы здесь не добавлены: это следующее замечание, а не повод задерживать исправление утечки. Долг записывают.

## Когда использовать

REST — не ответ на всё.

| Критерий | REST | [gRPC](../../../grpc-and-protobuf/overview.ru.md) | [GraphQL](../../../graphql/overview.ru.md) |
|---|---|---|---|
| контракт | OpenAPI, по желанию | `.proto`, обязателен | схема, обязательна |
| клиенты | любые | нужен сгенерированный код; из браузера через gRPC-Web | библиотека или обычный `POST` |
| HTTP-кэш | из коробки | нет | требует усилий |
| потоки | SSE | встроены, в обе стороны | подписки |
| выбор полей | ограниченный | нет | основное свойство |
| подходит | публичные API, интеграции | вызовы между своими сервисами | разные экраны с разными данными |

Стили сочетают: gRPC внутри, REST наружу.

## Попробуйте сами

<details>
<summary>Выполните POST /orders на исправленном сервере.</summary>

`501` с HTML-страницей: ответ стандартной библиотеки. Ещё одно замечание — формат ошибок; должно быть `405` с `Allow` и Problem Details.

</details>

<details>
<summary>Дважды удалите заказ 1. Идемпотентно ли это при разных кодах?</summary>

Да: `204`, затем `404`, а состояние сервера одинаково.

</details>

<details>
<summary>Вызовите присланный /getOrders?user= с пустым значением.</summary>

Вернутся все заказы: пустая строка отключает фильтр.

</details>

## Ошибки новичка

- ❌ Ревью начинается с имён → ✅ с доступа и данных.
- ❌ «Мне не нравится» → ✅ последствие и пример.
- ❌ Двадцать замечаний без приоритета → ✅ отметить блокирующие.
- ❌ Ревью после выпуска мобильного клиента → ✅ ревью описания до кода.

## Итоги

- Порядок проверки: доступ, семантика, рост, эволюция, имена.
- Замечание = место, последствие, исправление.
- Единые правила экономят споры.
- REST, gRPC и GraphQL решают разные задачи.

**Дальше:** реализация такого API — в треке [ASP.NET Core](../../../aspnet-core/overview.ru.md).

## Связанные материалы

- [Защита API](../../../application-security/modules/11-api-security/basics.ru.md)

## Источники

- [RFC 9110: Safe Methods](https://www.rfc-editor.org/rfc/rfc9110.html#name-safe-methods)
- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/)
