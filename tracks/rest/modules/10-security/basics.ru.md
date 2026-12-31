---
title: "10 · Безопасность: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 10-security
part: 2
tags: [rest, api-security, authentication, authorization, cors]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 10 · Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [06 · Ошибки](../06-errors/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавке чая» покупатель Алиса открыла свой заказ по адресу `/orders/1` и из любопытства набрала `/orders/2`. Если сервер показал заказ Боба, это утечка, причём без всякого взлома. К концу модуля читатель умеет различать аутентификацию и авторизацию, закрывать чужие объекты и понимает, что делает CORS.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import hashlib
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

# SHA-256 of a token -> user. Real tokens are random and issued by an authorization server.
USERS = {hashlib.sha256(token).hexdigest(): name
         for token, name in ((b"alice-token", "alice"), (b"bob-token", "bob"))}
orders = {1: {"id": 1, "owner": "alice", "status": "new", "comment": ""},
          2: {"id": 2, "owner": "bob", "status": "new", "comment": ""}}
invoices = {1: {"id": 1, "owner": "alice", "total": 1400},
            2: {"id": 2, "owner": "bob", "total": 500}}
ORIGINS = {"https://shop.tea.example"}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            media = "application/problem+json" if status >= 400 else "application/json"
            self.send_header("Content-Type", media)
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        origin = self.headers.get("Origin")
        if origin in ORIGINS:
            self.send_header("Access-Control-Allow-Origin", origin)
        self.send_header("Vary", "Origin")
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def user(self):
        scheme, _, token = self.headers.get("Authorization", "").partition(" ")
        name = USERS.get(hashlib.sha256(token.encode()).hexdigest()) if scheme.lower() == "bearer" else None
        if name is None:
            self.problem(401, "Unauthorized", [("WWW-Authenticate", 'Bearer realm="tea"')])
        return name

    def find(self, table, prefix):
        number = self.path.removeprefix(prefix)
        return table.get(int(number)) if number.isdecimal() else None

    def do_OPTIONS(self):
        """Preflight: the browser asks before sending the real request."""
        self.reply(204, headers=[("Access-Control-Allow-Methods", "GET, PATCH"),
                                 ("Access-Control-Allow-Headers", "Authorization, Content-Type")]
                   if self.headers.get("Origin") in ORIGINS else [])

    def do_GET(self):
        user = self.user()
        if user is None:
            return
        if self.path.startswith("/orders/"):
            order = self.find(orders, "/orders/")
            if order is None or order["owner"] != user:
                return self.problem(404, "Not Found")
            return self.reply(200, order)
        if self.path.startswith("/invoices/"):
            invoice = self.find(invoices, "/invoices/")  # no owner check
            return self.reply(200, invoice) if invoice else self.problem(404, "Not Found")
        self.problem(404, "Not Found")

    def do_PATCH(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        user = self.user()
        if user is None:
            return
        order = self.find(orders, "/orders/")
        if order is None or order["owner"] != user:
            return self.problem(404, "Not Found")
        try:
            patch = json.loads(raw)
        except ValueError:
            return self.problem(400, "Malformed JSON")
        if not isinstance(patch, dict) or set(patch) - {"comment"}:
            return self.problem(422, "Only the comment can be changed")
        order.update(patch)
        self.reply(200, order)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены. Сервер учебный: он слушает `127.0.0.1` без TLS, а токены записаны прямо в коде. В настоящем API и то и другое недопустимо.

## Модель: пропуск и двери

Охранник на входе проверяет пропуск — это **аутентификация** (кто вы). Но пропуск в здание не открывает все кабинеты: у каждой двери своя проверка — это **авторизация** (что вам можно).

```mermaid
flowchart LR
  R["request"] --> T["TLS"] --> A{"who is it?"}
  A -->|"unknown"| U["401"]
  A -->|"user"| O{"may touch this object?"}
  O -->|"no"| N["404"]
  O -->|"yes"| F{"may change these fields?"}
  F -->|"no"| V["422"]
  F -->|"yes"| OK["2xx"]
```

**TLS** шифрует соединение и подтверждает, что сервер тот самый; без него токен виден всем по пути. Подробнее — [модуль о TLS](../../../networks/modules/06-tls/overview.ru.md).

## Кто пришёл

```bash
curl -i http://127.0.0.1:8765/orders/1
```

```text
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json
Content-Length: 40
Vary: Origin
WWW-Authenticate: Bearer realm="tea"

{"title": "Unauthorized", "status": 401}
```

`401` означает «не опознан», несмотря на название. `WWW-Authenticate` сообщает ожидаемую схему. **Bearer-токен** (токен на предъявителя) — строка, которая даёт доступ любому, кто её предъявит, поэтому её берегут как пароль.

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token'
```

```text
{"id": 1, "owner": "alice", "status": "new", "comment": ""}
```

Сервер хранит не сами токены, а их хеши: утечка таблицы не даст готовых ключей.

## Чужой объект

```bash
curl -i http://127.0.0.1:8765/orders/2 -H 'Authorization: Bearer alice-token'
```

```text
HTTP/1.1 404 Not Found

{"title": "Not Found", "status": 404}
```

Ответ тот же, что для несуществующего заказа: Алиса не узнает, есть ли заказ 2. Теперь соседний адрес:

```bash
curl -i http://127.0.0.1:8765/invoices/2 -H 'Authorization: Bearer alice-token'
```

```text
HTTP/1.1 200 OK

{"id": 2, "owner": "bob", "total": 500}
```

Алиса читает счёт Боба. В обработчике счетов забыта проверка владельца. Это **нарушение авторизации на уровне объекта** (BOLA, оно же IDOR) — первый пункт OWASP API Security Top 10. Замена номеров на случайные UUID усложняет угадывание, но проверку не заменяет: идентификаторы попадают в ссылки и журналы.

## Лишние поля

Алиса пытается объявить заказ оплаченным:

```bash
curl -i -X PATCH http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token' -d '{"status":"paid"}'
```

```text
HTTP/1.1 422 Unprocessable Content

{"title": "Only the comment can be changed", "status": 422}
```

Объект принадлежит ей, но поле — нет. Если сервер сливает тело запроса с записью целиком, клиент меняет что угодно: это **mass assignment** (массовое присваивание). Разрешённые поля перечисляют явно. Комментарий изменить можно:

```bash
curl -i -X PATCH http://127.0.0.1:8765/orders/1 -H 'Authorization: Bearer alice-token' -d '{"comment":"after 6 pm"}'
```

```text
{"id": 1, "owner": "alice", "status": "new", "comment": "after 6 pm"}
```

## CORS

Браузер не даёт странице одного **источника** (origin: схема, хост, порт) читать ответы другого, пока тот не разрешит. Это разрешение — **CORS**. Перед запросом с `Authorization` браузер сам посылает предварительный `OPTIONS`:

```bash
curl -i -X OPTIONS http://127.0.0.1:8765/orders/1 -H 'Origin: https://shop.tea.example' -H 'Access-Control-Request-Method: PATCH'
```

```text
HTTP/1.1 204 No Content
Access-Control-Allow-Origin: https://shop.tea.example
Vary: Origin
Access-Control-Allow-Methods: GET, PATCH
Access-Control-Allow-Headers: Authorization, Content-Type
```

С `Origin: https://evil.example` заголовков разрешения нет, и браузер не отправит настоящий запрос. Но тот же `GET` из `curl` с этим `Origin` и токеном получит `200`: CORS ограничивает только браузер и защищает пользователя, а не API.

## Когда использовать

| Способ входа | Подходит | Не подходит |
|---|---|---|
| API-ключ | сервер вызывает сервер, учёт по клиентам | код, попадающий к пользователю |
| OAuth 2.0 | доступ от имени пользователя, сторонние приложения | скрипт из одной команды |
| Сессионная cookie | свой веб-интерфейс того же сайта | сторонние клиенты |
| Взаимный TLS | сервисы внутри компании, банки | массовые пользователи |

## Попробуйте сами

<details>
<summary>Запросите /orders/99 и /orders/2 от имени Алисы. Есть ли разница?</summary>

Нет: оба `404`. Это и нужно.

</details>

<details>
<summary>Отправьте PATCH с {"owner": "bob"} на свой заказ.</summary>

`422`: поля нет в разрешённом наборе.

</details>

<details>
<summary>Замените alice-token на неверный.</summary>

`401`, как и без заголовка: сервер не подсказывает, что именно не так.

</details>

## Ошибки новичка

- ❌ Проверен только вход → ✅ проверять владельца в каждом обработчике.
- ❌ Токен в адресе → ✅ в заголовке: адреса пишутся в журналы.
- ❌ «CORS защищает API» → ✅ защищают аутентификация и авторизация.
- ❌ Тело запроса целиком в базу → ✅ список разрешённых полей.

## Итоги

- TLS обязателен, токен — секрет.
- `401` — не опознан; чужое скрывают за `404`.
- Владельца проверяют на каждом объекте, поля — по списку.
- CORS — разрешение браузеру, не защита сервера.

**Дальше:** правила API описаны словами и кодом. Как записать их так, чтобы читали и люди, и программы, — в модуле [11 · OpenAPI и контракт](../11-openapi-and-contracts/basics.ru.md).

## Связанные материалы

- [Защита API](../../../application-security/modules/11-api-security/basics.ru.md)

## Источники

- [RFC 6750: Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750.html)
- [OWASP API Security Top 10 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/)
- [Fetch Standard: CORS protocol](https://fetch.spec.whatwg.org/#http-cors-protocol)
