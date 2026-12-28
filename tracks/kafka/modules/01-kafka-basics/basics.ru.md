---
title: "Основы Kafka: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 01-kafka-basics
part: 1
tags: [kafka, topic, partition, offset, producer, consumer, consumer-group, log, kraft]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Основы Kafka: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [трек Python](../../../python/overview.ru.md) (достаточно базового синтаксиса) · **Время:** ~2 ч

## О чём этот модуль

Модуль знакомит с Kafka с нуля: какую задачу она решает, из каких частей состоит и как проходит путь события — тема создаётся, в неё записываются заказы интернет-магазина, и их читают несколько независимых сервисов.

После модуля вы сможете:

- объяснить, чем журнал Kafka отличается от обычной очереди сообщений;
- создать тему, записать в неё записи и прочитать их из Python;
- понять по выводу программы, в какую партицию и на какое смещение попала запись;
- узнать, где остановилась каждая группа читателей;
- решить, подходит ли Kafka для вашей задачи или лучше взять что-то другое.

Через весь трек проходит один пример: **интернет-магазин и его заказы**. В этом модуле заказы впервые появятся в Kafka, а следующие модули будут развивать этот пример.

## Задача: о новом заказе должны узнать многие

В магазине оформлен заказ. Об этом должны узнать склад (собрать посылку), биллинг (списать деньги), аналитика (обновить отчёты) и рассылка (отправить письмо). Самое простое решение — сервис заказов по очереди вызывает каждый сервис по HTTP. У него три проблемы:

- **Связанность.** Сервис заказов знает всех получателей. Новый получатель (например, программа лояльности) — это правка и выкладка сервиса заказов.
- **Хрупкость.** Если аналитика лежит, вызов падает. Тогда заказ нужно либо отклонить, либо где-то запомнить и повторить позже.
- **Нет истории.** Аналитика упала на час или в её коде нашли ошибку, и заказы нужно пересчитать. Но прошедшие вызовы уже не повторить.

Kafka решает все три проблемы так: сервис заказов записывает **событие** «оформлен заказ» в общий журнал и больше ни о ком не думает. Каждый получатель сам читает журнал в своём темпе. Если получатель был недоступен, он продолжит с того места, где остановился. Нужно пересчитать — он перечитает журнал с начала.

## Журнал вместо очереди

**Журнал** (log) — это последовательность записей, в которую только дописывают в конец. Записи не меняются и не удаляются при чтении. Каждая запись получает порядковый номер — **смещение** (offset): 0, 1, 2, …

Аналогия — книга, которую читают несколько человек. Каждый держит свою закладку, читает со своей скоростью, а страницы от чтения не исчезают. Новичок может начать с первой страницы или с последней. Кто-то вернул закладку назад и перечитывает. Обычная очередь устроена иначе: это стопка писем, и взятое письмо уходит из стопки.

| | Очередь (например, [RabbitMQ](../../../rabbitmq/overview.ru.md)) | Журнал Kafka |
|---|---|---|
| прочитанное сообщение | удаляется после подтверждения | остаётся, пока не истечёт срок хранения |
| повторное чтение | нужна повторная публикация | читатель возвращается к нужному смещению |
| несколько независимых читателей | у каждого своя очередь, брокер копирует сообщение в каждую | все читают один журнал, у каждого своя позиция |
| позиция чтения | у брокера, по каждому сообщению | одно число на партицию у каждой группы читателей |

Срок хранения (retention) задаётся в теме: например, 7 дней, после чего старые записи удаляются. Подробнее — в [модуле 04](../04-topics-and-retention/overview.ru.md).

## Из чего состоит Kafka

```mermaid
flowchart LR
    OS[Сервис заказов<br/>producer] -->|запись| T
    subgraph B[Брокер Kafka]
        subgraph T[Тема orders]
            P0[Партиция 0: 0 1 2 …]
            P1[Партиция 1: 0 1 …]
            P2[Партиция 2: 0 1 2 3 …]
        end
    end
    T -->|чтение со своей позиции| W[Склад<br/>группа warehouse]
    T -->|чтение со своей позиции| BL[Биллинг<br/>группа billing]
    T -->|чтение со своей позиции| AN[Аналитика<br/>группа analytics]
```

