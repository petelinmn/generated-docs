---
title: "Мониторинг: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [kafka, monitoring, consumer-lag, jmx, metrics, operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Мониторинг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md), [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Система заказов работает: производители пишут, потребители (склад, доставка, письма) читают. Но «работает» нужно проверять: потребитель может зависнуть или не успевать за потоком, и заказы будут обрабатываться с опозданием на часы, хотя ошибок нигде нет. Брокер не выдаст исключение, если читатель молчит. Нужен показатель, который говорит, успевают ли потребители.

Модуль отвечает на вопросы:

1. **Что такое отставание (lag)** и как его прочитать из консоли и из кода?
2. **Как узнать состояние группы потребителей:** кто в ней, какие партиции у кого?
3. **Какие сигналы, кроме lag, говорят о здоровье кластера** и как строить тревоги?

В [модуле 03](../03-consumers-and-groups/basics.ru.md) потребитель фиксирует смещения в группе, в [модуле 07](../07-replication-and-availability/basics.ru.md) появилось понятие ISR. Здесь они используются как показатели. После модуля вы сможете измерить отставание каждой группы, объяснить, как читать вывод `kafka-consumer-groups.sh`, и отличить проблему потребителей от проблемы брокера.

## Что такое lag

Потребитель читает партицию по смещению (offset) и периодически **фиксирует** (commit) его в группе. Конец журнала растёт, пока производители пишут. Разница между концом журнала и зафиксированным смещением — **отставание** (lag): сколько записей потребитель ещё не обработал.

Аналогия — очередь заказов на складе. Приёмка кладёт заказы на полку (конец журнала), сборщик берёт их по порядку и ставит закладку на последнем собранном (зафиксированное смещение). Число заказов между закладкой и концом полки — отставание. Если оно растёт, сборщик не успевает или не работает.

```mermaid
flowchart LR
    subgraph Партиция
        A[0..99<br/>обработано] --> B[100..299<br/>lag = 200] 
    end
    CO[зафиксированное смещение = 100] -.-> B
    LE[конец журнала = 300] -.-> B
```

Отставание — главный показатель здоровья потребителей: оно отвечает на вопрос «успевают ли они».

## Подготовка

