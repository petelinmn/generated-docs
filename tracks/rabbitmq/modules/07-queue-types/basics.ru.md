---
title: "Типы очередей: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 07-queue-types
part: 2
tags: [rabbitmq, classic-queue, quorum-queue, stream, raft, queue-type]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Типы очередей: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md), [06 · Dead-lettering и повторы](../06-dead-lettering-and-retries/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

До сих пор все очереди были одного вида: обычные, на одном узле брокера. Если узел выходит из строя, такие очереди недоступны, а сообщения в них, возможно, потеряны. Магазину этого мало для оплаченных заказов. А журналу событий «заказ создан», который читают десять служб, нужны другие свойства: сообщения не должны исчезать после прочтения, и новая служба должна иметь возможность прочитать историю с начала. Одной очередью оба случая не решить.

Модуль отвечает на вопросы:

1. **Какие типы очередей есть в RabbitMQ** и чем они различаются (classic, quorum, stream)?
2. **Какие ограничения** накладывает каждый тип и как они проявляются?
3. **Как работает stream**: журнал, который не удаляет прочитанное.

После модуля вы сможете выбрать тип очереди под задачу и объявить его. Свойства, которые видны только на нескольких узлах (репликация, отказ узла), разбираются в [модуле 08](../08-clustering/basics.ru.md): здесь все опыты идут на одном узле.

## Три типа очередей

Аналогия — три способа хранить бумаги. Classic — лоток на одном столе: быстро и просто, но если стол сломался, бумаги недоступны. Quorum — комплект копий в нескольких кабинетах: бумага считается принятой, когда большинство копий записало её. Stream — подшитый журнал: записи только добавляются, и каждый читатель листает его со своего места, ничего не вырывая.

```mermaid
flowchart LR
    subgraph C[classic]
        C1[Один узел] --> CQ[(Очередь)]
    end
    subgraph Q[quorum]
        Q1[Лидер] --- Q2[Копия] --- Q3[Копия]
    end
    subgraph S[stream]
        S1[Журнал: e0 e1 e2 e3 ...]
        R1[Читатель A: с e0]
        R2[Читатель B: с e3]
        S1 --> R1
        S1 --> R2
    end
```

Тип выбирается при объявлении очереди аргументом `x-queue-type`; без него очередь — `classic`.

| Тип | Устройство | Для чего |
|---|---|---|
| `classic` | обычная очередь на одном узле | быстрые простые очереди, где допустима потеря при сбое узла |
| `quorum` | реплицируемая очередь на основе консенсуса (Raft): запись принята, когда её записало большинство реплик | важные данные: сохранность при отказе узла |
| `stream` | неразрушающий журнал только на добавление | много потребителей, повторное чтение, большие объёмы |

**Консенсус (Raft)** — алгоритм, которым несколько узлов договариваются о едином порядке записей; подробнее — в [распределённых системах](../../../distributed-systems/overview.ru.md).

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `rabbit_utils.py`:

```python
import pika


def connect():
    """Open a new connection; every experiment that may be rejected needs its own."""
    return pika.Connection(pika.ConnectionParameters("localhost"))


connection = connect()
channel = connection.channel()
```

`connect()` нужен, потому что брокер закрывает канал, а иногда и всё соединение при недопустимом объявлении: каждый такой опыт идёт на своём соединении.

`declare_types.py` объявляет по одной очереди каждого типа:

```python
from rabbit_utils import channel

channel.queue_declare("orders-classic", durable=True)  # no x-queue-type: classic
channel.queue_declare("orders-quorum", durable=True, arguments={"x-queue-type": "quorum"})
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    print("declared", name, "ready:", channel.queue_declare(name, passive=True).method.message_count)
```

```text
declared orders-classic ready: 0
declared orders-quorum ready: 0
declared orders-stream ready: 0
```

Типы очередей показывает `rabbitmqctl`:

```bash
docker exec learn-rabbit rabbitmqctl list_queues name type
```

```text
orders-quorum	quorum
orders-stream	stream
orders-classic	classic
```

Команда `rabbitmqctl list_queues name type` показывает имя и тип каждой очереди узла; по её выводу видно, что тип назначается при создании и хранится вместе с очередью, а не определяется по использованию. Тот же столбец есть в веб-интерфейсе управления (порт 15672), в таблице очередей.

Все три очереди объявлены durable: [RabbitMQ 4.4 не создаёт «ни durable, ни exclusive» очереди](../01-messaging-basics/basics.ru.md#очереди-должны-быть-durable-или-exclusive), а quorum и stream обязаны быть durable.

## Ограничения quorum-очередей и stream

У новых типов есть правила, которые брокер проверяет при объявлении. `restrictions.py` пробует недопустимые варианты, каждый на новом соединении.

```python
import time

from rabbit_utils import connect

attempts = {
    "quorum + exclusive": lambda ch: ch.queue_declare(
        "r-q1", exclusive=True, arguments={"x-queue-type": "quorum"}),
    "quorum, not durable": lambda ch: ch.queue_declare(
        "r-q2", durable=False, arguments={"x-queue-type": "quorum"}),
    "stream, not durable": lambda ch: ch.queue_declare(
        "r-s1", durable=False, arguments={"x-queue-type": "stream"}),
    "quorum + x-max-priority": lambda ch: ch.queue_declare(
        "r-q3", durable=True, arguments={"x-queue-type": "quorum", "x-max-priority": 5}),
    "unknown type": lambda ch: ch.queue_declare(
        "r-u1", durable=True, arguments={"x-queue-type": "magic"}),
    "same name, other type": lambda ch: ch.queue_declare(
        "orders-classic", durable=True, arguments={"x-queue-type": "quorum"}),
    "quorum + x-message-ttl": lambda ch: ch.queue_declare(
        "r-q4", durable=True, arguments={"x-queue-type": "quorum", "x-message-ttl": 60000}),
}
for label, attempt in attempts.items():
    connection = connect()  # a rejected declaration closes the channel or even the connection
    try:
        attempt(connection.channel())
        time.sleep(0.3)
        print(f"{label:<24} -> accepted")
    except Exception as error:  # pika raises a different class for every kind of failure
        code, text = error.args  # (reply code, reply text) from the broker
        print(f"{label:<24} -> {code} {text.split(chr(10))[0].split(' in vhost')[0]}")
    finally:
        if connection.is_open:
            connection.close()
```

```text
quorum + exclusive       -> 406 PRECONDITION_FAILED - invalid property 'exclusive-owner' for queue 'r-q1'
quorum, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
stream, not durable      -> 541 INTERNAL_ERROR - Feature `transient_nonexcl_queues` is deprecated.
quorum + x-max-priority  -> 406 PRECONDITION_FAILED - invalid arg 'x-max-priority' for queue 'r-q3'
unknown type             -> 406 PRECONDITION_FAILED - invalid arg 'x-queue-type' for queue 'r-u1'
same name, other type    -> 406 PRECONDITION_FAILED - inequivalent arg 'x-queue-type' for queue 'orders-classic'
quorum + x-message-ttl   -> accepted
```

Разбор:

- Quorum-очередь нельзя сделать `exclusive`: её реплики живут на нескольких узлах, а exclusive привязывает очередь к одному соединению.
- Quorum и stream без `durable` не создаются (код `541` закрывает всё соединение, а не только канал).
- `x-max-priority` у quorum-очереди отклоняется, а TTL (`x-message-ttl`) допустим.
- **Тип очереди изменить нельзя**: повторное объявление с другим `x-queue-type` — `406 inequivalent arg`. Придётся создать новую очередь и перенести сообщения.

## Stream: журнал вместо очереди

В обычной очереди подтверждение удаляет сообщение. В stream сообщения **не удаляются** при чтении: потребитель читает журнал с выбранной позиции (**offset** — порядковый номер записи), а подтверждение лишь двигает его собственную позицию. Удаление идёт по политике хранения (по возрасту или размеру), а не по прочтению. Позицию задают аргументом потребителя `x-stream-offset`: `first` (с начала), `last`, `next` (только новые) или число.

`stream.py`: публикуются пять событий, затем читают три потребителя.

```python
import time

from rabbit_utils import channel, connection

channel.queue_delete("orders-stream")
channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})


def publish(*bodies):
    for body in bodies:
        channel.basic_publish("", "orders-stream", body.encode())
    time.sleep(0.5)


def reader(offset):
    ch = connection.channel()
    ch.basic_qos(prefetch_count=10)  # mandatory for stream consumers
    received = []

    def on_message(ch, method, properties, body):
        received.append(body.decode())
        ch.basic_ack(method.delivery_tag)  # moves this consumer's position, deletes nothing

    ch.basic_consume("orders-stream", on_message, arguments={"x-stream-offset": offset})
    time.sleep(0.7)
    return ch, received


publish("e0", "e1", "e2", "e3", "e4")
a, first = reader("first")
print("offset 'first':", first)
b, following = reader("next")
publish("e5")
print("offset 'next': ", following, "| first reader now:", first)
c, again = reader("first")
print("re-read:       ", again)
for ch in (a, b, c):
    ch.close()
for name in ("orders-classic", "orders-quorum", "orders-stream"):
    channel.queue_delete(name)  # clean up the queues of this module
```

```text
offset 'first': ['e0', 'e1', 'e2', 'e3', 'e4']
offset 'next':  ['e5'] | first reader now: ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
re-read:        ['e0', 'e1', 'e2', 'e3', 'e4', 'e5']
```

Разбор:

- `first` прочитал журнал с начала; `next` получил только новое сообщение `e5`, опубликованное после его подписки.
- Первый потребитель, оставшийся подписанным, увидел `e5` тоже.
- Третий потребитель, пришедший позже, снова прочитал **всё**: прочитанное никуда не делось. В обычной очереди повторного чтения нет.
- Числовое значение работает как номер записи: `x-stream-offset: 3` на журнале из шести записей даёт `e3`, `e4`, `e5` (проверено отдельным запуском).

Прочитанные записи stream не удаляются сами, поэтому журналу нужна **политика хранения**: `x-max-age` (возраст записей) и `x-max-length-bytes` (размер журнала). Старые записи удаляются целыми сегментами (файлами журнала), поэтому граница приблизительна. `retention.py`:

```python
from rabbit_utils import channel

channel.queue_delete("orders-stream")
declared = channel.queue_declare("orders-stream", durable=True, arguments={
    "x-queue-type": "stream",
    "x-max-age": "7D",                 # drop segments older than seven days
    "x-max-length-bytes": 2_000_000_000,  # or when the log exceeds about 2 GB
})
print("stream with retention declared:", declared.method.queue)
channel.queue_delete("orders-stream")
```

```text
stream with retention declared: orders-stream
```

Очередь объявлена с обоими ограничениями; без них журнал растёт, пока не кончится диск. Размер журнала и сроки хранения выбирают из того, как далеко назад должны уметь читать самые поздние потребители.

У потребителя stream есть обязательные требования. `stream_errors.py`:

```python
import time

from rabbit_utils import channel, connect

channel.queue_declare("orders-stream", durable=True, arguments={"x-queue-type": "stream"})
for label, options in (("no prefetch", {}), ("auto_ack", {"auto_ack": True})):
    connection = connect()
    ch = connection.channel()
    try:
        if label == "no prefetch":
            ch.basic_consume("orders-stream", lambda *a: None)
        else:
            ch.basic_qos(prefetch_count=10)
            ch.basic_consume("orders-stream", lambda *a: None, auto_ack=True)
        time.sleep(0.5)
        print(label, "->", "channel open:", ch.is_open)
    except Exception as error:
        print(label, "->", type(error).__name__, str(error)[:100])
    time.sleep(0.2)
    print("   channel open after the call:", ch.is_open)
    if connection.is_open:
        connection.close()
channel.queue_delete("orders-stream")
```

```text
no prefetch -> ChannelClosedByBroker (406, "PRECONDITION_FAILED - consumer prefetch count is not set for stream queue 'orders-stream' in
   channel open after the call: False
auto_ack -> ConnectionClosedByBroker (540, "NOT_IMPLEMENTED - automatic acknowledgement not supported by stream queue 'orders-stream' in
   channel open after the call: False
```

Без `basic_qos(prefetch_count=…)` потребление запрещено (`406`), а `auto_ack=True` не поддерживается вовсе (`540`): подтверждение нужно, чтобы двигать позицию. Поэтому в `stream.py` стоит `prefetch_count=10` и `basic_ack`.

## Что выбрать

| Нужно | Тип |
|---|---|
| Очередь задач без требований к отказоустойчивости | classic |
| Задачи, которые нельзя потерять при сбое узла | quorum |
| Рассылка многим потребителям с повторным чтением, события «как журнал» | stream |

Практическое правило: начинайте с classic, пока потеря сообщений при сбое узла приемлема. Quorum выбирают, когда очередь хранит ценные данные и работает на кластере из трёх и более узлов: запись принята, когда её записало большинство реплик (две из трёх, три из пяти), поэтому отказ одного узла не теряет данные. Stream выбирают не вместо очереди задач, а для журнала событий, где много независимых читателей.

## Когда использовать

| Сценарий | Тип |
|---|---|
| Фоновые задачи на одном узле, потеря при сбое допустима | classic |
| Оплаченные заказы, которые нельзя потерять при отказе узла | quorum |
| Журнал событий, который читают многие службы и новые службы читают с начала | stream |
| Нужны приоритеты сообщений | classic |
| Нужна очередь «на время соединения» (`exclusive`) | classic |

| Критерий | classic | quorum | stream | [Kafka](../../../kafka/modules/01-kafka-basics/basics.ru.md) |
|---|---|---|---|---|
| Прочитанное | удаляется | удаляется | остаётся | остаётся |
| Повторное чтение | нет | нет | да, с любого offset | да |
| Отказоустойчивость | нет (один узел) | да (большинство реплик) | да (реплики) | да (реплики) |
| Приоритеты (`x-max-priority`) | да | нет | нет | нет |
| Модель потребления | конкурирующие потребители | конкурирующие потребители | каждый читает сам | группы потребителей |

## Попробуйте сами

<details>
<summary>1. Объявите <code>orders-classic</code> заново с <code>x-queue-type: quorum</code>. Что будет?</summary>

`406 PRECONDITION_FAILED - inequivalent arg 'x-queue-type'`: тип существующей очереди изменить нельзя. Нужно создать новую очередь и перенести сообщения.

</details>

<details>
<summary>2. Подпишитесь на stream с <code>x-stream-offset: 3</code>. Какие сообщения придут?</summary>

Записи с четвёртой: на журнале из шести записей (`e0`…`e5`) придут `e3`, `e4`, `e5`; позиция каждой записи видна в заголовке `x-stream-offset`.

</details>

<details>
<summary>3. Объявите quorum-очередь с <code>exclusive=True</code>. Что случится с каналом?</summary>

Брокер закроет канал ошибкой `406 PRECONDITION_FAILED - invalid property 'exclusive-owner'`. Соединение при этом останется открытым — в отличие от `541` для не-durable очереди.

</details>

## Типичные ошибки новичков

- ❌ Считать, что все очереди реплицируются → ✅ по умолчанию это classic на одном узле.
- ❌ Пытаться сменить тип существующей очереди → ✅ создать новую (`406`).
- ❌ Ждать, что чтение из stream удалит сообщение → ✅ журнал хранит их по политике хранения.
- ❌ Читать stream без `prefetch_count` или с `auto_ack` → ✅ задать prefetch и подтверждать.
- ❌ Объявлять quorum-очередь с `x-max-priority` → ✅ аргумент не поддерживается, объявление отклоняется (`406`).
- ❌ Объявлять quorum или stream без `durable` → ✅ `durable=True`.

## Итоги

- Тип очереди задаётся при объявлении аргументом `x-queue-type`: `classic` (по умолчанию), `quorum`, `stream`.
- Classic — простая быстрая очередь на одном узле; quorum — реплицируемая очередь с консенсусом для данных, которые нельзя терять; stream — журнал, который не удаляется при чтении.
- Quorum и stream обязаны быть durable; quorum нельзя сделать exclusive и задать ей `x-max-priority`.
- Тип существующей очереди изменить нельзя.
- Потребителю stream нужны `prefetch_count` и подтверждения; позиция чтения задаётся `x-stream-offset`.

**Дальше:** quorum-очередь и stream реплицируются между узлами, но все опыты прошли на одном. Как узлы объединяются в кластер, что происходит при отказе узла и как клиенты подключаются к кластеру — в [модуле 08 · Кластеризация и высокая доступность](../08-clustering/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — delivery limit, смещения stream
- Раньше: [06 · Dead-lettering и повторы](../06-dead-lettering-and-retries/basics.ru.md)
- Следующий модуль: [08 · Кластеризация и высокая доступность](../08-clustering/basics.ru.md)
- Аналог: [Kafka: основы](../../../kafka/modules/01-kafka-basics/basics.ru.md)

## Источники

- [Classic Queues](https://www.rabbitmq.com/docs/classic-queues)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Streams and Super Streams](https://www.rabbitmq.com/docs/streams)