- **Запись** (record, также «сообщение», «событие») — то, что хранит Kafka: **ключ** (key, необязателен), **значение** (value) и метка времени. Ключ и значение для Kafka — просто байты. В примерах значением служит JSON.
- **Тема** (topic) — именованный журнал одного вида событий, например `orders`. Аналог таблицы в базе данных или папки с файлами.
- **Партиция** (partition) — часть темы. Тема делится на несколько партиций, и каждая из них — отдельный журнал со своей нумерацией смещений. Партиции нужны для масштаба: разные партиции пишутся и читаются параллельно, разными машинами и процессами.
- **Брокер** (broker) — сервер Kafka, который хранит партиции на диске и обслуживает клиентов. В производстве брокеров несколько, и они образуют **кластер**. В примерах брокер один.
- **Производитель** (producer) — программа, которая пишет записи в тему.
- **Потребитель** (consumer) — программа, которая читает записи.
- **Группа потребителей** (consumer group) — имя, под которым читает потребитель. Kafka хранит позицию чтения отдельно для каждой группы. Склад и биллинг — разные группы, поэтому каждый получает все заказы. Как несколько экземпляров одного сервиса делят партиции внутри группы, разобрано в [модуле 03](../03-consumers-and-groups/overview.ru.md).

Какую партицию получит запись, решает производитель. Записи **с одинаковым ключом** всегда попадают в одну партицию, поэтому их порядок сохраняется. В примерах ключ — покупатель, поэтому все заказы одного покупателя идут по порядку.

## Подготовка

Понадобятся Docker и Python 3.12+. Запустите брокер:

```bash
docker run -d --name kafka -p 9092:9092 apache/kafka:4.3.1
```

Это один брокер в режиме **KRaft**: Kafka сама хранит сведения о кластере и не требует отдельного ZooKeeper, как старые версии. Вариант без ручных команд — `python labs/lab.py up kafka` из корня репозитория ([лаборатория](../../../../labs/README.ru.md)): контейнер там называется `learn-kafka`, подставляйте это имя в команды `docker exec`.

Установите клиент для Python:

```bash
pip install confluent-kafka==2.16.2
```

`confluent-kafka` — обёртка над библиотекой librdkafka на C, поэтому клиент быстрый и поддерживает почти все возможности протокола. Подробнее — [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md).

> В Git Bash на Windows перед `docker exec … /opt/kafka/bin/…` задайте `MSYS_NO_PATHCONV=1`: иначе путь превращается в `C:/Program Files/Git/…`.

Каждая программа ниже законченная: её можно сохранить в файл и запустить командой `python <файл>`. Программы выполняются по порядку: следующие используют данные, которые записали предыдущие.

## Тема и партиции

Создадим тему `orders` с тремя партициями. Темы создаёт администратор кластера, и для этого в клиенте есть `AdminClient`.

`create_topic.py`:

```python
from confluent_kafka.admin import AdminClient, NewTopic

admin = AdminClient({"bootstrap.servers": "localhost:9092"})

# One broker, so one copy of each partition (replication is module 07)
futures = admin.create_topics([NewTopic("orders", num_partitions=3, replication_factor=1)])
for topic, future in futures.items():
    future.result()  # raises KafkaException if the topic was not created
    print(f"topic {topic!r} created")

metadata = admin.list_topics(timeout=10)
print("partitions:", sorted(metadata.topics["orders"].partitions))
```

```text
topic 'orders' created
partitions: [0, 1, 2]
```

Разберём:

- `bootstrap.servers` — адрес, по которому клиент находит кластер. Клиенту достаточно знать один брокер: от него он узнает адреса остальных.
- `create_topics` не ждёт создания и сразу возвращает **future** — «обещание результата» для каждой темы. `future.result()` дожидается результата и выбрасывает исключение, если тему создать не удалось.
- `replication_factor=1` — сколько копий хранить у каждой партиции. Копий не может быть больше, чем брокеров, а в примерах брокер один. В производстве обычно 3 копии; как они защищают от потери данных, разобрано в [модуле 07](../07-replication-and-availability/overview.ru.md).
- Партиции нумеруются с нуля: 0, 1, 2.

Ту же тему видно из командной строки. Скрипты Kafka лежат в контейнере в `/opt/kafka/bin/`:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --describe --topic orders
```

```text
Topic: orders	TopicId: 4DuHxL84S2KCOfKR8jt_Vg	PartitionCount: 3	ReplicationFactor: 1	Configs: min.insync.replicas=1
	Topic: orders	Partition: 0	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
	Topic: orders	Partition: 1	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr: 
