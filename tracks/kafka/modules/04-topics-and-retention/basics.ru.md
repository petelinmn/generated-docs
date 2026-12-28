---
title: "Темы, хранение и компактация: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 04-topics-and-retention
part: 1
tags: [kafka, topic, retention, log-compaction, segment, tombstone, partition]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Темы, хранение и компактация: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-kafka-basics/basics.ru.md#журнал-вместо-очереди) говорилось, что Kafka не удаляет записи при чтении и хранит их, «пока не истечёт срок хранения». Здесь разбирается, что это значит на практике. Интернет-магазин копит заказы каждый день, и вряд ли нужно держать их на диске вечно, но и удалять сразу тоже нельзя: новому сервису понадобится история. Нужно решить:

1. **Сколько хранить записи** и что именно удаляется по истечении срока.
2. **Как хранить только актуальное состояние**: последний адрес покупателя, а не все его прошлые адреса. Для этого есть компактация.
3. **Сколько партиций дать теме**, если потом это трудно менять.

После модуля вы сможете настроить срок хранения темы, выбрать между удалением и компактацией, найти запись по времени и осознанно выбрать число партиций.

## Что такое политика очистки

Журнал партиции растёт и когда-нибудь занимает всё место на диске, поэтому у темы есть **политика очистки** (`cleanup.policy`). У неё два значения:

| Политика | Что делает | Для чего |
|---|---|---|
| `delete` (по умолчанию) | удаляет записи старше срока хранения (`retention.ms`) или сверх лимита размера (`retention.bytes`) | потоки событий: заказы, клики, логи |
| `compact` | оставляет для каждого ключа только последнюю запись | таблицы состояния: профиль покупателя, остатки на складе |