Нужен брокер из [модуля 01](../01-kafka-basics/basics.ru.md#подготовка) (контейнер `kafka`, порт 9092) и `confluent-kafka`. Помощники — файл `kafka_utils.py`:

```python
import os
import subprocess
import time

from confluent_kafka import Consumer, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
CONTAINER = "kafka"


def kafka(tool, *args):
    """Run a Kafka CLI tool inside the broker container and return its output."""
    command = ["docker", "exec", CONTAINER, f"/opt/kafka/bin/{tool}",
               "--bootstrap-server", "localhost:9092", *args]
    # MSYS_NO_PATHCONV keeps Git Bash on Windows from rewriting the /opt/... path
    result = subprocess.run(command, capture_output=True, text=True,
                            env={**os.environ, "MSYS_NO_PATHCONV": "1"})
    return (result.stdout + result.stderr).strip()


def fresh_topic(name, partitions=3):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            admin.create_topics([NewTopic(name, partitions, 1)])[name].result()
            break
        except Exception as e:
            if "ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def produce(topic, count, partitions=3):
    """Write `count` records, spread evenly: record i goes to partition i % partitions."""
    producer = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(count):
        producer.produce(topic, f"order-{i}".encode(), partition=i % partitions)
    producer.flush()
```

- `kafka` запускает утилиту Kafka внутри контейнера брокера и возвращает её вывод.
- `fresh_topic` пересоздаёт пустую тему.
- `produce` пишет записи равномерно по партициям: lag в опытах получается предсказуемым.

## Отставание в консоли

Опыт: в тему `orders-mon` из трёх партиций записано 900 записей (по 300 в каждую). Группа `shipping` читает их, но партицию 0 обрабатывает медленно: из неё прочитано 100 записей, из двух других — все 300. Потребитель фиксирует смещения и показывает состояние группы.

`lag_console.py`:

```python
from confluent_kafka import Consumer, TopicPartition

from kafka_utils import BOOTSTRAP, fresh_topic, kafka, produce

fresh_topic("orders-mon")
produce("orders-mon", 900)  # 300 records in each of the 3 partitions

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "shipping",
                     "auto.offset.reset": "earliest", "enable.auto.commit": False})
consumer.subscribe(["orders-mon"])

# How many records to read from each partition: partition 0 is processed slowly
limits = {0: 100, 1: 300, 2: 300}
counts = {0: 0, 1: 0, 2: 0}
while counts != limits:
    msg = consumer.poll(2.0)
    if msg is None or msg.error():
        continue
    p = msg.partition()
    counts[p] += 1
    if counts[p] == limits[p]:
        consumer.pause([TopicPartition("orders-mon", p)])  # nothing more from this partition
consumer.commit(asynchronous=False)
print("consumed and committed:", counts)

print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--state"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--members"))
consumer.close()
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "shipping", "--state"))
```

```text
consumed and committed: {0: 100, 1: 300, 2: 300}
GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID                                  HOST            CLIENT-ID
shipping        orders-mon      0          100             300             200             rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
shipping        orders-mon      1          300             300             0               rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
shipping        orders-mon      2          300             300             0               rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
shipping        localhost:9092  (1)       range                Stable               1
GROUP           CONSUMER-ID                                  HOST            CLIENT-ID       #PARTITIONS     
shipping        rdkafka-94e774cc-d954-4c6f-ab68-a22d3ff5770a /172.19.0.1     rdkafka         3
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
shipping        localhost:9092  (1)       -                    Empty                0
```

## Утилита kafka-consumer-groups

Первый вывод — таблица `--describe` по группе. Разбор столбцов:

- `CURRENT-OFFSET` — зафиксированное смещение группы (закладка), `LOG-END-OFFSET` — конец журнала, `LAG` — их разность.
- Партиция 0: закладка на 100, конец журнала 300, отставание 200. В партициях 1 и 2 отставания нет.
- `CONSUMER-ID`, `HOST`, `CLIENT-ID` показывают, какой участник группы владеет партицией.
- Суммарное отставание группы — сумма по партициям (200), но смотреть нужно **и на сумму, и на максимум**: одна отставшая партиция теряется в среднем. Именно по ней начнёт копиться задержка заказов, ключи которых попали в эту партицию.

## Состояние группы и участники

Опции `--state` и `--members` отвечают на вопрос «кто и в каком состоянии»:

- `STATE Stable` — группа работает, партиции распределены, `#MEMBERS 1` — один участник; `ASSIGNMENT-STRATEGY range` — способ раздачи партиций ([модуль 03](../03-consumers-and-groups/basics.ru.md)).
- В `--members` у участника `#PARTITIONS 3`: ему достались все три партиции.
- После закрытия потребителя последний вывод показывает `Empty` и `#MEMBERS 0`: группа без участников, но смещения сохранены (отставание по-прежнему видно в `--describe`).
- Состояния `PreparingRebalance` и `CompletingRebalance` означают перебалансировку; частые перебалансировки останавливают чтение.
- Список всех групп — `kafka-consumer-groups.sh --list`.

## Lag в коде приложения

Консольная утилита подходит человеку. Для автоматических тревог отставание считают в коде: конец журнала возвращает `get_watermark_offsets`, зафиксированное смещение — `committed`.

`lag_code.py`:

```python
import time

from confluent_kafka import Consumer, TopicPartition

from kafka_utils import BOOTSTRAP, produce


def lag(group, topic):
    """Lag per partition: end offset minus committed offset, computed on the client."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": group, "enable.auto.commit": False})
    partitions = [TopicPartition(topic, p) for p in consumer.list_topics(topic).topics[topic].partitions]
    committed = {tp.partition: tp.offset for tp in consumer.committed(partitions)}
    result = {}
    for tp in partitions:
        low, high = consumer.get_watermark_offsets(tp)
        done = committed[tp.partition] if committed[tp.partition] >= 0 else low  # no commit yet: count from the start
        result[tp.partition] = high - done
    consumer.close()
    return result


per_partition = lag("shipping", "orders-mon")
print("lag by partition:", per_partition, "total:", sum(per_partition.values()), "max:", max(per_partition.values()))
print("new group:", lag("brand-new", "orders-mon"))

produce("orders-mon", 300)  # nobody in the "shipping" group is reading now
print("after 300 more: total", sum(lag("shipping", "orders-mon").values()))
time.sleep(3)
print("a bit later:    total", sum(lag("shipping", "orders-mon").values()))
```

```text
lag by partition: {0: 200, 1: 0, 2: 0} total: 200 max: 200
new group: {0: 300, 1: 300, 2: 300}
after 300 more: total 500
a bit later:    total 500
```

- Первая строка совпадает с консольным выводом: `{0: 200, 1: 0, 2: 0}`.
- У новой группы `brand-new` ничего не зафиксировано (`committed` возвращает отрицательное смещение), и отставание считается от начала журнала: 300 на партицию. Без этой проверки получилось бы отрицательное число.
- Вспомогательная функция открывает потребителя только чтобы спросить смещения, группа при этом не меняется.

## Растущий lag

Последние строки опыта: в тему дописано ещё 300 записей, а потребителей группы `shipping` нет. Отставание выросло с 200 до 500 и через три секунды не изменилось: никто не опрашивает брокер. Тревогу строят не по значению (оно может быть большим и нормальным после пакетной загрузки), а по **тренду**: отставание, которое растёт или не уменьшается в течение нескольких минут.

## Что делать, когда lag растёт

Рост отставания — симптом. Причину ищут по картине: какие партиции отстают, что с группой и что с потоком.

| Картина | Вероятная причина | Что делать |
|---|---|---|
| Отстаёт одна партиция, остальные в порядке | неравномерные ключи («горячий» ключ) или один медленный участник | проверить распределение ключей и `--members`: кто владеет партицией |
| Отстают все партиции, участников хватает | обработка записи медленнее, чем поток | ускорить обработку или добавить участников (не больше числа партиций, [модуль 03](../03-consumers-and-groups/basics.ru.md)) |
| Отстают все, состояние `PreparingRebalance` повторяется | частые перебалансировки: участники падают или слишком долго обрабатывают пачку | искать причину падений, проверить `max.poll.interval.ms` |
| Отставание растёт, состояние `Empty` | потребителей нет (упали или не запущены) | запустить потребителей |
| Отставание выросло скачком и затем падает | всплеск записи (пакетная загрузка) | ничего, если тренд идёт вниз |

Число участников группы не поможет, если партиций меньше: лишние участники остаются без работы. Поэтому число партиций выбирают с запасом ([модуль 04](../04-topics-and-retention/basics.ru.md)).

## Что смотреть, кроме lag

Lag отвечает только за потребителей. Состояние брокеров и записи проверяют другие показатели:

| Показатель | Что означает | Как посмотреть сейчас |
|---|---|---|
| Lag группы (сумма и максимум) | потребители не успевают | `kafka-consumer-groups.sh --describe` |
| Недореплицированные партиции | ISR сжался: брокер отстаёт или упал ([модуль 07](../07-replication-and-availability/basics.ru.md)) | `kafka-topics.sh --describe --under-replicated-partitions` (пустой вывод — норма) |
| Состояние группы | перебалансировки, нет участников | `--state` |
| Задержка запросов, диск, число соединений | брокер перегружен | метрики брокера (JMX), [продвинутая теория](advanced.ru.md) |

Проверка недореплицированных партиций на здоровом брокере:

```bash
docker exec kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --describe --under-replicated-partitions
```

Команда ничего не вывела: все партиции синхронны.

## Когда использовать

| Способ | Подходит | Не подходит, лучше взять … |
|---|---|---|
| `kafka-consumer-groups.sh` | разовая проверка человеком, отладка | постоянные тревоги → код или экспортёр метрик |
| Lag в коде приложения (`committed` + `get_watermark_offsets`) | свои проверки и тревоги, простая интеграция | сотни групп и дашборды → готовый экспортёр |
| Метрики брокера и клиента через JMX | состояние брокера, запросы, диск | один потребитель и быстрый взгляд → консоль |
| Готовая система наблюдения (Prometheus + экспортёр, Grafana, Burrow) | постоянный мониторинг, графики и тревоги | учебный стенд |

Сравнение с [RabbitMQ](../../../rabbitmq/modules/09-monitoring/basics.ru.md): там показатель «здоровья» — длина очереди и число неподтверждённых сообщений; в Kafka очередь не уменьшается при чтении, поэтому показатель — **разность позиции группы и конца журнала**.

## Попробуйте сами

<details>
<summary>1. Что покажет <code>--describe</code> для группы, которая ещё ничего не зафиксировала?</summary>

У такой группы нет зафиксированных смещений: в столбцах `CURRENT-OFFSET` и `LAG` стоят прочерки, а отставание нужно считать от начала журнала (в коде — от `low`). В опыте новая группа `brand-new` имеет lag 300 на каждую партицию.

</details>

<details>
<summary>2. Потребитель закрыт, но отставание не исчезло. Почему?</summary>

Зафиксированные смещения живут в группе, а не в процессе потребителя. После закрытия группа в состоянии `Empty`, смещения сохранены, а конец журнала продолжает расти: отставание остаётся или увеличивается.

</details>

<details>
<summary>3. Отставание в 5000 записей: это плохо?</summary>

Само число ничего не говорит. Если оно держится или уменьшается, потребитель справляется (например, после пакетной загрузки). Тревога нужна, когда отставание растёт или не уменьшается несколько минут.

</details>

## Типичные ошибки новичков

- ❌ Смотреть только суммарный lag → ✅ ещё и по партициям и максимум.
- ❌ Считать lag по числу записей в теме → ✅ lag — это конец журнала минус зафиксированное смещение группы.
- ❌ Не фиксировать смещения (`enable.auto.commit=False` и забытый `commit`) → ✅ иначе lag не уменьшается, хотя записи обработаны.
- ❌ Ждать, что lag упадёт при отсутствии `poll` → ✅ потребитель, не вызывающий `poll`, ничего не читает.
- ❌ Тревога по порогу значения → ✅ тревога по тренду.
- ❌ Игнорировать состояние `PreparingRebalance` → ✅ частые перебалансировки останавливают чтение.

## Итоги

- Lag — разность конца журнала и зафиксированного смещения группы; он показывает, успевают ли потребители.
- Консоль: `kafka-consumer-groups.sh --describe`, `--state`, `--members`; код: `committed` и `get_watermark_offsets`.
- Смотрите и сумму, и максимум по партициям; у группы без фиксаций lag считается от начала журнала.
- Тревогу строят по тренду отставания, а не по значению.
- Состояние брокеров показывают другие сигналы: недореплицированные партиции, метрики запросов и диска.

**Дальше:** отставание есть, и потребители работают — как заставить Kafka работать быстрее, и от чего зависит пропускная способность? Ответ — в [модуле 10 · Производительность](../10-performance/overview.ru.md). Метрики брокера через JMX и статистика клиента — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — JMX, метрики брокера, статистика клиента
- Раньше: [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md), [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md)
- Следующий модуль: [10 · Производительность](../10-performance/overview.ru.md)
- Аналог в RabbitMQ: [Мониторинг](../../../rabbitmq/modules/09-monitoring/basics.ru.md)

## Источники

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations (consumer groups)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
