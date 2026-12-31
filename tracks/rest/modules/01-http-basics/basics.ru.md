---
title: "01 · HTTP для API: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 01 · HTTP для API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** адрес и порт, формат JSON · **Время:** ~1 ч

## О чём этот модуль

Интернет-магазину «Лавка чая» нужно, чтобы каталог читали сайт, мобильное приложение и склад. Общий язык для них — HTTP. Модуль показывает, из чего состоят запрос и ответ, что означают методы и коды и как всё это увидеть своими глазами. В конце читатель умеет вызвать API из терминала и объяснить каждую строку обмена.

## Подготовка

Нужны Python 3 и `curl`. Учебный сервер использует только стандартную библиотеку. Сохраните его в `shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"id": 1, "name": "Sencha", "price": 450}, 2: {"id": 2, "name": "Assam", "price": 390}}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_json(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        for name, value in headers:
            self.send_header(name, value)
        if body is not None:
            self.send_header("Content-Type", "application/json")
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def product_id(self):
        prefix, _, tail = self.path.rpartition("/")
        return int(tail) if prefix == "/products" and tail.isdigit() else None

    def do_GET(self):
        if self.path == "/products":
            self.send_json(200, list(products.values()))
        elif self.product_id() in products:
            self.send_json(200, products[self.product_id()])
        else:
            self.send_json(404, {"error": "not found"})

    def do_POST(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/products":
            return self.send_json(404, {"error": "not found"})
        if self.headers.get_content_type() != "application/json":
            return self.send_json(415, {"error": "send application/json"})
        try:
            data = json.loads(raw)
            name, price = str(data["name"]), int(data["price"])
        except (ValueError, KeyError, TypeError):
            return self.send_json(400, {"error": "need name and price"})
        new_id = max(products, default=0) + 1
        products[new_id] = {"id": new_id, "name": name, "price": price}
        self.send_json(201, products[new_id], [("Location", f"/products/{new_id}")])

    def do_DELETE(self):
        if products.pop(self.product_id(), None) is None:
            return self.send_json(404, {"error": "not found"})
        self.send_json(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Запустите его командой `python shop.py` и оставьте работать. Команды `curl` выполняются во втором терминале, в оболочке `bash` (на Windows — Git Bash): в PowerShell кавычки вокруг JSON передаются иначе.

## Модель: окошко с бланками

HTTP — это переписка по правилам. **Клиент** (client) отправляет **запрос** (request), **сервер** (server) возвращает ровно один **ответ** (response). Похоже на окошко выдачи: в бланке сказано, что сделать и с чем, в квитанции — получилось или нет.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: method + URI + headers + body
    S-->>C: status code + headers + body
```

**Ресурс** (resource) — то, над чем выполняется действие: товар, список товаров, заказ. **URI** (Uniform Resource Identifier) — его адрес, например `/products/1`. **Представление** (representation) — байты, которыми ресурс описан в сообщении; здесь это JSON.

## Запрос и ответ целиком

Ключ `-v` заставляет `curl` показать оба сообщения:

```bash
curl -v http://127.0.0.1:8765/products/1
```

```text
> GET /products/1 HTTP/1.1
> Host: 127.0.0.1:8765
> User-Agent: curl/8.14.1
> Accept: */*
>
< HTTP/1.1 200 OK
< Server: BaseHTTP/0.6 Python/3.13.7
< Date: Thu, 31 Dec 2026 13:55:50 GMT
< Content-Type: application/json
< Content-Length: 41
<
{"id": 1, "name": "Sencha", "price": 450}
```

Строки с `>` отправил клиент, с `<` — сервер.

- `GET /products/1 HTTP/1.1` — **метод** (method), путь и версия протокола.
- `Host` — к какому имени обращаются: на одном адресе может жить несколько сайтов.
- `Accept: */*` — клиент согласен на любой формат.
- `200 OK` — **код статуса** (status code). Значение несёт число, фраза после него — пояснение для человека.
- `Content-Type` — как читать тело; `Content-Length` — сколько в нём байт.

Пустая строка отделяет **заголовки** (headers) от **тела** (body). У этого `GET` тела нет.

## Методы

| Метод | Смысл | Пример в магазине |
|---|---|---|
| `GET` | получить представление | открыть карточку товара |
| `POST` | передать данные на обработку, часто — создать новое | добавить товар, оформить заказ |
| `PUT` | заменить ресурс целиком по известному адресу | перезаписать карточку |
| `PATCH` | изменить часть ресурса | поменять только цену |
| `DELETE` | удалить | снять товар с продажи |

Создание товара:

```bash
curl -i -X POST http://127.0.0.1:8765/products \
     -H 'Content-Type: application/json' -d '{"name": "Oolong", "price": 620}'
```

```text
HTTP/1.1 201 Created
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
Location: /products/3
Content-Type: application/json
Content-Length: 41

{"id": 3, "name": "Oolong", "price": 620}
```