```

`Leader: 1` означает, что партицию обслуживает брокер с номером 1, то есть наш единственный брокер. Столбцы `Replicas` и `Isr` про копии партиций, они понадобятся в модуле 07.

## Запись

Сервис заказов публикует шесть заказов от трёх покупателей. Ключ — имя покупателя, значение — заказ в JSON.

`produce_orders.py`:

```python
import json

from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092"})


def on_delivery(err, msg):
    # Called once per record, from inside flush() or poll()
    if err is not None:
        print("FAILED:", err)
    else:
        print(f"delivered key={msg.key().decode()} partition={msg.partition()} offset={msg.offset()}")


orders = [
    {"order_id": 1, "customer": "alice", "total": 30},
    {"order_id": 2, "customer": "boris", "total": 12},
    {"order_id": 3, "customer": "alice", "total": 7},
    {"order_id": 4, "customer": "erin", "total": 55},
    {"order_id": 5, "customer": "boris", "total": 20},
    {"order_id": 6, "customer": "alice", "total": 41},
]

for order in orders:
    producer.produce(
        "orders",
        key=order["customer"].encode(),
        value=json.dumps(order).encode(),
        on_delivery=on_delivery,
    )
print("6 records queued, waiting for the broker...")
producer.flush()  # blocks until every record is delivered or failed
```

```text
6 records queued, waiting for the broker...
delivered key=boris partition=1 offset=0
delivered key=boris partition=1 offset=1
delivered key=alice partition=2 offset=0
delivered key=alice partition=2 offset=1
delivered key=alice partition=2 offset=2
delivered key=erin partition=0 offset=0
```

Что здесь произошло:

1. **`produce` ничего не отправляет сам.** Он кладёт запись в буфер клиента и сразу возвращается. Поэтому строка `6 records queued` напечаталась раньше всех отчётов. Отправляет фоновый поток библиотеки, причём записи для одной партиции собираются в пакеты (batches): так меньше сетевых запросов.
2. **`flush()` ждёт**, пока все записи из буфера будут доставлены или окончательно не доставлены. Без `flush()` короткая программа может завершиться раньше, чем записи уйдут на брокер.
3. **`on_delivery` — отчёт о доставке.** Брокер подтвердил запись, и клиент вызывает функцию с партицией и смещением. Если запись не удалось доставить, `err` не `None`. Обратные вызовы выполняются внутри `flush()` или `poll()`.
4. **Один ключ — одна партиция.** Все заказы `alice` попали в партицию 2, `boris` — в 1, `erin` — в 0. Клиент считает хеш ключа (в librdkafka по умолчанию CRC32) и берёт остаток от деления на число партиций. Для одной темы с тем же числом партиций результат всегда тот же.
5. **Смещения считаются внутри партиции.** У `alice` — 0, 1, 2, у `boris` — 0, 1. Смещение 0 есть в каждой партиции: само по себе оно не уникально, уникальна пара «партиция и смещение».
6. **Отчёты пришли не в порядке отправки.** Сначала `boris`, потом `alice`, хотя первым был заказ `alice`. Записи разных партиций летят независимыми пакетами. Порядок гарантирован только **внутри партиции**: заказы `alice` идут как 1, 3, 6.

## Чтение и смещения

Склад читает заказы. Номер группы передаётся аргументом: по умолчанию `warehouse`.

`consume_orders.py`:

```python
import json
import sys

from confluent_kafka import Consumer

group = sys.argv[1] if len(sys.argv) > 1 else "warehouse"
consumer = Consumer({
    "bootstrap.servers": "localhost:9092",
    "group.id": group,                 # the group's position is stored in Kafka
    "auto.offset.reset": "earliest",   # a new group starts from the beginning
})
consumer.subscribe(["orders"])

idle = 0
try:
    while idle < 10:  # stop after ~10 s without new records
        msg = consumer.poll(1.0)
        if msg is None:
            idle += 1
            continue
        if msg.error():
            print("error:", msg.error())
            continue
        idle = 0
        order = json.loads(msg.value())
        print(f"[{group}] partition={msg.partition()} offset={msg.offset()} "
              f"order={order['order_id']} customer={order['customer']}")
finally:
    consumer.close()  # commits the position and leaves the group
