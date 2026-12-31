---
title: "13 · События и вебхуки: базовая теория"
lang: ru
track: rest
kind: module
doc: basics
slug: 13-events-and-webhooks
part: 3
tags: [rest, webhooks, server-sent-events, hmac, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 13 · События и вебхуки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [Упражнения](exercises.ru.md)

**Пререквизиты:** [09 · Надёжность](../09-reliability/basics.ru.md), [10 · Безопасность](../10-security/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Служба доставки спрашивает «Лавку чая» каждые пять секунд: «заказ 17 оплачен?». Тысячи запросов ради одного «да». К концу модуля читатель умеет присылать события самому, принимать вебхук так, чтобы его нельзя было подделать, и читать поток SSE.

## Подготовка

Сохраните сервер в `shop.py` и запустите `python shop.py`. Он играет две роли: принимает вебхуки на `POST` и отдаёт поток событий на `GET /events`.

```python
import hashlib
import hmac
import json
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

SECRET = b"whsec_demo"  # shared by sender and receiver
TOLERANCE = 300  # seconds
processed = set()
EVENTS = [(1, "order.paid", {"order": 17}), (2, "order.shipped", {"order": 17}),
          (3, "order.delivered", {"order": 17})]


def sign(timestamp, body):
    return hmac.new(SECRET, f"{timestamp}.".encode() + body, hashlib.sha256).hexdigest()


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, text=""):
        data = text.encode()
        self.send_response(status)
        if status != 204:
            self.send_header("Content-Type", "text/plain")
            self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def do_POST(self):
        """Webhook receiver."""
        body = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        timestamp = self.headers.get("Webhook-Timestamp", "")
        signature = self.headers.get("Webhook-Signature", "")
        if not timestamp.isdecimal() or not hmac.compare_digest(sign(timestamp, body).encode(), signature.encode()):
            return self.reply(401, "bad signature")
        if abs(time.time() - int(timestamp)) > TOLERANCE:
            return self.reply(401, "too old")
        event = json.loads(body)
        if event["id"] in processed:
            return self.reply(200, "duplicate")
        processed.add(event["id"])
        self.reply(204)

    def do_GET(self):
        """Server-Sent Events stream."""
        if self.path != "/events":
            return self.reply(404, "not found")
        last = self.headers.get("Last-Event-ID", "0")
        after = int(last) if last.isdecimal() else 0
        self.send_response(200)
        self.send_header("Content-Type", "text/event-stream")
        self.send_header("Cache-Control", "no-cache")
        self.send_header("Connection", "close")
        self.end_headers()
        self.wfile.write(b"retry: 3000\n\n")
        for number, kind, data in EVENTS:
            if number > after:
                self.wfile.write(f"id: {number}\nevent: {kind}\ndata: {json.dumps(data)}\n\n".encode())
                self.wfile.flush()
                time.sleep(0.2)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Отправитель — файл `send.py`:

```python
import hashlib
import hmac
import time
import urllib.error
import urllib.request

SECRET = b"whsec_demo"
URL = "http://127.0.0.1:8765/webhooks"


def deliver(body, signed_body=None, timestamp=None):
    timestamp = str(timestamp or int(time.time()))
    signature = hmac.new(SECRET, f"{timestamp}.".encode() + (signed_body or body), hashlib.sha256).hexdigest()
    request = urllib.request.Request(URL, data=body, headers={
        "Content-Type": "application/json", "Webhook-Timestamp": timestamp, "Webhook-Signature": signature})
    try:
        with urllib.request.urlopen(request, timeout=5) as response:
            return response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode()


event = b'{"id": "evt_1", "type": "order.paid", "order": 17}'
print("first     ", deliver(event))
print("repeat    ", deliver(event))
print("tampered  ", deliver(event.replace(b"17", b"99"), signed_body=event))
print("replayed  ", deliver(event, timestamp=int(time.time()) - 3600))
```

Заголовки `Server` и `Date` в выводах опущены. Секрет записан в коде только ради примера.

## Модель: звонок вместо проверки почтового ящика

Можно каждый час спускаться к ящику, а можно попросить курьера позвонить в дверь. **Вебхук** — такой звонок: клиент заранее сообщает адрес, и сервер при событии сам делает на него `POST`. Но позвонить в дверь может кто угодно, поэтому курьер показывает удостоверение — **подпись**.

```mermaid
sequenceDiagram
  participant S as shop
  participant R as receiver
  S->>R: POST event + signature
  R->>R: check signature and time
  R-->>S: 204
  S->>R: same event again
  R-->>S: 200 duplicate
```

## Доставка вебхука

```bash
python send.py
```

```text
first      (204, '')
repeat     (200, 'duplicate')
tampered   (401, 'bad signature')
replayed   (401, 'too old')
```

Четыре строки — четыре проверки получателя:

1. **Подлинное событие** принято: `204`.
2. **Повтор** опознан по `id` и не обработан второй раз. Ответ успешный, иначе отправитель будет слать снова.
3. **Изменённое тело** не сходится с подписью. **HMAC** — это хеш, вычисленный с общим секретом: без секрета верную подпись не составить.
4. **Старое сообщение** с правильной подписью отклонено: время входит в подпись, и перехваченный запрос нельзя прислать через час.

Подпись считают по байтам тела, как они пришли, а не по заново сериализованному JSON. Сравнивают функцией `hmac.compare_digest`, время работы которой не выдаёт, где строки разошлись.

## Поток событий

Вебхуку нужен адрес получателя. У браузера его нет — он подключается сам и держит соединение:

```bash
curl -i -N http://127.0.0.1:8765/events
```

```text
HTTP/1.1 200 OK
Content-Type: text/event-stream
Cache-Control: no-cache
Connection: close

retry: 3000

id: 1
event: order.paid
data: {"order": 17}

id: 2
event: order.shipped
data: {"order": 17}

id: 3
event: order.delivered
data: {"order": 17}
```

Это **SSE**: обычный HTTP-ответ, который не заканчивается сразу. Событие — строки `поле: значение`, завершённые пустой строкой. `retry` задаёт паузу перед переподключением в миллисекундах. Ключ `-N` отключает буферизацию `curl`. Учебный сервер закрывает поток после трёх событий; настоящий держит открытым.

После обрыва браузерный `EventSource` переподключается сам и присылает номер последнего события:

```bash
curl -i -N http://127.0.0.1:8765/events -H 'Last-Event-ID: 2'
```

```text
id: 3
event: order.delivered
data: {"order": 17}
```

Сервер досылает только пропущенное — для этого он должен хранить события.

## Когда использовать

| Способ | Направление | Подходит | Не подходит |
|---|---|---|---|
| опрос | клиент спрашивает | редкие проверки, простота | нужна мгновенная реакция |
| вебхук | сервер → сервер | интеграции компаний | получатель за NAT, браузер |
| SSE | сервер → клиент | уведомления, ход операции | двусторонний обмен |
| [WebSocket](../../../networks/modules/09-realtime-and-rpc/overview.ru.md) | в обе стороны | чат, игры | простые уведомления |
| брокер сообщений | через посредника | внутри своей системы | внешние клиенты |

## Попробуйте сами

<details>
<summary>Перезапустите сервер и снова запустите send.py. Что напечатает первая строка?</summary>

`first (204, '')`: список обработанных `id` жил в памяти, и то же событие принято повторно.

</details>

<details>
<summary>Измените SECRET только в send.py.</summary>

Все доставки получат `401 bad signature`.

</details>

<details>
<summary>Запросите /events с Last-Event-ID: 3.</summary>

Придёт только `retry`: пропущенных событий нет.

</details>

## Ошибки новичка

- ❌ Вебхук без проверки подписи → ✅ любой может объявить заказ оплаченным.
- ❌ Долгая обработка до ответа → ✅ сохранить, ответить, обработать.
- ❌ «Событие придёт один раз» → ✅ дедупликация по `id`.
- ❌ Полагаться только на вебхук → ✅ уметь дозапросить состояние.

## Итоги

- Вебхук избавляет от опроса.
- Получатель проверяет подпись, время и повтор.
- SSE — поток событий поверх HTTP с продолжением по `Last-Event-ID`.
- Дубликаты и пропуски возможны: проектировать с их учётом.

**Дальше:** все части API разобраны. Как проверить чужой проект целиком — в модуле [14 · Ревью дизайна и альтернативы](../14-design-review/basics.ru.md).

## Связанные материалы

- [Обмен в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/basics.ru.md)

## Источники

- [HTML Standard: Server-sent events](https://html.spec.whatwg.org/multipage/server-sent-events.html)
- [RFC 2104: HMAC](https://www.rfc-editor.org/rfc/rfc2104.html)
- [Standard Webhooks](https://www.standardwebhooks.com/)
