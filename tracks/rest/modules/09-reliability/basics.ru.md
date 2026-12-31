---
title: "09 · Надёжность: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 09 · Надёжность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [04 · Методы и коды ответа](../04-methods-and-status-codes/basics.ru.md), [06 · Ошибки](../06-errors/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель нажал «Оплатить», связь пропала, приложение показало тайм-аут. Списаны ли деньги? Повторить опасно, не повторить тоже. Из [модуля о методах](../04-methods-and-status-codes/basics.ru.md) известно, что `POST` не идемпотентен. К концу модуля читатель умеет делать повтор платежа безопасным, ограничивать слишком частые запросы и оформлять долгую работу.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`:

```python
import json
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

payments = []
seen = {}  # idempotency key -> (request body, response body or None while running)
exports = {}  # operation id -> number of polls
tokens = {}  # client -> (tokens left, time of last refill)
lock = threading.Lock()
CAPACITY, REFILL_SECONDS = 3, 10


def take_token(client):
    """Token bucket: returns 0 when allowed, else seconds to wait."""
    now = time.monotonic()
    with lock:
        left, since = tokens.get(client, (CAPACITY, now))
        gained = int((now - since) // REFILL_SECONDS)
        if gained:
            left, since = min(CAPACITY, left + gained), since + gained * REFILL_SECONDS
        if left == 0:
            return max(1, round(since + REFILL_SECONDS - now))
        tokens[client] = (left - 1, since)
        return 0


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body, headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        media = "application/problem+json" if status >= 400 else "application/json"
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def do_POST(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0))).decode()
        if self.path == "/payments":
            self.pay(raw)
        elif self.path == "/exports":
            number = str(len(exports) + 1)
            exports[number] = 0
            self.reply(202, {"status": "running"}, [("Location", "/operations/" + number), ("Retry-After", "1")])
        else:
            self.problem(404, "Not Found")

    def pay(self, raw):
        key = self.headers.get("Idempotency-Key")
        if not key:
            return self.problem(400, "Idempotency-Key is required")
        with lock:  # claim the key before doing the work
            previous = seen.get(key)
            if previous is None:
                seen[key] = (raw, None)
        if previous:
            body, result = previous
            if body != raw:
                return self.problem(422, "Key was used with another request")
            if result is None:
                return self.problem(409, "The first request is still running")
            return self.reply(201, result)
        time.sleep(float(self.headers.get("X-Delay", 0)))  # a slow payment provider
        payment = {"id": len(payments) + 1, **json.loads(raw)}
        payments.append(payment)
        seen[key] = (raw, payment)
        self.reply(201, payment)

    def do_GET(self):
        if self.path == "/payments":
            wait = take_token(self.headers.get("X-Client", "anonymous"))
            if wait:
                return self.problem(429, "Too Many Requests", [("Retry-After", str(wait))])
            return self.reply(200, {"items": payments})
        number = self.path.removeprefix("/operations/")
        if number not in exports:
            return self.problem(404, "Not Found")
        exports[number] += 1
        if exports[number] < 2:
            return self.reply(200, {"status": "running"}, [("Retry-After", "1")])
        self.reply(200, {"status": "succeeded", "result": "/files/" + number + ".csv"})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Заголовки `Server` и `Date` в выводах опущены.

## Модель: номер заявки

Позвонив в банк во второй раз, называют номер заявки: оператор находит её и не заводит новую. **Ключ идемпотентности** — такой номер, который клиент придумывает заранее, до первой попытки.

```mermaid
flowchart TD
  R["POST with key"] --> Q{"key known?"}
  Q -->|"no"| W["claim key, do the work, store the result"]
  Q -->|"yes, other body"| E["422"]
  Q -->|"yes, still running"| C["409"]
  Q -->|"yes, done"| S["return stored result"]
```

## Платёж и его повтор

Без ключа учебный сервер платёж не принимает:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -d '{"order":17,"amount":1400}'
```

```text
HTTP/1.1 400 Bad Request

{"title": "Idempotency-Key is required", "status": 400}
```

Теперь с ключом, и ту же команду выполните ещё раз — будто ответ потерялся:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-1' -d '{"order":17,"amount":1400}'
```

```text
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 38

{"id": 1, "order": 17, "amount": 1400}
```

Оба раза приходит платёж с `id` 1: второй раз сервер отдал сохранённый ответ и денег не списал. `k-1` взят для краткости; настоящий клиент генерирует случайный UUID и сохраняет его вместе с заказом.

Тот же ключ с другой суммой — это уже не повтор:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-1' -d '{"order":17,"amount":9900}'
```

