---
title: "Dead-lettering и повторы: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 06-dead-lettering-and-retries
part: 2
tags: [rabbitmq, retry, delayed-retry, x-death, parking-lot, poison-message, delivery-limit]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Dead-lettering и повторы: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код запускался на RabbitMQ 4.4.1 с pika 1.5.0.

## Повтор с задержкой

Немедленный возврат неудачного сообщения (`requeue=True`) бьёт по тому же сбою в ту же миллисекунду. Нужна **задержка**. Её собирают из двух очередей и двух DLX:

```text
main --(reject, requeue=False)--> rx --> retry (TTL 300 мс) --(expired)--> default exchange --> main
```

```python
ch.exchange_declare("rx", "direct")
ch.queue_declare("main", durable=True, arguments={
    "x-dead-letter-exchange": "rx", "x-dead-letter-routing-key": "retry"})
ch.queue_declare("retry", durable=True, arguments={
    "x-message-ttl": 300,
    "x-dead-letter-exchange": "", "x-dead-letter-routing-key": "main"})
ch.queue_bind("retry", "rx", "retry")
ch.queue_declare("parking", durable=True)
```

В `retry` нет потребителей: сообщение лежит там `x-message-ttl` мс, «умирает» по сроку и возвращается в `main` через обменник по умолчанию. Потребитель считает число попыток по `x-death` и после третьей отправляет сообщение в очередь для ручного разбора (`parking`):

```python
attempts = []

def on_msg(chn, m, p, b):
    deaths = p.headers.get("x-death", []) if p.headers else []
    n = sum(d["count"] for d in deaths if d["queue"] == "main")   # rejections so far
    attempts.append((time.perf_counter(), n))
    if n >= 3:
        chn.basic_publish("", "parking", b, pika.BasicProperties(headers={"attempts": n + 1}))
        chn.basic_ack(m.delivery_tag)
    else:
        chn.basic_reject(m.delivery_tag, requeue=False)

worker = conn.channel()
worker.basic_consume("main", on_msg)
start = time.perf_counter()
ch.basic_publish("", "main", b"job")
time.sleep(1.5)
print("attempts:", [(round(t - start, 2), n) for t, n in attempts])
print("parked:", ch.queue_declare("parking", passive=True).method.message_count)
m, p, b = get("parking")
print("parking headers:", p.headers)
worker.close()
```

```text
attempts: [(0.04, 0), (0.35, 1), (0.65, 2), (0.95, 3)]
parked: 1
parking headers: {'attempts': 4}
```

Четыре попытки с интервалом около 0,3 с (TTL очереди `retry`): счётчик `n` растёт 0, 1, 2, 3, на третьем повторе сообщение уходит в `parking`.

### Что накапливается в `x-death`

После двух циклов у сообщения две записи, у каждой свой `count`:

```python
def take():                                     # next delivery from main
    while True:
        m, p, b = ch.basic_get("main")
        if m: return m, p
        time.sleep(0.05)

ch.basic_publish("", "main", b"again")
for _ in range(2):                               # two full cycles
    m, p = take()
    ch.basic_reject(m.delivery_tag, requeue=False)
m, p = take()
for d in p.headers["x-death"]:
    print({k: d[k] for k in ("count", "reason", "queue", "routing-keys")})
print({k: v for k, v in sorted(p.headers.items()) if k != "x-death"})
ch.basic_ack(m.delivery_tag)
```

```text
{'count': 2, 'reason': 'expired', 'queue': 'retry', 'routing-keys': ['retry']}
{'count': 2, 'reason': 'rejected', 'queue': 'main', 'routing-keys': ['main']}
{'x-first-death-exchange': '', 'x-first-death-queue': 'main', 'x-first-death-reason': 'rejected', 'x-last-death-exchange': 'rx', 'x-last-death-queue': 'retry', 'x-last-death-reason': 'expired'}
```

Запись группируется по паре (очередь, причина), а `count` — сколько раз. Число отказов в `main` — это `count` записи с `queue == "main"` и `reason == "rejected"`. Суммируя все записи очереди `main`, вы смешаете причины, поэтому в боевом коде фильтруйте ещё и по `reason`.

## DLX без маршрута

Если указанный DLX не существует или нет подходящей привязки, сообщение **исчезает**, а ошибки нет:

```python
ch.queue_declare("orphan", durable=True, arguments={"x-dead-letter-exchange": "nowhere"})
ch.basic_publish("", "orphan", b"lost")
m, _, _ = ch.basic_get("orphan")
ch.basic_reject(m.delivery_tag, requeue=False)
time.sleep(0.3)
print("orphan DLX depth:", ch.queue_declare("orphan", passive=True).method.message_count, "open:", ch.is_open)
```

