---
title: "Потоковая обработка: базовая теория"
lang: ru
track: kafka
kind: module
doc: basics
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1 (Kafka Streams 4.3.1); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Потоковая обработка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md), [04 · Темы и хранение](../04-topics-and-retention/basics.ru.md), [05 · Семантика доставки](../05-delivery-semantics/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Заказы лежат в теме `orders`. Магазину нужны не только сами записи, но и производные данные: список крупных заказов для проверки, число заказов у каждого покупателя, сумма продаж за час. Можно выгружать всё в базу и считать запросами, а можно считать **на лету**, пока записи идут: это **потоковая обработка** (stream processing) — чтение тем, преобразование записей и запись результата в другие темы.

Модуль отвечает на вопросы:

1. **Чем обработка без состояния отличается от обработки с состоянием** и почему второе труднее?
2. **Что такое поток и таблица** и как они связаны через тему?
3. **Куда деть состояние**, чтобы оно пережило перезапуск, и как это делает Kafka Streams?

В [модуле 03](../03-consumers-and-groups/basics.ru.md) потребитель читает тему и фиксирует позицию, в [модуле 04](../04-topics-and-retention/basics.ru.md) тема со сжатием хранит последнее значение каждого ключа. Эти два механизма — основа потоковой обработки. После модуля вы сможете написать простой обработчик, объяснить, почему счётчик теряется при перезапуске и как его восстановить, и понимать, что делает библиотека Kafka Streams.

## Поток и таблица

**Поток** (stream) — последовательность событий: каждая запись — новое событие («заказ ann на 40»). **Таблица** (table) — состояние на сейчас: по одному значению на ключ («у ann 2 заказа»). Эти две идеи связаны: таблица — результат свёртки потока (каждое событие обновляет значение своего ключа), а изменения таблицы, записанные в тему, снова образуют поток.

Аналогия — банковский счёт. Список операций — поток, остаток — таблица. Остаток можно получить, сложив все операции, а каждое изменение остатка можно записать в журнал.

```mermaid
flowchart LR
    S[Поток orders<br/>ann, bob, ann] -->|без состояния:<br/>фильтр, преобразование| S2[Поток big-orders]
    S -->|с состоянием:<br/>счётчик по ключу| T[(Таблица:<br/>ann = 2, bob = 1)]
    T -->|каждое изменение| L[Тема-журнал изменений<br/>со сжатием]
    L -->|при перезапуске| T
```

- **Без состояния** (stateless): каждая запись обрабатывается сама по себе — фильтр, преобразование, обогащение. Экземпляров обработчика можно запустить столько, сколько партиций ([модуль 03](../03-consumers-and-groups/basics.ru.md)).
- **С состоянием** (stateful): результат зависит от прошлых записей — счётчик, сумма, соединение двух потоков. Состояние нужно где-то хранить.

## Подготовка

Нужен брокер из [модуля 01](../01-kafka-basics/basics.ru.md#подготовка) и `confluent-kafka`. Помощники — файл `stream_utils.py`:

```python
import json
import time

from confluent_kafka import Consumer, OFFSET_BEGINNING, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, config=None):
    """Delete the topic if it exists and create it again with one partition."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, 1, 1, config=config or {})])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def produce(topic, records):
    """Write (key, value[, timestamp_ms]) tuples; values are JSON."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for key, value, *timestamp in records:
        producer.produce(topic, key=key, value=json.dumps(value),
                         **({"timestamp": timestamp[0]} if timestamp else {}))
    producer.flush()


def read_all(topic):
    """Read the single partition from the start to its current end: [(key, value, timestamp_ms), ...]."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader", "enable.auto.commit": False})
    partition = TopicPartition(topic, 0, OFFSET_BEGINNING)
    consumer.assign([partition])
    end = consumer.get_watermark_offsets(partition, timeout=10)[1]
    result = []
    position = 0
    while position < end:
        msg = consumer.poll(1.0)
        if msg is None or msg.error():
            continue
        position = msg.offset() + 1
        value = json.loads(msg.value()) if msg.value() is not None else None
        result.append((msg.key().decode(), value, msg.timestamp()[1]))
    consumer.close()
    return result
```

- `fresh_topic` пересоздаёт пустую тему из одной партиции (с настройками, если они заданы).
- `produce` пишет кортежи «ключ, значение» (при необходимости с временем записи), значения — JSON.
- `read_all` читает единственную партицию с начала и до конца на момент вызова: так вывод примеров воспроизводим. Настоящий обработчик подписывается группой и работает бесконечно.

## Обработка без состояния

Выберем из заказов крупные (от 500) и пометим их.

`stateless.py`:

```python
from stream_utils import fresh_topic, produce, read_all

for topic in ("orders", "big-orders"):
    fresh_topic(topic)
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])

# Stateless step: each record is judged on its own, nothing is remembered between records
big = [(key, {**value, "flag": "big"}) for key, value, _ in read_all("orders") if value["total"] >= 500]
produce("big-orders", big)
for key, value, _ in read_all("big-orders"):
    print(key, value)
```

```text
bob {'total': 900, 'flag': 'big'}
ann {'total': 700, 'flag': 'big'}
```

В тему `big-orders` попали два из трёх заказов; заказ `ann` на 40 отфильтрован. Для решения о записи хватило самой записи: ничего не нужно помнить.

## Состояние

Теперь посчитаем число заказов у каждого покупателя. Обработчик останавливается после двух записей и запускается заново (новый процесс): смещения первых двух уже зафиксированы, а счётчик жил в памяти.

`stateful.py`:

```python
from stream_utils import fresh_topic, produce, read_all

fresh_topic("orders")
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])


def count_orders(records, state):
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
    return state


records = read_all("orders")
print("before restart:", count_orders(records[:2], {}))
# A new process: offsets of the first two records were committed, memory is empty
print("after restart: ", count_orders(records[2:], {}))
print("correct:       ", count_orders(records, {}))
```

```text
before restart: {'ann': 1, 'bob': 1}
after restart:  {'ann': 1}
correct:        {'ann': 2, 'bob': 1}
```

После перезапуска у `ann` получилось 1 вместо 2: новая запись `ann` прибавилась к нулю, потому что счётчик не пережил перезапуск, а читать прошлые записи заново не нужно — позиция уже зафиксирована. Есть два решения: пересчитывать всё с начала темы (долго и невозможно, если старые записи уже удалены по сроку хранения) или **сохранять состояние вместе с позицией**.

## Состояние в теме: журнал изменений

Состояние можно хранить в самой Kafka. Каждое изменение счётчика записывается в тему-**журнал изменений** (changelog) с ключом покупателя. Тема настроена на **сжатие** ([модуль 04](../04-topics-and-retention/basics.ru.md)): Kafka оставляет последнее значение каждого ключа, и журнал не растёт с числом записей. При запуске обработчик читает журнал и восстанавливает состояние: побеждает последнее значение ключа.

`changelog.py`:

```python
from confluent_kafka import Producer

from stream_utils import BOOTSTRAP, fresh_topic, produce, read_all

fresh_topic("orders")
fresh_topic("order-counts", config={"cleanup.policy": "compact"})  # the changelog of the state
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])


def restore():
    """Rebuild the state from the changelog: the last value of each key wins."""
    return {key: value for key, value, _ in read_all("order-counts")}


def process(records, state):
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
        producer.produce("order-counts", key=key, value=str(state[key]))  # every change is logged
    producer.flush()
    return state


records = read_all("orders")
print("before restart:", process(records[:2], {}))
state = restore()  # a new process starts from the changelog
print("restored:      ", state)
print("after restart: ", process(records[2:], state))
```

```text
before restart: {'ann': 1, 'bob': 1}
restored:       {'ann': 1, 'bob': 1}
after restart:  {'ann': 2, 'bob': 1}
```

Теперь после перезапуска результат верный: `ann` = 2. Журнал `order-counts` — это таблица счётчиков, записанная как поток изменений: здесь и видна связь потока и таблицы. Подвох: в этом упрощённом коде запись в журнал и фиксация позиции — разные действия, и сбой между ними даст повторную или потерянную обработку. Строгие гарантии даёт связка с транзакциями ([модуль 05](../05-delivery-semantics/basics.ru.md), [рецепт exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)); в Kafka Streams эта логика встроена.

## Kafka Streams

**Kafka Streams** — Java-библиотека потоковой обработки, а не отдельный кластер: приложение само читает и пишет темы и подключается к брокерам как обычный клиент. Библиотека делает то, что мы собрали вручную: хранит состояние локально (в RocksDB — встроенной базе «ключ — значение»), записывает каждое его изменение в тему-журнал со сжатием, а при перезапуске или переезде на другой экземпляр восстанавливает состояние из журнала. Масштабируется как группа потребителей: экземпляры делят партиции ([модуль 03](../03-consumers-and-groups/basics.ru.md)).

В дистрибутив входит демонстрация WordCount: считает слова во входной теме. Образ `apache/kafka` построен на Alpine без библиотеки `libstdc++`, и RocksDB падает с `UnsatisfiedLinkError`, поэтому её нужно добавить в одноразовый контейнер брокера (для своих образов на Alpine добавляйте явно). Команды (контейнер брокера — `kafka`):

```bash
docker exec -u root kafka apk add --no-cache libstdc++
export MSYS_NO_PATHCONV=1
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --create --topic streams-plaintext-input --partitions 1
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --create --topic streams-wordcount-output --partitions 1
printf 'to be or not to be\nkafka streams keeps state\nto keep state\n' | docker exec -i kafka /opt/kafka/bin/kafka-console-producer.sh --bootstrap-server localhost:9092 --topic streams-plaintext-input
docker exec -d kafka sh -c "timeout 40 /opt/kafka/bin/kafka-run-class.sh org.apache.kafka.streams.examples.wordcount.WordCountDemo"
sleep 25
docker exec kafka /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic streams-wordcount-output --from-beginning \
  --formatter-property print.key=true \
  --formatter-property value.deserializer=org.apache.kafka.common.serialization.LongDeserializer --timeout-ms 8000
```

```text
to	1
be	1
or	1
not	1
to	2
be	2
kafka	1
streams	1
keeps	1
state	1
to	3
keep	1
state	2
```

Разбор:

- Входная тема содержит три строки, демонстрация разбивает их на слова и считает.
- Выход — **поток изменений таблицы**: ключ — слово, значение — текущий счётчик. Слово `to` прошло путь 1, 2, 3: каждое новое вхождение даёт новую запись.
- Из-за внутренней буферизации и интервала фиксации промежуточные значения иногда схлопываются: в выводе может не быть каких-то из них.
- Приложение создало служебные темы. Команда `kafka-topics.sh --list` показывает, среди прочих, `streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog` — журнал изменений с `cleanup.policy=compact` (тот же приём, что в `changelog.py`) — и `…-repartition` — тему для перераспределения записей по ключу.

## Когда использовать

| Сценарий | Подходит ли потоковая обработка |
|---|---|
| Фильтровать, обогащать, маршрутизировать записи темы | да, достаточно потребителя и производителя |
| Счётчики, суммы, соединения по ключу в реальном времени | да: Kafka Streams, ksqlDB, Flink |
| Агрегаты по временным окнам (за час, за день) | да, см. [продвинутую теорию](advanced.ru.md) |
| Сложная аналитика по всей истории, произвольные запросы | нет: загрузите данные в аналитическую базу, например [ClickHouse](../../../clickhouse/overview.ru.md) |
| Однократная загрузка и выгрузка данных | нет: [Kafka Connect](../08-kafka-connect/basics.ru.md) |

| Критерий | Свой потребитель | Kafka Streams | ksqlDB | Flink |
|---|---|---|---|---|
| Как пишется | код на любом языке | библиотека Java/JVM | SQL-подобные запросы | код (Java, Python, SQL) |
| Отдельный кластер | нет | нет, приложение само | да, сервер ksqlDB | да |
| Состояние и восстановление | реализуете сами | встроено | встроено | встроено |
| Масштабирование | группа потребителей | группа экземпляров приложения | кластер серверов | кластер задач |

Таблица сравнения даёт ориентиры по документации продуктов: перед выбором сверьте актуальные возможности и лицензии.

## Попробуйте сами

<details>
<summary>1. Измените <code>stateless.py</code> так, чтобы в <code>big-orders</code> попадали заказы от 100. Сколько будет записей?</summary>

Две: заказ на 40 меньше порога 100 и отфильтровывается, остаются заказы на 900 (`bob`) и на 700 (`ann`). Порог 100 ничего не меняет в результате, потому что в данных нет заказов между 100 и 500.

</details>

<details>
<summary>2. Что произойдёт, если в <code>changelog.py</code> не включить сжатие (<code>cleanup.policy=delete</code>)?</summary>

Результат восстановления тот же: читаются все записи журнала, побеждает последняя. Но журнал будет расти с каждым изменением, а не хранить по одному значению ключа; по сроку хранения старые записи могут исчезнуть вместе со значениями редко обновляемых ключей, и состояние восстановится неполным. Сжатие нужно именно для этого.

</details>

<details>
<summary>3. Почему между экземплярами Kafka Streams нельзя делить счётчик одного ключа?</summary>

Все записи одного ключа попадают в одну партицию, а партиция принадлежит одному экземпляру группы ([модуль 03](../03-consumers-and-groups/basics.ru.md)). Поэтому счётчик ключа живёт в одном месте, и состояние делится между экземплярами по партициям.

</details>

## Типичные ошибки новичков

- ❌ Хранить состояние только в памяти процесса → ✅ записывать изменения в тему-журнал со сжатием.
- ❌ Считать, что перезапуск обработчика безопасен без восстановления состояния → ✅ при запуске восстановить его из журнала.
- ❌ Обрабатывать записи одного ключа в разных партициях → ✅ ключ определяет партицию, агрегаты по ключу считаются в одной.
- ❌ Брать Kafka Streams для разовой выгрузки → ✅ для переноса данных есть Connect.
- ❌ Ждать строгих гарантий от пары «записал в журнал, зафиксировал позицию» → ✅ использовать транзакции и Kafka Streams.
- ❌ Запускать демонстрацию Streams в образе на Alpine без `libstdc++` → ✅ добавить библиотеку или взять образ на glibc.

## Итоги

- Потоковая обработка читает темы, преобразует записи и пишет результат в другие темы.
- Обработка без состояния оценивает каждую запись отдельно; с состоянием — зависит от прошлых записей и требует хранить состояние.
- Поток — события, таблица — последнее значение по ключу; изменения таблицы снова образуют поток.
- Состояние переживает перезапуск, если каждое его изменение записано в тему-журнал со сжатием и восстанавливается из неё.
- Kafka Streams делает это автоматически: локальное хранилище, журнал изменений, восстановление, масштабирование по партициям.
- Для строгих гарантий нужны транзакции ([модуль 05](../05-delivery-semantics/basics.ru.md)).

**Дальше:** состояние можно восстановить, но как считать суммы «за последний час» и что делать с записями, которые пришли с опозданием? Окна и опоздавшие события — в [продвинутой теории](advanced.ru.md). А как Kafka хранит журнал и реплики на диске и откуда берётся её скорость — в [модуле 13 · Внутреннее устройство](../13-internals/overview.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — окна, опоздавшие события, внутренние темы
- Раньше: [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md), [04 · Темы и хранение](../04-topics-and-retention/basics.ru.md), [05 · Семантика доставки](../05-delivery-semantics/basics.ru.md)
- Следующий модуль: [13 · Внутреннее устройство](../13-internals/overview.ru.md)
- Рецепт: [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)

## Источники

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