print(f"[{group}] done")
```

`python consume_orders.py`:

```text
[warehouse] partition=2 offset=0 order=1 customer=alice
[warehouse] partition=2 offset=1 order=3 customer=alice
[warehouse] partition=2 offset=2 order=6 customer=alice
[warehouse] partition=1 offset=0 order=2 customer=boris
[warehouse] partition=1 offset=1 order=5 customer=boris
[warehouse] partition=0 offset=0 order=4 customer=erin
[warehouse] done
```

- `subscribe` подписывает потребителя на тему. Kafka сама решает, какие партиции он будет читать. Он один в группе, поэтому получил все три.
- `poll(1.0)` ждёт запись до одной секунды и возвращает её или `None`. Настоящий сервис крутит такой цикл бесконечно. Наш останавливается после 10 пустых секунд, чтобы программа завершилась.
- `msg.error()` нужно проверять: `poll` возвращает через тот же объект не только записи, но и ошибки.
- Внутри каждой партиции заказы идут по смещениям, между партициями порядок произвольный. Заказы `alice` — 1, 3, 6, как и были записаны.

Теперь читает биллинг, другая группа:

`python consume_orders.py billing`:

```text
[billing] partition=2 offset=0 order=1 customer=alice
[billing] partition=2 offset=1 order=3 customer=alice
[billing] partition=2 offset=2 order=6 customer=alice
[billing] partition=1 offset=0 order=2 customer=boris
[billing] partition=1 offset=1 order=5 customer=boris
[billing] partition=0 offset=0 order=4 customer=erin
[billing] done
```

Биллинг получил **те же** шесть заказов: склад их не «забрал». Это и есть журнал: чтение ничего не удаляет.

Снова запустим склад — `python consume_orders.py`:

```text
[warehouse] done
```

Пусто: склад уже всё прочитал. При чтении потребитель периодически сохраняет в Kafka свою позицию, а `close()` сохраняет её в конце. Это называется **фиксацией смещения** (commit). Позиция — это смещение следующей записи, которую группа ещё не читала. При перезапуске группа продолжает с неё. Так закладка из аналогии с книгой переживает перезапуск сервиса.

### Где закладка каждой группы

Позиции групп и границы журнала можно посмотреть программой.

`positions.py`:

```python
from confluent_kafka import Consumer, TopicPartition

partitions = [TopicPartition("orders", p) for p in range(3)]

# Log boundaries do not depend on the group
probe = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "probe"})
for tp in partitions:
    low, high = probe.get_watermark_offsets(tp, timeout=10)
    print(f"partition {tp.partition}: low={low} high={high}")
probe.close()

# Each group has its own bookmark: the offset of the next record to read
for group in ["warehouse", "billing", "analytics"]:
    consumer = Consumer({"bootstrap.servers": "localhost:9092", "group.id": group})
    committed = consumer.committed(partitions, timeout=10)
    print(group, [tp.offset for tp in committed])
    consumer.close()
```

```text
partition 0: low=0 high=1
partition 1: low=0 high=2
partition 2: low=0 high=3
warehouse [1, 2, 3]
billing [1, 2, 3]
analytics [-1001, -1001, -1001]
```

- **`low`** — самое раннее смещение, которое ещё хранится. Пока старые записи не удалены по сроку хранения, это 0.
- **`high`** — смещение, которое получит следующая запись, то есть число записей в партиции, если ничего не удалялось. В партиции 2 три заказа `alice`, поэтому `high=3`.
- У `warehouse` и `billing` позиции `[1, 2, 3]` равны `high`: обе группы дочитали до конца.
- `analytics` ещё ни разу не читала. `-1001` — это специальное значение «позиции нет» (`OFFSET_INVALID`).

То же самое, плюс **отставание** (lag) — сколько записей группа ещё не прочитала, — показывает утилита `kafka-consumer-groups.sh`. Вот так она выглядит позже, после того как в партицию 1 добавится ещё один заказ (следующий раздел):

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing
```

```text
Consumer group 'billing' has no active members.

GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID     HOST            CLIENT-ID
billing         orders          0          1               1               0               -               -               -
billing         orders          1          2               3               1               -               -               -
billing         orders          2          3               3               0               -               -               -
```

`CURRENT-OFFSET` — позиция группы, `LOG-END-OFFSET` — это `high`, а `LAG` — разница между ними. Биллинг отстаёт на одну запись в партиции 1. Отставание — главная метрика здоровья потребителя: если оно растёт, читатель не успевает за писателем ([модуль 09](../09-monitoring/overview.ru.md)).

