---
title: "Управление потоком и производительность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 10-performance
part: 3
tags: [rabbitmq, performance, throughput, publisher-confirms, prefetch, message-size, benchmark]
versions: "RabbitMQ 4.4.1; AMQP 0-9-1; Python pika 1.5.0"
status: verified
updated: 2026-12-02
---

# Управление потоком и производительность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Надёжность](../05-reliability/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Один узел RabbitMQ 4.4.1 в Docker (Docker Desktop под Windows, контейнер `learn-rmq`) и pika 1.5.0 на той же машине; выводы скопированы из запусков. **Абсолютные цифры не переносятся на ваше железо и сеть:** брокер и клиент делят одну машину, один клиентский процесс на Python, а при повторных запусках числа менялись на 10–40 %. Полезны **соотношения** между вариантами. Общая заготовка с помощниками (`publish_confirmed_pipeline` публикует с конвейерными подтверждениями, как в [модуле 05](../05-reliability/advanced.ru.md#пропускная-способность), и возвращает время):

```python
import subprocess, threading, time
import pika

conn = pika.Connection(pika.ConnectionParameters("localhost"))
ch = conn.channel()

def fresh(q, **args):
    ch.queue_delete(q)
    ch.queue_declare(q, durable=True, arguments=args)

def rate(n, seconds):
    return f"{n / seconds:,.0f} msg/s"

def publish_confirmed_pipeline(channel, q, n, props=None, body=b"x" * 100):
    """Publish n messages without waiting for each confirm; return the elapsed seconds."""
    acked, done, lock = [0], threading.Event(), threading.Lock()
    def on_confirm(frame):
        with lock:
            if isinstance(frame.method, pika.spec.Basic.Ack):
                acked[0] += (frame.method.delivery_tag - acked[0]) if frame.method.multiple else 1
            if acked[0] >= n:
                done.set()
    channel.confirm_delivery(on_confirm)
    start = time.perf_counter()
    for _ in range(n):
        channel.basic_publish("", q, body, props)
    done.wait(60)
    return time.perf_counter() - start
```

> Бенчмарк без измерения на вашей системе ничего не доказывает. Замеряйте под свою нагрузку: размер сообщений, число издателей и потребителей, тип очереди, диск, сеть.

## Что определяет скорость

| Фактор | Влияние |
|---|---|
| подтверждения издателя | один за другим — очень медленно, конвейером — быстро |
| подтверждения потребителя и prefetch | prefetch 1 — самое медленное чтение |
| размер сообщения | растёт пропускная способность в МБ/с, падает в сообщениях/с |
| тип очереди | classic, quorum и stream различаются |
| persistent и durable | дополнительная запись на диск |

## Публикация

20 000 сообщений по 100 байт в durable-очередь, без подтверждений (измерено на стороне клиента):

```python
N = 20000
persistent = pika.BasicProperties(delivery_mode=2)
for label, props in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    x = conn.channel()                                   # no confirms on this channel
    start = time.perf_counter()
    for _ in range(N):
        x.basic_publish("", "bench", b"x" * 100, props)
    seconds = time.perf_counter() - start
    time.sleep(1)
    print(f"publish {label} no confirms: {rate(N, seconds)} (client side)")
    print("   queued:", ch.queue_declare("bench", passive=True).method.message_count)
```

```text
publish transient no confirms: 46,927 msg/s (client side)
   queued: 20000
publish persistent no confirms: 46,130 msg/s (client side)
   queued: 20000
```

Без подтверждений клиент лишь складывает данные в сокет: эта скорость — не скорость брокера. С конвейерными подтверждениями:

```python
for label, props in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    seconds = publish_confirmed_pipeline(conn.channel(), "bench", N, props)
    print(f"publish {label} pipelined confirms: {rate(N, seconds)}")
```

```text
publish transient pipelined confirms: 26,205 msg/s
publish persistent pipelined confirms: 27,323 msg/s
```

