---
title: "Обмен сообщениями и модель AMQP: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 01-messaging-basics
part: 1
tags: [rabbitmq, amqp, message-broker, queue, exchange, binding, channel, acknowledgement]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Обмен сообщениями и модель AMQP: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** основы [Python](../../../python/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Интернет-магазин принимает заказ. После этого нужно списать товар на складе, отправить письмо покупателю, сообщить службе доставки. Если веб-приложение вызывает каждый сервис напрямую, оно ждёт их по очереди, а при недоступности одного из них заказ либо теряется, либо оформляется с ошибкой. Хочется отдать заказ «в одно место» и не ждать, пока им займутся остальные.

Для этого служит **брокер сообщений** (message broker) — посредник, который принимает сообщения от одних программ и передаёт другим. Модуль отвечает на вопросы:

1. **Зачем нужен брокер** и когда он лучше прямого вызова?
2. **Как устроена модель AMQP** в RabbitMQ: производитель, обменник, очередь, привязка, потребитель?
3. **Как отправить и получить первое сообщение**, что такое подтверждение и почему ошибки закрывают каналы?

После модуля вы запустите брокер, отправите заказ в очередь, получите его двумя способами, увидите, как брокер возвращает неподтверждённое сообщение, и сможете объяснить, чем это отличается от записи в базу или вызова по HTTP. Дальше трек разбирает [маршрутизацию](../02-exchanges-and-routing/basics.ru.md), [очереди и доставку](../03-queues-and-delivery/basics.ru.md) и [надёжность](../05-reliability/basics.ru.md).

## Зачем нужен брокер

Когда сервис A вызывает сервис B напрямую, оба должны быть живы одновременно, а A ждёт B. Брокер стоит между ними: A отдаёт сообщение брокеру и идёт дальше; B забирает его, когда готов.

Аналогия — почтовое отделение. Вы опускаете письмо в ящик и уходите; письмо ждёт, пока почтальон его заберёт, а получателю не нужно быть дома в этот момент.

Что это даёт магазину:

- **Развязка по времени.** Служба доставки может быть недоступна или медленна; заказы ждут в очереди.
- **Сглаживание всплесков.** В день распродажи заказов приходит в десять раз больше; очередь принимает пик, а склад обрабатывает его в своём темпе.
- **Рассылка.** Одно событие «заказ создан» может дойти до склада, до рассылки писем и до аналитики, а приложению не нужно знать, кто его читает.
- **Повторы и маршрутизация** в одном месте, а не в каждом сервисе.

Цена — ещё один компонент, который нужно эксплуатировать, согласованность в конечном счёте (eventual consistency: данные в разных сервисах совпадают не мгновенно) и необходимость думать о дубликатах и потерях ([модуль 05](../05-reliability/basics.ru.md)).

## Модель AMQP

RabbitMQ в основном работает по протоколу **AMQP 0-9-1** (Advanced Message Queuing Protocol): так клиенты на любом языке общаются с брокером. Его модель состоит из нескольких частей:

```mermaid
flowchart LR
    P[Производитель<br/>веб-приложение] -->|publish| E[Обменник]
    E -->|привязка + ключ маршрутизации| Q1[Очередь склада]
    E -->|привязка| Q2[Очередь писем]
    Q1 --> C1[Потребитель:<br/>склад]
    Q2 --> C2[Потребитель:<br/>рассылка]
```

- **Производитель** (producer) публикует сообщение в **обменник** (exchange), а не прямо в очередь. Обменник — «сортировочный центр».
- Обменник решает, куда отправить сообщение, по своему **типу** и **привязкам** (bindings): правилам, которые связывают обменник с очередью, обычно с ключом привязки. Сообщение несёт **ключ маршрутизации** (routing key) — «адрес», по которому обменник выбирает привязки.
- **Очередь** (queue) хранит сообщения, пока их не заберёт **потребитель** (consumer).
- Сообщение — это тело (байты) плюс свойства: тип содержимого, заголовки, режим доставки и другие.

Модель одинакова для любого клиента AMQP 0-9-1. Сначала используется **обменник по умолчанию**: безымянный (`""`), он создаёт ощущение записи прямо в очередь, потому что маршрутизирует по имени очереди. Остальные типы обменников — в [модуле 02](../02-exchanges-and-routing/basics.ru.md).

## Подготовка

Нужны Docker и Python 3.12+. Запустите брокер вместе с веб-интерфейсом управления и установите клиентскую библиотеку **pika**:

```bash
docker run -d --name rabbit -p 5672:5672 -p 15672:15672 rabbitmq:4-management
pip install pika
```

Порт 5672 — протокол AMQP, 15672 — веб-интерфейс (`http://localhost:15672`, пользователь `guest`, пароль `guest`; он работает только с локального компьютера). Проверьте, что брокер запустился:

```bash
docker exec rabbit rabbitmqctl version
```

```text
4.4.2
```

Примеры написаны для RabbitMQ 4.4 и pika 1.5. В pika 1.5 класс `BlockingConnection` объявлен устаревшим; замена — `pika.Connection`: она запускает собственный цикл ввода-вывода в фоновом потоке и даёт блокирующий потокобезопасный интерфейс. Примеры используют её. Остановить и удалить брокер после работы: `docker rm -f rabbit`.

## Соединение и канал

**Соединение** (connection) — одно долгоживущее TCP-подключение к брокеру. **Канал** (channel) — лёгкое виртуальное соединение внутри него; почти все операции выполняются на канале. Открыть TCP-соединение дорого, канал дёшев, поэтому приложение держит одно соединение и открывает из него каналы.

## Первый заказ

`first_order.py` объявляет очередь `orders`, публикует в неё заказ и получает его обратно:

```python
import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
print("channel", channel.channel_number)

declared = channel.queue_declare(queue="orders", durable=True)
print("declare:", declared.method.queue, "messages:", declared.method.message_count,
      "consumers:", declared.method.consumer_count)

# The default exchange ("") routes by queue name: routing_key is the queue name
channel.basic_publish(exchange="", routing_key="orders", body=b"order-1: 2 x book")

method, properties, body = channel.basic_get("orders", auto_ack=False)
print("get:", body, "tag:", method.delivery_tag, "redelivered:", method.redelivered,
      "exchange:", repr(method.exchange), "routing_key:", repr(method.routing_key))
channel.basic_ack(method.delivery_tag)
print("empty get:", channel.basic_get("orders"))
connection.close()
```

```text
channel 1
declare: orders messages: 0 consumers: 0
get: b'order-1: 2 x book' tag: 1 redelivered: False exchange: '' routing_key: 'orders'
empty get: (None, None, None)
```

Разбор:

- `channel 1` — первый канал соединения получил номер 1.
- `queue_declare` **идемпотентен**: создаёт очередь, если её нет, и ничего не делает, если она есть с теми же аргументами. В ответе — имя очереди, число готовых сообщений (0) и потребителей (0). `durable=True` делает очередь долговечной: она переживёт перезапуск брокера (подробнее — [ниже](#очереди-должны-быть-durable-или-exclusive)).
- Публикация в обменник по умолчанию с `routing_key="orders"` кладёт сообщение в очередь `orders`.
- `basic_get` забрал сообщение: `delivery_tag` (номер доставки, по нему подтверждают), `redelivered: False` (доставлено впервые), `exchange: ''` и `routing_key: 'orders'` (откуда пришло).
- После `basic_ack` очередь пуста: повторный `basic_get` вернул `(None, None, None)`.

## Получение: get и consume

Есть два способа получать сообщения:

- **`basic_get`** — запрашивает одно сообщение; если очередь пуста, возвращает `(None, None, None)`. Просто, но неэффективно: приходится опрашивать брокер.
- **`basic_consume`** — подписка: брокер сам **присылает** сообщения в обработчик, как только они появляются. Так работает большинство потребителей.

`consume.py` публикует два заказа и получает их обработчиком (он выполняется в рабочем потоке соединения):

```python
import queue

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
channel.queue_declare(queue="orders", durable=True)

received = queue.Queue()


def on_message(ch, method, properties, body):
    received.put(body)
    ch.basic_ack(method.delivery_tag)  # confirm only after the work is done


for body in (b"order-2", b"order-3"):
    channel.basic_publish("", "orders", body)

tag = channel.basic_consume("orders", on_message)
print("consumed:", [received.get(timeout=5), received.get(timeout=5)])
channel.basic_cancel(tag)
connection.close()
```

```text
consumed: [b'order-2', b'order-3']
```

Оба заказа пришли в обработчик в том порядке, в каком были отправлены. `basic_consume` возвращает тег подписки; `basic_cancel` отменяет подписку.

## Подтверждения

Отдав сообщение, брокер ждёт **подтверждения** (acknowledgement, ack) от потребителя — вызова `basic_ack`. До этого сообщение считается неподтверждённым. Если потребитель умер или его соединение закрылось без подтверждения, брокер **возвращает сообщение в очередь** и помечает его `redelivered`. На этом держится обработка «минимум один раз» (at-least-once): сообщение не потеряется, но может прийти повторно.

`redelivery.py` показывает возврат: первый потребитель берёт заказ и «падает» (закрывает соединение без ack), второй получает тот же заказ.

```python
import pika

params = pika.ConnectionParameters("localhost")

# First consumer: takes the message and "crashes" (closes the connection) without an ack
first = pika.Connection(params)
channel = first.channel()
channel.queue_declare(queue="orders", durable=True)
channel.basic_publish("", "orders", b"order-4")
method, _, body = channel.basic_get("orders", auto_ack=False)
print("first consumer got:", body, "redelivered:", method.redelivered)
first.close()  # no ack: the broker returns the message to the queue

# Second consumer: the same message arrives again, flagged as redelivered
second = pika.Connection(params)
channel = second.channel()
method, _, body = channel.basic_get("orders", auto_ack=False)
print("second consumer got:", body, "redelivered:", method.redelivered)
channel.basic_ack(method.delivery_tag)
second.close()
```

```text
first consumer got: b'order-4' redelivered: False
second consumer got: b'order-4' redelivered: True
```

Первый потребитель получил заказ с `redelivered: False`. Он не подтвердил его, и брокер отдал тот же заказ второму, уже с `redelivered: True`: так потребитель узнаёт, что сообщение могли обработать частично, и должен быть готов к дубликату. Режим `auto_ack=True` пропускает ожидание подтверждения: брокер считает сообщение доставленным сразу, и сбой потребителя его теряет (см. «Попробуйте сами»). Подробности — в [модуле 03](../03-queues-and-delivery/basics.ru.md).

## Ошибки закрывают каналы

Недопустимая операция не вызывает вежливого исключения посреди вызова: брокер отвечает ошибкой и **закрывает канал**, а иногда и всё соединение. `errors.py`:

```python
import pika

params = pika.ConnectionParameters("localhost")
connection = pika.Connection(params)

channel = connection.channel()
try:
    channel.queue_declare(queue="nobody", passive=True)  # passive: only check that it exists
except pika.exceptions.ChannelClosedByBroker as e:
    print("passive declare of a missing queue:", e.reply_code, e.reply_text)
print("connection open:", connection.is_open, "| channel closed:", channel.is_closed)

# A non-durable, non-exclusive queue is refused by RabbitMQ 4.4, and the whole connection is closed
other = pika.Connection(params)
try:
    other.channel().queue_declare("tmp-queue")
except pika.exceptions.ConnectionClosedByBroker as e:
    print("transient queue:", e.reply_code, e.reply_text.splitlines()[0])
connection.close()
```

```text
passive declare of a missing queue: 404 NOT_FOUND - no queue 'nobody' in vhost '/'
connection open: True | channel closed: True
transient queue: 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
```

- `queue_declare(passive=True)` только проверяет существование. Очереди `nobody` нет, брокер вернул `404 NOT_FOUND` и закрыл **канал**; соединение живо, канал мёртв, и его нужно заменить. Поэтому не делите один канал между несвязанными задачами.
- Публикация в несуществующее имя очереди через обменник по умолчанию **не** падает: сообщение молча отбрасывается (см. «Попробуйте сами»). Это случай «немаршрутизируемого» сообщения ([модуль 02](../02-exchanges-and-routing/basics.ru.md)).

## Очереди должны быть durable или exclusive

Вторая часть вывода: RabbitMQ 4.4 **отказывается создавать очередь, которая не durable и не exclusive**, и закрывает всё соединение (код `541`). Многие старые учебники объявляют `queue_declare("hello")` без `durable=True`; на этой версии такой код падает.

- `durable=True` — очередь переживает перезапуск брокера (сама очередь; чтобы пережили и сообщения, они должны быть публикуемы как persistent — [модуль 05](../05-reliability/basics.ru.md)).
- `exclusive=True` — личная очередь одного соединения, она удаляется вместе с ним.

## Заглянуть внутрь брокера

- Веб-интерфейс `http://localhost:15672` показывает очереди, соединения и каналы.
- В консоли: `docker exec rabbit rabbitmqctl list_queues name messages`.
- HTTP API, например `GET /api/overview`.

Счётчики сообщений сразу после публикации могут отставать: публикация асинхронна, а процесс очереди обновляет счётчик чуть позже.

## Когда использовать

| Сценарий | Подходит ли брокер |
|---|---|
| Фоновые задачи (письма, отчёты, обработка изображений) | да |
| Событие должно дойти до нескольких сервисов | да |
| Нужно сгладить пики нагрузки | да |
| Ответ нужен немедленно, в том же запросе | нет: прямой вызов (HTTP, gRPC); при необходимости — запрос-ответ через очередь ([модуль 04](../04-messaging-patterns/basics.ru.md)) |
| Нужно хранить историю событий и перечитывать её | нет: лучше журнал, например [Kafka](../../../kafka/overview.ru.md) или потоки RabbitMQ ([модуль 07](../07-queue-types/basics.ru.md)) |
| Очередь на десяток задач в день | возможно, достаточно таблицы в базе |

| Критерий | RabbitMQ | [Kafka](../../../kafka/overview.ru.md) | Очередь в базе данных | Прямой вызов HTTP |
|---|---|---|---|---|
| Модель | очередь с маршрутизацией | журнал, который читают многие | таблица со статусом | запрос и ответ |
| Сообщение после чтения | удаляется после подтверждения | остаётся по сроку хранения | вы удаляете сами | нет |
| Гибкая маршрутизация | да (обменники) | нет (тема и ключ) | нет | нет |
| Повторное чтение | нет (кроме streams) | да | зависит от вас | нет |
| Сложность | средняя | выше | низкая | низкая |

Для маленьких систем иногда достаточно [Redis](../../../redis/overview.ru.md) или таблицы в базе; брокер оправдан, когда нужны маршрутизация, подтверждения и повторы «из коробки».

## Попробуйте сами

<details>
<summary>1. Опубликуйте сообщение в очередь <code>ghost</code>, которой нет (через обменник по умолчанию), затем объявите очередь <code>ghost</code>. Сколько в ней сообщений?</summary>

Ноль: сообщение, которое обменник не смог направить ни в одну очередь, молча отбрасывается. В опыте `message_count` после объявления очереди равен 0. Способы узнать об этом — флаг `mandatory` и подтверждения публикации ([модуль 05](../05-reliability/basics.ru.md)).

</details>

<details>
<summary>2. Получите сообщение с <code>auto_ack=True</code> и сразу закройте соединение. Вернётся ли сообщение в очередь?</summary>

Нет. При `auto_ack=True` брокер считает сообщение доставленным в момент отправки. В опыте после «падения» новое соединение получило `(None, None, None)`: заказ `order-5` пропал. Для работы, которую нельзя терять, подтверждайте вручную после обработки.

</details>

<details>
<summary>3. Что произойдёт, если вызвать <code>basic_ack</code> с неизвестным номером доставки?</summary>

Брокер закроет канал с ошибкой `406 PRECONDITION_FAILED - unknown delivery tag` (так записано в журнале брокера), а любая следующая операция на этом канале вызовет в pika `ChannelWrongStateError: Channel is closed`. Подтверждать можно только полученные на этом канале сообщения, один раз.

</details>

## Типичные ошибки новичков

- ❌ Объявлять не-durable очередь на RabbitMQ 4.4 → ✅ `durable=True` или `exclusive=True`.
- ❌ Читать `message_count` сразу после публикации и верить ему → ✅ подождать или использовать подтверждения публикации ([модуль 05](../05-reliability/basics.ru.md)).
- ❌ `auto_ack=True` для работы, которую нельзя терять → ✅ подтверждать после обработки.
- ❌ Один общий канал на всё → ✅ соединение на процесс, каналы на задачу или поток.
- ❌ Отправлять в несуществующую очередь и ждать ошибки → ✅ сначала объявить очередь или использовать `mandatory` ([модуль 02](../02-exchanges-and-routing/basics.ru.md)).
- ❌ Оставлять `guest/guest` в рабочей системе → ✅ собственные пользователи ([модуль 11](../11-security/basics.ru.md)).

## Итоги

- Брокер сообщений развязывает сервисы по времени и скорости и позволяет рассылать события многим получателям.
- Производитель публикует сообщение в обменник; обменник по привязкам и ключу маршрутизации кладёт его в очереди; потребитель забирает из очереди.
- Одно соединение, много каналов; ошибки закрывают канал (иногда и соединение), его нужно пересоздавать.
- Сообщение удаляется после подтверждения; неподтверждённое возвращается в очередь с пометкой `redelivered`, поэтому потребитель должен терпеть дубликаты.
- RabbitMQ 4.4 требует, чтобы очередь была durable или exclusive.
- `auto_ack=True` и публикация в несуществующую очередь молча теряют данные.

**Дальше:** пока сообщения шли через обменник по умолчанию прямо в одну очередь. А как отправить одно событие в несколько очередей или выбирать очередь по содержимому? Это решают типы обменников — [модуль 02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md). Свойства сообщений, параметры соединения и ошибки при публикации — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — свойства, параметры соединения, ошибки при публикации
- Следующий модуль: [02 · Обменники и маршрутизация](../02-exchanges-and-routing/basics.ru.md)
- Аналог: [Kafka: основы](../../../kafka/modules/01-kafka-basics/basics.ru.md)
- Параллели: [очереди Python asyncio](../../../python/overview.ru.md), [фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)

## Источники

- [AMQP 0-9-1 Model Explained](https://www.rabbitmq.com/tutorials/amqp-concepts)
- [Queues](https://www.rabbitmq.com/docs/queues)
- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [pika: thread-safe connection](https://pika.github.io/pika/latest/modules/adapters/thread_safe/)