## Откуда читать, если у группы нет сохранённой позиции

У новой группы закладки нет. Где ей начать, решает параметр `auto.offset.reset`:

- `earliest` — с начала журнала (с `low`). Так читали выше.
- `latest` — с конца (с `high`): только записи, появившиеся после подключения. Это **значение по умолчанию**.

Рассылке старые заказы не нужны: письмо о заказе недельной давности никого не обрадует. Подключим группу `email` с `latest` и после подключения запишем новый заказ.

`only_new.py`:

```python
import json
import time

from confluent_kafka import Consumer, Producer

consumer = Consumer({
    "bootstrap.servers": "localhost:9092",
    "group.id": "email",
    "auto.offset.reset": "latest",   # a new group sees only records written from now on
})
consumer.subscribe(["orders"])

# Wait until the group has joined and found its starting position
deadline = time.time() + 5
while time.time() < deadline:
    consumer.poll(0.5)

producer = Producer({"bootstrap.servers": "localhost:9092"})
order = {"order_id": 7, "customer": "boris", "total": 99}
producer.produce("orders", key=b"boris", value=json.dumps(order).encode())
producer.flush()
print("order 7 written")

seen = []
deadline = time.time() + 10
while time.time() < deadline and not seen:
    msg = consumer.poll(1.0)
    if msg is not None and not msg.error():
        seen.append(json.loads(msg.value())["order_id"])
consumer.close()
print("email group saw orders:", seen)
```

```text
order 7 written
email group saw orders: [7]
```

Рассылка не увидела шесть старых заказов, но получила новый, седьмой. Первые 5 секунд потребитель вызывает `poll` вхолостую: в это время он вступает в группу и узнаёт свои партиции и стартовую позицию. Если записать заказ раньше, `latest` может указать уже *после* него, и заказ будет пропущен.

`auto.offset.reset` действует **только пока у группы нет сохранённой позиции**. Склад перечитал журнал с начала только при первом запуске, а дальше продолжал с закладки. Запустим его снова, `python consume_orders.py`:

```text
[warehouse] partition=1 offset=2 order=7 customer=boris
[warehouse] done
```

Склад получил ровно один новый заказ: `boris` → партиция 1, следующее смещение 2.

## Как это лежит на диске

Партиция на брокере — это каталог `<тема>-<номер>`. Найдём каталоги темы:

```bash
docker exec kafka sh -c 'find / -type d -name "orders-*" 2>/dev/null'
```

```text
/tmp/kafka-logs/orders-1
/tmp/kafka-logs/orders-2
/tmp/kafka-logs/orders-0
```

Корневой каталог задаёт настройка брокера `log.dirs`, а путь зависит от того, как запущен контейнер (в примере — `/tmp/kafka-logs`), поэтому каталоги ищутся командой `find`. В командах ниже подставьте найденный путь. Внутри каталога партиции:

```bash
docker exec kafka ls /tmp/kafka-logs/orders-1
```

```text
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
leader-epoch-checkpoint
partition.metadata
```

Записи лежат в файле `.log`. Журнал партиции разбит на **сегменты** — файлы, имя которых равно смещению первой записи в них (здесь 0). Сегменты нужны, чтобы старые данные удалять целыми файлами. `.index` и `.timeindex` помогают быстро найти запись по смещению или времени. Содержимое сегмента можно посмотреть утилитой `kafka-dump-log.sh` (вывод сокращён):

```bash
docker exec kafka /opt/kafka/bin/kafka-dump-log.sh --print-data-log --files /tmp/kafka-logs/orders-1/00000000000000000000.log
```

```text
offset: 0 CreateTime: 1797963499154 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 2, "customer": "boris", "total": 12}
offset: 1 CreateTime: 1797963499155 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 5, "customer": "boris", "total": 20}
offset: 2 CreateTime: 1797963539142 keySize: 5 valueSize: 49 sequence: -1 headerKeys: [] key: boris payload: {"order_id": 7, "customer": "boris", "total": 99}
```

Это и есть журнал: три заказа `boris` по порядку, смещения 0, 1, 2. Брокер хранит те самые байты, что отправил производитель, и ничего не знает о JSON. Сегменты и индексы подробно разобраны в [экспертной теории](expert.ru.md).

## Когда использовать

**Kafka подходит, если:**

