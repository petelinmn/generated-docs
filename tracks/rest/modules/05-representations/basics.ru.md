---
title: "05 · Представления: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Представления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [01 · HTTP для API](../01-http-basics/basics.ru.md), JSON · **Время:** ~1 ч

## О чём этот модуль

Заказы «Лавки чая» читают приложение и бухгалтерия: приложению нужен JSON, бухгалтерии — таблица CSV. А в самом JSON у команды уже возникли вопросы: почему номер заказа в браузере «поменялся», а сумма стала `0.30000000000000004`. К концу модуля читатель умеет отдавать ресурс в нескольких форматах и записывать значения так, чтобы их нельзя было прочитать по-разному.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

order = {"id": "9007199254740993", "createdAt": "2026-12-31T09:30:00Z",
         "total": {"amount": "1290.00", "currency": "RUB"}, "comment": None}


def as_csv():
    return f"id,total,currency\r\n{order['id']},{order['total']['amount']},{order['total']['currency']}\r\n"


OFFERS = {"application/json": lambda: json.dumps(order), "text/csv": as_csv}


def choose(accept):
    ranges = []
    for item in (accept or "*/*").split(","):
        media, *params = [part.strip() for part in item.split(";")]
        q = 1.0
        for param in params:
            if param.startswith("q="):
                q = float(param[2:])
        ranges.append((media, q))
    best, best_q = None, 0.0
    for offer in OFFERS:
        main = offer.split("/")[0]
        matches = [(media.count("*"), q) for media, q in ranges if media in (offer, main + "/*", "*/*")]
        if matches:
            q = min(matches)[1]
            if q > best_q:
                best, best_q = offer, q
    return best


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, media, text):
        data = text.encode()
        self.send_response(status)
        self.send_header("Content-Type", media + "; charset=utf-8")
        self.send_header("Vary", "Accept")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_GET(self):
        if self.path != "/orders/1":
            return self.reply(404, "application/json", '{"error": "not found"}')
        media = choose(self.headers.get("Accept"))
        if media is None:
            return self.reply(406, "application/json", json.dumps({"supported": list(OFFERS)}))
        self.reply(200, media, OFFERS[media]())


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: один заказ, разные бумаги

Заказ существует в базе. Покупателю печатают чек, складу — накладную. Это разные **представления** (representation) одного ресурса. Выбор представления по пожеланиям клиента называется **согласованием содержимого** (content negotiation).

```mermaid
flowchart LR
  R["order 1"] --> N{"Accept"}
  N -->|"application/json"| J["JSON"]
  N -->|"text/csv"| C["CSV"]
  N -->|"application/xml"| E["406"]
```

Формат называется **типом содержимого** (media type): `application/json`, `text/csv`, `image/png`.

## Accept и Content-Type

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: */*'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Vary: Accept
Content-Length: 131

{"id": "9007199254740993", "createdAt": "2026-12-31T09:30:00Z", "total": {"amount": "1290.00", "currency": "RUB"}, "comment": null}
```

`*/*` значит «любой», и сервер берёт свой основной формат. Теперь просим таблицу:

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: text/csv'
```

```text
HTTP/1.1 200 OK
Content-Type: text/csv; charset=utf-8
Vary: Accept
Content-Length: 49

id,total,currency
9007199254740993,1290.00,RUB
```

Адрес тот же, ресурс тот же, байты другие. `Vary: Accept` предупреждает кэш, что ответ зависит от заголовка `Accept`. А если формата нет:

```bash
curl -i http://127.0.0.1:8765/orders/1 -H 'Accept: application/xml'
```

```text
HTTP/1.1 406 Not Acceptable
Content-Type: application/json; charset=utf-8
Vary: Accept
Content-Length: 47

{"supported": ["application/json", "text/csv"]}
```

`406` говорит «так отдать не могу». Не путайте с `415`: тот про формат тела, которое прислал клиент.

## Числа

JSON не ограничивает размер числа, а программы ограничивают. JavaScript хранит числа как 64-битные числа с плавающей точкой:

```javascript
const o = JSON.parse('{"id": 9007199254740993, "a": 0.1, "b": 0.2}');
console.log(o.id, o.a + o.b);
```

```text
9007199254740992 0.30000000000000004
```

Идентификатор изменился на единицу без всякой ошибки: целые точны только до 2^53 − 1. Поэтому большие идентификаторы передают строкой, как `"id"` в примере.

## Деньги

Вторая цифра в том же выводе показывает, что десятичные дроби в двоичном виде неточны. Два надёжных способа:

| Способ | Пример | Замечание |
|---|---|---|
| Целое в минимальных единицах | `{"amount": 129000, "currency": "RUB"}` | надо знать, сколько знаков у валюты |
| Десятичная строка | `{"amount": "1290.00", "currency": "RUB"}` | клиент разбирает в десятичный тип |

Сумма без валюты — не сумма: код валюты (ISO 4217) передают рядом.

## Даты и время

Момент времени записывают строкой по RFC 3339: `2026-12-31T09:30:00Z`. `Z` означает UTC; можно указать смещение: `2026-12-31T12:30:00+03:00` — тот же момент. Строка без пояса читается по-разному на разных машинах. Дата без времени (`2026-12-31`, например день доставки) — отдельный тип: её не превращают в полночь UTC.

## Имена и пустые значения

Стиль имён (`createdAt` или `created_at`) выбирают один раз. Три состояния поля различаются:

| Запись | Обычный смысл |
|---|---|
| `"comment": "call first"` | значение есть |
| `"comment": null` | значения нет |
| поля нет | не прислали или не положено видеть |

Пустая коллекция — `[]`, а не `null`: клиенту не нужна отдельная проверка.

## Когда использовать

| Формат | Сильная сторона | Когда брать |
|---|---|---|
| JSON | читается, поддерживается везде | основной формат API |
| CSV | открывается в табличном редакторе | выгрузки плоских списков |
| [Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md) | компактность и схема | внутренние вызовы с большим трафиком |
| XML | требуют существующие системы | интеграции |

## Попробуйте сами

<details>
<summary>Отправьте Accept: text/* — какой формат придёт?</summary>

CSV: из предложений сервера под `text/*` подходит только `text/csv`.

</details>

<details>
<summary>Отправьте Accept: application/json;q=0.5, text/csv — что выберет сервер?</summary>

CSV. `q` — вес предпочтения: у CSV он 1 по умолчанию, у JSON — 0.5.

</details>

<details>
<summary>Уберите кавычки вокруг id в словаре order и прочитайте ответ в браузере — что изменится?</summary>

JSON на проводе будет верным, но `JSON.parse` вернёт `9007199254740992`.

</details>

## Ошибки новичка

- ❌ Формат в адресе и в заголовке одновременно и вразнобой → ✅ один основной способ.
- ❌ Деньги числом с дробью → ✅ минимальные единицы или строка, с валютой.
- ❌ `"31.12.2026 12:30"` → ✅ `"2026-12-31T09:30:00Z"`.
- ❌ Отдавать `200` с JSON, когда просили только XML, без оговорок → ✅ решить и задокументировать: `406` или формат по умолчанию.

## Итоги

- Ресурс один, представлений может быть несколько.
- `Accept` просит, `Content-Type` называет, `406` отказывает.
- Ответ, зависящий от заголовка, объявляет `Vary`.
- Большие целые и деньги требуют особой записи.
- Время — с часовым поясом; правила для `null` едины.

**Дальше:** в модуле ошибка выглядела то как `{"error": ...}`, то как `{"supported": ...}`. Единый формат ошибок — тема [06 · Ошибки](../06-errors/basics.ru.md).

## Связанные материалы

- [Сети · HTTP](../../../networks/modules/05-http/overview.ru.md)

## Источники

- [RFC 9110: согласование содержимого](https://www.rfc-editor.org/rfc/rfc9110.html#name-content-negotiation)
- [RFC 8259: JSON](https://www.rfc-editor.org/rfc/rfc8259.html)
- [RFC 3339: дата и время](https://www.rfc-editor.org/rfc/rfc3339.html)
