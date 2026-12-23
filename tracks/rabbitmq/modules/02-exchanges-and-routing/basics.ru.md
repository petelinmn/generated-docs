---
title: "Обменники и маршрутизация: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 02-exchanges-and-routing
part: 1
tags: [rabbitmq, exchange, routing-key, binding, topic-exchange, fanout, direct-exchange, headers-exchange]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Обменники и маршрутизация: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Обмен сообщениями и модель AMQP](../01-messaging-basics/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-messaging-basics/basics.ru.md) заказ шёл через обменник по умолчанию прямо в одну очередь. Реальному магазину этого мало. Событие «заказ оплачен» нужно бухгалтерии, а «заказ отправлен» — службе доставки; «заказ создан» нужно сразу и складу, и рассылке писем, и аналитике; а сообщения о заказах из Европы нужны только европейской команде. Если издатель сам знает всех получателей и шлёт каждому, он оказывается привязан к ним. Маршрутизацию берёт на себя **обменник**, а производитель лишь называет тип события.

Модуль отвечает на вопросы:

1. **Что делает обменник** и чем отличаются его типы: direct, fanout, topic, headers?
2. **Как привязки и ключ маршрутизации определяют**, в какие очереди попадёт сообщение?
3. **Какой тип выбрать** для данной задачи?

После модуля вы создадите обменники всех типов, привяжете к ним очереди и по выводу предскажете, куда попадёт любое сообщение. Дальше — [очереди и доставка](../03-queues-and-delivery/basics.ru.md) и [шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md).

## Что делает обменник

Аналогия — сортировочный центр почты. Письмо приходит с адресом (ключом маршрутизации), сотрудник центра смотрит правила (привязки) и раскладывает копии по почтовым ящикам (очередям). Сам центр письма не хранит.

Производитель публикует **(обменник, ключ маршрутизации, сообщение)**. Обменник просматривает свои **привязки** (bindings) — связи «обменник → очередь» с ключом или условием — и копирует сообщение в каждую очередь, чья привязка подходит. Правило сопоставления определяется **типом** обменника. Обменник ничего не хранит: если ни одна очередь не подошла, сообщение исчезает.

```mermaid
flowchart LR
    P[Производитель] -->|"ключ маршрутизации:<br/>orders.eu.paid"| E{{Обменник<br/>тип определяет правило}}
    E -->|привязка 1 подходит| Q1[Очередь А]
    E -->|привязка 2 подходит| Q2[Очередь Б]
    E -.->|привязка 3 не подходит| Q3[Очередь В]
```

| Тип | Правило сопоставления |
|---|---|
| по умолчанию | ключ маршрутизации = имя очереди |
| `direct` | ключ привязки **равен** ключу маршрутизации |
| `fanout` | все привязанные очереди, ключ не важен |
| `topic` | ключ привязки — шаблон со словами через точку |
| `headers` | совпадение заголовков сообщения |

Привязка — связь многие-ко-многим: одна очередь может иметь несколько привязок к одному обменнику (как `support` в примере выше), а один обменник — привязки ко многим очередям. Если сообщение подходит под несколько привязок **одной** очереди, оно попадёт туда один раз. Привязать можно и обменник к обменнику: так строят цепочки маршрутизации, но для первого знакомства достаточно привязок к очередям.

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `rabbit_utils.py` для опытов:

```python
import time

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


def drain(queue_name):
    """Read everything from a queue and return the bodies as strings."""
    time.sleep(0.3)  # publishing is asynchronous: give the broker a moment
    bodies = []
    while True:
        method, _, body = channel.basic_get(queue_name, auto_ack=True)
        if method is None:
            return bodies
        bodies.append(body.decode())


def setup(exchange, exchange_type, bindings):
    """Declare an exchange and one exclusive queue per entry of `bindings`.

    `bindings` maps a queue name to a list of binding keys (strings) or to a
    list of header tables (dicts, for a headers exchange)."""
    channel.exchange_declare(exchange, exchange_type=exchange_type)
    for queue_name, keys in bindings.items():
        channel.queue_declare(queue_name, exclusive=True)
        for key in keys:
            if isinstance(key, str):
                channel.queue_bind(queue_name, exchange, routing_key=key)
            else:
                channel.queue_bind(queue_name, exchange, arguments=key)
```