- **Одно событие нужно многим независимым потребителям.** Как наш заказ: склад, биллинг, аналитика, рассылка. Новый потребитель подключается без изменений у производителя.
- **Нужно перечитывать историю.** Например, пересчитать отчёт после исправления ошибки, наполнить новый сервис прошлыми событиями или восстановить состояние после сбоя.
- **Поток большой.** Сотни тысяч и миллионы событий в секунду: клики, логи, метрики, телеметрия. Партиции позволяют распределить этот поток по многим машинам.
- **Нужен порядок по ключу.** Например, все события одного заказа или одного счёта обрабатываются по порядку.
- **Данные нужно передать между системами.** Из базы данных — в поиск, аналитику, хранилище ([Kafka Connect](../08-kafka-connect/overview.ru.md)).

**Kafka не подходит или избыточна, если:**

- **Нужна очередь задач с подтверждением каждого сообщения**: повтор отдельной упавшей задачи, приоритеты, отложенная доставка, сложная маршрутизация по правилам. Лучше [RabbitMQ](../../../rabbitmq/overview.ru.md). В Kafka 4 есть share groups — режим, похожий на очередь, с подтверждением отдельных записей. Подробнее о выборе между ними — в [рецепте с повторами](../../recipes/consumer-with-retries/overview.ru.md).
- **Нужен ответ на запрос.** «Посчитай цену и верни» — это вызов HTTP или [gRPC](../../../grpc-and-protobuf/overview.ru.md), а не событие.
- **Сообщений мало, а инфраструктуры хочется меньше.** Тысяча событий в день спокойно проходит через таблицу в PostgreSQL или Redis. Кластер Kafka нужно эксплуатировать: следить за дисками, репликацией, обновлениями.
- **Нужны произвольные запросы к данным.** «Все заказы `alice` за май» — это запрос к базе данных. Kafka умеет читать только последовательно, начиная со смещения.

**Сравнение с аналогами:**

| Критерий | Kafka | [RabbitMQ](../../../rabbitmq/overview.ru.md) | [Redis Streams](../../../redis/modules/08-pubsub-and-streams/overview.ru.md) | Таблица в БД как очередь | Прямой вызов HTTP |
|---|---|---|---|---|---|
| Модель | журнал с позициями читателей | очереди и маршрутизация через обменники | журнал в памяти с группами потребителей | строки с отметкой «обработано» | запрос и ответ |
| Повторное чтение истории | да, в пределах срока хранения | нет у классических очередей (есть у RabbitMQ Streams) | да, пока поток не обрезан | если строки не удалять | нет |
| Подтверждение отдельного сообщения | нет, фиксируется позиция в партиции (кроме share groups) | да | да | да, обновлением строки | — |
| Порядок | внутри партиции | внутри очереди при одном потребителе | внутри потока | по запросу `ORDER BY` | — |
| Масштаб потока | очень большой, горизонтально через партиции | средний и большой | ограничен памятью узла | малый и средний | зависит от получателя |
| Получатель недоступен | события ждут в журнале | сообщения ждут в очереди | события ждут в потоке | строки ждут в таблице | вызов падает |
| Эксплуатация | кластер, диски, мониторинг отставания | кластер, проще для небольших нагрузок | обычно уже есть Redis | уже есть база | ничего нового |

