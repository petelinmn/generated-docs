---
title: "Типы очередей: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 07-queue-types
part: 2
tags: [rabbitmq, quorum-queue, delivery-limit, poison-message, stream, stream-offset]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-01
---

# Типы очередей: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [overview](overview.ru.md) · [1. Основы](basics.ru.md) · **2. Продвинутый** · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код запускался на RabbitMQ 4.4.1 (один узел) с pika 1.5.0.

## Delivery limit

Quorum-очередь считает, сколько раз сообщение возвращали в очередь, и по превышении `x-delivery-limit` отправляет его в DLX ([модуль 06](../06-dead-lettering-and-retries/basics.ru.md)) или удаляет. Это защита от «ядовитых» сообщений.

```python
def fresh():
    ch.queue_delete("qq")
    ch.queue_delete("qqd")
    ch.queue_declare("qqd", durable=True)
    ch.queue_declare("qq", durable=True, arguments={
        "x-queue-type": "quorum", "x-delivery-limit": 3,
        "x-dead-letter-exchange": "", "x-dead-letter-routing-key": "qqd"})
    ch.basic_publish("", "qq", b"poison")
    time.sleep(0.3)

def depth(q):
    return ch.queue_declare(q, passive=True).method.message_count

def by_get(nack, limit=8):
    x, seen = conn.channel(), []
    while len(seen) < limit:
        time.sleep(0.15)
        m, p, b = x.basic_get("qq")
        if m is None:
            break
        count = (p.headers or {}).get("x-delivery-count")
        seen.append((len(seen), count, m.redelivered))
        if nack:
            x.basic_nack(m.delivery_tag, requeue=True)
        else:
            x.basic_reject(m.delivery_tag, requeue=True)
    x.close()
    return seen

def by_consumer(nack, limit=30):
    x, counts = conn.channel(), []
    def cb(c, m, p, b):
        counts.append((p.headers or {}).get("x-delivery-count"))
        if len(counts) >= limit:
            return                                   # safety stop: leave it unacked
        if nack:
            c.basic_nack(m.delivery_tag, requeue=True)
        else:
            c.basic_reject(m.delivery_tag, requeue=True)
    x.basic_consume("qq", cb)
    time.sleep(2)
    x.close()
    time.sleep(0.3)
    return counts

fresh()
print("basic_get+reject(requeue):", by_get(nack=False))
time.sleep(0.5)
print("dead:", depth("qqd"), "qq:", depth("qq"))
m, p, b = ch.basic_get("qqd", auto_ack=True)
print("reason:", p.headers["x-first-death-reason"])

fresh()
rounds = 0
for _ in range(8):                                   # drop the connection before the ack
    c = P()
    m, p, b = c.channel().basic_get("qq")
    c.close()
    if m is None:
        break
    rounds += 1
    time.sleep(0.3)
print("crash rounds delivered:", rounds, "dead:", depth("qqd"), "qq:", depth("qq"))

fresh()
n = len(by_get(nack=True))
print("get+nack: deliveries", n, "dead", depth("qqd"))
fresh()
counts = by_consumer(nack=False)
print("consumer+reject: deliveries", len(counts), counts, "dead", depth("qqd"))
fresh()
counts = by_consumer(nack=True)
print("consumer+nack: deliveries", len(counts), "dead", depth("qqd"))
```

Одно и то же сообщение возвращали в очередь четырьмя способами (лимит 3):

| Способ | Доставок | В DLX |
|---|---|---|
| `basic_get` + `basic_reject(requeue=True)` | 4 | да |
| потребитель + `basic_reject(requeue=True)` | 4 | да |
| обрыв соединения до подтверждения | 4 | да |
| `basic_get` + `basic_nack(requeue=True)` | 8 (остановили сами) | нет |
| потребитель + `basic_nack(requeue=True)` | 30 (остановили сами) | нет |

Вывод фрагментов:

```text
basic_get+reject(requeue): [(0, None, False), (1, 1, True), (2, 2, True), (3, 3, True)]
dead: 1 qq: 0
reason: delivery_limit
crash rounds delivered: 4 dead: 1 qq: 0
get+nack: deliveries 8 dead 0
consumer+reject: deliveries 4 [None, 1, 2, 3] dead 1
consumer+nack: deliveries 30 dead 0
```

Что видно:

- Заголовок `x-delivery-count` появляется у повторных доставок и растёт: `1, 2, 3`.
- После превышения лимита (четвёртая доставка — это три возврата) сообщение уходит в DLX с причиной `delivery_limit`. Без явного значения лимит равен 20.

