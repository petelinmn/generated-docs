---
title: "Мониторинг: основы"
lang: ru
track: kafka
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Мониторинг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~1,5 ч

## Как проверялся код

Один брокер Apache Kafka 4.3.1 в Docker (`apache/kafka:4.3.1`, контейнер `kafka`, порт 9092) и `confluent-kafka` 2.16.2; выводы скопированы из запусков. Общая заготовка с помощниками: `kafka` запускает утилиту Kafka в контейнере, `fresh` пересоздаёт тему, `produce` публикует записи.
```python
import json, subprocess, time
from confluent_kafka import Consumer, Producer, TopicPartition
from confluent_kafka.admin import AdminClient, NewTopic

BOOTSTRAP = "localhost:9092"
admin = AdminClient({"bootstrap.servers": BOOTSTRAP})

def kafka(tool, *args):
    """Run a Kafka CLI tool inside the container and return its output."""
    cmd = ["docker", "exec", "kafka", f"/opt/kafka/bin/{tool}", "--bootstrap-server", "localhost:9092", *args]
    r = subprocess.run(cmd, capture_output=True, text=True)
    return (r.stdout + r.stderr).strip()

def fresh(topic, partitions=3):
    if topic in admin.list_topics().topics:
        admin.delete_topics([topic])[topic].result()
    time.sleep(1)
    admin.create_topics([NewTopic(topic, partitions, 1)])[topic].result()
    time.sleep(1)

def produce(topic, n, key_mod=None):
    p = Producer({"bootstrap.servers": BOOTSTRAP})
    for i in range(n):
        p.produce(topic, f"m{i}".encode(), key=None if key_mod is None else str(i % key_mod).encode())
    p.flush()
```

> На Windows в Git Bash перед командами `docker exec … /opt/kafka/…` задайте `MSYS_NO_PATHCONV=1`, иначе путь будет искажён.

## Что такое lag

Потребитель читает партицию по смещению (offset) и периодически **фиксирует** (commit) его в группе. Конец журнала растёт, пока производители пишут. Разница между ними — **отставание** (lag): сколько записей потребитель ещё не обработал. Это главный показатель здоровья потребителей: он отвечает на вопрос «успевают ли они».

Опыт: в тему `mon` из трёх партиций записано 900 записей, потребитель группы `mon-group` прочитал 600 и зафиксировал смещения:
```python
fresh("mon")
produce("mon", 900)                                         # about 300 per partition, no keys

consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "mon-group",
                     "auto.offset.reset": "earliest", "enable.auto.commit": False})
consumer.subscribe(["mon"])
taken = 0
while taken < 600:                                          # read 600 of 900 and commit
    msg = consumer.poll(2.0)
    if msg is not None and not msg.error():
        taken += 1
consumer.commit(asynchronous=False)
print("consumed and committed:", taken)
```

```text
consumed and committed: 600
```

## Утилита kafka-consumer-groups

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group"))
```

```text
GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID                                  HOST            CLIENT-ID
mon-group       mon             0          310             610             300             rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
mon-group       mon             1          150             150             0               rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
mon-group       mon             2          140             140             0               rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka
```

- `CURRENT-OFFSET` — зафиксированное смещение группы, `LOG-END-OFFSET` — конец журнала, `LAG` — их разность.
- Записи без ключей легли в партиции неравномерно (610, 150 и 140; в другом запуске 566, 167 и 167): lag есть только в нулевой партиции — 300 непрочитанных.
- Суммарный lag группы — сумма по партициям; смотреть полезно **и на сумму, и на максимум**: одна отставшая партиция скрывается в среднем.
- `CONSUMER-ID`, `HOST`, `CLIENT-ID` показывают, кто владеет партицией.

## Состояние группы и участники

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group", "--state"))
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group", "--members"))
print(kafka("kafka-consumer-groups.sh", "--list"))
```

```text
GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
mon-group       localhost:9092  (1)       range                Stable               1

GROUP           CONSUMER-ID                                  HOST            CLIENT-ID       #PARTITIONS
mon-group       rdkafka-10da25a8-3a71-4303-a4d5-700655991d4d /172.17.0.1     rdkafka         3
mon-group
```

Состояние `Stable` — группа работает, партиции распределены. Состояние `Empty` означает группу без участников (смещения сохранены), `PreparingRebalance` и `CompletingRebalance` — перебалансировку ([модуль 03](../03-consumers-and-groups/basics.ru.md)).

## Lag в коде приложения

Тот же lag считается на клиенте: конец журнала дают `get_watermark_offsets`, зафиксированные смещения — `committed`.
```python
def lag(group, topic, brokers=BOOTSTRAP):
    """Lag per partition: end offset minus committed offset (computed on the client)."""
    c = Consumer({"bootstrap.servers": brokers, "group.id": group, "enable.auto.commit": False})
    partitions = [TopicPartition(topic, p) for p in c.list_topics(topic).topics[topic].partitions]
    committed = {tp.partition: tp.offset for tp in c.committed(partitions)}
    result = {}
    for tp in partitions:
        low, high = c.get_watermark_offsets(tp)
        done = committed[tp.partition] if committed[tp.partition] >= 0 else low
        result[tp.partition] = high - done
    c.close()
    return result

print("lag by partition:", lag("mon-group", "mon"), "total:", sum(lag("mon-group", "mon").values()))
```

```text
lag by partition: {0: 300, 1: 0, 2: 0} total: 300
```

Если у партиции нет зафиксированного смещения (отрицательное значение), lag считают от начала журнала — иначе новая группа покажет отрицательное число.

## Растущий lag

Остановим чтение и продолжим писать:
```python
produce("mon", 300)                                         # the consumer is not polling now
print("after 300 more:  total lag", sum(lag("mon-group", "mon").values()))
time.sleep(3)
print("still stalled:   total lag", sum(lag("mon-group", "mon").values()))
```

```text
after 300 more:  total lag 600
still stalled:   total lag 600
```

Lag вырос с 300 до 600 и не падает: потребитель не опрашивает брокер. Тревогу строят не по значению, а по **тренду**: lag, который растёт или не уменьшается в течение нескольких минут.

## Типичные ошибки новичков

- ❌ Смотреть только суммарный lag → ✅ ещё и по партициям и максимум.
- ❌ Считать lag по числу записей в теме → ✅ lag — это конец журнала минус зафиксированное смещение группы.
- ❌ Не фиксировать смещения (`enable.auto.commit=False` и забытый `commit`) → ✅ иначе lag не уменьшается, хотя записи обработаны.
- ❌ Ждать, что lag упадёт при отсутствии `poll` → ✅ потребитель, не вызывающий `poll`, ничего не читает.
- ❌ Игнорировать состояние `PreparingRebalance` → ✅ частые перебалансировки останавливают чтение.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — JMX, метрики брокера, статистика клиента
- Раньше: [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md)
- Следующий модуль: [10 · Производительность](../10-performance/overview.ru.md)
- Аналог в RabbitMQ: [Мониторинг](../../../rabbitmq/modules/09-monitoring/basics.ru.md)

## Источники

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations (consumer groups)](https://kafka.apache.org/43/operations/basic-kafka-operations/)
