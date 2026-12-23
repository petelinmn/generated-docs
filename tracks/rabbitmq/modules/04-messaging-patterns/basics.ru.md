---
title: "Шаблоны обмена сообщениями: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 04-messaging-patterns
part: 1
tags: [rabbitmq, work-queue, publish-subscribe, routing, rpc, correlation-id, reply-to]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Шаблоны обмена сообщениями: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md), [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Из обменников ([модуль 02](../02-exchanges-and-routing/basics.ru.md)) и очередей с подтверждениями ([модуль 03](../03-queues-and-delivery/basics.ru.md)) складываются типовые схемы. У интернет-магазина они встречаются постоянно: тяжёлые задачи (формирование накладной) нужно раздать нескольким воркерам; событие «заказ создан» должно дойти до всех подписанных служб; журнал ошибок читает одна служба, а весь журнал — другая; а сервису цен иногда нужно получить ответ на вопрос «сколько стоит корзина».

Модуль разбирает четыре шаблона:

1. **Work queue** — раздача задач группе воркеров.
2. **Publish/subscribe** — рассылка всем подписчикам.
3. **Routing** — выборочная подписка по ключам.
4. **RPC** — запрос и ответ поверх очередей.

После модуля вы сможете по описанию задачи выбрать шаблон и собрать его из обменников и очередей. Следующий шаг — [надёжность](../05-reliability/basics.ru.md): как не потерять сообщение при публикации.

## Как устроены шаблоны

Все четыре шаблона строятся из тех же кирпичей (обменник, очередь, привязка). Различается то, **кто делит сообщения и кто их копирует**. Аналогия — редакция газеты: можно положить одну стопку заданий на стол, и репортёры разберут её по очереди (work queue); можно разослать каждому по экземпляру выпуска (publish/subscribe); можно разослать только нужные рубрики (routing); а можно отправить запрос в архив и дождаться ответа на отдельном бланке (RPC).

```mermaid
flowchart LR
    subgraph WQ[Work queue]
        P1[Издатель] --> Q1[(tasks)]
        Q1 --> W1[Воркер 1]
        Q1 --> W2[Воркер 2]
    end
    subgraph PS[Publish/subscribe]
        P2[Издатель] --> X2{{fanout}}
        X2 --> Q2[(очередь A)] --> S1[Подписчик A]
        X2 --> Q3[(очередь B)] --> S2[Подписчик B]
    end
```

| Шаблон | Обменник | Очереди | Смысл |
|---|---|---|---|
| Work queue | по умолчанию | одна общая | каждое сообщение получает один воркер |
| Publish/subscribe | fanout | по очереди на подписчика | каждое сообщение получают все |
| Routing | direct (или topic) | по очереди на интерес | подписчик выбирает ключи |
| RPC | по умолчанию | очередь запросов + очередь ответов | запрос и ответ, связанные `correlation_id` |

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `rabbit_utils.py` для всех примеров:

```python
import pika


def connect():
    """Open a new connection and return it; each worker or subscriber uses its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()  # the main channel used by the publisher side


def fib(n):
    a, b = 0, 1
    for _ in range(n):
        a, b = b, a + b
    return a
```

- `connect()` открывает новое соединение: у каждого воркера и подписчика оно своё, как у отдельных процессов.
- `channel` — канал издателя; `fib` — «тяжёлая» функция для примера RPC.
- Обработчик `basic_consume` вызывается на рабочем потоке `pika`, поэтому в примерах достаточно `time.sleep`, чтобы дождаться результата.

## Work queue

Задача: сформировать накладные для десяти заказов. Работа тяжёлая, поэтому её раздают нескольким воркерам. Одна очередь, несколько потребителей: брокер раздаёт сообщения по очереди, а `prefetch_count=1` ([модуль 03](../03-queues-and-delivery/basics.ru.md#prefetch-и-справедливость)) не даёт медленному воркеру копить задачи.

`work_queue.py`: воркер `w1` тратит 0,5 с на задачу, `w2` — 0,05 с.

```python
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("tasks", durable=True)
channel.queue_purge("tasks")
done = {"w1": [], "w2": []}


def start_worker(name, delay):
    conn = connect()
    ch = conn.channel()
    ch.basic_qos(prefetch_count=1)  # one unacknowledged task at a time

    def on_task(ch, method, properties, body):
        time.sleep(delay)  # pretend to work
        done[name].append(body.decode())
        ch.basic_ack(method.delivery_tag)  # acknowledge after the work

    ch.basic_consume("tasks", on_task)
    return conn


slow = start_worker("w1", 0.5)
fast = start_worker("w2", 0.05)
for i in range(10):
    channel.basic_publish("", "tasks", f"job{i}".encode(),
                          pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
time.sleep(2)
counts = {name: len(jobs) for name, jobs in done.items()}
print("work queue:", counts, "total", sum(counts.values()))
slow.close()
fast.close()
channel.queue_delete("tasks")
```

```text
work queue: {'w1': 2, 'w2': 8} total 10
```

Разбор:

- Все десять задач выполнены (`total 10`), каждая ровно одним воркером.
- Быстрый воркер взял восемь задач, медленный — две: брокер выдаёт следующую задачу тому, кто подтвердил предыдущую. Распределение идёт «по готовности», а не поровну; точные числа от запуска к запуску немного меняются, но быстрый воркер всегда берёт большинство.
- Подтверждение стоит **после** работы: если воркер упадёт, задача вернётся в очередь ([модуль 03](../03-queues-and-delivery/basics.ru.md#ack-nack-reject)). Задачи persistent, а очередь durable, чтобы пережить перезапуск брокера.

## Publish/subscribe

Задача: событие журнала должны получить все подписанные службы: хранилище, мониторинг, уведомления. Fanout-обменник копирует каждое сообщение во все привязанные очереди. У каждого подписчика своя **временная очередь**: `queue_declare("", exclusive=True)` просит брокера придумать имя, а очередь исчезает вместе с соединением.

`pubsub.py`:

```python
import time

from rabbit_utils import channel, connect

channel.exchange_declare("logs", "fanout")
received = {"A": [], "B": [], "C": []}


def subscribe(name):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue  # the broker picks the name
    ch.queue_bind(queue_name, "logs")
    ch.basic_consume(queue_name, lambda ch, m, p, body: received[name].append(body.decode()),
                     auto_ack=True)
    return conn, queue_name


conn_a, queue_a = subscribe("A")
conn_b, _ = subscribe("B")
print("server-named queue:", queue_a.startswith("amq.gen-"))
for i in range(3):
    channel.basic_publish("logs", "", f"log{i}".encode())
time.sleep(0.5)
print("pub/sub:", {name: received[name] for name in ("A", "B")})

conn_c, _ = subscribe("C")  # joins after the first three messages
channel.basic_publish("logs", "", b"log3")
time.sleep(0.5)
print("late subscriber:", received["C"])
for conn in (conn_a, conn_b, conn_c):
    conn.close()
channel.exchange_delete("logs")
```

```text
server-named queue: True
pub/sub: {'A': ['log0', 'log1', 'log2'], 'B': ['log0', 'log1', 'log2']}
late subscriber: ['log3']
```

Разбор:

- Имя временной очереди начинается с `amq.gen-` — его выдал брокер.
- A и B получили **по полной копии** трёх сообщений.
- Подписчик C пришёл позже и увидел только `log3`: fanout ничего не хранит, а сообщение, опубликованное при **нуле** привязанных очередей, пропадает.

## Маршрутизация по ключам

Задача: служба оповещений нужна только ошибки, а архив — все уровни. Direct-обменник доставляет сообщение в очереди, чей ключ привязки равен ключу маршрутизации. Одна очередь может иметь несколько привязок.

`routing.py`:

```python
import time

from rabbit_utils import channel, connect

channel.exchange_declare("severity", "direct")
received = {"errors": [], "all": []}


def subscribe(name, keys):
    conn = connect()
    ch = conn.channel()
    queue_name = ch.queue_declare("", exclusive=True).method.queue
    for key in keys:
        ch.queue_bind(queue_name, "severity", routing_key=key)  # one binding per key
    ch.basic_consume(queue_name,
                     lambda ch, m, p, body: received[name].append((m.routing_key, body.decode())),
                     auto_ack=True)
    return conn


errors_only = subscribe("errors", ["error"])
everything = subscribe("all", ["info", "warning", "error"])
for key in ("info", "warning", "error"):
    channel.basic_publish("severity", key, f"{key}-msg".encode())
time.sleep(0.5)
print("routing:", received)
errors_only.close()
everything.close()
channel.exchange_delete("severity")
```

```text
routing: {'errors': [('error', 'error-msg')], 'all': [('info', 'info-msg'), ('warning', 'warning-msg'), ('error', 'error-msg')]}
```

Подписчик `errors` получил только `error`, а `all` — все три сообщения. Сообщение с ключом `error` попало в **обе** очереди: оно подходит под обе привязки. Для иерархических ключей (`orders.eu.created`) вместо direct берут topic-обменник ([модуль 02](../02-exchanges-and-routing/basics.ru.md#topic)).

## RPC

Задача: сервису корзины нужно узнать значение, которое считает другой сервис, и дождаться ответа. Запрос-ответ поверх очередей: клиент шлёт запрос в очередь `rpc` и указывает в свойствах, **куда** ответить (`reply_to`) и **как опознать** ответ (`correlation_id`). Сервер отвечает в очередь из `reply_to` и копирует `correlation_id`. Здесь «сервером» служит функция `fib`, а клиент отправляет три запроса сразу.

`rpc.py`:

```python
import time
import uuid

import pika

from rabbit_utils import channel, connect, fib

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")


def on_request(ch, method, properties, body):  # the server side
    result = str(fib(int(body))).encode()
    ch.basic_publish("", properties.reply_to, result,
                     pika.BasicProperties(correlation_id=properties.correlation_id))
    ch.basic_ack(method.delivery_tag)


server = connect()
server.channel().basic_consume("rpc", on_request)

client = connect()  # the client side
client_channel = client.channel()
replies = {}
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(
    reply_queue, lambda ch, m, p, body: replies.__setitem__(p.correlation_id, body.decode()),
    auto_ack=True)

sent = []
for n in (10, 20, 5):
    correlation_id = str(uuid.uuid4())
    sent.append((n, correlation_id))
    client_channel.basic_publish("", "rpc", str(n).encode(),
                                 pika.BasicProperties(reply_to=reply_queue,
                                                      correlation_id=correlation_id))
time.sleep(0.5)
print("rpc:", [(n, replies.get(cid)) for n, cid in sent])
server.close()
client.close()
channel.queue_delete("rpc")
```

```text
rpc: [(10, '55'), (20, '6765'), (5, '5')]
```

Разбор:

- Для каждого запроса клиент создал `correlation_id` и сохранил соответствие «аргумент → идентификатор».
- Ответы пришли в одну очередь `reply_queue`, и по `correlation_id` каждый нашёл свой запрос: `fib(10)=55`, `fib(20)=6765`, `fib(5)=5`.
- Одна очередь ответов обслуживает много запросов; заводить очередь на каждый запрос не нужно.

Если сервер не запущен, запрос ждёт в очереди, а ответа нет. `rpc_no_server.py`:

```python
import time

import pika

from rabbit_utils import channel, connect

channel.queue_declare("rpc", durable=True)
channel.queue_purge("rpc")

client = connect()
client_channel = client.channel()
replies = []
reply_queue = client_channel.queue_declare("", exclusive=True).method.queue
client_channel.basic_consume(reply_queue, lambda ch, m, p, body: replies.append(body), auto_ack=True)
client_channel.basic_publish("", "rpc", b"1",
                             pika.BasicProperties(reply_to=reply_queue, correlation_id="x"))
time.sleep(0.5)
print("reply received:", bool(replies), "| requests waiting:",
      channel.queue_declare("rpc", passive=True).method.message_count)
client.close()
channel.queue_delete("rpc")
```

```text
reply received: False | requests waiting: 1
```

Клиент не получил ответа, а запрос остался в очереди: брокер не сообщает об отсутствии сервера. Поэтому у RPC клиент сам ставит **таймаут** и решает, что делать дальше. Подробнее — в [продвинутой теории](advanced.ru.md).

## Когда использовать

| Задача | Шаблон |
|---|---|
| Тяжёлые фоновые задачи, раздать нескольким воркерам | work queue |
| Событие должно дойти до всех служб | publish/subscribe |
| Разным службам нужны разные категории событий | routing (direct или topic) |
| Нужен результат вычисления от другой службы | RPC |
| Ответ нужен немедленно и с гарантией | обычный HTTP-вызов, а не очередь |

| Критерий | Шаблоны RabbitMQ | [Kafka](../../../kafka/modules/03-consumers-and-groups/basics.ru.md) | HTTP-вызов между службами |
|---|---|---|---|
| Раздача задач группе | work queue, брокер выбирает воркера | группа потребителей, делит партиции | балансировщик |
| Рассылка всем | fanout, очередь на подписчика | у каждой группы свой офсет | издатель знает всех |
| Подписка по шаблону | direct, topic | нет, фильтрует потребитель | нет |
| Запрос-ответ | RPC через `reply_to` | не предназначена | естественный способ |
| Если получатель недоступен | сообщение ждёт в очереди | сообщение ждёт в журнале | ошибка у клиента |

## Попробуйте сами

<details>
<summary>1. Уберите <code>basic_qos</code> из <code>work_queue.py</code>. Как изменится результат через 2 секунды?</summary>

Брокер сразу раздаёт сообщения поровну: по пять задач каждому воркеру. Медленный воркер не успевает их выполнить, и за две секунды выполнено не десять задач, а меньше: в проверочном запуске `{'w1': 3, 'w2': 5} total 8`, остальные две всё ещё у `w1`. Быстрый воркер простаивает, пока медленный возится со своей долей.

</details>

<details>
<summary>2. В <code>pubsub.py</code> привяжите обоих подписчиков к одной именованной очереди вместо временных. Что получит каждый?</summary>

Подписчики станут конкурирующими потребителями одной очереди: сообщения делятся между ними, а не копируются. В проверочном запуске с четырьмя сообщениями A получил `log0` и `log2`, B — `log1` и `log3`. Чтобы каждый получал копию, нужна своя очередь на подписчика.

</details>

<details>
<summary>3. Клиент RPC не копирует <code>correlation_id</code> в ответ на сервере. Что произойдёт?</summary>

Ответ дойдёт до клиента, но с пустым `correlation_id`, и клиент не сможет связать его с запросом: все три ответа окажутся в словаре под одним ключом `None` (в проверочном запуске: `{None: '5'}`, каждый следующий затирает предыдущий), а поиск по идентификатору запроса вернёт `None`.

</details>

## Типичные ошибки новичков

- ❌ Один потребитель на общую очередь в pub/sub → ✅ по очереди на подписчика (иначе сообщения делятся, а не копируются).
- ❌ Публикация в fanout до появления подписчиков → ✅ сначала очереди и привязки, потом публикация.
- ❌ Не копировать `correlation_id` в ответ → ✅ клиент не сможет связать ответ с запросом.
- ❌ Work queue без prefetch и без ручного ack → ✅ `basic_qos(1)` и `basic_ack` после работы.
- ❌ Именованная очередь для временного подписчика → ✅ `queue_declare("", exclusive=True)`.
- ❌ RPC без таймаута → ✅ клиент сам ограничивает ожидание.

## Итоги

- Work queue делит задачи между воркерами; с `prefetch_count=1` быстрый берёт больше.
- Publish/subscribe копирует сообщение каждому подписчику: у каждого своя очередь; опоздавший не получает старые сообщения.
- Routing выбирает сообщения по ключу: одна очередь может иметь несколько привязок, а сообщение попадает в каждую подходящую очередь.
- RPC строится на `reply_to` и `correlation_id`; без сервера запрос просто ждёт в очереди.
- Шаблоны различаются тем, кто делит сообщения и кто их копирует.

**Дальше:** публикуя сообщение, издатель не знает, дошло ли оно до брокера и очереди. Что произойдёт при сбое сети, как узнать, что сообщение никуда не попало? Об этом — [модуль 05 · Надёжность](../05-reliability/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — direct reply-to, таймауты RPC, выбор шаблона
- Раньше: [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md), [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md)
- Следующий модуль: [05 · Надёжность](../05-reliability/basics.ru.md)
- Аналог в другом треке: [фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)

## Источники

- [RabbitMQ tutorials](https://www.rabbitmq.com/tutorials)
- [Direct Reply-to](https://www.rabbitmq.com/docs/direct-reply-to)
- [Exchanges](https://www.rabbitmq.com/docs/exchanges)