Можно включить обе сразу (`compact,delete`). Но удаляются не отдельные записи, а целые **сегменты**: журнал партиции состоит из файлов-сегментов ([модуль 01](../01-kafka-basics/basics.ru.md#как-это-лежит-на-диске)), и очистка работает с сегментами.

```mermaid
flowchart LR
    subgraph S[Партиция]
        A[Сегмент 1<br/>закрыт, старый] --> B[Сегмент 2<br/>закрыт] --> C[Активный сегмент<br/>в него пишут]
    end
    D[delete: сегмент удаляется целиком,<br/>когда истёк срок] -.-> A
    K[compact: в закрытых сегментах остаётся<br/>последняя запись каждого ключа] -.-> B
```

Сегмент **закрывается**, когда достигает размера `segment.bytes` или возраста `segment.ms`, и после этого новые записи идут в следующий. Закрытый сегмент больше не изменяется — очистка работает только с ним.

## Подготовка

Для опытов нужен брокер, который проверяет сроки хранения часто. Брокер по умолчанию делает это раз в 5 минут (`log.retention.check.interval.ms=300000`), и пришлось бы ждать минуты. Запустите **отдельный** брокер на порту 9094, не трогая брокер из прошлых модулей:

```bash
docker run -d --name kafka-fast -p 9094:9094 \
  -e KAFKA_NODE_ID=1 -e KAFKA_PROCESS_ROLES=broker,controller \
  -e KAFKA_LISTENERS=PLAINTEXT://:9094,CONTROLLER://:9093 \
  -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://localhost:9094 \
  -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT \
  -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@localhost:9093 \
  -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 -e KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_MIN_ISR=1 -e KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS=0 \
  -e KAFKA_LOG_RETENTION_CHECK_INTERVAL_MS=2000 -e KAFKA_LOG_CLEANER_BACKOFF_MS=1000 \
  apache/kafka:4.3.1
```

Последние две переменные ускоряют проверку срока хранения (до 2 секунд) и работу компактации (до 1 секунды; по умолчанию 15 секунд). Это настройки **брокера**, их нельзя менять на лету, поэтому и нужен отдельный контейнер. На боевом брокере такие значения ставить не нужно: частые проверки создают лишнюю нагрузку.

Для этого модуля замените файл `kafka_utils.py` на версию ниже. В ней другой адрес брокера и функция `fresh_topic` умеет создавать тему с настройками:

```python
import time

from confluent_kafka import Consumer, KafkaException, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9094"  # the broker with frequent retention checks


def fresh_topic(name, partitions=1, config=None):
    """Delete the topic if it exists and create it again, empty, with the given settings."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            new_topic = NewTopic(name, num_partitions=partitions, replication_factor=1, config=config or {})
            admin.create_topics([new_topic])[name].result()
            break
        except KafkaException as e:
            if "TOPIC_ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)  # the old topic is still being removed
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)  # wait until the new topic is visible


def watermarks(topic, partition=0):
    """Return (low, high): the first available offset and the offset of the next record."""
    probe = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "probe"})
    try:
        return probe.get_watermark_offsets(TopicPartition(topic, partition), timeout=10)
    finally:
        probe.close()


def read_all(topic, partition=0):
    """Read the partition from its first available offset to the end: [(offset, key, value)]."""
    reader = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader", "enable.auto.commit": False})
    low, high = reader.get_watermark_offsets(TopicPartition(topic, partition), timeout=10)
    records = []
    if high > low:
        reader.assign([TopicPartition(topic, partition, low)])
        while True:
            msg = reader.poll(2.0)
            if msg is None:
                break
            if not msg.error():
                key = msg.key().decode() if msg.key() else None
                value = msg.value().decode() if msg.value() is not None else None
                records.append((msg.offset(), key, value))
                if msg.offset() >= high - 1:
                    break
    reader.close()
    return records
```

- `watermarks` возвращает пару `(low, high)`: самое раннее доступное смещение и смещение, которое получит следующая запись ([модуль 01](../01-kafka-basics/basics.ru.md#где-закладка-каждой-группы)).
- `read_all` читает партицию с `low` до конца без групп и фиксации: это просто «снимок» содержимого.

Когда закончите, удалите брокер: `docker rm -f kafka-fast`.

## Срок хранения

Политика `delete` удаляет записи по возрасту: `retention.ms`. По умолчанию в образе `log.retention.hours=168`, то есть 7 суток. Чтобы увидеть удаление за секунды, создадим тему, где записи живут 4 секунды.

`retention.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, watermarks

# Keep records for 4 s
fresh_topic("ret", config={"retention.ms": "4000"})
producer = Producer({"bootstrap.servers": BOOTSTRAP})

for i in range(5):
    producer.produce("ret", value=f"old{i}".encode())
producer.flush()
print("t=0s   (low, high) =", watermarks("ret"))

time.sleep(8)
print("t=8s   (low, high) =", watermarks("ret"))

producer.produce("ret", value=b"new0")
producer.produce("ret", value=b"new1")
producer.flush()
print("two new records written:", watermarks("ret"))

time.sleep(8)
print("8 s later:", watermarks("ret"))
```

```text
t=0s   (low, high) = (0, 5)
t=8s   (low, high) = (5, 5)
two new records written: (5, 7)
8 s later: (7, 7)
```

Разбор:

- В начале в партиции пять записей: `low=0`, `high=5`.
- Через 8 секунд `low` дошёл до 5, то есть **все пять записей удалены**, а `high` остался 5. Журнал пуст.
- Новые записи продолжили нумерацию с 5 (`(5, 7)`): смещения **не переиспользуются** и не откатываются. Старое смещение 0 больше никогда не появится в этой партиции.
- Ещё через 8 секунд удалены и они: `(7, 7)`.

Из опыта следуют два вывода:

- **Удаление идёт сегментами.** Сегмент удаляется целиком, когда самая новая запись в нём достигла возраста `retention.ms`. Поэтому в боевой теме, где сегмент закрывается лишь при достижении размера в гигабайт, старые записи могут жить заметно дольше срока: пока в сегменте есть свежие записи, он остаётся.
- **Не рассчитывайте, что последние записи темы переживут срок.** Активный сегмент тоже удаляется: если все его записи старше срока, брокер сам закрывает сегмент и удаляет его. В опыте опустела вся тема, включая последнюю запись.

Проверка срока выполняется периодически (по умолчанию раз в 5 минут), поэтому удаление происходит не «ровно по таймеру».

## Удалить записи вручную

Иногда нужно убрать начало журнала немедленно, не дожидаясь срока: например, ошибочно записали чужие данные. Для этого есть команда «удалить записи до смещения».

`delete_records.py`:

```python
from confluent_kafka import Producer, TopicPartition
from confluent_kafka.admin import AdminClient

from kafka_utils import BOOTSTRAP, fresh_topic, watermarks

fresh_topic("dr")
producer = Producer({"bootstrap.servers": BOOTSTRAP})
for i in range(10):
    producer.produce("dr", value=f"m{i}".encode())
producer.flush()
print("before:", watermarks("dr"))

admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
result = admin.delete_records([TopicPartition("dr", 0, 6)])  # delete everything below offset 6
for tp, future in result.items():
    print("new low watermark:", future.result().low_watermark)
print("after: ", watermarks("dr"))
```

```text
before: (0, 10)
new low watermark: 6
after:  (6, 10)
```

Записи со смещениями 0–5 стали недоступны: нижняя граница журнала `low` сдвинулась до 6, а `high` осталась 10. Операция не удаляет «одну запись из середины»: Kafka умеет только отрезать начало журнала. Эту же операцию выполняет утилита `kafka-delete-records.sh`.

## Настройки темы

У темы десятки настроек. Значение берётся из первого источника по порядку: настройка самой темы, затем настройка брокера, затем значение по умолчанию. Их можно задать при создании темы (как мы делали выше) или изменить позже.

`settings.py`:

```python
from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, ConfigResource, ConfigSource, NewTopic

from kafka_utils import BOOTSTRAP, fresh_topic

fresh_topic("cfg", config={"retention.ms": "86400000"})
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

resource = ConfigResource(ConfigResource.Type.TOPIC, "cfg")
entries = admin.describe_configs([resource])[resource].result()
for name in ["retention.ms", "cleanup.policy", "segment.bytes"]:
    entry = entries[name]
    print(f"{name} = {entry.value}  (source: {ConfigSource(entry.source).name})")

try:
    admin.create_topics([NewTopic("too-small", config={"segment.bytes": "100000"})])["too-small"].result()
except KafkaException as e:
    print("error:", e.args[0].str())
```

```text
retention.ms = 86400000  (source: DYNAMIC_TOPIC_CONFIG)
cleanup.policy = delete  (source: DEFAULT_CONFIG)
segment.bytes = 1073741824  (source: DEFAULT_CONFIG)
error: Invalid value 100000 for configuration segment.bytes: Value must be at least 1048576
```

- `retention.ms` задан для этой темы (`DYNAMIC_TOPIC_CONFIG`): 86 400 000 мс — это одни сутки.
- `cleanup.policy` и `segment.bytes` взяты из значений по умолчанию (`DEFAULT_CONFIG`): политика `delete` и сегмент в 1 ГиБ.
- Те же настройки показывает и командная строка: `kafka-configs.sh --describe --topic cfg`.

### Ограничение на размер сегмента

Сегмент нельзя сделать меньше 1 МиБ: брокер отвергает `segment.bytes=100000`. Поэтому в опытах размер сегмента ограничивали временем (`segment.ms`), а не размером.

## Компактация

Теперь другая задача: хранить профили покупателей. Адрес покупателя меняется, и нужна **последняя** версия, а не вся история. Политика `compact` оставляет для каждого ключа только последнюю запись, поэтому такая тема работает как таблица «ключ → текущее значение».

`compact.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, read_all, watermarks

fresh_topic("profiles", config={
    "cleanup.policy": "compact",
    "segment.ms": "1000",                  # close segments quickly: only closed segments are compacted
    "min.cleanable.dirty.ratio": "0.01",   # start compaction at once
    "delete.retention.ms": "2000",         # how long a tombstone stays visible
})
producer = Producer({"bootstrap.servers": BOOTSTRAP})

# Each round rewrites the address of every customer
for round_no in range(1, 4):
    for customer in ["alice", "boris"]:
        producer.produce("profiles", key=customer.encode(), value=f"address v{round_no}".encode())
    producer.flush()
    time.sleep(1.5)

# One more record in a new segment, so that all earlier segments are closed
producer.produce("profiles", key=b"erin", value=b"address v1")
producer.flush()
print("written:", watermarks("profiles"))
time.sleep(12)
print("after compaction:", read_all("profiles"))

# A tombstone (a record with a key and no value) deletes the key
producer.produce("profiles", key=b"boris", value=None)
producer.flush()
time.sleep(1.5)
producer.produce("profiles", key=b"erin", value=b"address v2")
producer.flush()
time.sleep(12)
print("after tombstone:", read_all("profiles"))
```

```text
written: (0, 7)
after compaction: [(4, 'alice', 'address v3'), (5, 'boris', 'address v3'), (6, 'erin', 'address v1')]
after tombstone: [(4, 'alice', 'address v3'), (6, 'erin', 'address v1'), (7, 'boris', None), (8, 'erin', 'address v2')]
```

Разбор:

- Всего записано 7 записей: по три версии адреса у `alice` и `boris` и одна у `erin`. После компактации остались последние версии (`address v3`) с **исходными смещениями** 4 и 5. Смещения 0–3 исчезли, но остальные записи не перенумеровались.
- Компактация обрабатывает только закрытые сегменты, поэтому в опыте сегмент закрывается каждую секунду, а перед проверкой записана ещё одна запись `erin`: она уходит в новый сегмент и «закрывает» предыдущие.
- **Tombstone** («надгробие») — запись с ключом и пустым значением (`None`). Это способ удалить ключ из compact-темы: запись `boris → None` под смещением 7 означает, что `boris` удалён, и после компактации прежние значения `boris` пропали (смещение 5 исчезло).
- Запись `erin` со смещением 6 осталась, хотя у `erin` есть более новая версия `v2` (смещение 8): она лежит в активном сегменте, а он не компактируется. То есть в журнале compact-темы **всегда могут быть устаревшие значения** — гарантируется лишь, что последнее значение каждого ключа сохранено.
- Сам tombstone позднее тоже удаляется: через `delete.retention.ms` после того, как сегмент будет уплотнён. В опыте он ещё лежит в журнале.

Читателю compact-темы это нужно учитывать: прочитав тему с начала, он может встретить несколько значений одного ключа и должен считать актуальным последнее, а пустое значение — удалением.

## Поиск по времени

У каждой записи есть метка времени. По ней можно найти смещение, с которого читать «последний час» или «со вчерашнего дня».

`time_search.py`:

```python
import time

from confluent_kafka import Consumer, Producer, TopicPartition

from kafka_utils import BOOTSTRAP, fresh_topic

fresh_topic("tsq")
producer = Producer({"bootstrap.servers": BOOTSTRAP})
producer.produce("tsq", value=b"a")
producer.flush()
time.sleep(2)
middle = int(time.time() * 1000)  # a moment between the two records
time.sleep(2)
producer.produce("tsq", value=b"b")
producer.flush()

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "ts-search"})
result = consumer.offsets_for_times([TopicPartition("tsq", 0, middle)], timeout=10)
print("first offset with timestamp >= middle:", result[0].offset)
consumer.close()
```

```text
first offset with timestamp >= middle: 1
```

Запись `a` записана до `middle`, запись `b` — после. `offsets_for_times` вернул первое смещение, у которого метка времени не раньше `middle`: это 1, то есть запись `b`. Дальше можно прочитать тему с этого смещения через `assign` и `seek` ([модуль 03](../03-consumers-and-groups/basics.ru.md#чтение-с-заданной-позиции)). Время передаётся в миллисекундах.

## Сколько партиций дать теме

Число партиций задают при создании темы, и менять его потом неудобно. Вот что нужно знать:

- **Параллелизм группы ограничен числом партиций** ([модуль 03](../03-consumers-and-groups/basics.ru.md#потребителей-больше-чем-партиций)). Если сервис склада должен работать в десяти экземплярах, нужно не меньше десяти партиций.
- **Партиции можно добавить, но не убрать.** Добавление меняет соответствие «ключ → партиция» ([модуль 02](../02-producers/basics.ru.md#записи-с-ключом)): новые записи ключа могут пойти в другую партицию, и порядок по ключу между старыми и новыми записями нарушится.
- **Каждая партиция — это файлы на диске и работа для брокера.** Тысячи лишних партиций увеличивают нагрузку, поэтому «взять с запасом в сто раз» — тоже плохо.

Практика: прикиньте нужный параллелизм читателей на ближайшие годы, возьмите число с запасом в 2–3 раза и фиксируйте его в документации темы.

## Когда использовать

**Политика `delete` — для событий:** заказы, клики, логи, метрики. Срок хранения выбирают по задаче: сколько истории нужно, чтобы новый или упавший читатель мог догнать поток.

| Задача | Срок хранения |
|---|---|
| читатели догоняют поток за часы | дни (по умолчанию 7 суток подходит чаще всего) |
| возможен пересчёт или восстановление из журнала | недели и больше, учитывайте диск |
| тема-буфер, данные нужны минуты | минуты или часы |

**Политика `compact` — для состояния:** профили, настройки, остатки, справочники. Новый сервис читает тему с начала и получает актуальное состояние, а не всю историю изменений. Если важна и история, и актуальное состояние, заводят две темы.

**Сравнение подходов к хранению:**

| Критерий | Тема с `delete` | Тема с `compact` | Таблица в БД | Очередь [RabbitMQ](../../../rabbitmq/overview.ru.md) |
|---|---|---|---|---|
| Что хранится | события за срок | последнее значение по каждому ключу | текущее состояние | сообщения до подтверждения |
| История изменений | да, в пределах срока | нет | только если вести отдельно | нет |
| Новый читатель получает | события за срок | всё актуальное состояние | запрос к таблице | только новые (или то, что в очереди) |
| Удаление записи | по сроку, сегментами | tombstone | `DELETE` | подтверждение |
| Запросы по произвольному полю | нет | нет (только по ключу) | да | нет |

## Попробуйте сами

<details>
<summary>1. В retention.py поставьте `retention.ms` равным 60000 и прочитайте тему через 10 секунд. Что останется?</summary>

Все записи на месте: ни одна ещё не старше минуты, и `low` остаётся 0. Срок считается от метки времени самой новой записи сегмента, поэтому удаление не происходит, пока она не достигнет этого возраста.

</details>

<details>
<summary>2. В delete_records.py удалите записи до смещения 20 при 10 записях в теме. Что произойдёт?</summary>

Ошибка придёт в `future.result()`: `KafkaError{code=OFFSET_OUT_OF_RANGE,...,str="Broker: Offset out of range"}`. Отрезать журнал дальше `high` нельзя.

</details>

<details>
<summary>3. Как задать теме `profiles` сразу обе политики: уплотнение и удаление старого?</summary>

`cleanup.policy` равным `compact,delete`. Тогда для каждого ключа остаётся последняя запись, а записи старше `retention.ms` всё равно удаляются, включая последнюю версию ключа, к которому давно не обращались.

</details>

<details>
<summary>4. Как прочитать из темы только записи за последний час?</summary>

Найти смещение `offsets_for_times` для момента «сейчас минус час» (в миллисекундах), затем назначить партицию с этим смещением через `assign` и читать, как в `time_search.py`. Партиций несколько — смещение ищут для каждой.

</details>

## Типичные ошибки новичков

- ❌ Считать, что тема хранит данные вечно → ✅ действует `retention.ms` (по умолчанию 7 суток).
- ❌ Ожидать, что последняя запись переживёт срок хранения → ✅ сегменты удаляются целиком, и активный тоже, когда все его записи старше срока.
- ❌ Ждать переиспользования смещений → ✅ нумерация только растёт, даже когда журнал пуст.
- ❌ Ждать удаления «ровно по сроку» → ✅ проверка идёт периодически (по умолчанию раз в 5 минут), сегментами.
- ❌ Ждать, что compact-тема содержит по одной записи на ключ → ✅ устаревшие значения могут оставаться, пока их не очистила компактация.
- ❌ Удалять ключ из compact-темы записью с пустым ключом или обычным значением → ✅ нужен tombstone: запись с этим ключом и пустым значением.
- ❌ Добавлять партиции в тему, где важен порядок по ключу → ✅ выбирать число партиций с запасом при создании.

## Итоги

- Политика очистки темы: `delete` (по сроку или размеру) или `compact` (последняя запись по ключу).
- Очистка работает целыми сегментами. Компактация обрабатывает только закрытые сегменты, а по сроку удаляется и активный, когда все его записи состарились.
- Смещения не переиспользуются, `low` растёт при удалении, `high` — при записи.
- Tombstone — запись с ключом и пустым значением — удаляет ключ из compact-темы.
- Найти смещение по времени можно через `offsets_for_times`.
- Число партиций ограничивает параллелизм читателей и влияет на порядок по ключу, поэтому его выбирают заранее.

**Дальше:** мы разобрались, как записи хранятся и удаляются. Но при обработке записи всё ещё могут потеряться или обработаться дважды. [Модуль 05 · Семантика доставки](../05-delivery-semantics/overview.ru.md) показывает, какие гарантии даёт Kafka и как получить «ровно один раз». Как добавлять партиции и что с компактацией на уровне настроек, разобрано в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — компактация, добавление партиций
- Раньше: [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md)
- Следующий модуль: [05 · Семантика доставки](../05-delivery-semantics/overview.ru.md)
- Аналог в другом треке: [RabbitMQ: TTL и лимиты длины](../../../rabbitmq/modules/03-queues-and-delivery/advanced.ru.md)

## Источники

- [Apache Kafka: Topic configs](https://kafka.apache.org/documentation/#topicconfigs)
- [Apache Kafka: Log compaction](https://kafka.apache.org/documentation/#compaction)
- [Apache Kafka: Basic Kafka operations](https://kafka.apache.org/documentation/#basic_ops)
- [confluent-kafka-python: AdminClient](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#adminclient)