- `drain` забирает всё из очереди (с `auto_ack=True`, это допустимо для опытов) и возвращает тела сообщений; пауза нужна, потому что публикация асинхронна.
- `setup` объявляет обменник и по одной очереди на каждый элемент словаря с заданными привязками. Очереди `exclusive` — личные для соединения и пропадают вместе с ним ([модуль 01](../01-messaging-basics/basics.ru.md#очереди-должны-быть-durable-или-exclusive)), так что опыты не оставляют мусора.

## Обменник по умолчанию

Безымянный обменник `""` — это `direct`-обменник, который брокер сам привязывает к каждой очереди под её именем. Поэтому `basic_publish("", "orders", …)` попадает в очередь `orders`. Объявить, удалить или привязать к нему вручную нельзя.

## Direct

Сообщение уходит в очереди, чей ключ привязки **равен** ключу маршрутизации. Пример: статусы заказа — бухгалтерии нужны оплаты, доставке отправки, поддержке отправки и отмены.

`default_direct.py`:

```python
from rabbit_utils import channel, drain, setup

# The default exchange routes by queue name
channel.queue_declare("orders", durable=True)
channel.basic_publish("", "orders", b"order-1")
print("default exchange:", drain("orders"))

# A direct exchange: a message goes to queues whose binding key equals the routing key
setup("order-status", "direct", {
    "accounting": ["paid"],
    "delivery": ["shipped"],
    "support": ["shipped", "cancelled"],
})
for status in ("paid", "shipped", "cancelled", "refunded"):
    channel.basic_publish("order-status", status, f"order-1 {status}".encode())
for queue_name in ("accounting", "delivery", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
```

```text
default exchange: ['order-1']
accounting  ['order-1 paid']
delivery    ['order-1 shipped']
support     ['order-1 shipped', 'order-1 cancelled']
```

Разбор:

- Первая строка — обменник по умолчанию: заказ попал в очередь `orders`.
- Очередь `support` привязана двумя ключами (`shipped` и `cancelled`) и получила оба сообщения; `delivery` — только `shipped`.
- Статус `refunded` ни с одной привязкой не совпал, и сообщение **исчезло** без ошибки.

## Fanout

Каждая привязанная очередь получает копию, ключ маршрутизации игнорируется. Подходит для рассылки: событие «заказ создан» нужно сразу складу, рассылке и аналитике.

`fanout.py`:

```python
from rabbit_utils import channel, drain, setup

setup("order-created", "fanout", {"warehouse": ["x"], "mailer": ["y"], "analytics": ["z"]})
channel.basic_publish("order-created", "ignored-key", b"order-2 created")
for queue_name in ("warehouse", "mailer", "analytics"):
    print(f"{queue_name:<10}", drain(queue_name))
```

```text
warehouse  ['order-2 created']
mailer     ['order-2 created']
analytics  ['order-2 created']
```

Все три очереди получили копию, хотя ключ публикации `ignored-key` не совпадает ни с одним из ключей привязок (`x`, `y`, `z`): у fanout-обменника ключи привязки не играют роли. Новый получатель подключается привязкой своей очереди, и издатель не меняется.

## Topic

Ключ маршрутизации — слова через точку (`orders.eu.paid`: заказы, регион, статус). В ключе привязки `*` означает **ровно одно слово**, `#` — **ноль или больше слов**.

`topic.py`:

```python
from rabbit_utils import channel, drain, setup

setup("order-events", "topic", {
    "eu-team": ["orders.eu.*"],
    "accounting": ["orders.*.paid"],
    "audit": ["orders.#"],
    "support": ["#.cancelled"],
})
for key in ("orders.eu.created", "orders.us.paid", "orders.eu.paid", "orders.us.cancelled", "orders"):
    channel.basic_publish("order-events", key, key.encode())
for queue_name in ("eu-team", "accounting", "audit", "support"):
    print(f"{queue_name:<11}", drain(queue_name))
```

```text
eu-team     ['orders.eu.created', 'orders.eu.paid']
accounting  ['orders.us.paid', 'orders.eu.paid']
audit       ['orders.eu.created', 'orders.us.paid', 'orders.eu.paid', 'orders.us.cancelled', 'orders']
support     ['orders.us.cancelled']
```

Разбор:

- `orders.eu.*` (команда Европы) — любые события региона `eu`.
- `orders.*.paid` (бухгалтерия) — оплаты из любого региона: `*` заменяет одно слово между `orders` и `paid`.
- `orders.#` (аудит) — всё, что начинается с `orders`, **включая** одиночное `orders` (`#` совпадает и с нулём слов).
- `#.cancelled` (поддержка) — всё, что заканчивается на `cancelled`.
- Привязка без `*` и `#` ведёт себя как `direct`, а одиночный `#` подходит под любой ключ (как fanout).

## Headers

Маршрутизация смотрит на **заголовки** сообщения, а ключ маршрутизации игнорирует. Привязка несёт таблицу заголовков и служебный аргумент `x-match`: `all` требует совпадения всех заголовков, `any` — хотя бы одного.

`headers.py`:

```python
import pika

from rabbit_utils import channel, drain, setup

setup("documents", "headers", {
    "all-match": [{"x-match": "all", "format": "pdf", "type": "invoice"}],
    "any-match": [{"x-match": "any", "format": "pdf", "type": "invoice"}],
})
documents = ({"format": "pdf", "type": "invoice"}, {"format": "pdf"}, {"format": "zip"})
for headers in documents:
    channel.basic_publish("documents", "", str(headers).encode(), pika.BasicProperties(headers=headers))
print("all:", drain("all-match"))
print("any:", drain("any-match"))
```

```text
all: ["{'format': 'pdf', 'type': 'invoice'}"]
any: ["{'format': 'pdf', 'type': 'invoice'}", "{'format': 'pdf'}"]
```

Очередь `all-match` получила только документ, у которого совпали оба заголовка; `any-match` — оба документа, где есть `format: pdf` или `type: invoice`. Документ `zip` не подошёл никому. Headers используют, когда признаков несколько и они не складываются в иерархию слов.

## Выбор типа

| Нужно | Тип |
|---|---|
| Прямо в очередь по имени | обменник по умолчанию |
| Точная категория (статус, тип события) | `direct` |
| Всем подписчикам | `fanout` |
| Иерархический шаблон (регион, статус) | `topic` |
| Несколько независимых атрибутов | `headers` |

Topic-обменники покрывают большинство реальных нужд; `direct` и `fanout` — их частные случаи.

## Когда использовать

| Сценарий | Подходящий вариант |
|---|---|
| Одна очередь задач | обменник по умолчанию |
| Разным службам нужны разные статусы | `direct` |
| Событие должно дойти до всех подписчиков | `fanout` |
| Подписки по шаблону (регион, тип, важность) | `topic` |
| Выбор по набору свойств документа | `headers` |

| Критерий | Обменники RabbitMQ | Темы и ключ [Kafka](../../../kafka/modules/01-kafka-basics/basics.ru.md) | Условия в коде издателя |
|---|---|---|---|
| Кто решает, куда пойдёт сообщение | брокер по привязкам | издатель выбирает тему; читатели фильтруют | издатель |
| Новый получатель | привязать очередь, издатель не меняется | подписаться на тему | менять издателя |
| Фильтр по шаблону | да (`topic`) | нет, фильтрует потребитель | в коде |
| Копия на каждого получателя | да, у каждой очереди своя | нет, читатели делят один журнал | в коде |

## Попробуйте сами

<details>
<summary>1. Объявите существующий обменник <code>order-events</code> (тип <code>topic</code>) заново с типом <code>direct</code>. Что будет?</summary>

Брокер закроет канал: `406 PRECONDITION_FAILED - inequivalent arg 'type' for exchange 'order-events' in vhost '/': received 'direct' but current is 'topic'`. Тип обменника задаётся при создании и не меняется; повторное объявление допустимо только с теми же параметрами.

</details>

<details>
<summary>2. Опубликуйте сообщение в обменник без привязанных очередей. Будет ли ошибка?</summary>

Нет: публикация проходит без ошибки, а сообщение исчезает. Узнать о потере можно флагом `mandatory` или подтверждениями публикации ([модуль 05](../05-reliability/basics.ru.md)).

</details>

<details>
<summary>3. Какие из ключей <code>orders.eu.paid</code>, <code>orders.paid</code>, <code>orders</code> подойдут под привязку <code>orders.*</code>?</summary>

Только `orders.paid`: `*` заменяет ровно одно слово. `orders.eu.paid` содержит два слова после `orders`, а в `orders` слов после точки нет совсем. Чтобы подошли все три, нужна привязка `orders.#`.

</details>

## Типичные ошибки новичков

- ❌ Публиковать в именованный обменник, не привязав очередь → ✅ сначала привязать; иначе сообщение отбрасывается.
- ❌ Ждать, что `*` совпадёт с несколькими словами → ✅ `*` — одно слово, `#` — любое число слов, включая ноль.
- ❌ Фильтровать ключом на fanout-обменнике → ✅ он игнорируется; используйте `direct` или `topic`.
- ❌ Забыть `x-match` у headers-привязки → ✅ задайте `all` или `any` явно.
- ❌ Объявлять обменник заново с другим типом → ✅ `406 PRECONDITION_FAILED`.
- ❌ Привязывать очередь повторно с теми же параметрами и ждать дубликатов → ✅ привязка идемпотентна; чтобы получать копии, нужны разные очереди.

## Итоги

- Обменник принимает сообщение и копирует его в подходящие очереди; сам ничего не хранит.
- Обменник по умолчанию маршрутизирует по имени очереди; `direct` — по равенству ключей; `fanout` — всем; `topic` — по шаблону (`*` одно слово, `#` ноль или больше); `headers` — по заголовкам.
- Сообщение, не подошедшее ни одной очереди, молча исчезает.
- Тип обменника задаётся при создании и не меняется.
- Новый получатель подключается привязкой своей очереди, издатель не меняется.
- Для большинства задач хватает `topic` (и его частных случаев).

**Дальше:** сообщение попало в очередь, но что происходит с ним там? Как брокер раздаёт его нескольким потребителям, что значит prefetch и можно ли задать срок жизни сообщения? Об этом — [модуль 03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md). Немаршрутизируемые сообщения и alternate exchange — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — немаршрутизируемые сообщения, alternate exchange
- Раньше: [01 · Обмен сообщениями и модель AMQP](../01-messaging-basics/basics.ru.md)
- Следующий модуль: [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md)
- Аналог: [Kafka: темы и партиции](../../../kafka/modules/01-kafka-basics/basics.ru.md)

## Источники

- [AMQP 0-9-1 Model Explained](https://www.rabbitmq.com/tutorials/amqp-concepts)
- [Exchanges](https://www.rabbitmq.com/docs/exchanges)
- [Tutorial 4: Routing](https://www.rabbitmq.com/tutorials/tutorial-four-python)
- [Tutorial 5: Topics](https://www.rabbitmq.com/tutorials/tutorial-five-python)
