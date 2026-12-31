---
title: "06 · Ошибки: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 06 · Ошибки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [04 · Методы и коды ответа](../04-methods-and-status-codes/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Приложение «Лавки чая» получило `409` при оформлении заказа. Что показать покупателю: «нет в наличии» или «заказ уже оплачен»? Один код на оба случая. В [прошлых модулях](../05-representations/basics.ru.md) тело ошибки каждый раз выглядело по-своему. К концу модуля читатель умеет отдавать ошибки в одном формате, по которому клиент принимает решение.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import json
import uuid
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

BASE = "https://api.tea.example/problems/"
stock = {"sencha": 3}


class Problem(Exception):
    def __init__(self, status, kind, title, detail=None, **extra):
        self.status = status
        self.body = {"type": BASE + kind if kind else "about:blank", "title": title, "status": status, **extra}
        if detail:
            self.body["detail"] = detail


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_body(self, status, media, body):
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def create_order(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/orders":
            raise Problem(404, None, "Not Found")
        try:
            order = json.loads(raw)
        except ValueError:
            raise Problem(400, "malformed-json", "Malformed JSON")
        if not isinstance(order, dict):
            raise Problem(400, "malformed-json", "Malformed JSON", "An object is expected.")
        errors = []
        if order.get("product") not in stock:
            errors.append({"pointer": "#/product", "detail": "unknown product"})
        quantity = order.get("quantity")
        if type(quantity) is not int or quantity < 1:
            errors.append({"pointer": "#/quantity", "detail": "must be a positive integer"})
        if errors:
            raise Problem(422, "validation", "Validation failed", errors=errors)
        available = stock[order["product"]]
        if quantity > available:
            raise Problem(409, "out-of-stock", "Not enough stock",
                          f"Packs left: {available}.", available=available)
        stock[order["product"]] = available - quantity
        return order

    def do_POST(self):
        try:
            self.send_body(201, "application/json", self.create_order())
        except Problem as problem:
            self.send_body(problem.status, "application/problem+json", problem.body)
        except Exception as error:
            trace = uuid.uuid4().hex[:8]
            self.log_error("trace %s: %r", trace, error)
            self.send_body(500, "application/problem+json", {"type": "about:blank",
                           "title": "Internal Server Error", "status": 500, "traceId": trace})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: квитанция об отказе

Хороший отказ в окошке — это не «нельзя», а бланк: что за причина, что именно в вашем случае и что с этим делать. **Problem Details** — такой бланк для HTTP API.

```mermaid
flowchart TD
  S["status code: class of the failure"] --> T["type: which problem"]
  T --> D["detail: what happened this time"]
  T --> X["extensions: data for the program"]
```

| Поле | Что это | Кто читает |
|---|---|---|
| `type` | URI вида проблемы | программа |
| `title` | краткое название вида | разработчик |
| `status` | копия кода ответа | оба |
| `detail` | объяснение этого случая | человек |
| `instance` | URI этого конкретного случая | поддержка |
| свои поля | данные по проблеме | программа |

## Конфликт с состоянием

Сначала удачный заказ на две пачки из трёх, затем ещё на пять:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 2}'
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 5}'
```

Ответ на второй запрос:

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json
Content-Length: 145

{"type": "https://api.tea.example/problems/out-of-stock", "title": "Not enough stock", "status": 409, "available": 1, "detail": "Packs left: 1."}
```

Клиент сравнивает `type` и берёт число из `available`. Ему не нужно разбирать текст `detail`: тот может измениться или быть переведён.

## Ошибки проверки

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "puer", "quantity": 0}'
```

```text
HTTP/1.1 422 Unprocessable Content
Content-Type: application/problem+json
Content-Length: 234

{"type": "https://api.tea.example/problems/validation", "title": "Validation failed", "status": 422, "errors": [{"pointer": "#/product", "detail": "unknown product"}, {"pointer": "#/quantity", "detail": "must be a positive integer"}]}
```

Обе ошибки пришли сразу, и форма может подсветить оба поля. `pointer` — это **JSON Pointer**: путь к значению в теле запроса. Функция `create_order` накапливает ошибки в списке и бросает исключение один раз.

Если тело не разобрать, проверять поля нечего:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": '
```

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json
Content-Length: 101

{"type": "https://api.tea.example/problems/malformed-json", "title": "Malformed JSON", "status": 400}
```

Когда кода достаточно, свой тип не нужен — используют `about:blank`:

```bash
curl -i -X POST http://127.0.0.1:8765/carts -d '{}'
```

```text
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Content-Length: 60

{"type": "about:blank", "title": "Not Found", "status": 404}
```

## Непредвиденная ошибка

Список вместо названия товара сервер не предусмотрел:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": ["sencha"], "quantity": 1}'
```

```text
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json
Content-Length: 95

{"type": "about:blank", "title": "Internal Server Error", "status": 500, "traceId": "c6860f9a"}
```

А в журнале сервера:

```text
127.0.0.1 - - [31/Dec/2026 18:25:48] trace c6860f9a: TypeError("unhashable type: 'list'")
```

Клиент не видит тип исключения и устройство кода, но может назвать `traceId` поддержке, и по нему найдётся запись. Сама по себе эта `500` — дефект: неверный ввод должен давать `4xx`.

## Когда использовать

| Формат | Сильная сторона | Слабая |
|---|---|---|
| Problem Details | стандарт, расширяется | надо вести список типов |
| Свой `{"error": "..."}` | проще начать | клиент разбирает строки |
| `200` с `success: false` | — | ломает кэш, мониторинг, клиентов |
| Статусы [gRPC](../../../grpc-and-protobuf/overview.ru.md) | единые коды в RPC | не для HTTP-клиентов напрямую |

## Попробуйте сами

<details>
<summary>Отправьте GET на /orders — в каком формате придёт ошибка?</summary>

HTML и код `501`: этот ответ формирует стандартная библиотека мимо вашего кода. Клиент, ожидающий JSON, не сможет его разобрать.

</details>

<details>
<summary>Закажите 0 пачек несуществующего товара и ещё раз корректный заказ — изменится ли остаток после первой попытки?</summary>

Нет: исключение брошено до изменения `stock`.

</details>

<details>
<summary>Отправьте тело [1, 2] — какой код?</summary>

`400` с `detail: "An object is expected."`: JSON верный, но это не объект.

</details>

## Ошибки новичка

- ❌ Разный формат ошибок в разных местах → ✅ один на всё API.
- ❌ Текст исключения или трассировка в ответе → ✅ `traceId`, подробности в журнале.
- ❌ Клиент ищет слово в `detail` → ✅ ветвиться по `type`.
- ❌ По одной ошибке проверки за запрос → ✅ все сразу.

## Итоги

- Формат `application/problem+json`: `type`, `title`, `status`, `detail`, расширения.
- `type` устойчив, `detail` свободен.
- Ошибки проверки — список с указателями на поля.
- `500` не раскрывает внутренности и несёт идентификатор.
- Следить надо и за ответами, которые формирует не ваш код.

**Дальше:** ошибки разобраны, а список заказов растёт. Пагинация, фильтры и сортировка — в модуле про коллекции [дорожной карты](../../overview.ru.md).

## Связанные материалы

- [Проектирование API](../../../system-design/modules/05-api-design/basics.ru.md)

## Источники

- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457.html)
- [RFC 6901: JSON Pointer](https://www.rfc-editor.org/rfc/rfc6901.html)