Внутри Kafka тоже есть выбор: одна тема или несколько, сколько партиций, какой ключ. Об этом — модули [02](../02-producers/overview.ru.md) и [04](../04-topics-and-retention/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Запустите create_topic.py второй раз. Что произойдёт?</summary>

Программа упадёт с исключением:

```text
cimpl.KafkaException: KafkaError{code=TOPIC_ALREADY_EXISTS,val=36,str="Topic 'orders' already exists."}
```

Тема уже есть, а `future.result()` превращает ошибку в исключение. В настоящем коде такую ошибку обычно перехватывают и считают успехом: тема нужна, и она есть.

</details>

<details>
<summary>2. Поменяйте в consume_orders.py earliest на latest и запустите с новой группой analytics. Что она прочитает?</summary>

Ничего:

```text
[analytics] done
```

Новая группа с `latest` начинает с конца журнала, а новых записей за время работы программы не было. Старые заказы для неё как будто не существуют, хотя лежат в теме.

</details>

<details>
<summary>3. Что покажет positions.py, если запустить его после всех шагов?</summary>

`high` у партиции 1 станет 3 из-за седьмого заказа. Склад прочитал его и стоит на 3, а биллинг — нет и стоит на 2. Это то же отставание в одну запись, что показала `kafka-consumer-groups.sh`. Группа `email` прочитала только седьмой заказ, и после `close()` у неё есть закладка — но только по партиции 1, где этот заказ лежит: `1 → 3`.

</details>

<details>
<summary>4. Как прочитать все заказы ещё раз той же группой warehouse?</summary>

Нужно передвинуть закладку группы назад. Это делается, когда в группе нет работающих потребителей:

```bash
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group warehouse --topic orders --reset-offsets --to-earliest --execute
```

После этого `python consume_orders.py` снова выведет все заказы. Сдвиг позиций и другие способы разобраны в [модуле 03](../03-consumers-and-groups/overview.ru.md).

</details>

## Начать заново

Удалить тему и позиции групп, чтобы пройти модуль с начала:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic orders
docker exec kafka /opt/kafka/bin/kafka-consumer-groups.sh --bootstrap-server localhost:9092 --delete --group warehouse --group billing
```

```text
Deletion of requested consumer groups ('warehouse', 'billing') was successful.
```

Удалить брокер вместе со всеми данными: `docker rm -f kafka`.

## Типичные ошибки новичков

- ❌ Думать, что прочитанное сообщение исчезает → ✅ записи хранятся до истечения срока хранения, их читают сколько угодно групп.
- ❌ Ожидать порядок по всей теме → ✅ порядок гарантирован только внутри партиции, поэтому связанные события получают один ключ.
- ❌ Новая группа с настройками по умолчанию «ничего не читает» → ✅ по умолчанию `auto.offset.reset=latest`; чтобы прочитать историю, нужен `earliest`.
- ❌ Ждать, что `auto.offset.reset` перечитает тему при каждом запуске → ✅ он действует только для группы без сохранённой позиции.
- ❌ Не вызывать `flush()` в короткой программе → ✅ записи останутся в буфере клиента и не дойдут до брокера.
- ❌ Не проверять `err` в отчёте о доставке и `msg.error()` при чтении → ✅ ошибки приходят через эти поля, а не исключениями.
- ❌ Создавать тему с `replication_factor` больше числа брокеров → ✅ копий не может быть больше, чем брокеров.

## Итоги

- Kafka хранит события в **журнале**: записи дописываются в конец и не удаляются при чтении.
- **Тема** делится на **партиции**. Запись адресуется парой «партиция и смещение», а порядок гарантирован внутри партиции.
- Производитель выбирает партицию по **ключу**: один ключ — одна партиция.
- Каждая **группа потребителей** хранит свою позицию, поэтому независимые сервисы читают одни и те же данные и продолжают после перезапуска.
- `auto.offset.reset` решает, откуда начать группе без позиции: `earliest` или `latest` (по умолчанию).
- Kafka хороша для потоков событий с многими потребителями и историей. Для очереди задач и запросов-ответов есть более подходящие инструменты.

**Дальше:** `produce` и `flush()` здесь просто доставляли записи. А что если брокер недоступен, запись слишком большая или ключа нет? Что значит «брокер подтвердил»? Это [модуль 02 · Производители](../02-producers/overview.ru.md). А что внутри у одного брокера, — режим KRaft, конфигурация и хранение позиций групп, — разобрано в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — брокер, KRaft, конфигурация, позиции групп
- Следующий модуль: [02 · Производители](../02-producers/overview.ru.md)
- Аналог в другом треке: [RabbitMQ: основы AMQP](../../../rabbitmq/modules/01-messaging-basics/overview.ru.md)
- Потоки в памяти: [Redis: Pub/Sub и Streams](../../../redis/modules/08-pubsub-and-streams/overview.ru.md)
- Инструменты: [Kafka CLI](../../tools/kafka-cli/overview.ru.md), [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)

## Источники

- [Apache Kafka: Introduction](https://kafka.apache.org/intro)
- [Apache Kafka: Design](https://kafka.apache.org/documentation/#design)
- [Apache Kafka: Consumer configs — auto.offset.reset](https://kafka.apache.org/documentation/#consumerconfigs_auto.offset.reset)
- [librdkafka: CONFIGURATION.md — partitioner](https://github.com/confluentinc/librdkafka/blob/master/CONFIGURATION.md)
- [confluent-kafka-python: API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html)
