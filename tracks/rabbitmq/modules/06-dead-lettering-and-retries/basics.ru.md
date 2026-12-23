---
title: "Dead-lettering и повторы: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, dead-letter-exchange, dlx, x-death, poison-message, message-ttl]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Dead-lettering и повторы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md), [05 · Надёжность](../05-reliability/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-queues-and-delivery/basics.ru.md) потребитель, не справившийся с заказом, отвечал `nack` или `reject`. С `requeue=True` сообщение возвращается в очередь и тут же приходит снова, и так по кругу: заказ с неверными данными зациклится и займёт воркера навсегда. С `requeue=False` сообщение просто отбрасывается, и о нём никто не узнает. Нужно третье: **отложить сообщение в сторону для разбора** или **повторить позже** и не больше нескольких раз.

Модуль отвечает на вопросы:

1. **Что такое dead-lettering** и в каких случаях сообщение становится «мёртвым»?
2. **Как настроить очередь для разбора** и что про сообщение записывает брокер?
3. **Как собрать повтор с задержкой** с ограничением числа попыток?

После модуля вы сможете настроить очередь так, чтобы сбойные заказы не терялись и не зацикливались, и объяснить по заголовку `x-death`, что с сообщением произошло. Следующий шаг — [типы очередей](../07-queue-types/basics.ru.md), у которых есть собственный механизм ограничения повторов.

## Зачем нужен dead-lettering

Аналогия — отдел обработки писем с ящиком «невостребованное». Письмо, которое нельзя вручить, не выбрасывают и не гоняют по кругу: его кладут в особый ящик с пометкой, почему оно не доставлено, и разбирают отдельно.

**Dead letter exchange (DLX)** — обменник, куда брокер сам перенаправляет «мёртвые» сообщения очереди. Он обычный: к нему привязывают очередь для разбора (она же «очередь мёртвых писем», dead letter queue), и сообщение попадает туда по ключу маршрутизации. Очередь указывает свой DLX в аргументах при объявлении.

```mermaid
flowchart LR
    P[Издатель] --> W[(work)]
    W -->|потребитель взял| C[Потребитель]
    C -->|reject, requeue=False| W
    W -.->|мёртвое сообщение| X{{dlx}}
    X --> D[(dead)]
    D --> H[Разбор вручную]
```

Сообщение становится «мёртвым» (dead-lettered) в одном из случаев:

| Причина (`reason`) | Когда |
|---|---|
| `rejected` | потребитель сделал `reject` или `nack` с `requeue=False` |
| `expired` | истёк TTL сообщения (`expiration` у сообщения или `x-message-ttl` у очереди); удаление самой очереди по `x-expires` dead-lettering не вызывает |
| `maxlen` | сообщение вытеснено из очереди по `x-max-length` (при `drop-head`) |

