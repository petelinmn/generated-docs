---
title: "04 · Методы и коды ответа: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Методы и коды ответа: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [01 · HTTP для API](../01-http-basics/basics.ru.md), [03 · Ресурсы и URI](../03-resource-modeling/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Адреса товаров в «Лавке чая» уже выбраны. Менеджер хочет завести товар с заранее известным номером, поправить цену, стереть пометку о сезоне и снять товар с продажи. Для каждого действия нужно выбрать метод и коды ответов так, чтобы клиент не гадал. К концу модуля читатель умеет отличить замену от частичного изменения и объяснить каждый код.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`. Команды `curl` выполняются во втором терминале.

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"name": "Sencha", "price": 450, "note": "spring harvest"}}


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

    def read_object(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        try:
            data = json.loads(raw)
        except ValueError:
            return None
        return data if isinstance(data, dict) else None

    def product_id(self):
        prefix, _, tail = self.path.rpartition("/")
        return int(tail) if prefix == "/products" and tail.isdigit() else None

    def do_GET(self):
        key = self.product_id()
        if key not in products:
            return self.send_json(404, {"error": "not found"})
        self.send_json(200, products[key])

    def do_PUT(self):
        key, data = self.product_id(), self.read_object()
        if key is None:
            return self.send_json(404, {"error": "not found"})
        if data is None or "name" not in data or "price" not in data:
            return self.send_json(400, {"error": "need a full product"})
        created = key not in products
        products[key] = data
        self.send_json(201 if created else 200, data)

    def do_PATCH(self):
        key, data = self.product_id(), self.read_object()
        if key not in products:
            return self.send_json(404, {"error": "not found"})
        if self.headers.get_content_type() != "application/merge-patch+json":
            return self.send_json(415, {"error": "use merge patch"}, [("Accept-Patch", "application/merge-patch+json")])
        if data is None:
            return self.send_json(400, {"error": "need a JSON object"})
        updated = dict(products[key])
        for name, value in data.items():
            if value is None:
                updated.pop(name, None)
            else:
                updated[name] = value
        if "name" not in updated or "price" not in updated:
            return self.send_json(422, {"error": "name and price are required"})
        products[key] = updated
        self.send_json(200, updated)

    def do_DELETE(self):
        if products.pop(self.product_id(), None) is None:
            return self.send_json(404, {"error": "not found"})
        self.send_json(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

В выводах ниже опущены заголовки `Server` и `Date`: они есть в каждом ответе и на смысл не влияют.

## Модель: переписать карточку или поправить строку

Есть бумажная карточка товара. Можно выбросить её и положить новую — это **замена** (replacement). Можно вручить записку «цена теперь 500, пометку вычеркнуть» — это **частичное изменение** (partial update).

```mermaid
flowchart TD
  Q{"what does the client send?"} -->|"the whole new state, known address"| PUT["PUT"]
  Q -->|"only the changes"| PATCH["PATCH"]
  Q -->|"data for processing"| POST["POST"]
  Q -->|"nothing, remove it"| DEL["DELETE"]
```

## PUT: создать или заменить

Клиент сам называет адрес:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/2 -H 'Content-Type: application/json' -d '{"name": "Assam", "price": 390}'
```

```text
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 31

{"name": "Assam", "price": 390}
```

Та же команда ещё раз:

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 31

{"name": "Assam", "price": 390}
```

Первый раз ресурса не было — `201 Created`. Второй раз он заменён тем же содержимым — `200 OK`. Состояние одинаково после одного вызова и после десяти: `PUT` идемпотентен. Поэтому после обрыва связи его можно смело повторить.

`PUT` требует полное представление. Прислать только цену нельзя:

```bash
curl -X PUT http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' -d '{"price": 500}' -w ' [%{http_code}]'
```

```text
{"error": "need a full product"} [400]
```

Если бы сервер принял такое тело, название товара пропало бы: замена заменяет всё.

## PATCH: изменить названное

У `PATCH` нет одного формата тела, поэтому его называет `Content-Type`. Самый простой — **JSON Merge Patch**: объект с полями, которые нужно поменять.

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"price": 500, "note": "autumn"}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 50

{"name": "Sencha", "price": 500, "note": "autumn"}
```

Название не упоминалось и осталось. Значение `null` означает «удалить поле»:

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"note": null}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 32

{"name": "Sencha", "price": 500}
```

Обычный `application/json` этот сервер не принимает и подсказывает нужный тип заголовком `Accept-Patch`:

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' -d '{"price": 1}'
```

```text
HTTP/1.1 415 Unsupported Media Type
Accept-Patch: application/merge-patch+json
Content-Type: application/json
Content-Length: 28

{"error": "use merge patch"}
```

Правила относятся к результату, а не только к присланному. Удалить обязательное название нельзя:

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"name": null}'
```

```text
HTTP/1.1 422 Unprocessable Content
Content-Type: application/json
Content-Length: 40

{"error": "name and price are required"}
```

Тело разобрано без ошибок, но результат был бы неверным — отсюда `422`, а не `400`. Сервер сначала строит новый вариант в копии `updated` и только после проверки записывает его: отклонённый запрос ничего не меняет.

## DELETE

```bash
curl -i -X DELETE http://127.0.0.1:8765/products/2
```

```text
HTTP/1.1 204 No Content
```

Повтор даёт `404`. «Снять с продажи» и «стереть» — разные вещи: если товар нужен в старых заказах, сервер на `DELETE` может лишь пометить его. Клиенту важно одно: по этому адресу товара больше нет.

## Как выбрать код успеха и отказа

Вопрос не «что случилось внутри», а «что клиенту делать дальше».

| Ситуация | Код | Что делает клиент |
|---|---|---|
| прочитано или изменено, есть что вернуть | `200` | берёт тело |
| создан новый ресурс | `201` | запоминает адрес |
| сделано, возвращать нечего | `204` | ничего |
| принято, выполнится позже | `202` | проверяет статус |
| тело не разобрано или неполно | `400` | исправляет запрос |
| разобрано, но недопустимо | `422` | исправляет данные |
| мешает текущее состояние | `409` | перечитывает и решает заново |
| не тот формат тела | `415` | меняет формат |

## Когда использовать

| Задача | Метод | Почему не другой |
|---|---|---|
| форма редактирования всей карточки | `PUT` | клиент и так держит все поля |
| переключить один флаг | `PATCH` | `PUT` перезаписал бы чужие изменения остальных полей |
| оформить заказ | `POST` | адрес нового заказа назначает сервер |
| оплатить заказ | `POST` на подресурс | это действие с правилами, а не правка поля |

## Попробуйте сами

<details>
<summary>Отправьте PUT на /products/2 с ценой -5 и лишним полем color — что будет?</summary>

`201`, и оба значения сохранятся: сервер проверяет только наличие `name` и `price`. Настоящий API проверяет тип, диапазон и решает, что делать с неизвестными полями.

</details>

<details>
<summary>Отправьте PATCH с пустым объектом — что изменится?</summary>

Ничего: `200` и прежнее представление.

</details>

<details>
<summary>Отправьте PATCH на несуществующий товар 9 — создастся ли он?</summary>

Нет, `404`. Изменять нечего; создавать по клиентскому адресу в этом сервере умеет только `PUT`.

</details>

## Ошибки новичка

- ❌ `PUT` с двумя полями как «обновление» → ✅ `PUT` заменяет всё, для части есть `PATCH`.
- ❌ `POST` на любое изменение → ✅ метод должен сообщать о смысле и повторяемости.
- ❌ Записать изменения, а потом проверить → ✅ проверить результат до записи.
- ❌ `200` на всё, включая создание → ✅ `201` с `Location`, `204` без тела.

## Итоги

- `PUT` — полное состояние по известному адресу, идемпотентен.
- `PATCH` — изменения в формате, названном в `Content-Type`.
- В Merge Patch `null` удаляет поле.
- Проверяется получившийся ресурс.
- Код подсказывает клиенту следующий шаг.

**Дальше:** во всех примерах тело было JSON. Как договариваться о формате и как записывать даты и деньги — в [05 · Представления](../05-representations/basics.ru.md).

## Связанные материалы

- [Проектирование API](../../../system-design/modules/05-api-design/basics.ru.md)

## Источники

- [RFC 9110: PUT](https://www.rfc-editor.org/rfc/rfc9110.html#name-put)
- [RFC 5789: PATCH](https://www.rfc-editor.org/rfc/rfc5789.html)
- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396.html)
