---
title: "07 · Коллекции: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 07 · Коллекции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [03 · Ресурсы и URI](../03-resource-modeling/basics.ru.md), [06 · Ошибки](../06-errors/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавке чая» было пять товаров, и `GET /products` отдавал все. Через год товаров тысячи: ответ весит мегабайты, телефон покупателя разбирает его секундами, база читает всю таблицу. Из прошлых модулей известно, что коллекция — это [ресурс](../03-resource-modeling/basics.ru.md), а неверный запрос получает [Problem Details](../06-errors/basics.ru.md). К концу модуля читатель умеет отдавать коллекцию страницами, фильтровать и сортировать её и выбирать между смещением и курсором.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import base64
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qsl, urlencode, urlsplit

products = [
    {"id": 1, "name": "sencha", "kind": "green", "price": 700},
    {"id": 2, "name": "puer", "kind": "dark", "price": 1500},
    {"id": 3, "name": "assam", "kind": "black", "price": 500},
    {"id": 4, "name": "gyokuro", "kind": "green", "price": 2400},
    {"id": 5, "name": "keemun", "kind": "black", "price": 900},
]
ALLOWED = {"limit", "offset", "cursor", "sort", "kind", "fields"}
SORTS = {"id", "-id", "price", "-price"}


def encode(key):
    return base64.urlsafe_b64encode(json.dumps(key).encode()).decode()


def number(query, name, default):
    value = query.get(name, str(default))
    if not value.isdecimal():
        raise ValueError(name + " must be a non-negative integer")
    return int(value)


def decode(cursor):
    try:
        key = json.loads(base64.urlsafe_b64decode(cursor))
    except ValueError:
        key = None
    if not (isinstance(key, list) and len(key) == 2 and all(type(v) is int for v in key)):
        raise ValueError("bad cursor")
    return key


