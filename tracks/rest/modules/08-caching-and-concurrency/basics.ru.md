---
title: "08 · Кэширование и конкурентность: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 08 · Кэширование и конкурентность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [02 · Ограничения REST](../02-rest-constraints/basics.ru.md), [04 · Методы и коды ответа](../04-methods-and-status-codes/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Две проблемы одного ресурса. Первая: каталог читают тысячи раз в минуту, а меняется он раз в день. Вторая: два администратора открыли карточку «сенчи», один поменял цену, второй — остаток, и правка первого исчезла. Обе решает метка версии. Кэш как [ограничение REST](../02-rest-constraints/basics.ru.md) уже знаком; здесь читатель научится управлять им и защищать запись.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import hashlib
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {"1": {"name": "sencha", "price": 700, "stock": 10}}
lock = threading.Lock()


def etag(product):
    canonical = json.dumps(product, sort_keys=True).encode()
    return '"' + hashlib.sha256(canonical).hexdigest()[:8] + '"'


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            media = "application/problem+json" if status >= 400 else "application/json"
            self.send_header("Content-Type", media)
        if status != 304:
            self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title):
        self.reply(status, {"title": title, "status": status})

    def find(self):
        return products.get(self.path.removeprefix("/products/"))

    def do_GET(self):
        product = self.find()
        if product is None:
            return self.problem(404, "Not Found")
        tag = etag(product)
        headers = [("ETag", tag), ("Cache-Control", "max-age=60")]
        if self.headers.get("If-None-Match") == tag:
            return self.reply(304, headers=headers)
        self.reply(200, product, headers)

    def do_PUT(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        with lock:  # compare and write must be one step
            product = self.find()
            if product is None:
                return self.problem(404, "Not Found")
            expected = self.headers.get("If-Match")
            if expected is None:
                return self.problem(428, "Precondition Required")
            if expected != etag(product):
                return self.problem(412, "Precondition Failed")
            product.clear()
            product.update(json.loads(raw))
            self.reply(200, product, [("ETag", etag(product))])


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: номер редакции на документе

На договоре стоит номер редакции. Можно позвонить и спросить: «у меня редакция 3, она ещё действует?» — и не пересылать весь текст. А юрист не примет правку, сделанную по редакции 3, если уже есть четвёртая. **`ETag`** (entity tag) — такой номер для HTTP-ресурса: строка, которая меняется вместе с содержимым.

```mermaid
sequenceDiagram
  participant C as client
  participant S as server
  C->>S: GET /products/1
  S-->>C: 200 + ETag v1
  C->>S: GET, If-None-Match v1
  S-->>C: 304, no body
  C->>S: PUT, If-Match v1
  S-->>C: 200 + ETag v2
  C->>S: PUT, If-Match v1
  S-->>C: 412
```

Учебный сервер вычисляет метку как начало хеша содержимого. Подошёл бы и номер версии из базы.

## Первое чтение

```bash
curl -i http://127.0.0.1:8765/products/1
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 45
ETag: "5c4e55cb"
Cache-Control: max-age=60

{"name": "sencha", "price": 700, "stock": 10}
```

`Cache-Control: max-age=60` означает: 60 секунд копия **свежая** (fresh), и кэш вправе отдавать её без обращения к серверу. Кавычки — часть значения `ETag`.

## Перепроверка

Через минуту копия **устарела** (stale). Выбрасывать её незачем — можно спросить, изменилась ли:

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "5c4e55cb"'
```

```text
HTTP/1.1 304 Not Modified
ETag: "5c4e55cb"
Cache-Control: max-age=60
```

`304` не несёт тела: клиент берёт свою копию и снова считает её свежей. Это **условный запрос**. Экономится передача данных, но не обращение: сервер всё равно ищет товар и вычисляет метку. Сам `curl` копии не хранит — метку здесь передаёт человек; браузер делает это сам.

## Защита записи

Администратор меняет цену и указывает, какую версию видел:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -H 'If-Match: "5c4e55cb"' -d '{"name":"sencha","price":800,"stock":10}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 45
ETag: "165869e0"

{"name": "sencha", "price": 800, "stock": 10}
```

Метка сменилась. Теперь второй администратор, читавший ту же старую версию, меняет остаток:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -H 'If-Match: "5c4e55cb"' -d '{"name":"sencha","price":700,"stock":8}'
```

```text
HTTP/1.1 412 Precondition Failed
Content-Type: application/problem+json
Content-Length: 47

{"title": "Precondition Failed", "status": 412}
```

Без проверки этот запрос вернул бы цену `700`: так выглядит **потерянное обновление** (lost update). Теперь клиент должен перечитать товар, перенести свою правку на новую версию и повторить.

Если клиент не прислал `If-Match` вовсе, сервер отвечает `428 Precondition Required`:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -d '{"name":"sencha","price":800,"stock":10}'
```

```text
HTTP/1.1 428 Precondition Required
```

Иначе защиту обходил бы любой клиент, забывший о ней.

## Проверка и запись вместе

В `do_PUT` сравнение и изменение стоят под `lock`. Без него два запроса могли бы одновременно увидеть старую метку и оба записать. С базой данных то же делают одним запросом: `UPDATE ... SET version = version + 1 WHERE id = 1 AND version = 3`; ноль изменённых строк означает конфликт.

## Когда использовать

| Приём | Подходит | Не подходит |
|---|---|---|
| `max-age` | справочники, картинки, каталог | данные, где минута задержки опасна |
| `ETag` + `304` | крупные ответы, меняющиеся редко | ответы, уникальные каждый раз |
| `If-Match` | редактирование людьми и программами | добавление в список |
| Блокировка «взял на редактирование» | долгая правка, конфликт дорог | обычное API: клиент может пропасть |

Первые три называют **оптимистичной** защитой: конфликт не предотвращают, а обнаруживают. Блокировка — **пессимистичная**.

## Попробуйте сами

<details>
<summary>Отправьте GET со старой меткой после изменения цены. Что придёт?</summary>

`200` с новым телом и `ETag: "165869e0"`: копия клиента неверна.

</details>

<details>
<summary>Верните цену 700 и остаток 10 с правильным If-Match. Какой будет метка?</summary>

Снова `"5c4e55cb"`: она вычисляется из содержимого. Счётчик версий дал бы новое значение.

</details>

<details>
<summary>Выполните curl -I (метод HEAD). Что ответит сервер?</summary>

`501`: стандартный обработчик не поддерживает `HEAD`, пока не написан `do_HEAD`. HTTP требует от сервера поддерживать `GET` и `HEAD`.

</details>

## Ошибки новичка

- ❌ Нет `Cache-Control`, и кэш решает сам → ✅ задать политику явно.
- ❌ После `412` клиент повторяет `PUT` с новой меткой, не перечитав данные → ✅ объединить изменения.
- ❌ Личные данные кэшируются общим кэшем → ✅ `private` или `no-store`.
- ❌ Сравнение без блокировки → ✅ неделимая операция.

## Итоги

- `max-age` задаёт срок свежести, `ETag` — версию.
- `If-None-Match` → `304`; `If-Match` → `412`.
- `428` требует присылать условие.
- Проверка и запись неделимы.

**Дальше:** повтор `PUT` с меткой безопасен, а повтор `POST /payments` спишет деньги дважды. Ключи идемпотентности, повторы и лимиты — в модуле [09 · Надёжность](../09-reliability/basics.ru.md).

## Связанные материалы

- [Кэширование](../../../system-design/modules/03-caching/basics.ru.md)

## Источники

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111.html)
- [RFC 9110: Conditional Requests](https://www.rfc-editor.org/rfc/rfc9110.html#name-conditional-requests)
- [RFC 6585: 428 Precondition Required](https://www.rfc-editor.org/rfc/rfc6585.html#section-3)
