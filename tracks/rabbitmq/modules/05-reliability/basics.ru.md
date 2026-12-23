---
title: "Надёжность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 05-reliability
part: 2
tags: [rabbitmq, publisher-confirms, mandatory, basic-return, persistence, at-least-once]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Надёжность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md), [04 · Шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 03](../03-queues-and-delivery/basics.ru.md) потребитель научился не терять заказ: подтверждает после работы, очередь durable, сообщение persistent. Но защищена только вторая половина пути. Издатель вызывает `basic_publish` и идёт дальше, не зная, принял ли брокер заказ, записал ли его и нашёл ли для него очередь. Сеть оборвалась в неудачный момент, очередь переполнена, привязки нет — заказ исчез, а издатель об этом не узнает.

Модуль отвечает на вопросы:

1. **Где по пути может потеряться сообщение** и чем защищён каждый участок?
2. **Как издатель узнаёт, что брокер взял сообщение** (publisher confirms)?
3. **Как узнать, что сообщению не нашлась очередь** (`mandatory` и `Basic.Return`)?

После модуля вы сможете публиковать заказы с проверкой результата и объяснить, какую гарантию вы получили. Следующий шаг — [dead-lettering и повторы](../06-dead-lettering-and-retries/basics.ru.md): что делать с сообщениями, которые не удалось обработать.

## Где сообщение может потеряться

Аналогия — отправка заказного письма: можно бросить письмо в ящик и надеяться, а можно получить расписку от почтальона. Доставка по цепочке «издатель → брокер → очередь → диск → потребитель» надёжна ровно настолько, насколько надёжно её самое слабое звено.

```mermaid
flowchart LR
    P[Издатель] -->|1. confirms| X{{Обменник}}
    X -->|2. mandatory| Q[(Очередь)]
    Q -->|3. durable + persistent| D[(Диск)]
    Q -->|4. ack после работы| C[Потребитель]
    C -->|5. идемпотентность| R[Результат]
```