```text
HTTP/1.1 422 Unprocessable Content

{"title": "Key was used with another request", "status": 422}
```

## Повтор, пока первый ещё идёт

Заголовок `X-Delay` учебного сервера изображает медленный платёжный шлюз:

```bash
curl -s -o /dev/null -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-2' -H 'X-Delay: 2' -d '{"order":18,"amount":500}' &
sleep 0.5
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-2' -d '{"order":18,"amount":500}'
```

```text
HTTP/1.1 409 Conflict

{"title": "The first request is still running", "status": 409}
```

Ключ занят **до** начала работы, внутри `lock`. Если записывать его после платежа, два одновременных запроса оба прошли бы проверку.

## Лимит частоты

Зациклившийся клиент может положить API. **Ограничение частоты** (rate limiting) отвечает лишним запросам кодом `429`. Сервер даёт каждому клиенту три запроса и возвращает по одному раз в 10 секунд. Выполните четыре раза подряд:

```bash
curl -i http://127.0.0.1:8765/payments -H 'X-Client: app'
```

Первые три ответа — `200`, четвёртый:

```text
HTTP/1.1 429 Too Many Requests
Content-Type: application/problem+json
Content-Length: 45
Retry-After: 10

{"title": "Too Many Requests", "status": 429}
```

`Retry-After` говорит, через сколько секунд пробовать снова. Клиент `other` в это же время получает `200`: счётчики раздельные. `X-Client` — упрощение; настоящий API различает клиентов по проверенной [личности](../../../identity/overview.ru.md), а не по заголовку, который можно выдумать.

## Долгая операция

Выгрузка отчёта занимает минуты — держать соединение открытым незачем:

```bash
curl -i -X POST http://127.0.0.1:8765/exports
curl -i http://127.0.0.1:8765/operations/1
curl -i http://127.0.0.1:8765/operations/1
```

```text
HTTP/1.1 202 Accepted
Location: /operations/1
Retry-After: 1

{"status": "running"}
```

```text
{"status": "running"}
{"status": "succeeded", "result": "/files/1.csv"}
```

`202 Accepted` означает «принято, ещё не сделано». `Location` указывает на ресурс **операции**, который клиент опрашивает. Учебный сервер считает работу законченной со второго опроса.

## Когда использовать

| Приём | Подходит | Альтернатива |
|---|---|---|
| Ключ идемпотентности | платежи, заказы, письма | `PUT` на адрес, выбранный клиентом |
| `429` + `Retry-After` | защита от всплесков и жадных клиентов | очередь с отказом по переполнению |
| `202` + опрос | минуты и часы | [вебхук](../13-events-and-webhooks/basics.ru.md) по готовности |
| Обычный синхронный ответ | доли секунды | — |

## Попробуйте сами

<details>
<summary>Перезапустите сервер и повторите платёж с k-1. Что будет?</summary>

Создастся новый платёж: ключи живут в памяти процесса. Настоящее API хранит их в базе.

</details>

<details>
<summary>Подождите 10 секунд после 429 и запросите дважды.</summary>

Первый запрос пройдёт, второй снова получит `429`: вернулся один разрешённый запрос.

</details>

<details>
<summary>Запросите /operations/99.</summary>

`404`: такой операции нет.

</details>

## Ошибки новичка

- ❌ Новый ключ на каждую попытку → ✅ один на намерение.
- ❌ Повтор сразу и без конца → ✅ пауза, разброс, предел.
- ❌ `200` и ответ через пять минут → ✅ `202` и статус.
- ❌ `429` без `Retry-After` → ✅ подсказать, когда вернуться.

## Итоги

- После тайм-аута результат неизвестен.
- Ключ делает `POST` безопасным для повтора; сервер занимает его заранее.
- Тот же ключ с другим телом — ошибка.
- `429` ограничивает частоту, `202` отделяет приём работы от выполнения.

**Дальше:** сервер доверяет заголовку `X-Client` и отдаёт все платежи любому. Аутентификация и доступ к чужим объектам — в модуле [10 · Безопасность](../10-security/basics.ru.md).

## Связанные материалы

- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/basics.ru.md)

## Источники

- [Черновик IETF: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [RFC 6585: 429 Too Many Requests](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
- [RFC 9110: 202 Accepted](https://www.rfc-editor.org/rfc/rfc9110.html#name-202-accepted)
