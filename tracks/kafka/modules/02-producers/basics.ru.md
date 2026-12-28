---
title: "Производители: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 02-producers
part: 1
tags: [kafka, producer, partitioning, message-key, acks, delivery-report]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Производители: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md) (тема, партиция, смещение) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-kafka-basics/basics.ru.md#запись) сервис заказов записывал заказы в тему методами `produce` и `flush()`. Здесь устройство записи разбирается подробно. Три вопроса определяют, насколько можно доверять записанным данным:

1. **В какую партицию попадёт запись?** От этого зависят порядок записей и равномерность нагрузки.
2. **Когда запись считается принятой?** Кто и что должен подтвердить, прежде чем производитель может считать работу выполненной.
3. **Что будет, если что-то пошло не так?** Брокер недоступен, запись слишком большая, сеть оборвалась.

После модуля вы сможете выбрать ключ записи, настроить подтверждения `acks`, прочитать отчёт о доставке и обработать основные ошибки записи.

## Путь записи от кода до диска

Вызов `produce` не отправляет запись по сети. Запись проходит несколько шагов:

```mermaid
sequenceDiagram
    participant App as Ваш код
    participant Buf as Буфер клиента
    participant BG as Фоновый поток
    participant Br as Брокер, лидер партиции
    App->>Buf: produce(тема, ключ, значение)
    Note over App: вызов возвращается сразу
    BG->>Buf: забирает записи пакетом
    BG->>Br: отправляет пакет
    Br->>Br: записывает в журнал партиции
    Br-->>BG: подтверждение (по acks)
    BG-->>App: on_delivery(err, msg) внутри flush() или poll()
```

- **Буфер клиента.** `produce` кладёт запись в очередь в памяти и сразу возвращает управление. Приложение не ждёт сеть.
- **Фоновый поток.** Он группирует записи одной партиции в **пакеты** (batches), чтобы отправлять их одним запросом, и отправляет брокеру.
- **Лидер партиции.** У каждой партиции есть брокер-**лидер** (leader): через него идут все записи в эту партицию. В кластере у партиции есть и копии на других брокерах — **реплики** (replicas); их роль — тема [модуля 07](../07-replication-and-availability/overview.ru.md). В примерах брокер один, и он лидер всех партиций.
- **Отчёт о доставке.** Когда брокер ответил (или записать не удалось), клиент вызывает функцию `on_delivery`. Она запускается внутри `flush()` или `poll()`, а не сама по себе.

## Подготовка