- Подтверждения стоят пропускной способности (≈26 тыс. против ≈47 тыс. сообщений/с), но дают уверенность в доставке ([модуль 05](../05-reliability/basics.ru.md)).
- Persistent и transient в этом тесте почти не различались: диск быстрый, а брокер пишет на диск пачками. На медленном диске разница может быть больше.

## Размер сообщения

3000 persistent-сообщений с подтверждениями:

```python
N = 3000
persistent = pika.BasicProperties(delivery_mode=2)
for size in (100, 10_000, 100_000):
    fresh("bench")
    seconds = publish_confirmed_pipeline(conn.channel(), "bench", N, persistent, b"x" * size)
    print(f"size {size:>7} B persistent confirmed: {rate(N, seconds)} = {N * size / seconds / 1e6:.1f} MB/s")
```

```text
size     100 B persistent confirmed: 24,849 msg/s = 2.5 MB/s
size   10000 B persistent confirmed: 13,550 msg/s = 135.5 MB/s
size  100000 B persistent confirmed: 1,701 msg/s = 170.1 MB/s
```

С ростом размера сообщений в секунду меньше, а МБ/с больше: для мелких сообщений узкое место — накладные расходы на каждое сообщение, для крупных — полоса и диск. Очень крупные сообщения лучше не отправлять через брокер: кладите данные в хранилище, а в сообщении — ссылку.

## Чтение: prefetch и подтверждения

10 000 сообщений, потребитель подтверждает каждое:

```python
N = 10000
fresh("bench")
publish_confirmed_pipeline(conn.channel(), "bench", N)

def consume(prefetch, ack_every=1):
    x = conn.channel()
    x.basic_qos(prefetch_count=prefetch)
    done, count = threading.Event(), [0]
    def cb(c, m, p, b):
        count[0] += 1
        if ack_every == 1:
            c.basic_ack(m.delivery_tag)
        elif count[0] % ack_every == 0 or count[0] == N:
            c.basic_ack(m.delivery_tag, multiple=True)   # one frame acks everything up to the tag
        if count[0] == N:
            done.set()
    start = time.perf_counter()
    tag = x.basic_consume("bench", cb)
    done.wait(60)
    seconds = time.perf_counter() - start
    x.close()
    return seconds

for prefetch in (1, 10, 100, 1000):
    ch.queue_purge("bench")
    publish_confirmed_pipeline(conn.channel(), "bench", N)
    print(f"consume prefetch {prefetch:>4}, ack each: {rate(N, consume(prefetch))}")
```

```text
consume prefetch    1, ack each: 1,251 msg/s
consume prefetch   10, ack each: 8,550 msg/s
consume prefetch  100, ack each: 21,794 msg/s
consume prefetch 1000, ack each: 31,525 msg/s
```

`prefetch_count=1` — самое медленное: брокер ждёт подтверждения, прежде чем прислать следующее сообщение, и каждое сообщение платит сетевую задержку. Рост prefetch до сотни резко ускоряет чтение, дальше выигрыш мал. Справедливое распределение медленных задач ([модуль 03](../03-queues-and-delivery/basics.ru.md#prefetch-и-справедливость)) требует малого prefetch: это компромисс.

## Типичные ошибки новичков

- ❌ Верить чужим бенчмаркам → ✅ мерить на своей системе.
- ❌ Публиковать без подтверждений ради скорости, когда сообщения важны → ✅ конвейерные подтверждения.
- ❌ `prefetch_count=1` для быстрых коротких задач → ✅ prefetch в десятки или сотни.
- ❌ Гонять через брокер многомегабайтные сообщения → ✅ ссылка на объект в хранилище.
- ❌ Мерить скорость клиента, а не брокера → ✅ считать подтверждённые и прочитанные сообщения.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — множественные подтверждения, типы очередей, управление потоком
- Раньше: [09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md), [05 · Надёжность](../05-reliability/basics.ru.md)
- Следующий модуль: [11 · Безопасность](../11-security/overview.ru.md)

## Источники

- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