> Четвёртая причина, `delivery_limit`, относится к quorum-очередям ([модуль 07](../07-queue-types/basics.ru.md)); проверена в [продвинутой теории](advanced.ru.md#delivery-limit-quorum-очередей).

Термины, которые встретятся в примерах:

- **TTL** (time to live) — время жизни сообщения в очереди: по истечении оно «умирает».
- **`x-death`** — заголовок, который брокер добавляет к мёртвому сообщению: список записей «из какой очереди, по какой причине, сколько раз».

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `rabbit_utils.py`:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def get(queue_name, timeout=2.0):
    """First message of a queue as (method, properties, body); (None, None, None) after the timeout."""
    deadline = time.monotonic() + timeout
    while True:
        method, properties, body = channel.basic_get(queue_name, auto_ack=True)
        if method is not None or time.monotonic() > deadline:
            return method, properties, body
        time.sleep(0.05)


def show(properties):
    """The x-death header, shortened to the interesting keys."""
    keys = ("count", "reason", "queue", "exchange", "routing-keys")
    return [{k: death[k] for k in keys} for death in (properties.headers or {}).get("x-death", [])]


def reset(*queues, exchanges=()):
    """Delete the named queues and exchanges so every script starts clean."""
    for name in queues:
        channel.queue_delete(name)
    for name in exchanges:
        channel.exchange_delete(name)


def connect():
    """Open one more connection (a worker needs its own)."""
    return pika.Connection(pika.ConnectionParameters("localhost"))
```

- `get` ждёт сообщение до таймаута: сообщения доходят до очереди не мгновенно.
- `show` оставляет в `x-death` только интересные поля.
- `reset` удаляет очереди и обменники, чтобы каждый пример начинался с чистого стенда.
- `connect` открывает дополнительное соединение для воркера.

## Настройка

DLX задаётся аргументами очереди: `x-dead-letter-exchange` и, по желанию, `x-dead-letter-routing-key` (иначе остаётся исходный ключ маршрутизации). Нужны обменник `dlx`, очередь `dead`, привязанная к нему по ключу `dead`, и рабочая очередь `work` с этими аргументами.

## Отклонённое сообщение

`dlx_reject.py` настраивает очереди, отклоняет сообщение в `work` и читает его из очереди `dead`.

```python
from rabbit_utils import channel, get, reset, show

reset("work", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
channel.queue_declare("work", durable=True, arguments={
    "x-dead-letter-exchange": "dlx",
    "x-dead-letter-routing-key": "dead",
})

channel.basic_publish("", "work", b"bad-order")
method, _, _ = channel.basic_get("work")
channel.basic_reject(method.delivery_tag, requeue=False)  # the consumer gives up on the message

method, properties, body = get("dead")
print("rejected:", body, show(properties))
print("first/last death reason:", properties.headers.get("x-first-death-reason"),
      properties.headers.get("x-last-death-reason"))
print("routing key now:", method.routing_key)
reset("work", "dead", exchanges=["dlx"])
```

```text
rejected: b'bad-order' [{'count': 1, 'reason': 'rejected', 'queue': 'work', 'exchange': '', 'routing-keys': ['work']}]
first/last death reason: rejected rejected
routing key now: dead
```

Разбор:

- Отклонённый заказ оказался в очереди `dead`, а не пропал и не вернулся в `work`.
- Брокер добавил заголовок `x-death`: запись говорит, что сообщение умерло в очереди `work` по причине `rejected`, один раз (`count: 1`). Сводные поля `x-first-death-reason` и `x-last-death-reason` дают то же без разбора списка.
- Ключ маршрутизации стал `dead` — из `x-dead-letter-routing-key`. Без этого аргумента он остался бы `work`.

## Без DLX сообщение исчезает

Если у очереди нет DLX, `reject` с `requeue=False` просто отбрасывает сообщение.

```python
import time

from rabbit_utils import channel, reset

reset("plain")
channel.queue_declare("plain", durable=True)  # no dead-letter exchange
channel.basic_publish("", "plain", b"bad-order")
method, _, _ = channel.basic_get("plain")
channel.basic_reject(method.delivery_tag, requeue=False)
time.sleep(0.3)
print("plain queue depth:", channel.queue_declare("plain", passive=True).method.message_count)
reset("plain")
```

```text
plain queue depth: 0
```

Очередь пуста, а сообщение нигде не лежит. Поэтому на каждую рабочую очередь заводят DLX и очередь для разбора. Если у DLX нет привязки под ключ сообщения, оно тоже исчезает молча: в проверочном запуске после отвязки очереди `dead` второе отклонённое сообщение не появилось нигде ([продвинутая теория](advanced.ru.md#dlx-без-маршрута)).

## Другие причины

Просроченное (`x-message-ttl` 200 мс) и вытесненное (`x-max-length: 1`) сообщения тоже попадают в DLX; причина записывается в `x-death`.

```python
from rabbit_utils import channel, get, reset, show

reset("ttlq", "mlq", "dead", exchanges=["dlx"])
channel.exchange_declare("dlx", "direct")
channel.queue_declare("dead", durable=True)
channel.queue_bind("dead", "dlx", "dead")
to_dlx = {"x-dead-letter-exchange": "dlx", "x-dead-letter-routing-key": "dead"}

channel.queue_declare("ttlq", durable=True, arguments={**to_dlx, "x-message-ttl": 200})
channel.basic_publish("", "ttlq", b"old")
_, properties, body = get("dead")
print("expired:", body, show(properties))

channel.queue_declare("mlq", durable=True, arguments={**to_dlx, "x-max-length": 1})
channel.basic_publish("", "mlq", b"first")
channel.basic_publish("", "mlq", b"second")
_, properties, body = get("dead")
print("maxlen: ", body, show(properties))
reset("ttlq", "mlq", "dead", exchanges=["dlx"])
```

```text
expired: b'old' [{'count': 1, 'reason': 'expired', 'queue': 'ttlq', 'exchange': '', 'routing-keys': ['ttlq']}]
maxlen:  b'first' [{'count': 1, 'reason': 'maxlen', 'queue': 'mlq', 'exchange': '', 'routing-keys': ['mlq']}]
```

Разбор:

- Сообщение `old` умерло по причине `expired`: за 200 мс его никто не забрал.
- Во втором опыте очередь вмещает одно сообщение. При публикации `second` самым старым оказалось `first`, и «мёртвым» стало именно оно (`maxlen`), а не новое: по умолчанию переполнение вытесняет голову очереди (`drop-head`).

## Повтор с задержкой

Задача: заказ не обработался из-за временной ошибки (сервис оплаты недоступен). Повторять сразу бесполезно, бросать после первой попытки жалко. Схема строится из тех же кирпичей: рабочая очередь `orders` отправляет отклонённые сообщения в **очередь ожидания** `orders.wait`; у неё TTL 500 мс и свой DLX, который возвращает сообщение обратно в `orders`. Число прошедших кругов видно в `x-death`; после третьей попытки воркер откладывает заказ в `orders.failed` для ручного разбора.

```mermaid
flowchart LR
    O[(orders)] -->|reject| R{{retry}}
    R --> WAIT[(orders.wait<br/>TTL 500 мс)]
    WAIT -->|TTL истёк, DLX по умолчанию| O
    O -->|3-я попытка| F[(orders.failed)]
```

`retry.py`:

```python
import time

from rabbit_utils import channel, connect, get, reset

MAX_ATTEMPTS = 3
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
channel.exchange_declare("retry", "direct")
# A rejected order goes to the wait queue; when its TTL expires it returns to "orders"
channel.queue_declare("orders.wait", durable=True, arguments={
    "x-message-ttl": 500,
    "x-dead-letter-exchange": "",
    "x-dead-letter-routing-key": "orders",
})
channel.queue_bind("orders.wait", "retry", "wait")
channel.queue_declare("orders", durable=True, arguments={
    "x-dead-letter-exchange": "retry",
    "x-dead-letter-routing-key": "wait",
})
channel.queue_declare("orders.failed", durable=True)

attempts = []


def attempt_number(properties):
    """How many times the message was rejected from 'orders' so far."""
    for death in (properties.headers or {}).get("x-death", []):
        if death["queue"] == "orders" and death["reason"] == "rejected":
            return death["count"]
    return 0


def on_order(ch, method, properties, body):
    tries = attempt_number(properties) + 1
    attempts.append(tries)
    if tries < MAX_ATTEMPTS:
        ch.basic_reject(method.delivery_tag, requeue=False)  # fails: retry after the delay
    else:
        ch.basic_publish("", "orders.failed", body)  # give up: park for a human
        ch.basic_ack(method.delivery_tag)


worker = connect()
worker_channel = worker.channel()
worker_channel.basic_consume("orders", on_order)
started = time.monotonic()
channel.basic_publish("", "orders", b"order-7")
method, _, body = get("orders.failed", timeout=10)
print("attempts:", attempts, "| parked:", body, "| seconds:", round(time.monotonic() - started, 1))
worker.close()
reset("orders", "orders.wait", "orders.failed", exchanges=["retry"])
```

```text
attempts: [1, 2, 3] | parked: b'order-7' | seconds: 1.0
```

Разбор:

- Заказ обработан три раза: попытки 1 и 2 отклонены, на третьей воркер сдался и положил заказ в `orders.failed`.
- Число попыток воркер берёт из `x-death`: запись для очереди `orders` с причиной `rejected` содержит счётчик `count`, который брокер увеличивает при каждом круге.
- Две паузы по 500 мс дали около секунды общего времени (`seconds: 1.0`).
- Очередь ожидания пустует: сообщение живёт в ней только до конца TTL, после чего возвращается в `orders` без участия издателя и воркера.

Это базовая схема; варианты с нарастающей задержкой и ограничения TTL — в [продвинутой теории](advanced.ru.md).

## Когда использовать

| Ситуация | Решение |
|---|---|
| «Ядовитое» заказ-сообщение, которое всегда падает | DLX и очередь для разбора |
| Временная ошибка внешнего сервиса | повтор с задержкой (очередь ожидания) |
| Сообщение устарело | TTL с DLX: просроченное уходит на разбор |
| Ошибка в данных, повтор бессмыслен | сразу в `failed` без повторов |
| Потеря допустима | `requeue=False` без DLX |

| Критерий | DLX и очередь ожидания в RabbitMQ | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.ru.md) | Таблица заданий в БД |
|---|---|---|---|
| Очередь «мёртвых» | встроена (DLX) | вручную: отдельная тема | поле статуса |
| Повтор с задержкой | очередь с TTL + DLX | отдельные темы-повторы или паузы | поле «повторить после» |
| Причина и число попыток | заголовок `x-death` | свои заголовки | свои поля |
| Разбор вручную | читаем очередь `failed` | читаем тему | запрос к таблице |

## Попробуйте сами

<details>
<summary>1. Уберите <code>x-dead-letter-routing-key</code> из очереди <code>work</code> и привяжите <code>dead</code> к <code>dlx</code> по ключу <code>work</code>. Что изменится?</summary>

Сообщение дойдёт: при отсутствии `x-dead-letter-routing-key` брокер оставляет исходный ключ (`work`), а привязка именно под него. В проверочном запуске `routing_key` в очереди `dead` был `work`.

</details>

<details>
<summary>2. Что будет, если отвязать очередь <code>dead</code> от <code>dlx</code> и отклонить сообщение?</summary>

Сообщение исчезнет без ошибки: DLX получил его, но не нашёл подходящей привязки. В проверочном запуске после отвязки чтение из `dead` вернуло `None`.

</details>

<details>
<summary>3. Поставьте в <code>retry.py</code> <code>MAX_ATTEMPTS = 5</code>. Сколько будет длиться опыт и сколько раз сработает ожидание?</summary>

Четыре отклонения, четыре ожидания по 500 мс: около 2 секунд (в проверочном запуске `seconds: 2.1`). Пятая попытка уже не отклоняет заказ, а откладывает его в `orders.failed`.

</details>

## Типичные ошибки новичков

- ❌ Рабочая очередь без DLX → ✅ сообщения при `reject` пропадают; заведите DLX.
- ❌ `nack(requeue=True)` для неисправимой ошибки → ✅ `requeue=False` и DLX.
- ❌ DLX без привязанной очереди → ✅ сообщение молча исчезает ([продвинутая теория](advanced.ru.md#dlx-без-маршрута)).
- ❌ Не смотреть `x-death` → ✅ там причина и число попыток.
- ❌ Ожидать, что DLX сам повторит обработку → ✅ повтор нужно собрать: очередь ожидания с TTL и возвратом.
- ❌ Повторять без ограничения числа попыток → ✅ считать попытки по `x-death` и откладывать в `failed`.

## Итоги

- Dead letter exchange принимает сообщения, которые очередь не смогла или не должна хранить: отклонённые, просроченные, вытесненные.
- DLX настраивается аргументами очереди; без него `reject(requeue=False)` просто отбрасывает сообщение.
- Брокер записывает в `x-death` причину, очередь и число раз; по нему видно, что произошло с сообщением.
- Повтор с задержкой — это очередь ожидания с TTL, чей DLX возвращает сообщение в рабочую очередь.
- Число попыток ограничивают сами по `x-death`; исчерпавшее лимит сообщение откладывают для ручного разбора.

**Дальше:** до сих пор рассматривался один тип очереди. У RabbitMQ есть ещё несколько с разными гарантиями и ценой: классические, quorum и stream. Что выбрать и чем они отличаются — в [модуле 07 · Типы очередей](../07-queue-types/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — повторы с задержкой, «ядовитые» сообщения
- Раньше: [05 · Надёжность](../05-reliability/basics.ru.md), [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md)
- Следующий модуль: [07 · Типы очередей](../07-queue-types/basics.ru.md)
- Рецепт: [очередь задач с повторами](../../recipes/task-queue-with-retries/overview.ru.md)

## Источники

- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
- [Time-To-Live and Expiration](https://www.rabbitmq.com/docs/ttl)
- [Queue Length Limits](https://www.rabbitmq.com/docs/maxlength)