def list_products(query):
    unknown = set(query) - ALLOWED
    if unknown:
        raise ValueError("unknown parameter: " + ", ".join(sorted(unknown)))
    sort = query.get("sort", "id")
    if sort not in SORTS:
        raise ValueError("unknown sort: " + sort)
    limit = number(query, "limit", 2)
    if not 1 <= limit <= 100:
        raise ValueError("limit must be from 1 to 100")
    field, sign = sort.lstrip("-"), -1 if sort.startswith("-") else 1

    def key(product):
        return [sign * product[field], product["id"]]  # id breaks ties

    items = sorted((p for p in products if query.get("kind") in (None, p["kind"])), key=key)
    if "cursor" in query:
        last = decode(query["cursor"])
        items = [p for p in items if key(p) > last]
    else:
        items = items[number(query, "offset", 0):]
    page, rest = items[:limit], items[limit:]
    body = {"items": page}
    if rest:
        params = {k: v for k, v in query.items() if k not in ("offset", "cursor")}
        params["cursor"] = encode(key(page[-1]))
        body["next"] = "/products?" + urlencode(params)
    if "fields" in query:
        names = query["fields"].split(",")
        body["items"] = [{n: p[n] for n in names if n in p} for p in page]
    return body


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_body(self, status, body, media="application/json", headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        url = urlsplit(self.path)
        if url.path != "/products":
            return self.send_body(404, {"title": "Not Found", "status": 404}, "application/problem+json")
        try:
            body = list_products(dict(parse_qsl(url.query)))
        except ValueError as error:
            problem = {"title": "Bad query", "status": 400, "detail": str(error)}
            return self.send_body(400, problem, "application/problem+json")
        links = [("Link", f'<{body["next"]}>; rel="next"')] if "next" in body else []
        self.send_body(200, body, headers=links)

    def do_POST(self):
        product = json.loads(self.rfile.read(int(self.headers.get("Content-Length", 0))))
        product["id"] = len(products) + 1
        products.append(product)
        self.send_body(201, product, headers=[("Location", f"/products/{product['id']}")])


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены. Размер страницы по умолчанию — 2, чтобы страницы были видны на пяти товарах; в настоящем API это 20–100.

## Модель: закладка против номера страницы

Книгу можно открыть «на странице 3» или там, где лежит закладка. Если в начало вклеить новый лист, третья страница окажется другой, а закладка останется на том же месте текста. **Пагинация** (выдача списка частями) бывает такой же: по **смещению** («пропусти N элементов») и по **курсору** («дай то, что после этого элемента»).

```mermaid
flowchart LR
  L["all products"] --> F["filter"] --> S["sort"] --> P["cut one page"] --> R["items + next link"]
```

Порядок шагов важен: страницу вырезают из уже отфильтрованного и упорядоченного списка.

## Первая страница

```bash
curl -i "http://127.0.0.1:8765/products?sort=price"
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 184
Link: </products?sort=price&cursor=WzcwMCwgMV0%3D>; rel="next"

{"items": [{"id": 3, "name": "assam", "kind": "black", "price": 500}, {"id": 1, "name": "sencha", "kind": "green", "price": 700}], "next": "/products?sort=price&cursor=WzcwMCwgMV0%3D"}
```

Ответ — объект, а не голый массив: рядом с `items` есть место для ссылки и других сведений о странице. Ссылка `next` повторена в заголовке `Link` (RFC 8288); достаточно одного способа, главное — один на всё API. Клиент не собирает адрес сам. Когда элементов дальше нет, `next` отсутствует.

## Смещение на изменяющихся данных

Пока покупатель смотрит первую страницу, добавляется дешёвый товар. Затем покупатель просит вторую страницу смещением:

```bash
curl -i -X POST http://127.0.0.1:8765/products -d '{"name":"bancha","kind":"green","price":300}'
curl -i "http://127.0.0.1:8765/products?sort=price&offset=2"
```

```text
{"items": [{"id": 1, "name": "sencha", "kind": "green", "price": 700}, {"id": 5, "name": "keemun", "kind": "black", "price": 900}], ...}
```

`sencha` пришёл второй раз. Новый товар встал в начало и сдвинул всех на одно место. При удалении случилось бы обратное: элемент пропал бы между страницами, и этого никто бы не заметил.

## Курсор

Тот же момент, но по ссылке `next` из первого ответа:

```bash
curl -i "http://127.0.0.1:8765/products?sort=price&cursor=WzcwMCwgMV0%3D"
```

```text
{"items": [{"id": 5, "name": "keemun", "kind": "black", "price": 900}, {"id": 2, "name": "puer", "kind": "dark", "price": 1500}], ...}
```

Повторов нет. **Курсор** — это строка, в которой сервер запомнил ключ последнего отданного элемента: здесь цену `700` и `id` `1`, закодированные в base64. Следующая страница — элементы с ключом больше этого. Вставки в начале на неё не влияют.

`id` в ключе нужен из-за равных цен: без него два товара по 700 неразличимы, и один из них может потеряться на границе страниц.

## Фильтры, сортировка, поля

```bash
curl -i "http://127.0.0.1:8765/products?kind=green&sort=-price&fields=name,price"
```

```text
{"items": [{"name": "gyokuro", "price": 2400}, {"name": "sencha", "price": 700}], "next": "/products?kind=green&sort=-price&fields=name%2Cprice&cursor=Wy03MDAsIDFd"}
```

- `kind=green` — **фильтр**: имя параметра совпадает с именем поля.
- `sort=-price` — по убыванию цены; минус перед именем — распространённое соглашение.
- `fields=name,price` — **выбор полей**: мобильному списку не нужны описания и фото.

Ссылка `next` сохранила фильтр, сортировку и поля: следующая страница относится к тому же запросу.

## Неверный запрос

```bash
curl -i "http://127.0.0.1:8765/products?colour=red"
curl -i "http://127.0.0.1:8765/products?limit=1000"
```

```text
{"title": "Bad query", "status": 400, "detail": "unknown parameter: colour"}
{"title": "Bad query", "status": 400, "detail": "limit must be from 1 to 100"}
```

Оба ответа — `400`. Молча пропущенный фильтр вернул бы все товары, и клиент решил бы, что они все красные. Многие API всё же игнорируют незнакомые параметры ради совместимости; выбор нужно сделать один раз и описать. Ограничение `limit` защищает сервер.

## Когда использовать

| Способ | Подходит | Не подходит |
|---|---|---|
| Смещение (`offset`, `page`) | номера страниц, переход в середину, малые списки | частые вставки, глубокие страницы |
| Курсор | ленты, синхронизация, большие таблицы | «открыть страницу 57» |
| Без страниц | короткий неизменный справочник | всё, что растёт |
| [GraphQL](../../../graphql/overview.ru.md) | клиент сам выбирает поля и связи | простому API избыточен |

## Попробуйте сами

<details>
<summary>Что вернёт ?offset=50 — ошибку или пустой список?</summary>

`200` и `{"items": []}` без `next`: такой запрос корректен, за концом списка просто ничего нет.

</details>

<details>
<summary>Добавьте после первой страницы товар дороже всех. Появится ли он при обходе по курсору?</summary>

Да: он встанет в конец, то есть после курсора.

</details>

<details>
<summary>Что произойдёт, если курсор из sort=price передать с sort=-price?</summary>

Придёт пустой список без ошибки: ключ `[700, 1]` не имеет смысла для обратного порядка. Разбор — в [экспертной теории](expert.ru.md).

</details>

## Ошибки новичка

- ❌ `GET` отдаёт всю коллекцию → ✅ страница с первого дня: добавить позже — ломающее изменение.
- ❌ Сортировка только по неуникальному полю → ✅ добавить `id`.
- ❌ Клиент сам строит курсор → ✅ берёт `next`.
- ❌ Любой `limit` принимается → ✅ предел на сервере.

## Итоги

- Коллекция отдаётся объектом с `items` и ссылкой на следующую страницу.
- Смещение повторяет и пропускает элементы при изменениях, курсор — нет.
- Порядок однозначен благодаря `id`.
- Фильтры, `sort` и `fields` живут в строке запроса, их набор закрыт.

**Дальше:** список читают снова и снова, а двое администраторов правят один товар. Кэш и защита от потерянного обновления — в модуле [08 · Кэширование и конкурентность](../08-caching-and-concurrency/basics.ru.md).

## Связанные материалы

- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/basics.ru.md)

## Источники

- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288.html)
- [RFC 3986: Query](https://www.rfc-editor.org/rfc/rfc3986.html#section-3.4)
