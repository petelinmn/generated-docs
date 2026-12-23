---
title: "Управление потоком и производительность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 10-performance
part: 2
tags: [rabbitmq, performance, throughput, prefetch, publisher-confirms, flow-control]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Управление потоком и производительность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Надёжность](../05-reliability/basics.ru.md), [09 · Мониторинг](../09-monitoring/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Мониторинг из [модуля 09](../09-monitoring/basics.ru.md) показал: очередь заказов растёт, потребители не успевают. Что можно сделать? Добавить потребителей — не всегда возможно; поэтому полезно знать, **из чего складывается скорость** и какие настройки на неё влияют. Самые заметные: ожидание подтверждений издателем, `prefetch` и способ подтверждения у потребителя, размер сообщений, надёжность хранения.

Модуль отвечает на вопросы:

1. **Что определяет скорость** публикации и чтения в RabbitMQ?
2. **Сколько стоит надёжность**: подтверждения издателя и persistent-сообщения?
3. **Как выбрать prefetch** и подтверждать пачками?

После модуля вы сможете измерить скорость на своей системе, понять, на что она упирается, и выбрать настройки под задачу. Следующий шаг — [безопасность](../11-security/basics.ru.md).

## Что определяет скорость

Аналогия — конвейер доставки. Скорость определяется самым медленным звеном: курьер (сеть), ожидание подписи получателя (подтверждения), вес посылки (размер сообщения), склад (диск). Ускорять можно только то звено, которое сейчас узкое; поэтому сначала измеряют.

```mermaid
flowchart LR
    P[Издатель] -->|сеть, подтверждения| B[Брокер]
    B -->|диск: persistent, durable| Q[(Очередь)]
    Q -->|prefetch, подтверждения| C[Потребитель]
```

| Фактор | Влияние |
|---|---|
| подтверждения издателя | одно за другим — очень медленно, конвейером — быстро |
| подтверждения потребителя и prefetch | prefetch 1 — самое медленное чтение; пачка подтверждений — быстрее |
| размер сообщения | растёт пропускная способность в МБ/с, падает в сообщениях/с |
| тип очереди | classic, quorum и stream различаются ([модуль 07](../07-queue-types/basics.ru.md)) |
| persistent и durable | дополнительная запись на диск |

> Бенчмарк без измерения на вашей системе ничего не доказывает. **Абсолютные цифры ниже не переносятся на ваше железо:** брокер в Docker и клиент на Python делят одну машину, а при повторных запусках числа менялись на 10–40 %. Полезны **соотношения** между вариантами. Типичный порядок действий при низкой скорости: сначала включить конвейерные подтверждения и увеличить prefetch, затем перейти на подтверждение пачкой, и только потом добавлять потребителей или менять тип очереди. В этих опытах скорость ограничена в основном клиентом (один процесс на Python), а не брокером; это не мешает сравнивать варианты между собой.

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `perf_utils.py`:

```python
import threading
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def fresh(queue_name):
    """Delete the queue and declare it again, durable and empty."""
    channel.queue_delete(queue_name)
    channel.queue_declare(queue_name, durable=True)


def rate(count, seconds):
    return f"{count / seconds:,.0f} msg/s"


def publish_pipelined(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish `count` messages without waiting for each confirm; return the elapsed seconds."""
    confirmed, done, lock = [0], threading.Event(), threading.Lock()

    def on_confirm(frame):
        with lock:
            if isinstance(frame.method, pika.spec.Basic.Ack):
                # one frame may confirm many messages at once (multiple=True)
                confirmed[0] += (frame.method.delivery_tag - confirmed[0]) if frame.method.multiple else 1
            if confirmed[0] >= count:
                done.set()

    ch.confirm_delivery(on_confirm)
    started = time.perf_counter()
    for _ in range(count):
        ch.basic_publish("", queue_name, body, properties)
    done.wait(60)
    return time.perf_counter() - started


def publish_one_by_one(ch, queue_name, count, properties=None, body=b"x" * 100):
    """Publish and wait for each confirm before sending the next message."""
    waiting = threading.Event()
    ch.confirm_delivery(lambda frame: waiting.set())
    started = time.perf_counter()
    for _ in range(count):
        waiting.clear()
        ch.basic_publish("", queue_name, body, properties)
        waiting.wait(10)
    return time.perf_counter() - started
```

- `publish_pipelined` публикует сообщения **конвейером**: не ждёт подтверждения каждого, а отправляет все и ждёт, пока брокер подтвердит последнее. Подтверждения приходят в обратный вызов; один ответ с `multiple=True` покрывает сразу несколько сообщений.
- `publish_one_by_one` ждёт подтверждения после каждого сообщения — самый медленный способ, нужный для сравнения.
- `fresh` пересоздаёт очередь, `rate` форматирует скорость.


Как мерить правильно: прогоните каждый вариант несколько раз, отбросьте первый прогон (прогрев), сравнивайте медианы, а не лучшие значения, и следите, чтобы во время замера на машине не работало ничего лишнего. Скорость считают по подтверждённым и прочитанным сообщениям, а не по числу вызовов `basic_publish`.

## Публикация

`publish_speed.py` измеряет 20 000 сообщений по 100 байт в durable-очередь тремя способами: без подтверждений, с конвейерными подтверждениями и с подтверждением на каждое сообщение (последнее — на 1000 сообщений, чтобы не ждать долго).

```python
import time

import pika

from perf_utils import channel, connection, fresh, publish_one_by_one, publish_pipelined, rate

COUNT = 20000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    plain = connection.channel()  # no confirms on this channel
    started = time.perf_counter()
    for _ in range(COUNT):
        plain.basic_publish("", "bench", b"x" * 100, properties)
    seconds = time.perf_counter() - started
    time.sleep(1)
    queued = channel.queue_declare("bench", passive=True).method.message_count
    print(f"{label:<10} no confirms:        {rate(COUNT, seconds):>14} (client side, queued {queued})")

for label, properties in (("transient", None), ("persistent", persistent)):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, properties)
    print(f"{label:<10} pipelined confirms: {rate(COUNT, seconds):>14}")

fresh("bench")
seconds = publish_one_by_one(connection.channel(), "bench", 1000, persistent)
print(f"{'persistent':<10} one confirm each:    {rate(1000, seconds):>14}")
channel.queue_delete("bench")
```

```text
transient  no confirms:           4,442 msg/s (client side, queued 20000)
persistent no confirms:           4,806 msg/s (client side, queued 20000)
transient  pipelined confirms:    4,557 msg/s
persistent pipelined confirms:    4,678 msg/s
persistent one confirm each:         274 msg/s
```

Разбор:

- Без подтверждений клиент лишь складывает данные в сокет: эта скорость — скорость клиента, а не брокера. Все 20 000 сообщений при этом дошли (`queued 20000`).
- Конвейерные подтверждения почти не замедлили публикацию: брокер подтверждает пачками, а клиент не ждёт.
- **Подтверждение на каждое сообщение — примерно в 17 раз медленнее** (274 против 4678 msg/s): каждое сообщение платит полную сетевую задержку. Для потока сообщений ждать подтверждение по одному нельзя ([модуль 05](../05-reliability/basics.ru.md)).
- Persistent и transient в этом тесте почти не различаются: на быстром диске и брокер пишет пачками. На медленном диске разница может быть заметной.

## Размер сообщения

`message_size.py`: 3000 persistent-сообщений с конвейерными подтверждениями, размер разный.

```python
import pika

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 3000
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

for size in (100, 10_000, 100_000):
    fresh("bench")
    seconds = publish_pipelined(connection.channel(), "bench", COUNT, persistent, b"x" * size)
    print(f"{size:>7} B: {rate(COUNT, seconds):>13} = {COUNT * size / seconds / 1e6:6.1f} MB/s")
channel.queue_delete("bench")
```

```text
    100 B:   3,513 msg/s =    0.4 MB/s
  10000 B:   4,316 msg/s =   43.2 MB/s
 100000 B:     648 msg/s =   64.8 MB/s
```

С ростом размера сообщений в секунду приходит меньше, а МБ/с больше: для мелких сообщений узкое место — накладные расходы на каждое сообщение, для крупных — полоса и диск. Очень крупные сообщения лучше не отправлять через брокер: кладите данные в хранилище, а в сообщении — ссылку.

## Чтение: prefetch и подтверждения

`consume_speed.py` читает 10 000 сообщений при разных `prefetch_count`. Последний вариант подтверждает **пачкой**: один `basic_ack(multiple=True)` на каждые 100 сообщений.

```python
import threading
import time

from perf_utils import channel, connection, fresh, publish_pipelined, rate

COUNT = 10000


def consume(prefetch, ack_every=1):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=prefetch)
    done, seen = threading.Event(), [0]

    def on_message(ch, method, properties, body):
        seen[0] += 1
        if ack_every == 1:
            ch.basic_ack(method.delivery_tag)
        elif seen[0] % ack_every == 0 or seen[0] == COUNT:
            ch.basic_ack(method.delivery_tag, multiple=True)  # one frame acknowledges all up to the tag
        if seen[0] == COUNT:
            done.set()

    started = time.perf_counter()
    ch.basic_consume("bench", on_message)
    done.wait(60)
    seconds = time.perf_counter() - started
    ch.close()
    return seconds


for prefetch, ack_every in ((1, 1), (10, 1), (100, 1), (1000, 1), (1000, 100)):
    fresh("bench")
    publish_pipelined(connection.channel(), "bench", COUNT)
    label = "ack each" if ack_every == 1 else f"ack every {ack_every}"
    print(f"prefetch {prefetch:>4}, {label:<13}: {rate(COUNT, consume(prefetch, ack_every))}")
channel.queue_delete("bench")
```

```text
prefetch    1, ack each     : 342 msg/s
prefetch   10, ack each     : 2,525 msg/s
prefetch  100, ack each     : 3,824 msg/s
prefetch 1000, ack each     : 4,267 msg/s
prefetch 1000, ack every 100: 19,344 msg/s
```

Разбор:

- `prefetch_count=1` — самое медленное: брокер ждёт подтверждения, прежде чем прислать следующее сообщение, и каждое сообщение платит сетевую задержку.
- Рост prefetch до десятков и сотен резко ускоряет чтение (342 → 3824 msg/s), дальше выигрыш мал.
- Подтверждение пачкой (`multiple=True`) ускорило чтение ещё в 4–5 раз: один кадр подтверждает все сообщения до указанного номера. Это самый дешёвый способ ускорить потребитель, если можно подтверждать с запасом (при сбое вся неподтверждённая пачка вернётся в очередь и будет обработана повторно).
- Справедливое распределение медленных задач ([модуль 03](../03-queues-and-delivery/basics.ru.md#prefetch-и-справедливость)) требует малого prefetch: это компромисс между скоростью и справедливостью.

## Что происходит при перегрузке

Если издатели шлют быстрее, чем брокер успевает принять и записать, он сам притормаживает их: **управление потоком** (flow control) замедляет соединение, а при нехватке памяти или диска брокер **блокирует** публикующие соединения (оповещения — в [модуле 09](../09-monitoring/basics.ru.md#проверка-здоровья)). Издатель замечает это по тому, что публикация замедлилась или соединение перешло в состояние `blocked`. Подробности и опыт с оповещением о диске — в [продвинутой теории](advanced.ru.md#управление-потоком).

## Когда использовать

| Задача | Настройка |
|---|---|
| Много сообщений, потеря недопустима | конвейерные подтверждения + persistent |
| Быстрые короткие задачи | prefetch в десятки-сотни, подтверждение пачкой |
| Долгие задачи, справедливое распределение | prefetch 1–5 |
| Крупные файлы | хранилище + ссылка в сообщении |
| Нужна максимальная скорость, потери допустимы | transient, без подтверждений, `auto_ack` |

| Критерий | RabbitMQ | [Kafka](../../../kafka/modules/10-performance/basics.ru.md) | Прямой вызов по HTTP |
|---|---|---|---|
| Главный рычаг публикации | конвейерные подтверждения | пакетная отправка (`linger.ms`, `batch.size`) | пул соединений |
| Главный рычаг чтения | prefetch и подтверждение пачкой | размер выборки, число потребителей | параллелизм |
| Цена надёжности | запись на диск, подтверждения | `acks=all`, репликация | повторные запросы |
| Крупные сообщения | не рекомендуются | настраиваются, но не рекомендуются | передача по потоку |

## Попробуйте сами

<details>
<summary>1. Увеличьте <code>COUNT</code> в <code>publish_speed.py</code> для «одного подтверждения на сообщение» с 1000 до 5000. Изменится ли скорость?</summary>

Скорость (в сообщениях в секунду) останется примерно прежней, а время вырастет пропорционально: каждое сообщение платит одну и ту же задержку, поэтому пропускная способность не зависит от количества (в проверочном запуске 270 msg/s на 1000 и 305 msg/s на 3000).

</details>

<details>
<summary>2. Поставьте в <code>consume_speed.py</code> <code>ack_every=1000</code> при <code>prefetch=100</code>. Что произойдёт?</summary>

Потребитель зависнет: брокер не пришлёт больше 100 неподтверждённых сообщений, а следующее подтверждение будет только после 1000-го. В проверочном запуске получено ровно 100 сообщений. Подтверждать пачкой нужно не реже, чем раз в `prefetch` сообщений.

</details>

<details>
<summary>3. Почему скорость «без подтверждений» ни о чём не говорит?</summary>

Клиент только кладёт сообщения в сетевой буфер и не знает, дошли ли они: это скорость клиента, а не брокера. Корректно мерить скорость по подтверждённым сообщениям.

</details>

## Типичные ошибки новичков

- ❌ Верить чужим бенчмаркам → ✅ мерить на своей системе.
- ❌ Публиковать без подтверждений ради скорости, когда сообщения важны → ✅ конвейерные подтверждения.
- ❌ Ждать подтверждение после каждого сообщения → ✅ конвейер или пачка.
- ❌ `prefetch_count=1` для быстрых коротких задач → ✅ prefetch в десятки или сотни.
- ❌ Гонять через брокер многомегабайтные сообщения → ✅ ссылка на объект в хранилище.
- ❌ Мерить скорость клиента, а не брокера → ✅ считать подтверждённые и прочитанные сообщения.
- ❌ Подтверждать пачкой реже, чем `prefetch` → ✅ интервал не больше `prefetch`.

## Итоги

- Скорость определяет самое узкое звено: сеть, подтверждения, размер сообщения, диск, prefetch.
- Подтверждение на каждое сообщение в десятки раз медленнее конвейерного: для потока сообщений ждать по одному нельзя.
- `prefetch_count=1` — самое медленное чтение; десятки-сотни резко его ускоряют; подтверждение пачкой (`multiple=True`) ускоряет ещё.
- Мелкие сообщения упираются в накладные расходы, крупные — в полосу и диск; очень крупные лучше держать вне брокера.
- Абсолютные цифры не переносятся между системами: сравнивайте варианты на своей.

**Дальше:** брокер быстр, но к нему обращаются люди и приложения, и не все должны делать всё. Кто и что имеет право читать и писать, как защитить соединение — [модуль 11 · Безопасность](../11-security/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — множественные подтверждения, типы очередей, управление потоком
- Раньше: [09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md), [05 · Надёжность](../05-reliability/basics.ru.md)
- Следующий модуль: [11 · Безопасность](../11-security/basics.ru.md)
- Аналог: [Kafka: производительность](../../../kafka/modules/10-performance/basics.ru.md)

## Источники

- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Consumer Prefetch](https://www.rabbitmq.com/docs/consumer-prefetch)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