Ключ `-X` задаёт метод, `-H` добавляет заголовок, `-d` — тело, `-i` печатает заголовки ответа. Код `201 Created` говорит, что появился новый ресурс, а `Location` — где он лежит. Идентификатор `3` выбрал сервер.

Тот же запрос без `Content-Type`:

```bash
curl -i -X POST http://127.0.0.1:8765/products -d 'name=Puer'
```

```text
HTTP/1.1 415 Unsupported Media Type
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
Content-Type: application/json
Content-Length: 34

{"error": "send application/json"}
```

`curl -d` по умолчанию объявляет тело как данные формы (`application/x-www-form-urlencoded`), и сервер отказывается их читать.

## Коды статуса

| Класс | Значение | Что делать клиенту |
|---|---|---|
| `1xx` | промежуточный ответ | ждать окончательный |
| `2xx` | успех | пользоваться результатом |
| `3xx` | ресурс в другом месте или не изменился | перейти по `Location` или взять копию из кэша |
| `4xx` | ошибка в запросе | исправить запрос; повтор без изменений не поможет |
| `5xx` | ошибка на сервере | можно повторить позже |

Коды, которые встречаются постоянно: `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request` (запрос не разобран), `401 Unauthorized` (не представился), `403 Forbidden` (нельзя), `404 Not Found`, `409 Conflict`, `429 Too Many Requests`, `500 Internal Server Error`.

Удаление отвечает без тела:

```bash
curl -i -X DELETE http://127.0.0.1:8765/products/2
```

```text
HTTP/1.1 204 No Content
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
```

Повтор той же команды даёт `404 Not Found`: удалять уже нечего. Состояние сервера при этом не изменилось по сравнению с первым разом — это свойство разобрано в [продвинутой теории](advanced.ru.md).

## Когда использовать

HTTP-API подходит, когда клиент сам спрашивает, а сервер отвечает: каталоги, заказы, настройки, интеграции между компаниями.

| Способ | Сильная сторона | Когда брать |
|---|---|---|
| HTTP + JSON | работает везде, читается глазами, кэшируется | API для разных клиентов |
| [gRPC](../../../grpc-and-protobuf/overview.ru.md) | компактный формат, контракт, потоки | вызовы между своими сервисами |
| [GraphQL](../../../graphql/overview.ru.md) | клиент выбирает поля | много разных экранов над связанными данными |
| WebSocket | обе стороны шлют сообщения в любой момент | чат, котировки, игры |
| Очередь сообщений | отправитель не ждёт получателя | фоновая обработка |

## Попробуйте сами

<details>
<summary>Отправьте curl -i -I на адрес товара — что ответит сервер?</summary>

`-I` отправляет `HEAD`: «заголовки как у `GET`, но без тела». В сервере нет метода `do_HEAD`, поэтому стандартная библиотека отвечает `501 Unsupported method`. Это недочёт учебного сервера: RFC 9110 требует от серверов общего назначения поддерживать `GET` и `HEAD`.

</details>

<details>
<summary>Отправьте POST с JSON без поля price — какой будет код?</summary>

`400 Bad Request` с телом `{"error": "need name and price"}`: тип содержимого верный, но данных не хватает.

</details>

<details>
<summary>Остановите сервер, запустите снова и запросите созданный товар — что произойдёт?</summary>

`404`: товары хранятся в памяти процесса. HTTP ничего не говорит о том, где сервер держит данные.

</details>

## Ошибки новичка

- ❌ Отвечать `200` с телом `{"error": ...}` → ✅ ставить код `4xx` или `5xx`: по нему работают клиенты, мониторинг и кэш.
- ❌ Изменять данные через `GET` → ✅ `GET` только читает: его повторяют и вызывают заранее прокси, браузеры и роботы.
- ❌ Отправлять JSON без `Content-Type` → ✅ всегда объявлять тип тела.
- ❌ Шифровать смысл в адресе вроде `/deleteProduct?id=2` → ✅ `DELETE /products/2`.

## Итоги

- Запрос — метод, URI, заголовки, тело; ответ — код, заголовки, тело.
- Метод описывает действие, URI — объект действия.
- Класс кода показывает, кто должен что-то исправить.
- `201` + `Location` для созданного, `204` для успеха без тела.
- `curl -i` и `-v` — первый инструмент отладки API.

**Дальше:** HTTP даёт слова, но не говорит, как из них сложить хороший API. Набор правил для этого — в [02 · Ограничения REST](../02-rest-constraints/basics.ru.md).

## Связанные материалы

- [Сети · HTTP](../../../networks/modules/05-http/overview.ru.md) — соединения, cookie, CORS
- [curl](../../../linux/tools/curl/overview.ru.md) — ключи инструмента

## Источники

- [RFC 9110, раздел 9: методы](https://www.rfc-editor.org/rfc/rfc9110.html#name-methods)
- [RFC 9110, раздел 15: коды статуса](https://www.rfc-editor.org/rfc/rfc9110.html#name-status-codes)
- [curl: manual page](https://curl.se/docs/manpage.html)