Нужен брокер из [модуля 01](../01-kafka-basics/basics.ru.md#подготовка) и пакет `confluent-kafka`. Примеры используют общий файл с двумя помощниками. Сохраните его как `kafka_utils.py` рядом с остальными программами:

```python
import time

from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, num_partitions=partitions, replication_factor=1)])[name].result()
            return
        except KafkaException:
            time.sleep(0.5)  # the old topic is still being removed


def send(producer, topic, items, **kwargs):
    """Publish records, wait for delivery, return (error, key, partition, offset) per record.

    An item is a value or a (key, value) pair. Reports arrive in delivery order,
    which can differ from the sending order when records go to different partitions.
    """
    reports = []

    def on_delivery(err, msg):
        reports.append((err, msg.key(), msg.partition(), msg.offset()))

    for item in items:
        key, value = item if isinstance(item, tuple) else (None, item)
        producer.produce(topic, key=key, value=value, on_delivery=on_delivery, **kwargs)
    producer.flush()
    return reports
```

- `fresh_topic` каждый раз создаёт пустую тему, поэтому опыты можно повторять.
- `send` публикует записи, ждёт доставки и возвращает по каждой записи кортеж из ошибки, ключа, партиции и смещения. Отчёты приходят в порядке **доставки**, который может отличаться от порядка отправки, поэтому ключ записи возвращается тоже: по нему можно понять, какому отчёту какая запись соответствует.

## Как выбирается партиция

Производитель выбирает партицию для каждой записи сам, по одному из трёх правил:

| Условие | Партиция |
|---|---|
| в `produce` указан `partition=` | указанная |
| у записи есть ключ | определяется хешем ключа: один ключ — всегда одна партиция |
| ключа нет | выбирает клиент, равномерности и предсказуемости нет |

Выбор партиции — это выбор гарантий. Внутри партиции порядок записей сохраняется, между партициями — нет. Если важно, чтобы события одного заказа или одного покупателя обрабатывались по порядку, у них должен быть одинаковый ключ.

### Явная партиция

Номер партиции можно задать прямо. Нужно это редко: обычно достаточно ключа, а число партиций потом может измениться.

`explicit.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("ex")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

reports = send(producer, "ex", [(b"same-key", b"v")] * 3, partition=2)
print("explicit partition=2:", [partition for _, _, partition, _ in reports])
```

```text
explicit partition=2: [2, 2, 2]
```

Все три записи попали в партицию 2, хотя ключ у них один. Явный номер сильнее ключа.

### Записи с ключом

`keys.py`:

```python
from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("keys")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

customers = ["alice", "boris", "erin", "olga", "max", "grace"]
for round_no in range(2):
    items = [(name.encode(), f"order-{round_no}".encode()) for name in customers]
    reports = send(producer, "keys", items)
    print(f"round {round_no}:", {key.decode(): partition for _, key, partition, _ in sorted(reports, key=lambda r: customers.index(r[1].decode()))})
```

```text
round 0: {'alice': 2, 'boris': 1, 'erin': 0, 'olga': 2, 'max': 2, 'grace': 0}
round 1: {'alice': 2, 'boris': 1, 'erin': 0, 'olga': 2, 'max': 2, 'grace': 0}
```

Программа дважды отправляет по заказу от шести покупателей. В обоих раундах у каждого покупателя **одна и та же** партиция: `alice` всегда во 2-й, `boris` в 1-й. Клиент считает хеш ключа (по умолчанию в librdkafka — CRC32) и берёт остаток от деления на число партиций. Поэтому порядок заказов одного покупателя сохраняется, а разные покупатели распределяются по партициям более-менее равномерно. Но у разных ключей партиция может совпасть: `alice`, `olga` и `max` оказались во 2-й партиции вместе.

Эта привязка действует, пока **число партиций темы не меняется**. Если добавить партицию, остаток от деления станет другим, и новые записи одного ключа пойдут уже в другую партицию. Поэтому число партиций выбирают с запасом заранее ([модуль 04](../04-topics-and-retention/overview.ru.md)).

### Записи без ключа

Если ключа нет, партицию выбирает клиент. Программа ниже показывает, как раскладываются записи без ключа: сначала 300 записей одним потоком, затем 30 записей, каждая со своим `flush()`.

`keyless.py`:

```python
from collections import Counter

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("keyless")
producer = Producer({"bootstrap.servers": BOOTSTRAP})

# 300 records in one go
reports = send(producer, "keyless", [b"v"] * 300)
print("300 records in one go:", dict(Counter(partition for _, _, partition, _ in reports)))

# 30 records, each flushed on its own
counts = Counter()
for _ in range(30):
    counts.update(partition for _, _, partition, _ in send(producer, "keyless", [b"v"]))
print("30 records one by one:", dict(counts))
```

```text
300 records in one go: {0: 298, 2: 2}
30 records one by one: {2: 11, 1: 5, 0: 14}
```

Записи без ключа расходятся по партициям **неравномерно и непредсказуемо**, и при каждом запуске картина другая. В первой строке 298 записей из 300 попали в партицию 0, потому что клиент на короткое время «приклеивается» к одной партиции и набирает в неё крупный пакет (настройка `sticky.partitioning.linger.ms`). В больших потоках нагрузка всё равно выравнивается, но на порядок и конкретную партицию рассчитывать нельзя. Нужен порядок — задавайте ключ.

## Обратный вызов доставки

Результат каждой записи приходит в функцию `on_delivery(err, msg)`:

- при успехе `err` равно `None`, а `msg` содержит тему, партицию, смещение, ключ и значение;
- при ошибке `err` описывает причину, и запись **не записана**.

Функцию передают в `produce(..., on_delivery=...)` или задают один раз для всего производителя. Вызывается она только внутри `flush()` или `poll()`. Если ни то ни другое не вызывается, отчёты не придут, а буфер заполнится. В коротких программах достаточно `flush()` в конце, в долгих сервисах вызывают `poll(0)` в цикле.

Типичная ошибка — не проверять `err`: приложение считает записи отправленными, хотя часть из них потеряна. Минимальный обработчик печатает или считает ошибки (`send` из «Подготовки» возвращает `err` первым элементом отчёта именно для этого).

## Подтверждения брокера: `acks`

Брокер может подтверждать запись на разных этапах. Параметр `acks` решает, сколько подтверждений ждёт производитель, прежде чем считать запись доставленной:

| Значение | Что ждёт производитель | Что это даёт |
|---|---|---|
| `0` | ничего: запись отправлена по сети, и достаточно | максимальная скорость, но нет ни гарантий, ни смещений в отчёте |
| `1` | пока лидер партиции запишет у себя | запись может пропасть, если лидер упал раньше, чем копии успели её получить |
| `all` | пока лидер и **все синхронные реплики** запишут запись | максимальная надёжность |

«Синхронные реплики» — те копии партиции, которые не отстают от лидера (in-sync replicas, ISR). Подробно — [модуль 07](../07-replication-and-availability/overview.ru.md). Пока важно: чем больше подтверждений, тем надёжнее запись и тем дольше ожидание. Значение по умолчанию зависит от клиента и его версии, поэтому `acks` лучше задавать явно.

Сравним три режима на 20 000 записей по 100 байт.

`acks.py`:

```python
import time

from confluent_kafka import Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("acks")
for acks in ["0", "1", "all"]:
    producer = Producer({"bootstrap.servers": BOOTSTRAP, "acks": acks})
    started = time.perf_counter()
    reports = send(producer, "acks", [b"x" * 100] * 20000)
    elapsed = time.perf_counter() - started
    errors = sum(1 for err, *_ in reports if err is not None)
    with_offset = sum(1 for _, _, _, offset in reports if offset is not None and offset >= 0)
    print(f"acks={acks}: 20000 records in {elapsed:.2f} s, errors={errors}, offset known for {with_offset}")
```

```text
acks=0: 20000 records in 0.24 s, errors=0, offset known for 16948
acks=1: 20000 records in 0.17 s, errors=0, offset known for 20000
acks=all: 20000 records in 0.12 s, errors=0, offset known for 20000
```

- **Скорость практически одинакова.** Брокер один, ждать других реплик нечего, поэтому `all` ничего не стоит. В кластере `all`, как правило, медленнее. Время в строках — шум измерения, а не свойство режимов.
- **При `acks=0` смещение известно не для всех записей.** Брокер ничего не отвечает, и клиент не знает, куда запись легла (для таких записей `msg.offset()` равно `None`). В этом запуске смещение узнали для 16 948 записей из 20 000, в других запусках цифры были другими.
- **При `acks=0` ошибки не видны.** Если запись не дошла, в отчёте об этом ничего не будет. Кроме того, `flush()` возвращается, когда записи отправлены, а не когда они сохранены: сразу после него в теме иногда оказывалось меньше записей, чем отправлено (в одном из запусков 19 794 из 20 000).

Вывод: для данных, которые нельзя терять, нужен `acks=all`. `acks=0` годится разве что для телеметрии, где потеря части записей допустима.

## Ошибки

Ошибки записи бывают двух видов. Одни видны сразу при вызове `produce`, другие — позже, в отчёте о доставке.

`errors.py`:

```python
from confluent_kafka import KafkaException, Producer

from kafka_utils import BOOTSTRAP, fresh_topic, send

fresh_topic("errors")

# 1. A record larger than the limit is rejected at once, in produce()
producer = Producer({"bootstrap.servers": BOOTSTRAP})
try:
    producer.produce("errors", value=b"x" * 2_000_000)
except KafkaException as e:
    print("2 MB record:", e.args[0])

# 2. An unreachable broker: the record is not lost silently, it times out
lost = Producer({"bootstrap.servers": "localhost:1", "message.timeout.ms": 3000})
reports = send(lost, "errors", [b"v"])
print("unreachable broker:", [(err.name(), err.str()) for err, *_ in reports])
```

```text
2 MB record: KafkaError{code=MSG_SIZE_TOO_LARGE,val=10,str="Unable to produce message: Broker: Message size too large"}
unreachable broker: [('_MSG_TIMED_OUT', 'Local: Message timed out')]
```

1. **Запись крупнее лимита отвергается сразу**, при вызове `produce`, исключением `KafkaException`. По умолчанию предел около 1 МБ; 2 МБ в него не вмещаются. Выход — делить данные или хранить крупные файлы вне Kafka, а в записи оставлять ссылку.
2. **Недоступный брокер не приводит к тихой потере.** Клиент пытается отправить запись до истечения `message.timeout.ms` (здесь заданы 3 секунды вместо значения по умолчанию), после чего вызывает `on_delivery` с ошибкой `_MSG_TIMED_OUT`. Поэтому проверять `err` обязательно: только так приложение узнает, что запись не записана.

Некоторые временные сбои (смена лидера, обрыв соединения) клиент устраняет сам, повторяя отправку. Как именно, и как при этом не получить дубликаты, — тема [продвинутого уровня](advanced.ru.md) (идемпотентность).

## Когда что использовать

**Выбор ключа:**

| Задача | Ключ |
|---|---|
| события одного объекта (заказа, покупателя, счёта) должны идти по порядку | идентификатор объекта |
| порядок не важен, нужна равномерная нагрузка | без ключа |
| нужно «сложить» все записи в одну партицию (мало данных, нужен общий порядок) | один и тот же ключ у всех — но тогда читать тему сможет только один потребитель в группе, масштаба нет |
| нагрузка перекошена: один ключ даёт в десятки раз больше записей, чем остальные | составной ключ (например, покупатель плюс номер заказа) или другой признак |

**Выбор `acks`:**

| Данные | `acks` |
|---|---|
| заказы, платежи, любые бизнес-события | `all` |
| логи и метрики, где потеря малой доли допустима | `1`, иногда `0` |

**Ждать ли отчёт о каждой записи?** Вызов `flush()` после каждой записи превращает асинхронный клиент в синхронный и сильно замедляет запись. Замер (1000 записей по 100 байт):

```text
1000 records, one flush at the end: 0.11 s
1000 records, flush after each:     2.70 s
ratio: 25x
```

В повторном запуске разница была 11-кратной. Практика: ставить записи в очередь и вызывать `flush()` один раз в конце (в долгоживущем сервисе — `poll(0)` в цикле). Ожидание каждой записи оправдано, только когда следующий шаг нельзя делать без подтверждения (например, прежде чем ответить клиенту HTTP «заказ принят»).

**Сравнение с аналогами:**

| Критерий | Запись в Kafka | Публикация в [RabbitMQ](../../../rabbitmq/overview.ru.md) | `INSERT` в таблицу БД | HTTP-запрос к сервису |
|---|---|---|---|---|
| Кто выбирает адресата | производитель по ключу (партиция) | обменник по правилам маршрутизации | таблица указана в запросе | URL адресата |
| Подтверждение | `acks` + отчёт о доставке | publisher confirms | завершение транзакции | ответ сервиса |
| Порядок | внутри партиции | внутри очереди | по `ORDER BY` при чтении | — |
| Если получатель недоступен | запись сохраняется, читатели догонят потом | сообщение ждёт в очереди | запись ждёт в таблице | запрос падает |

## Попробуйте сами

<details>
<summary>1. Поменяйте в keys.py число партиций темы с 3 на 6. Останутся ли ключи в тех же партициях?</summary>

Нет. Партиция вычисляется как остаток хеша от деления на число партиций, поэтому при другом числе партиций часть ключей получит другие номера. В проверочном запуске с шестью партициями `alice`, `olga` и `max` переехали из партиции 2 в партицию 5, `grace` — из 0 в 3, а `boris` и `erin` остались на месте. Из этого следует правило: число партиций выбирают с запасом заранее, а не меняют потом на работающей теме, если порядок по ключу важен.

</details>

<details>
<summary>2. Уберите `flush()` из send и запустите explicit.py. Что произойдёт?</summary>

Программа завершится без единого отчёта, а в теме не окажется ни одной записи (в проверочном запуске `high` партиции 2 осталось равно 0): `produce` только положил записи в буфер клиента, и при выходе они пропали. `flush()` как раз дожидается отправки и запускает `on_delivery`.

</details>

<details>
<summary>3. Что станет, если в errors.py поставить `message.timeout.ms` равным 30000?</summary>

Программа будет ждать около 30 секунд (в проверочном запуске — 31), прежде чем получит `_MSG_TIMED_OUT`. Клиент всё это время пытается подключиться. Чем больше таймаут, тем дольше приложение не знает о проблеме, но тем больше шансов пережить короткий сбой сети.

</details>

<details>
<summary>4. Как убедиться, что запись при acks=all действительно лежит в теме?</summary>

Прочитать тему любым потребителем (например, `kafka-console-consumer.sh`) или сравнить `high` у партиций до и после записи, как в [модуле 01](../01-kafka-basics/basics.ru.md#где-закладка-каждой-группы).

</details>

## Типичные ошибки новичков

- ❌ Не вызывать `flush()` перед выходом из программы → ✅ записи останутся в буфере клиента и не дойдут до брокера.
- ❌ Не проверять `err` в отчёте о доставке → ✅ потери остаются незамеченными.
- ❌ Ждать равномерного распределения без ключа → ✅ равномерность есть только в больших потоках, порядка нет; нужен порядок — задавайте ключ.
- ❌ Использовать `acks=0` для важных данных → ✅ `acks=all`.
- ❌ Вызывать `flush()` после каждой записи ради «надёжности» → ✅ `acks=all` и один `flush()` на пачку.
- ❌ Публиковать записи крупнее лимита (около 1 МБ) → ✅ делить данные или хранить крупные объекты вне Kafka.
- ❌ Менять число партиций, когда порядок по ключу важен → ✅ выбирать число партиций с запасом заранее.

## Итоги

- Запись идёт через буфер клиента: `produce` ставит её в очередь, фоновый поток отправляет пакетами, `flush()` дожидается результата.
- Партицию определяет номер, ключ или клиент. Один ключ — одна партиция, пока их число не меняется.
- Записи без ключа расходятся неравномерно и непредсказуемо.
- `acks` задаёт, что нужно подтвердить: `0` — ничего, `1` — лидеру, `all` — всем синхронным репликам. Для важных данных нужен `all`.
- Результат каждой записи приходит в `on_delivery`; `err` нужно проверять всегда.
- Ошибки видны сразу (слишком большая запись) или позже, по истечении `message.timeout.ms`.

**Дальше:** пока читатель был один. В [модуле 03 · Потребители и группы](../03-consumers-and-groups/overview.ru.md) разбирается, как несколько экземпляров сервиса делят партиции между собой, как фиксируется прогресс и что происходит при перезапуске. А как сделать запись надёжной при повторных попытках и без дубликатов — в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — идемпотентность, пакеты, сжатие
- Раньше: [01 · Основы Kafka](../01-kafka-basics/basics.ru.md)
- Следующий модуль: [03 · Потребители и группы](../03-consumers-and-groups/overview.ru.md)
- Подтверждения в другом брокере: [RabbitMQ: надёжность](../../../rabbitmq/modules/05-reliability/overview.ru.md)

## Источники

- [Apache Kafka: Producer configs — acks](https://kafka.apache.org/documentation/#producerconfigs_acks)
- [Apache Kafka: Design — The Producer](https://kafka.apache.org/documentation/#design_producer)
- [librdkafka: CONFIGURATION.md — partitioner, sticky.partitioning.linger.ms, message.timeout.ms](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: Producer](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#confluent_kafka.Producer)
