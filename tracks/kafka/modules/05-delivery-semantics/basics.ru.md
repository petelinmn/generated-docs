---
title: "Семантика доставки: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 05-delivery-semantics
part: 2
tags: [kafka, delivery-semantics, at-least-once, exactly-once, transactions, idempotence]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Семантика доставки: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [02 · Производители](../02-producers/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Сервисы падают, сеть обрывается, брокер перезапускается. Между «заказ записан в Kafka» и «письмо клиенту отправлено» всегда есть моменты, когда сбой оставляет систему в неопределённом состоянии: письмо ушло, а позиция не сохранена; позиция сохранена, а письмо не ушло. В модулях [02](../02-producers/basics.ru.md#подтверждения-брокера-acks) и [03](../03-consumers-and-groups/basics.ru.md#что-будет-без-фиксации) уже встречались две половины этой задачи: подтверждения записи и фиксация позиции чтения. Здесь они сводятся вместе. Вопросы такие:

1. **Что гарантирует система при сбое:** запись может потеряться, может прийти дважды, или ни то ни другое?
2. **Как выбрать нужную гарантию** для конкретного сервиса?
3. **Что даёт «ровно один раз»** и где у этой гарантии граница?

После модуля вы сможете выбрать порядок «обработка и фиксация», объяснить, чем транзакции Kafka отличаются от идемпотентного производителя, и прочитать транзакционную тему так, чтобы не увидеть отменённые записи.

## Три семантики доставки

Рассмотрим сервис рассылки: он читает заказы и отправляет письма. Две операции — «отправить письмо» и «зафиксировать позицию» — нельзя выполнить как одно неделимое действие, а процесс может упасть между ними. От порядка этих двух шагов зависит, что случится при сбое:

```mermaid
flowchart TB
    subgraph A[Сначала фиксация]
        A1[прочитать запись] --> A2[зафиксировать позицию] --> A3[отправить письмо]
        A2 -. падение .-> AX[запись потеряна: позиция уже сдвинута]
    end
    subgraph B[Сначала работа]
        B1[прочитать запись] --> B2[отправить письмо] --> B3[зафиксировать позицию]
        B2 -. падение .-> BX[письмо дойдёт дважды: позиция не сдвинута]
    end
```

| Семантика | Смысл | Как получить |
|---|---|---|
| не более одного раза (at-most-once) | запись не дублируется, но может потеряться | зафиксировать позицию **до** обработки |
| минимум один раз (at-least-once) | запись не теряется, но может прийти повторно | зафиксировать позицию **после** обработки |
| ровно один раз (exactly-once) | эффект один, без потерь и дублей | идемпотентный производитель + транзакции |

## Подготовка

Нужны брокер и файл `kafka_utils.py` из модулей [02](../02-producers/basics.ru.md#подготовка) и [03](../03-consumers-and-groups/basics.ru.md#подготовка). Замените в нём строку `from confluent_kafka import Consumer, Producer` на следующую и допишите в конец файла новые функции:

```python
from confluent_kafka import Consumer, Producer, TopicPartition


def fill_one(topic, values):
    """Write the values to partition 0 of the topic, in order."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for value in values:
        producer.produce(topic, value=value.encode(), partition=0)
    producer.flush()


def read_topic(topic, isolation="read_uncommitted", idle_seconds=3):
    """Read partition 0 from the beginning: [(offset, value)]. Stops after `idle_seconds` of silence."""
    reader = Consumer({
        "bootstrap.servers": BOOTSTRAP,
        "group.id": "reader",
        "enable.auto.commit": False,
        "isolation.level": isolation,
    })
    reader.assign([TopicPartition(topic, 0, 0)])
    records, idle = [], 0
    while idle < idle_seconds:
        msg = reader.poll(1.0)
        if msg is None:
            idle += 1
        elif not msg.error():
            idle = 0
            records.append((msg.offset(), msg.value().decode()))
    reader.close()
    return records


def end_offsets(topic):
    """Return (low, high) of partition 0."""
    probe = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "probe"})
    try:
        return probe.get_watermark_offsets(TopicPartition(topic, 0), timeout=10)
    finally:
        probe.close()
```

- `fill_one` записывает значения в партицию 0 по порядку: тема из одной партиции делает опыты детерминированными.
- `read_topic` читает партицию с начала без групп и останавливается, когда новых записей нет `idle_seconds` секунд. Параметр `isolation` пригодится в разделе про транзакции.
- `end_offsets` возвращает границы журнала `(low, high)` ([модуль 01](../01-kafka-basics/basics.ru.md#где-закладка-каждой-группы)).

## Потеря и дубли на деле

Симулируем сбой сервиса рассылки на записи `m2`: процесс «падает» один раз, затем перезапускается и продолжает с сохранённой позиции. Функция `run` умеет работать в двух порядках.

`crash.py`:

```python
from kafka_utils import fill_one, fresh_topic, make_consumer


class Crash(Exception):
    """Simulated process crash."""


def run(group, topic, commit_first, crash_on):
    """Process records until the topic is exhausted; crash once at `crash_on`. Returns what was 'sent'."""
    sent = []
    crashed = False
    consumer = make_consumer(group)
    consumer.subscribe([topic])
    idle = 0
    while idle < 6:
        msg = consumer.poll(1.0)
        if msg is None or msg.error():
            idle += 1
            continue
        idle = 0
        value = msg.value().decode()
        try:
            if commit_first:
                consumer.commit(message=msg, asynchronous=False)  # mark as done...
                if value == crash_on and not crashed:
                    crashed = True
                    raise Crash(value)  # ...then die before doing the work
                sent.append(value)
            else:
                sent.append(value)  # do the work (send the email)...
                if value == crash_on and not crashed:
                    crashed = True
                    raise Crash(value)  # ...then die before the commit
                consumer.commit(message=msg, asynchronous=False)
        except Crash:
            consumer.close()  # the process is gone; the group keeps the last commit
            consumer = make_consumer(group)  # the service is restarted
            consumer.subscribe([topic])
    consumer.close()
    return sent


for name, commit_first in [("at-most-once  (commit, then work)", True), ("at-least-once (work, then commit)", False)]:
    topic = "mails-" + ("most" if commit_first else "least")
    fresh_topic(topic, partitions=1)
    fill_one(topic, ["m0", "m1", "m2", "m3", "m4"])
    sent = run("mailer-" + topic, topic, commit_first, crash_on="m2")
    print(f"{name}: sent {sent}")
```

```text
at-most-once  (commit, then work): sent ['m0', 'm1', 'm3', 'm4']
at-least-once (work, then commit): sent ['m0', 'm1', 'm2', 'm2', 'm3', 'm4']
```

Разбор:

- **Сначала фиксация (at-most-once):** позиция сдвинута за `m2` до того, как письмо отправлено. Сервис падает, перезапускается, продолжает с `m3`, а письмо по `m2` **так и не ушло**. Запись потеряна.
- **Сначала работа (at-least-once):** письмо по `m2` отправлено, но позиция не сохранена. После перезапуска сервис читает `m2` снова, и клиент получает **два письма**. Запись продублирована, зато не потеряна.

Для заказов, платежей и любых данных, которые нельзя терять, обычно выбирают «минимум один раз» и делают обработчик **идемпотентным**: повторная обработка записи не меняет результат (например, письмо с номером заказа не отправляется, если уже отправлено). «Не более одного раза» годится, когда потеря допустима, а дубль вреднее: показания датчиков, где важна свежесть, а не полнота.

## Идемпотентный производитель — первая ступень

Дубли возникают и при записи: производитель не получил подтверждение, отправил запись ещё раз, а первая на самом деле дошла ([модуль 02](../02-producers/basics.ru.md#ошибки)). Настройка `enable.idempotence=true` защищает от этого: брокер замечает повтор записи одного производителя в одну партицию и не пишет её второй раз. Подробности устройства — в [продвинутой теории модуля 02](../02-producers/advanced.ru.md#идемпотентный-производитель).

Но идемпотентность имеет границы: она не делает атомарной запись в **несколько** партиций или тем и не связывает запись с фиксацией позиции потребителя. Для этого нужны транзакции.

## Транзакции производителя

**Транзакция** группирует записи в несколько партиций и тем так, что потребители увидят все записи или ни одной. Производителю для этого задают стабильное имя `transactional.id`: по нему брокер узнаёт один и тот же логический сервис после перезапуска.

`txn.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, end_offsets, fresh_topic, read_topic

fresh_topic("tx", partitions=1)
producer = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "orders-tx-1"})
producer.init_transactions()

producer.begin_transaction()
producer.produce("tx", value=b"committed-0", partition=0)
producer.produce("tx", value=b"committed-1", partition=0)
producer.commit_transaction()

producer.begin_transaction()
producer.produce("tx", value=b"aborted-0", partition=0)
producer.produce("tx", value=b"aborted-1", partition=0)
producer.flush()  # make sure the records reach the broker before aborting
producer.abort_transaction()

producer.begin_transaction()
producer.produce("tx", value=b"committed-2", partition=0)
producer.commit_transaction()

print("(low, high):     ", end_offsets("tx"))
print("read_committed:  ", read_topic("tx", "read_committed"))
print("read_uncommitted:", read_topic("tx", "read_uncommitted"))
```

```text
(low, high):      (0, 8)
read_committed:   [(0, 'committed-0'), (1, 'committed-1'), (6, 'committed-2')]
read_uncommitted: [(0, 'committed-0'), (1, 'committed-1'), (3, 'aborted-0'), (4, 'aborted-1'), (6, 'committed-2')]
```

Разбор:

- `init_transactions()` вызывают один раз после создания производителя. Дальше повторяется цикл: `begin_transaction()` → `produce(...)` → `commit_transaction()` (записи становятся видны) или `abort_transaction()` (записи отменяются).
- Опыт содержит три транзакции: подтверждённую с двумя записями, отменённую с двумя и подтверждённую с одной.
- **`isolation.level=read_committed`** показывает только записи подтверждённых транзакций: отменённые `aborted-*` скрыты. Читатель с **`read_uncommitted`** (это значение по умолчанию) видит и отменённые.
- **Метки транзакций занимают смещения.** Когда транзакция завершается, брокер дописывает в партицию служебную **метку** (marker): «подтверждена» или «отменена». Здесь записи первой транзакции — смещения 0 и 1, её метка — 2, отменённые записи — 3 и 4, метка отмены — 5, запись `committed-2` — 6, её метка — 7. Поэтому `high` равен 8: пять записей и три метки, а в списках читателя смещения идут с пропусками (2, 5, 7 — метки). Клиент метки не показывает.
- `flush()` перед `abort_transaction()` нужен только в этом опыте: он гарантирует, что отменяемые записи дошли до брокера, и `read_uncommitted` их покажет. В обычном коде перед отменой `flush()` не нужен.

## Открытая транзакция

Пока транзакция не завершена, читатель `read_committed` не видит её записей. Хуже того, он **не видит и более поздних записей других транзакций**: читатель не уходит дальше самой старой открытой транзакции.

`txn_block.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, read_topic

fresh_topic("tx-block", partitions=1)
slow = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "slow-writer"})
fast = Producer({"bootstrap.servers": BOOTSTRAP, "transactional.id": "fast-writer"})
slow.init_transactions()
fast.init_transactions()

slow.begin_transaction()
slow.produce("tx-block", value=b"slow-record", partition=0)
slow.flush()  # the slow transaction stays open

fast.begin_transaction()
fast.produce("tx-block", value=b"fast-record", partition=0)
fast.commit_transaction()  # a different transaction, fully committed

print("slow open, read_committed:", [v for _, v in read_topic("tx-block", "read_committed")])

slow.commit_transaction()
print("slow committed, read_committed:", [v for _, v in read_topic("tx-block", "read_committed")])
```

```text
slow open, read_committed: []
slow committed, read_committed: ['slow-record', 'fast-record']
```

Запись `fast-record` подтверждена, но пока открыта транзакция `slow`, `read_committed`-читатель её не получает: порядок записей в партиции фиксирован, и пропустить открытую транзакцию вперёд нельзя. После `commit_transaction()` у `slow` читатель получает обе записи в порядке смещений. Вывод для практики: **транзакции должны быть короткими**. Забытая или зависшая открытая транзакция останавливает всех `read_committed`-читателей партиции (до `transaction.timeout.ms`, после чего брокер сам отменяет транзакцию).

## Что такое «ровно один раз» и где её граница

«Ровно один раз» в Kafka означает атомарный цикл **чтение из Kafka → обработка → запись в Kafka**: результат записи и фиксация позиции чтения подтверждаются одной транзакцией. Либо сдвинулась позиция и появились результаты, либо не произошло ни того ни другого. Этот цикл подробно разобран в [продвинутой теории](advanced.ru.md).

Граница: гарантия действует **внутри Kafka**. Письмо клиенту, запрос к платёжной системе, запись в базу данных не участвуют в транзакции Kafka и откатить их она не умеет. Для внешних эффектов остаются два приёма: идемпотентный обработчик (проверка «уже сделано?» по идентификатору заказа) и [паттерн outbox](../../recipes/outbox/overview.ru.md), который связывает запись в базу с публикацией события.

## Когда использовать

| Сервис | Семантика | Что делать |
|---|---|---|
| рассылка писем, платежи, обновление остатков | минимум один раз | фиксировать после обработки, обработчик идемпотентен |
| метрики, датчики, логи | не более одного раза или минимум один раз | автофиксация по умолчанию ([модуль 03](../03-consumers-and-groups/basics.ru.md#автоматическая-фиксация)) |
| конвейер «Kafka → преобразование → Kafka» (подсчёт, обогащение) | ровно один раз | транзакции, `read_committed` у читателей |
| запись в базу данных, внешние сервисы | минимум один раз + идемпотентность | outbox, уникальные ключи в базе |

**Транзакции не нужны, если** вы просто пишете в одну тему из одного места и дубли допустимы или убираются идемпотентностью. Они добавляют задержку и сложность: служебные метки, зависимость читателей от завершения транзакций.

**Сравнение с аналогами:**

| Критерий | Kafka: минимум один раз | Kafka: транзакции | [RabbitMQ](../../../rabbitmq/overview.ru.md): подтверждения | Транзакция в БД |
|---|---|---|---|---|
| Что подтверждается | фиксация позиции после работы | запись результатов и позиции атомарно | `ack` каждого сообщения | `COMMIT` изменений |
| Возможны дубли | да | нет, внутри Kafka | да, при повторной доставке | нет |
| Возможна потеря | нет | нет | нет при `ack` после обработки | нет |
| Охватывает внешние системы | нет | нет | нет | только эту БД |
| Цена | обработчик должен быть идемпотентным | задержка, короткие транзакции | то же, что у Kafka | блокировки |

## Попробуйте сами

<details>
<summary>1. В crash.py замените crash_on="m2" на "m0". Что изменится в обеих строках вывода?</summary>

Принцип тот же, но для первой записи: в варианте «сначала фиксация» потеряется `m0`, в варианте «сначала работа» `m0` будет отправлено дважды. Позиция сдвигается по одной записи, поэтому сбой на любой записи затрагивает именно её.

</details>

<details>
<summary>2. В txn.py замените `abort_transaction()` на `commit_transaction()`. Что покажет read_committed?</summary>

Все пять записей: `committed-0`, `committed-1`, `aborted-0`, `aborted-1`, `committed-2`. Название записи ничего не значит: видимость определяет итог транзакции.

</details>

<details>
<summary>3. Что произойдёт, если в txn_block.py не вызывать `slow.commit_transaction()`?</summary>

Читатель `read_committed` так и не увидит ни `slow-record`, ни `fast-record`, пока брокер не отменит зависшую транзакцию по `transaction.timeout.ms`. После отмены `slow-record` останется скрытым, а `fast-record` станет видимым.

</details>

<details>
<summary>4. Почему при `read_uncommitted` нельзя использовать темы с транзакциями «как есть»?</summary>

Читатель увидит записи отменённых транзакций и записи ещё не завершённых. Для потребителей транзакционных тем нужен `isolation.level=read_committed`.

</details>

## Типичные ошибки новичков

- ❌ Считать, что идемпотентность даёт «ровно один раз» везде → ✅ она защищает только повторы одного производителя внутри партиции.
- ❌ Читать транзакционную тему в `read_uncommitted` и видеть отменённое → ✅ задавать `isolation.level=read_committed`.
- ❌ Ожидать, что «ровно один раз» охватит письмо или запись в базу данных → ✅ гарантия действует только внутри Kafka; для внешних эффектов нужны идемпотентность и outbox.
- ❌ Удивляться пропускам в смещениях → ✅ метки транзакций занимают смещения.
- ❌ Держать транзакции открытыми долго → ✅ короткие транзакции: открытая останавливает `read_committed`-читателей.
- ❌ Не задавать стабильный `transactional.id` → ✅ после перезапуска брокер не сможет связать нового производителя со старым.

## Итоги

- Порядок «обработка → фиксация» даёт «минимум один раз» (дубли возможны), «фиксация → обработка» — «не более одного раза» (возможна потеря).
- Для данных, которые нельзя терять, выбирают «минимум один раз» и идемпотентный обработчик.
- Идемпотентный производитель убирает дубли повторов записи в одну партицию.
- Транзакции делают запись в несколько партиций и тем атомарной; читатели с `read_committed` не видят отменённое и незавершённое.
- Метки транзакций занимают смещения, а открытая транзакция задерживает чтение `read_committed`.
- «Ровно один раз» действует в цикле Kafka → Kafka; внешние эффекты требуют идемпотентности или outbox.

**Дальше:** до сих пор значения записей были просто строками. [Модуль 06 · Схемы и сериализация](../06-schemas-and-serialization/overview.ru.md) показывает, как описывать структуру данных, чтобы производители и потребители договаривались о формате и могли его менять. Как собрать атомарный цикл чтение-обработка-запись и что такое «зомби»-производители — в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — чтение-обработка-запись, «зомби»
- Раньше: [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md), [02 · Производители](../02-producers/basics.ru.md)
- Следующий модуль: [06 · Схемы и сериализация](../06-schemas-and-serialization/overview.ru.md)
- Аналог в другом треке: [RabbitMQ: надёжность и идемпотентность](../../../rabbitmq/modules/05-reliability/advanced.ru.md)
- Рецепты: [конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md), [transactional outbox](../../recipes/outbox/overview.ru.md)

## Источники

- [Apache Kafka: Message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [Apache Kafka: Transactions](https://kafka.apache.org/documentation/#design_transactions)
- [Apache Kafka: Producer configs — transaction.timeout.ms](https://kafka.apache.org/documentation/#producerconfigs_transaction.timeout.ms)
- [confluent-kafka-python: Producer transactions](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#confluent_kafka.Producer.init_transactions)