| Участок | Что защищает |
|---|---|
| издатель → брокер | publisher confirms |
| брокер, неподходящий маршрут | `mandatory` + `Basic.Return` |
| брокер → диск | durable-очередь + `delivery_mode=2` ([модуль 03](../03-queues-and-delivery/basics.ru.md#durable-и-persistent)) |
| брокер → потребитель | ручной ack после работы ([модуль 03](../03-queues-and-delivery/basics.ru.md#ack-nack-reject)) |
| потребитель обработал дважды | идемпотентность |

Первые два участка относятся к издателю и разобраны в этом модуле. Остальные — уже изучены.

Основные понятия:

- **Publisher confirm** — ответ брокера издателю по каждой публикации: `ack` («принято») или `nack` («не смог»).
- **`mandatory`** — флаг публикации: «если сообщение не удалось положить ни в одну очередь, верни его мне».
- **`Basic.Return`** — сообщение брокера, возвращающее такое сообщение издателю.

## Подготовка

Нужны брокер и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). В `pika.Connection` публикация **асинхронна**: `basic_publish` ничего не возвращает, а подтверждение приходит позже в обратный вызов. Чтобы в примерах получать вердикт как значение, используется небольшой помощник в файле `rabbit_utils.py`:

```python
import threading

import pika

connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()


class Confirmed:
    """Publish and wait for the broker's verdict: 'ack', 'nack' or 'timeout'.

    With pika.Connection, basic_publish returns nothing and confirmations arrive
    later in a callback; this helper turns the callback into a return value."""

    def __init__(self, ch):
        self.ch = ch
        self.events = {}   # delivery tag -> threading.Event
        self.verdict = {}  # delivery tag -> "ack" / "nack"
        self.returned = []  # (reply_code, reply_text) of messages the broker returned
        self.lock = threading.Lock()
        ch.confirm_delivery(self._on_confirm)
        ch.add_on_return_callback(
            lambda c, m, p, b: self.returned.append((m.reply_code, m.reply_text)))

    def _on_confirm(self, frame):
        method = frame.method
        kind = "ack" if isinstance(method, pika.spec.Basic.Ack) else "nack"
        with self.lock:
            if method.multiple:  # one frame may confirm every tag up to delivery_tag
                tags = [t for t in self.events if t <= method.delivery_tag]
            else:
                tags = [method.delivery_tag]
            for tag in tags:
                self.verdict[tag] = kind
                if tag in self.events:
                    self.events[tag].set()

    def publish(self, exchange, routing_key, body, properties=None, mandatory=False, timeout=5):
        tag_box, event = [], threading.Event()

        def on_publish(tag):  # called on the connection thread with the message's tag
            with self.lock:
                self.events[tag] = event
            tag_box.append(tag)

        self.ch.basic_publish(exchange, routing_key, body, properties, mandatory,
                              on_publish=on_publish)
        if not event.wait(timeout):
            return "timeout"
        verdict = self.verdict.pop(tag_box[0])
        del self.events[tag_box[0]]
        return verdict


publisher = Confirmed(channel)
```

- `confirm_delivery(callback)` включает на канале режим подтверждений: каждой публикации присваивается порядковый номер (`delivery tag`), а брокер присылает `ack` или `nack` с этим номером. Один ответ может покрывать сразу несколько публикаций (`multiple=True`).
- `publish` публикует сообщение, ждёт ответа и возвращает `"ack"`, `"nack"` или `"timeout"`.
- `publisher.returned` накапливает сообщения, которые брокер вернул по флагу `mandatory`.

## Publisher confirms

После включения режима брокер подтверждает каждую публикацию: `ack` — «принял» (для persistent-сообщения в durable-очереди — записал на диск), `nack` — «не смог».

`confirm.py`:

```python
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("reliable", durable=True)
started = time.perf_counter()
verdict = publisher.publish("", "reliable", b"order-1",
                            pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent))
print("confirmed publish:", verdict, "| ms:", round((time.perf_counter() - started) * 1000, 1))
print("queue holds:", channel.queue_declare("reliable", passive=True).method.message_count)
channel.queue_delete("reliable")
```

```text
confirmed publish: ack | ms: 9.3
queue holds: 1
```

Разбор:

- Издатель получил `ack` и после этого сообщение действительно лежит в очереди (`queue holds: 1`).
- Время подтверждения зависит от машины и Docker; для persistent-сообщения брокер ждёт записи на диск, поэтому это самый долгий этап публикации.
- `ack` означает «брокер взял на себя ответственность», а **не** «потребитель обработал».

Подтверждение может быть и отрицательным. `nack.py`: очередь вмещает одно сообщение и отвергает лишние (`x-overflow: reject-publish`, подробнее — в [продвинутой теории](../03-queues-and-delivery/advanced.ru.md)).

```python
from rabbit_utils import channel, publisher

channel.queue_delete("tiny")
channel.queue_declare("tiny", durable=True,
                      arguments={"x-max-length": 1, "x-overflow": "reject-publish"})
for n in (1, 2):
    print(f"publish {n}:", publisher.publish("", "tiny", f"order-{n}".encode()))
channel.queue_delete("tiny")
```

```text
publish 1: ack
publish 2: nack
```

Второй заказ не поместился, и брокер сообщил об этом `nack`. Получив `nack`, издатель должен повторить публикацию позже или сообщить об ошибке: брокер сообщение **не принял**.

## Mandatory и Basic.Return

Если для сообщения нет подходящей очереди (обменник без привязок, нет такой очереди для ключа), брокер по умолчанию молча его отбрасывает **и всё равно подтверждает** публикацию: сообщение корректно обработано, просто маршрута для него нет. Флаг `mandatory=True` меняет это: брокер сначала вернёт сообщение издателю (`Basic.Return`, код 312 `NO_ROUTE`), а потом всё равно пришлёт `ack`.

`mandatory.py`:

```python
from rabbit_utils import channel, publisher

channel.exchange_declare("status", "direct")  # no queue is bound to it

verdict = publisher.publish("status", "paid", b"order-1", mandatory=True)
print("mandatory:      ", verdict, publisher.returned)
publisher.returned.clear()

verdict = publisher.publish("status", "paid", b"order-1")
print("not mandatory:  ", verdict, publisher.returned)
channel.exchange_delete("status")
```

```text
mandatory:       ack [(312, 'NO_ROUTE')]
not mandatory:   ack []
```

Разбор:

- В обоих случаях издатель получил `ack`: **`ack` не доказывает, что сообщение попало в очередь.**
- Только с `mandatory=True` в `publisher.returned` появился возврат `(312, 'NO_ROUTE')`: так издатель узнаёт о потере маршрута.
- Если маршрутизация важна, используйте `mandatory` вместе с confirms и обработчик возвратов ([модуль 02](../02-exchanges-and-routing/basics.ru.md#что-делает-обменник)).

## Что гарантирует «минимум один раз»

Confirms у издателя и ack у потребителя вместе дают доставку **минимум один раз** (at-least-once): сообщение не потеряется, но может прийти дважды. Дубликат появляется, если издатель повторил публикацию, не дождавшись подтверждения (а брокер всё же её принял), или потребитель упал после работы, но до ack. Защита от дубликатов — идемпотентный потребитель ([продвинутая теория](advanced.ru.md#идемпотентный-потребитель)). Доставка «ровно один раз» на уровне брокера недостижима, она строится из «минимум один раз» и идемпотентности. Практическое правило: у каждого сообщения должен быть собственный идентификатор (например, номер заказа), по которому потребитель узнаёт уже обработанное и пропускает его.

## Цена подтверждений

Подтверждение нужно дождаться, и ожидание стоит времени. `cost.py` публикует 200 persistent-сообщений двумя способами: с ожиданием `ack` после каждого и без ожидания.

```python
import time

import pika

from rabbit_utils import channel, publisher

channel.queue_declare("bulk", durable=True)
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)

started = time.perf_counter()
for i in range(200):
    publisher.publish("", "bulk", b"order", persistent)  # wait for every confirmation
confirmed = time.perf_counter() - started

started = time.perf_counter()
for i in range(200):
    channel.basic_publish("", "bulk", b"order", persistent)  # fire and forget
time.sleep(0.5)
print(f"200 messages: one confirm each {confirmed * 1000:.0f} ms, no waiting (incl. 500 ms pause) "
      f"{(time.perf_counter() - started) * 1000:.0f} ms")
channel.queue_delete("bulk")
```

```text
200 messages: one confirm each 1955 ms, no waiting (incl. 500 ms pause) 739 ms
```

Разбор: ожидание подтверждения после каждого сообщения заметно медленнее, чем отправка потоком: в двух запусках разница составила от 3 до 7 раз (первый запуск: 4183 мс и 585 мс). Цифры зависят от машины и сильно колеблются, но порядок виден. Поэтому при большом потоке сообщений издатели не ждут каждое подтверждение по отдельности, а отправляют пачку и проверяют вердикты группой. Как — в [продвинутой теории](advanced.ru.md#пропускная-способность).

## Когда использовать

| Ситуация | Что включить |
|---|---|
| Заказ или платёж нельзя потерять | confirms + `mandatory` + durable + persistent + ack после работы |
| Допустима потеря (метрики, прогресс) | достаточно обычной публикации |
| Ошибка маршрутизации критична | `mandatory` и обработчик возвратов |
| Нужна высокая скорость публикации | confirms пачками, а не по одному ([продвинутая теория](advanced.ru.md)) |
| Публикация и запись в БД должны быть атомарны | outbox (см. [рецепт](../../recipes/outbox/overview.ru.md)) |

| Критерий | RabbitMQ: confirms | [Kafka](../../../kafka/modules/02-producers/basics.ru.md): `acks=all` | Транзакция в БД |
|---|---|---|---|
| Подтверждение записи | `ack` по каждой публикации | подтверждение от реплик (`acks`) | `COMMIT` |
| Ответ при невозможности принять | `nack` | ошибка в обратном вызове | ошибка |
| Что подтверждается | принято брокером (и записано, если persistent) | записано на нужные реплики | записано |
| Контроль маршрута | `mandatory` | не нужен (одна тема) | не нужен |
| Дубликаты при повторе | возможны | возможны (без идемпотентного производителя) | зависит от ключей |

## Попробуйте сами

<details>
<summary>1. Опубликуйте с <code>mandatory=True</code> в обменник по умолчанию с ключом несуществующей очереди. Что вернётся?</summary>

То же, что и в примере: `ack` и возврат `(312, 'NO_ROUTE')` — обменник по умолчанию не нашёл очередь с таким именем.

</details>

<details>
<summary>2. Опубликуйте в несуществующий обменник. Какой вердикт получит издатель?</summary>

Никакого: `ack` не придёт, помощник вернёт `timeout` через 5 секунд, а канал будет закрыт брокером (`404 NOT_FOUND`, в проверочном запуске `channel.is_open` стал `False`). Ошибка маршрутизации к **несуществующему обменнику** приводит к закрытию канала, а не к возврату.

</details>

<details>
<summary>3. Что, если после <code>ack</code> брокер сразу перезапустят, а сообщение было transient в durable-очереди?</summary>

Сообщение пропадёт, хотя издатель получил `ack`: подтверждение значит «принято», а transient-сообщение после перезапуска не восстанавливается ([модуль 03](../03-queues-and-delivery/basics.ru.md#durable-и-persistent)). Для сохранности нужны durable-очередь, `delivery_mode=2` и confirms вместе.

</details>

## Типичные ошибки новичков

- ❌ Считать `basic_publish` без confirms надёжным → ✅ включить confirms.
- ❌ Считать `ack` подтверждением маршрута → ✅ `mandatory`.
- ❌ Persistent-сообщение в не-durable очереди (на 4.4 такую очередь не создать, если она не exclusive) → ✅ durable + persistent.
- ❌ Подтверждать потребителю до работы → ✅ после.
- ❌ Считать доставку «ровно один раз» → ✅ «минимум один раз» и идемпотентность.
- ❌ Игнорировать `nack` → ✅ повторить публикацию позже или сообщить об ошибке.

## Итоги

- Надёжность — цепочка: издатель → брокер → очередь → диск → потребитель; защищать нужно каждое звено.
- Publisher confirms сообщают издателю `ack` (принято) или `nack` (не принято); без них издатель не знает судьбу сообщения.
- `ack` не означает, что сообщение попало в очередь: если маршрута нет, брокер всё равно подтверждает; чтобы узнать о потере, нужен `mandatory`.
- Публикация в несуществующий обменник закрывает канал, а не возвращает ошибку в вердикте.
- Confirms и ack потребителя вместе дают «минимум один раз»; дубликаты гасит идемпотентный потребитель.

**Дальше:** что делать с сообщением, которое потребитель не смог обработать, — повторять бесконечно нельзя, терять тоже. Для этого очереди «мёртвых» сообщений и отложенные повторы: [модуль 06 · Dead-lettering и повторы](../06-dead-lettering-and-retries/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — пропускная способность, nack, транзакции, идемпотентность
- Раньше: [04 · Шаблоны обмена сообщениями](../04-messaging-patterns/basics.ru.md), [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md)
- Следующий модуль: [06 · Dead-lettering и повторы](../06-dead-lettering-and-retries/basics.ru.md)
- Аналог: [Kafka: производители](../../../kafka/modules/02-producers/basics.ru.md)

## Источники

- [Consumer Acknowledgements and Publisher Confirms](https://www.rabbitmq.com/docs/confirms)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
- [Publishers](https://www.rabbitmq.com/docs/publishers)