- **`basic_nack(requeue=True)` счётчик не увеличивает**, и сообщение ходит по кругу. Так задумано: с RabbitMQ 4.3 счётчик растёт только при сбоях (`basic.reject`, обрыв канала или соединения). Это объясняет результат модуля 06.

Для защиты от «ядовитых» сообщений используйте `reject` либо `requeue=False` с DLX.

## Смещения в stream

Позицию чтения задаёт аргумент `x-stream-offset` при `basic_consume`. Журнал: `e0…e5`.

| Значение | Результат (проверено) |
|---|---|
| `"first"` | `e0…e5` |
| `"last"` | `e0…e5` (последний записанный **чанк**, а не последнее сообщение) |
| `"next"` | пусто, пока не придут новые сообщения |
| число `3` | `e3, e4, e5` |

```python
ch.queue_delete("st")
ch.queue_declare("st", durable=True, arguments={"x-queue-type": "stream"})
for i in range(6):
    ch.basic_publish("", "st", f"e{i}".encode())
time.sleep(1)

for offset in ("first", "last", "next", 3):
    x = conn.channel()
    x.basic_qos(prefetch_count=10)
    got = []
    def cb(c, m, p, body):
        got.append(body.decode())
        c.basic_ack(m.delivery_tag)
    x.basic_consume("st", cb, arguments={"x-stream-offset": offset})
    time.sleep(0.7)
    print("offset", repr(offset), got)
    x.close()
```

```text
offset 'first' ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
offset 'last' ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
offset 'next' []
offset 3 ['e3', 'e4', 'e5']
```

`last` начинает с последнего **чанка** — блока сообщений, записанных вместе; шесть сообщений, опубликованных подряд, оказались в одном чанке, поэтому прочиталось всё.

Чанк (chunk) — это пачка сообщений, единица хранения и передачи в stream; его размер зависит от скорости поступления сообщений. Кроме значений из таблицы `x-stream-offset` принимает:

- **метку времени** (время поступления в брокер): в pika — `datetime`; чтение началось с первого сообщения после метки (проверено), но подключение идёт по границе чанка;
- **интервал** строкой от текущего момента, например `"1h"` (в тесте прочиталось всё, а `"1s"` не вернуло старых сообщений).

## Quorum-очередь и привычные возможности

В тесте quorum-очередь приняла `x-message-ttl` и DLX, а `exclusive` не поддерживает ([основы](basics.ru.md#ограничения-quorum-очередей-и-stream)).

**Приоритеты** у quorum-очереди работают без объявления: с RabbitMQ 4.3 это 32 уровня (0–31) со строгим порядком, сообщение без приоритета получает уровень 4 (по документации). Тест: сообщения с `priority` 0, 4, 5, 9 выданы в порядке 9, 5, 4, 0. Аргумент `x-max-priority` относится к classic-очередям: при объявлении quorum с ним брокер ответил `406`. Остальное по типам — в [экспертной теории](expert.ru.md#справочник).

## Лучшие практики

- Для важных задач — quorum-очередь с `x-delivery-limit` и DLX; в потребителе при неисправимой ошибке — `reject(requeue=False)`, а не `nack(requeue=True)`.
- Не меняйте тип на лету: планируйте миграцию (новая очередь, перенос, переключение).
- Stream — для событий, которые читают разные потребители с разных позиций; удаление сообщений — по политике хранения, а не по ack.
- Следите за размером журнала stream (политика хранения по времени или размеру).

## Частые ошибки

- ❌ Полагаться на delivery limit при `nack(requeue=True)` → ✅ `reject` или DLX.
- ❌ Читать stream с `auto_ack` → ✅ prefetch и ack.
- ❌ Считать, что `last` вернёт одно сообщение → ✅ это последний чанк.
- ❌ Объявлять quorum без `durable` → ✅ `durable=True`.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [06 · Dead-lettering и повторы](../06-dead-lettering-and-retries/advanced.ru.md) — причина `delivery_limit`
- Следующий модуль: [08 · Кластеризация и высокая доступность](../08-clustering/overview.ru.md)

## Источники

- [Quorum Queues: Poison Message Handling](https://www.rabbitmq.com/docs/quorum-queues)
- [Streams and Super Streams](https://www.rabbitmq.com/docs/streams)
- [Dead Letter Exchanges](https://www.rabbitmq.com/docs/dlx)
