---
title: "12 · Версионирование и эволюция: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 12 · Версионирование и эволюция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [11 · OpenAPI и контракт](../11-openapi-and-contracts/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

«Лавка чая» выходит на второй рынок: цене нужна валюта. Заменить число `price` объектом просто, но в телефонах покупателей стоят приложения, которые ждут число. К концу модуля читатель умеет отличать ломающее изменение от совместимого и выводить старую версию из эксплуатации.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

product = {"id": 1, "name": "sencha", "cents": 700, "status": "in_stock"}


def v1(p):
    return {"id": p["id"], "name": p["name"], "price": p["cents"], "status": p["status"]}


def v2(p):
    return {"id": p["id"], "title": p["name"], "price": {"amount": p["cents"], "currency": "USD"},
            "status": p["status"]}


OLD = [("Deprecation", "@1798761600"),  # 2027-01-01
       ("Sunset", "Thu, 01 Jul 2027 00:00:00 GMT"),
       ("Link", '</v2/products/1>; rel="successor-version"')]


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        routes = {"/v1/products/1": (v1, OLD), "/v2/products/1": (v2, [])}
        status, media, body, headers = 404, "application/problem+json", {"title": "Not Found", "status": 404}, []
        if self.path in routes:
            view, headers = routes[self.path]
            status, media, body = 200, "application/json", view(product)
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: розетка

Добавить в доме ещё одну розетку можно в любой день. Поменять форму всех розеток — значит, что старые приборы перестанут включаться. API — такие же розетки для клиентских программ.

```mermaid
flowchart TD
  C["change"] --> Q{"does an old client keep working?"}
  Q -->|"yes"| A["ship it in the same version"]
  Q -->|"no"| N["new version"] --> O["old one: deprecate, then remove"]
```

| Изменение | Ломает |
|---|---|
| новое необязательное поле в ответе | нет, если клиент игнорирует незнакомое |
| новый адрес или необязательный параметр | нет |
| удалить или переименовать поле | да |
| сменить тип или смысл поля | да |
| сделать параметр запроса обязательным | да |
| ужесточить проверку ввода | да |
| новое значение `enum` в ответе | возможно |

## Терпимый клиент

Сервер добавил поле `status`. Два способа разобрать ответ:

```python
import json
from dataclasses import dataclass, fields


@dataclass
class Product:
    id: int
    name: str
    price: int


def strict(data):
    return Product(**data)


def tolerant(data):
    return Product(**{f.name: data[f.name] for f in fields(Product)})


response = json.loads('{"id": 1, "name": "sencha", "price": 700, "status": "in_stock"}')
for reader in (strict, tolerant):
    try:
        print(reader.__name__, reader(response))
    except TypeError as error:
        print(reader.__name__, "failed:", error)
```

```text
strict failed: Product.__init__() got an unexpected keyword argument 'status'
tolerant Product(id=1, name='sencha', price=700)
```

Первый клиент упал от изменения, которое сервер считал безопасным. Второй берёт только нужное — это **tolerant reader** (терпимый читатель). Правило «незнакомые поля игнорируются» записывают в контракт.

## Две версии рядом

```bash
curl -i http://127.0.0.1:8765/v1/products/1
curl -i http://127.0.0.1:8765/v2/products/1
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 63
Deprecation: @1798761600
Sunset: Thu, 01 Jul 2027 00:00:00 GMT
Link: </v2/products/1>; rel="successor-version"

{"id": 1, "name": "sencha", "price": 700, "status": "in_stock"}
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 95

{"id": 1, "title": "sencha", "price": {"amount": 700, "currency": "USD"}, "status": "in_stock"}
```

Обе версии строятся из одних данных функциями `v1` и `v2`: бизнес-логика не раздваивается.

## Объявление об уходе

- `Deprecation` (RFC 9745) — ресурс считается устаревшим с этого момента; значение — `@` и секунды Unix, здесь 1 января 2027 года.
- `Sunset` (RFC 8594) — после этой даты ресурс может перестать отвечать; значение — обычная HTTP-дата.
- `Link` указывает замену.

Заголовки ничего не выключают и мало кем читаются, поэтому их дополняют письмами, документацией и измерением: кто ещё вызывает `v1`. Выключают, когда вызовов не осталось или срок, объявленный заранее, истёк.

## Расширить, затем сжать

Часто новая версия не нужна: добавляют `price_currency` рядом с `price`, переводят клиентов, и только потом убирают старое. Пока оба поля живут, ничего не ломается.

## Когда использовать

| Способ | Пример | Плюс | Минус |
|---|---|---|---|
| путь | `/v2/products` | виден, легко маршрутизировать | у ресурса появляется второй адрес |
| заголовок | `API-Version: 2` | адрес не меняется | не виден в ссылке, нужен `Vary` |
| тип содержимого | `Accept: application/vnd.tea.v2+json` | средствами HTTP | сложнее для клиентов |
| параметр | `?version=2` | просто | легко забыть, смешивается с фильтрами |
| без версий | только совместимые изменения | один код | требует дисциплины |

## Попробуйте сами

<details>
<summary>Запросите /v3/products/1.</summary>

`404`: такой версии нет.

</details>

<details>
<summary>Уберите price из строки response в скрипте. Что произойдёт?</summary>

`tolerant` бросит `KeyError`: терпимость не спасает от удалённого поля. Удаление ломает.

</details>

<details>
<summary>Добавьте в v1 поле currency. Нужна ли новая версия?</summary>

Нет, добавление совместимо — при условии, что клиенты игнорируют незнакомое.

</details>

## Ошибки новичка

- ❌ Переименовали поле «для красоты» → ✅ оставить или добавить новое рядом.
- ❌ Новая версия на каждый релиз → ✅ редко и крупно.
- ❌ Выключили по календарю, не глядя на трафик → ✅ измерять и предупреждать.
- ❌ Сменили смысл поля, сохранив имя → ✅ это самая незаметная поломка.

## Итоги

- Добавление обычно совместимо, удаление и изменение — нет.
- Клиент берёт нужное и пропускает остальное.
- `Deprecation` и `Sunset` объявляют сроки.
- Версия — крайнее средство, «расширить и сжать» часто достаточно.

**Дальше:** клиенты спрашивают API, когда заказ отправлен, каждые пять секунд. Как сервер сообщает сам, — в модуле [13 · События и вебхуки](../13-events-and-webhooks/basics.ru.md).

## Связанные материалы

- [Версионирование и эволюция микросервисов](../../../microservices/modules/15-versioning-and-evolution/basics.ru.md)

## Источники

- [RFC 9745: The Deprecation HTTP Response Header Field](https://www.rfc-editor.org/rfc/rfc9745.html)
- [RFC 8594: The Sunset HTTP Header Field](https://www.rfc-editor.org/rfc/rfc8594.html)