```text
orphan DLX depth: 0 open: True
```

Канал остался открытым, сообщения нигде нет. Поэтому DLX и очередь для разбора создают заранее, а мониторят глубину очереди разбора.

## Переменная задержка

TTL очереди `retry` один на всех. Для нарастающей задержки (backoff) заводят несколько очередей с разным TTL (например, `retry.1s`, `retry.10s`, `retry.60s`) и по `x-death`-счётчику выбирают ключ маршрутизации. TTL отдельного сообщения (`expiration`) работает только на голове очереди ([модуль 03](../03-queues-and-delivery/advanced.ru.md#ttl-сообщений)), поэтому для очереди задержки с разными значениями он не годится.

## Delivery limit quorum-очередей

Для quorum-очередей в документации описан `x-delivery-limit` (и ключ политики `delivery-limit`): после превышения числа доставок сообщение отбрасывается или уходит в DLX. Тест: quorum-очередь с `x-delivery-limit: 3` и DLX, сообщение в цикле забирают и возвращают в очередь — один раз через `nack(requeue=True)`, другой через `reject(requeue=True)`.

```python
ch.exchange_declare("qdlx", "fanout")
ch.queue_declare("qdead", durable=True)
ch.queue_bind("qdead", "qdlx")

for how in ("nack", "reject"):
    q = f"q-{how}"
    ch.queue_declare(q, durable=True, arguments={
        "x-queue-type": "quorum", "x-delivery-limit": 3, "x-dead-letter-exchange": "qdlx"})
    ch.basic_publish("", q, b"poison")
    deliveries = 0
    while deliveries < 30:                       # safety stop for the test
        m, p, b = ch.basic_get(q)
        if m is None:
            time.sleep(0.2)
            m, p, b = ch.basic_get(q)
            if m is None:
                break
        deliveries += 1
        if how == "nack":
            ch.basic_nack(m.delivery_tag, requeue=True)
        else:
            ch.basic_reject(m.delivery_tag, requeue=True)
    m, p, b = get("qdead", 1.0)
    print(how, "deliveries:", deliveries, "dead-lettered:", p.headers["x-first-death-reason"] if m else None)
    ch.queue_delete(q)
```

```text
nack deliveries: 30 dead-lettered: None
reject deliveries: 4 dead-lettered: delivery_limit
```

С `nack(requeue=True)` лимит не сработал: 30 доставок, после чего тест остановлен, в очереди разбора пусто. С `reject(requeue=True)` — 4 доставки и DLX с причиной `delivery_limit`. Так и задумано: с RabbitMQ 4.3 счётчик доставок растёт только при сбоях (`basic.reject`, обрыв канала или соединения), а `basic.nack` его не увеличивает ([модуль 07](../07-queue-types/advanced.ru.md#delivery-limit)). Без явного значения лимит quorum-очереди равен 20 (проверено: 21 доставка, затем DLX). Для защиты от «ядовитых» сообщений используйте `reject` или `requeue=False` с DLX.

## Лучшие практики

- На каждую рабочую очередь — DLX и очередь для разбора (`parking`/`dead`).
- Неисправимые ошибки (формат, валидация) — сразу в DLX; временные (сеть, блокировка) — повтор с задержкой.
- Число попыток считать по `x-death` (фильтр по очереди **и** причине) или своим заголовком.
- После исчерпания попыток — в очередь ручного разбора с контекстом ошибки в заголовках.
- Мониторить глубину очередей разбора и `retry`.
- Обработчик идемпотентен: повтор может прийти после частичного успеха.

## Частые ошибки

- ❌ Повтор без задержки → ✅ очередь `retry` с TTL.
- ❌ Бесконечный цикл main → retry → main → ✅ предел попыток и `parking`.
- ❌ Суммировать `count` по всем записям → ✅ фильтр по очереди и причине.
- ❌ Положиться на delivery limit без проверки → ✅ проверить на своей версии.
- ❌ DLX без очереди → ✅ создать топологию заранее.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [03 · Очереди и доставка](../03-queues-and-delivery/advanced.ru.md) — TTL и лимиты длины
- [05 · Надёжность](../05-reliability/advanced.ru.md) — идемпотентный потребитель
- Рецепт `task-queue-with-retries`: [task-queue-with-retries](../../recipes/task-queue-with-retries/overview.ru.md)

## Источники

- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
- [Quorum Queues: Poison Message Handling](https://www.rabbitmq.com/docs/quorum-queues)
- [Time-To-Live and Expiration](https://www.rabbitmq.com/docs/ttl)
