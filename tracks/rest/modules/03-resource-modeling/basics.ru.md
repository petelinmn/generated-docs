---
title: "03 · Ресурсы и URI: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 03 · Ресурсы и URI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [02 · Ограничения REST](../02-rest-constraints/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

[Единый интерфейс](../02-rest-constraints/basics.ru.md) требует, чтобы у ресурса был адрес. Команде «Лавки чая» нужно решить, какие адреса будут у товаров, заказов и отмены заказа. К концу модуля читатель умеет по описанию задачи составить список ресурсов и их URI.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, unquote, urlsplit

products = {"green-sencha": {"name": "Sencha", "category": "green"},
            "black-assam": {"name": "Assam", "category": "black"}}
orders = {17: {"id": 17, "customer": 5, "status": "new"},
          18: {"id": 18, "customer": 9, "status": "paid"}}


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

    def route(self):
        url = urlsplit(self.path)
        segments = [unquote(part) for part in url.path.split("/")[1:]]
        return segments, parse_qs(url.query)

    def do_GET(self):
        match self.route():
            case ["products"], query:
                wanted = query.get("category")
                self.send_json(200, [p for p in products.values() if not wanted or p["category"] in wanted])
            case ["products", slug], _ if slug in products:
                self.send_json(200, products[slug])
            case ["orders", number], _ if number.isdigit() and int(number) in orders:
                self.send_json(200, orders[int(number)])
            case ["customers", customer, "orders"], _ if customer.isdigit():
                self.send_json(200, [o for o in orders.values() if o["customer"] == int(customer)])
            case segments, _:
                self.send_json(404, {"error": "not found", "segments": segments})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

## Модель: существительные предметной области

**Ресурс** (resource) — всё, что стоит назвать и на что стоит сослаться: товар, заказ, корзина, отчёт за месяц. Это не обязательно строка таблицы: «отмена заказа» или «результат поиска» тоже могут быть ресурсами.

```mermaid
flowchart TD
  R["/"] --> P["/products"] --> P1["/products/green-sencha"]
  R --> O["/orders"] --> O1["/orders/17"] --> OC["/orders/17/cancellation"]
  R --> C["/customers"] --> C1["/customers/5"] --> CO["/customers/5/orders"]
```

**Коллекция** (collection) — набор однотипных ресурсов, **элемент** (item) — один из них.

| Адрес | `GET` | `POST` | `PUT` | `DELETE` |
|---|---|---|---|---|
| `/products` | список | создать товар | обычно нет | обычно нет |
| `/products/{id}` | товар | обычно нет | заменить | удалить |

Правила именования, принятые в большинстве API: существительные, множественное число для коллекций, строчные буквы, слова через дефис, без расширений вроде `.json`. HTTP этого не требует; важно, чтобы правило было одно.

## Коллекция и фильтр

```bash
curl 'http://127.0.0.1:8765/products?category=green'
```

```text
[{"name": "Sencha", "category": "green"}]
```

```bash
curl http://127.0.0.1:8765/products/green-sencha
```

```text
{"name": "Sencha", "category": "green"}
```

**Путь** (path) называет ресурс. **Строка запроса** (query string) — часть после `?` — уточняет, какую выборку из него нужно получить. Поэтому категория здесь в запросе: это фильтр, а не отдельный раздел каталога. Повторённый параметр сервер получает списком: `?category=green&category=black` вернёт оба чая.

## Вложенные ресурсы

```bash
curl http://127.0.0.1:8765/customers/5/orders
```

```text
[{"id": 17, "customer": 5, "status": "new"}]
```

Вложенность читается как «заказы покупателя 5». У самого заказа адрес короткий:

```bash
curl http://127.0.0.1:8765/orders/17
```

```text
{"id": 17, "customer": 5, "status": "new"}
```

Заказ имеет собственный идентификатор, поэтому путь `/customers/5/orders/17` ничего не добавляет, зато заставляет клиента знать покупателя. Практичное правило: вкладывать, когда дочерний ресурс не имеет смысла без родителя, и не уходить глубже одного уровня.

## Действия, которые не похожи на CRUD

Отмена заказа — не «удаление» и не просто запись поля. Три распространённых решения:

| Решение | Запрос | Когда |
|---|---|---|
| Изменить состояние | `PATCH /orders/17` с `{"status": "cancelled"}` | действие — простая смена поля |
| Создать подресурс | `POST /orders/17/cancellation` | у действия есть свои данные: причина, время, возврат |
| Глагол в адресе | `POST /orders/17/cancel` | команда без собственных данных; компромисс со стилем |

Для магазина подходит подресурс: отмену можно потом прочитать вместе с причиной. `DELETE /orders/17` означал бы, что заказа больше нет, а бухгалтерии он нужен.

## Когда использовать

| Стиль адресов | Сильная сторона | Слабая |
|---|---|---|
| Ресурсы | кэш, единые методы, предсказуемость | действия-процессы требуют выдумки |
| RPC: `/cancelOrder` | прямо называет операцию | нет общих правил, всё через `POST` |
| [GraphQL](../../../graphql/overview.ru.md): один адрес | клиент описывает выборку | кэш по URI почти не работает |

## Попробуйте сами

<details>
<summary>Запросите /products/ с косой чертой в конце — что вернётся?</summary>

`404`. Сегменты получаются `["products", ""]`: для URI это другой адрес, чем `/products`. API выбирает одну форму и держится её.

</details>

<details>
<summary>Запросите заказы несуществующего покупателя 404 — какой будет код?</summary>

`200` и пустой список. Сервер не проверяет, есть ли такой покупатель. Правильнее вернуть `404`: у несуществующего покупателя нет и коллекции заказов.

</details>

<details>
<summary>Запросите /Products — найдётся ли каталог?</summary>

Нет: путь чувствителен к регистру.

</details>

## Ошибки новичка

- ❌ `/getProducts`, `/createOrder` → ✅ `GET /products`, `POST /orders`.
- ❌ `/customers/5/orders/17/items/2/product` → ✅ дать ресурсу собственный адрес.
- ❌ Фильтр в пути: `/products/green` рядом с `/products/green-sencha` → ✅ `?category=green`.
- ❌ Адреса по таблицам базы: `/order_items_link` → ✅ ресурсы предметной области.

## Итоги

- Сначала ресурсы, потом методы.
- Коллекция — множественное число, элемент — идентификатор под ней.
- Путь называет, строка запроса уточняет.
- Действие с собственными данными — подресурс.
- Единые правила именования важнее конкретного выбора.

**Дальше:** адреса есть; остаётся точно выбрать метод и код для каждой операции. Это тема [04 · Методы и коды ответа](../04-methods-and-status-codes/basics.ru.md).

## Связанные материалы

- [Проектирование API](../../../system-design/modules/05-api-design/basics.ru.md)

## Источники

- [RFC 3986: URI](https://www.rfc-editor.org/rfc/rfc3986.html)
- [Microsoft: Web API design best practices](https://learn.microsoft.com/azure/architecture/best-practices/api-design)
