---
title: "Репликация и доступность: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 07-replication-and-availability
part: 2
tags: [kafka, replication, isr, leader, min-insync-replicas, availability, fault-tolerance]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Репликация и доступность: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [02 · Производители](../02-producers/basics.ru.md), [06 · Схемы и сериализация](../06-schemas-and-serialization/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Все прошлые опыты шли на одном брокере. В производстве так нельзя: диск или сервер выходит из строя, и тогда заказы, лежавшие на нём, потеряны, а новые некуда записывать. Нужно, чтобы отказ одной машины не останавливал магазин и не уничтожал данные. Вопросы:

1. **Как Kafka хранит копии данных** на нескольких брокерах и кто из них главный?
2. **Что происходит при отказе брокера** и что видит приложение?
3. **Сколько брокеров может отказать**, чтобы запись продолжала работать и данные не терялись?

В [модуле 02](../02-producers/basics.ru.md#подтверждения-брокера-acks) уже встречались `acks` и «синхронные реплики». Здесь эти понятия обретают смысл. После модуля вы сможете выбрать коэффициент репликации и `min.insync.replicas`, прочитать состояние партиции (лидер, реплики, ISR) и объяснить, почему запись при `acks=all` останавливается, а при `acks=1` продолжается.

## Лидеры, фолловеры и ISR

Каждая партиция хранится на нескольких брокерах: это её **реплики** (replicas). Число реплик называют **коэффициентом репликации** (replication factor, RF). Одна из реплик — **лидер** (leader): через него идут все записи и чтения партиции. Остальные — **фолловеры** (followers): они постоянно подтягивают новые записи с лидера и хранят копию.

Аналогия — основной экземпляр документа в главном офисе и копии в филиалах. Правки вносят только в основной экземпляр, а филиалы синхронизируются с ним. Если главный офис недоступен, роль основного назначают одному из филиалов, у которого свежая копия.

**ISR** (in-sync replicas, синхронные реплики) — реплики, которые не отстают от лидера. Лидер входит в ISR всегда. Только из ISR можно выбрать нового лидера без потери подтверждённых записей: у отставшей копии не хватает последних записей.

```mermaid
flowchart LR
    P[Производитель] -->|запись| L[Брокер 3<br/>лидер партиции 0]
    L -->|копирует| F1[Брокер 1<br/>фолловер]
    L -->|копирует| F2[Брокер 2<br/>фолловер]
    C[Потребитель] -->|чтение| L
    subgraph ISR[ISR партиции 0: брокеры 3, 1, 2]
        L
        F1
        F2
    end
```

## Подготовка

Нужен кластер из **трёх брокеров**. Остановите прежние контейнеры Kafka (`docker rm -f kafka`, `docker compose down` в каталоге с файлом из модуля 06), чтобы освободить порты. Сохраните как `compose.yaml`:

```yaml
services:
  kafka1:
    image: apache/kafka:4.3.1
    container_name: kafka1
    ports: ["9091:9091"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 1
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9091,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9091,INTERNAL://kafka1:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0

  kafka2:
    image: apache/kafka:4.3.1
    container_name: kafka2
    ports: ["9092:9092"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 2
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9092,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9092,INTERNAL://kafka2:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0

  kafka3:
    image: apache/kafka:4.3.1
    container_name: kafka3
    ports: ["9093:9093"]
    environment:
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
      KAFKA_NODE_ID: 3
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: HOST://:9093,INTERNAL://:19092,CONTROLLER://:29093
      KAFKA_ADVERTISED_LISTENERS: HOST://localhost:9093,INTERNAL://kafka3:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: HOST:PLAINTEXT,INTERNAL:PLAINTEXT,CONTROLLER:PLAINTEXT
      KAFKA_INTER_BROKER_LISTENER_NAME: INTERNAL
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:29093,2@kafka2:29093,3@kafka3:29093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 3
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 2
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0
```

Каждый узел выполняет сразу две роли (`broker` и `controller`); три контроллера образуют кворум, который хранит сведения о кластере ([модуль 01](../01-kafka-basics/basics.ru.md#подготовка), режим KRaft). У каждого брокера свой порт на хосте: 9091, 9092 и 9093. Запустите и проверьте:

```bash
docker compose up -d
docker exec kafka1 /opt/kafka/bin/kafka-broker-api-versions.sh --bootstrap-server kafka1:19092 | grep -c "id:"
```

```text
3
```

Три брокера отвечают. Общий файл `cluster.py` — помощники для опытов:

```python
import time

from confluent_kafka import KafkaException
from confluent_kafka.admin import AdminClient, NewTopic

# Any live broker is enough to find the cluster; list all three so the client survives one failure
BOOTSTRAP = "localhost:9091,localhost:9092,localhost:9093"


def fresh_topic(name, partitions=3, replication=3, config=None):
    """Delete the topic if it exists and create it again, empty."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    if name in admin.list_topics(timeout=10).topics:
        admin.delete_topics([name])[name].result()
        while name in admin.list_topics(timeout=10).topics:
            time.sleep(0.5)
    while True:
        try:
            new_topic = NewTopic(name, num_partitions=partitions, replication_factor=replication, config=config or {})
            admin.create_topics([new_topic])[name].result()
            break
        except KafkaException as e:
            if "TOPIC_ALREADY_EXISTS" not in str(e):
                raise
            time.sleep(0.5)
    while name not in admin.list_topics(timeout=10).topics:
        time.sleep(0.2)


def describe(name):
    """One line per partition: leader, replicas and the in-sync replicas (ISR)."""
    admin = AdminClient({"bootstrap.servers": BOOTSTRAP})
    topic = admin.list_topics(name, timeout=10).topics[name]
    lines = []
    for partition_id, p in sorted(topic.partitions.items()):
        lines.append(f"p{partition_id} leader={p.leader} replicas={list(p.replicas)} isr={sorted(p.isrs)}")
    return lines
```

- `BOOTSTRAP` перечисляет все три брокера: клиенту достаточно любого живого, а при отказе одного он найдёт другие.
- `fresh_topic` теперь принимает коэффициент репликации.
- `describe` печатает по строке на партицию: лидер, список реплик и ISR.

## Репликация

Создадим тему с тремя партициями и тремя копиями каждой. Настройка `min.insync.replicas=2` понадобится чуть позже.

`create.py`:

```python
from cluster import describe, fresh_topic

# 3 partitions, 3 copies of each; a write with acks=all needs at least 2 in-sync copies
fresh_topic("replicated", partitions=3, replication=3, config={"min.insync.replicas": "2"})
print("\n".join(describe("replicated")))
```

```text
p0 leader=3 replicas=[3, 1, 2] isr=[1, 2, 3]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2, 3]
p2 leader=2 replicas=[2, 3, 1] isr=[1, 2, 3]
```

Разбор строки `p0 leader=3 replicas=[3, 1, 2] isr=[1, 2, 3]`:

- `leader=3` — партицию 0 обслуживает брокер 3. Лидеры разных партиций **распределены** по брокерам (3, 1, 2): нагрузка делится между машинами.
- `replicas=[3, 1, 2]` — копии лежат на брокерах 3, 1 и 2. Первый в списке — **предпочтительный лидер**: кластер старается держать лидером именно его.
- `isr=[1, 2, 3]` — все три копии синхронны.

## Отказ лидера

Остановим брокера 3 — лидера партиции 0 — и посмотрим на состояние, затем запишем по одной записи в каждую партицию с `acks=all`. Программа `send.py` принимает значение `acks` аргументом.

`state.py`:

```python
from cluster import describe

print("\n".join(describe("replicated")))
```

`send.py`:

```python
import sys

from confluent_kafka import Producer

from cluster import BOOTSTRAP

acks = sys.argv[1]
results = []


def on_delivery(err, msg):
    results.append("ok" if err is None else err.name())


producer = Producer({"bootstrap.servers": BOOTSTRAP, "acks": acks, "message.timeout.ms": 10000})
for i in range(3):
    producer.produce("replicated", value=f"order-{i}".encode(), partition=i, on_delivery=on_delivery)
producer.flush()
print(f"acks={acks}: {sorted(results)}")
```

```bash
docker stop kafka3
python state.py
python send.py all
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1, 2]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2]
p2 leader=2 replicas=[2, 3, 1] isr=[1, 2]
acks=all: ['ok', 'ok', 'ok']
```

Через несколько секунд после остановки:

- Лидером партиции 0 стал брокер 1: кластер выбрал нового лидера среди реплик из ISR. Клиент обновил метаданные и нашёл его сам, поэтому приложению не пришлось ничего перенастраивать.
- Из ISR выбыл брокер 3 (`isr=[1, 2]` у всех партиций). Список `replicas` не изменился: брокер 3 по-прежнему числится репликой, но отстаёт от лидеров.
- Запись с `acks=all` продолжает проходить: синхронных реплик осталось две.

## `acks` и `min.insync.replicas`

Надёжность записи определяют две настройки, которые работают только вместе:

- `acks=all` ([модуль 02](../02-producers/basics.ru.md#подтверждения-брокера-acks)) — запись подтверждается, когда её приняли **все** реплики из текущего ISR;
- `min.insync.replicas` (настройка темы; у нашей темы 2) — **минимальное** число реплик в ISR, при котором лидер вообще принимает запись с `acks=all`. Если реплик в ISR меньше, запись отклоняется.

Без второй настройки `acks=all` ничего не гарантирует: когда ISR сжался до одного лидера, «все синхронные реплики» — это один лидер, и запись подтверждена одной копией. `min.insync.replicas=2` запрещает такое: запись подтверждена минимум на двух брокерах.

Остановим и второго брокера: остался один из трёх.

```bash
docker stop kafka2
python state.py
python send.py all
python send.py 1
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1]
p1 leader=1 replicas=[1, 2, 3] isr=[1]
p2 leader=1 replicas=[2, 3, 1] isr=[1]
acks=all: ['_MSG_TIMED_OUT', '_MSG_TIMED_OUT', '_MSG_TIMED_OUT']
acks=1: ['ok', 'ok', 'ok']
```

- С `acks=all` записи **не принимаются**: в ISR одна реплика, а нужно минимум две. Клиент несколько раз пробует отправить запись и по истечении `message.timeout.ms` получает `_MSG_TIMED_OUT`. Система предпочла остановить запись, чтобы не создать видимость надёжности.
- С `acks=1` записи проходят: лидер жив, и ему этого достаточно. Но они **не защищены**: подтвердил только лидер, и если он выйдет из строя до того, как копии получат запись, она будет потеряна.

Это компромисс между доступностью и надёжностью: при `acks=all` и `min.insync.replicas=2` Kafka выбирает надёжность и останавливает запись, а при `acks=1` — доступность ценой возможной потери.

## Восстановление

Запустим остановленных брокеров.

```bash
docker start kafka2 kafka3
python state.py
```

```text
p0 leader=1 replicas=[3, 1, 2] isr=[1, 2, 3]
p1 leader=1 replicas=[1, 2, 3] isr=[1, 2, 3]
p2 leader=1 replicas=[2, 3, 1] isr=[1, 2, 3]
```

Через полминуты брокеры догнали лидеров и вернулись в ISR: везде `isr=[1, 2, 3]`. Запись с `acks=all` снова работает. Лидеры при этом **не вернулись** к предпочтительным: лидером всех трёх партиций остался брокер 1. Перераспределение лидеров к предпочтительным выполняется отдельно (периодической проверкой брокера, настройка `auto.leader.rebalance.enable`) и в опыте ещё не произошло.

## Когда использовать

Три настройки задают, какие отказы система переживает:

| RF | `min.insync.replicas` | `acks` | Что переносит | Что теряет |
|---|---|---|---|---|
| 1 | 1 | любой | ничего: один брокер | отказ брокера = потеря данных и доступности |
| 2 | 2 | `all` | потерю данных не допускает | при отказе любого брокера запись останавливается |
| 3 | 2 | `all` | **отказ одного брокера:** запись и чтение продолжаются, данные не теряются | при отказе двух запись останавливается (чтение остаётся) |
| 3 | 1 | `all` | отказ двух брокеров: запись продолжается | подтверждение может лежать на одной копии: потеря при отказе лидера |
| 3 | любой | `1` | запись продолжается при любом отказе, пока жив лидер | подтверждение у одного лидера: возможна потеря |

Обычный выбор для важных данных: RF=3, `min.insync.replicas=2`, `acks=all`. Для логов и метрик, где потеря малой доли допустима, а доступность важнее, берут `acks=1` или меньший RF.

**Сколько брокеров нужно:** RF не может превышать число брокеров. Тема с RF=4 на трёх брокерах не создаётся. Для RF=3 нужно минимум три брокера, и чтобы переживать отказ одного без остановки записи, при `min.insync.replicas=2` нужен ещё и запас: три брокера выдерживают отказ одного, а второй отказ уже останавливает запись.

**Сравнение с аналогами:**

| Критерий | Репликация партиций Kafka | Кворумные очереди [RabbitMQ](../../../rabbitmq/overview.ru.md) | Репликация БД (primary и реплики) |
|---|---|---|---|
| Единица репликации | партиция | очередь | вся база или таблица |
| Кто принимает запись | лидер партиции (у разных партиций разные лидеры) | лидер очереди | основной узел |
| Подтверждение | `acks` + `min.insync.replicas` | подтверждение большинства узлов | синхронная или асинхронная репликация |
| Нагрузка по узлам | лидеры распределены по брокерам | лидеры очередей на разных узлах | запись на одном узле |
| Выбор нового лидера | автоматический, из ISR | автоматический, по кворуму | автоматический или ручной |

## Попробуйте сами

<details>
<summary>1. После остановки одного брокера изменился ли список replicas в state.py?</summary>

Нет. `replicas` показывает, где **должны** лежать копии, и остаётся прежним (`replicas=[3, 1, 2]`). Меняется только `isr`: брокер 3 выбыл из синхронных реплик (`isr=[1, 2]`).

</details>

<details>
<summary>2. Что произойдёт при создании темы с replication=4 на трёх брокерах?</summary>

Создание завершится ошибкой: `INVALID_REPLICATION_FACTOR - Unable to replicate the partition 4 time(s): The target replication factor of 4 cannot be reached because only 3 broker(s) are registered or some brokers have all their log directories cordoned.` Копий не может быть больше, чем брокеров.

</details>

<details>
<summary>3. Создайте тему с `min.insync.replicas` равным 1, остановите два брокера и отправьте записи с acks=all. Что получится?</summary>

Записи пройдут (`['ok', 'ok', 'ok']`): для ISR из одного лидера минимум 1 выполнен. Но `acks=all` здесь означает «подтвердил один лидер», то есть защиты от потери нет. Именно поэтому `acks=all` без `min.insync.replicas` не гарантирует надёжность.

</details>

<details>
<summary>4. Как сделать так, чтобы лидеры вернулись к предпочтительным сразу после восстановления?</summary>

Запустить выбор предпочтительных лидеров вручную: утилита `kafka-leader-election.sh` с типом `PREFERRED`. Автоматически это делает периодическая проверка брокера, но не мгновенно.

</details>

## Типичные ошибки новичков

- ❌ RF=1 в рабочей системе → ✅ минимум RF=3 для важных тем.
- ❌ `acks=all` при `min.insync.replicas=1` → ✅ `all` защищает только вместе с `min.insync.replicas` не меньше 2.
- ❌ `acks=1` для важных данных → ✅ запись, подтверждённая лишь лидером, теряется при его отказе.
- ❌ Считать, что после восстановления лидеры вернутся на места сразу → ✅ они могут остаться на других брокерах.
- ❌ Два брокера «для надёжности» с RF=2 → ✅ при `min.insync.replicas=2` отказ любого из двух остановит запись; для переносимости отказа нужны три брокера и RF=3.
- ❌ Путать `replicas` и `isr` → ✅ `replicas` — где должны быть копии, `isr` — какие копии сейчас синхронны.

## Итоги

- Партиция хранится на нескольких брокерах: лидер принимает записи и чтения, фолловеры копируют данные.
- ISR — реплики, не отстающие от лидера; новый лидер выбирается только из них.
- При отказе лидера кластер за секунды выбирает нового, клиенты находят его сами.
- `acks=all` надёжен только вместе с `min.insync.replicas` не меньше 2: тогда запись подтверждена минимум двумя брокерами.
- Если синхронных реплик меньше `min.insync.replicas`, запись с `acks=all` останавливается: надёжность выбрана вместо доступности.
- Для важных данных: RF=3, `min.insync.replicas=2`, `acks=all`; такой кластер переносит отказ одного брокера.

**Дальше:** Kafka хранит и реплицирует данные, а как загрузить в неё содержимое баз данных и файлов, не написав производителя вручную? [Модуль 08 · Kafka Connect](../08-kafka-connect/overview.ru.md) показывает готовый механизм переноса данных. Как устроены кворум контроллеров и выбор лидера, разобрано в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — кворум контроллеров, выбор лидера
- Раньше: [06 · Схемы и сериализация](../06-schemas-and-serialization/basics.ru.md), [02 · Производители](../02-producers/basics.ru.md)
- Следующий модуль: [08 · Kafka Connect](../08-kafka-connect/overview.ru.md)
- Аналог в другом треке: [RabbitMQ: кластеризация и кворумные очереди](../../../rabbitmq/modules/08-clustering/basics.ru.md)

## Источники

- [Apache Kafka: Replication](https://kafka.apache.org/documentation/#replication)
- [Apache Kafka: Topic configs — min.insync.replicas](https://kafka.apache.org/documentation/#topicconfigs_min.insync.replicas)
- [Apache Kafka: Producer configs — acks](https://kafka.apache.org/documentation/#producerconfigs_acks)
- [Apache Kafka: Broker configs — auto.leader.rebalance.enable](https://kafka.apache.org/documentation/#brokerconfigs_auto.leader.rebalance.enable)
