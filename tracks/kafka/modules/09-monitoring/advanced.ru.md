---
title: "Мониторинг: продвинутый уровень"
lang: ru
track: kafka
kind: module
doc: advanced
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Мониторинг: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md) (та же заготовка и тема `mon`). Код запускался на Apache Kafka 4.3.1 с `confluent-kafka` 2.16.2.

## Смещения из командной строки

`kafka-get-offsets.sh` печатает конец (`--time -1`) и начало (`--time -2`) журнала по партициям:
```python
print(kafka("kafka-get-offsets.sh", "--topic", "mon", "--time", "-1"))     # latest
print(kafka("kafka-get-offsets.sh", "--topic", "mon", "--time", "-2"))     # earliest
```

```text
mon:0:714
mon:1:243
mon:2:243
mon:0:0
mon:1:0
mon:2:0
```

Формат — `тема:партиция:смещение`. Разность конца и начала — число записей, которые сейчас хранятся в партиции (с учётом срока хранения, [модуль 04](../04-topics-and-retention/basics.ru.md)).

## Кворум контроллеров

В режиме KRaft метаданными кластера управляет кворум контроллеров. Его состояние показывает `kafka-metadata-quorum.sh`:
```python
print(kafka("kafka-metadata-quorum.sh", "describe", "--status"))
```

```text
ClusterId:              5L6g3nShT-eMCtK--X86sw
LeaderId:               1
LeaderEpoch:            1
HighWatermark:          470
MaxFollowerLag:         0
MaxFollowerLagTimeMs:   0
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://localhost:9093"]}]
CurrentObservers:       []
```

Здесь один узел, он же лидер. В кластере смотрят на `LeaderId` (лидер есть и не меняется), `LeaderEpoch` (частая смена эпох означает перевыборы), `MaxFollowerLag` и `MaxFollowerLagTimeMs` (фолловер догоняет лидера) и состав `CurrentVoters`.

## Размер партиций на диске

`kafka-log-dirs.sh --describe` показывает размер каждой партиции в каталоге журналов и отставание реплик:
```python
print(kafka("kafka-log-dirs.sh", "--describe", "--topic-list", "mon")[:400])
```

```text
Querying brokers for log directories information
Received log directory information from brokers 1
{"brokers":[{"broker":1,"logDirs":[{"partitions":[{"partition":"mon-2","size":2844,"offsetLag":0,"isFuture":false},{"partition":"mon-0","size":8483,"offsetLag":0,"isFuture":false},{"partition":"mon-1","size":2835,"offsetLag":0,"isFuture":false}],"error":null,"logDir":"/tmp/kraft-combined-logs"}]}],"v
```

Размеры в байтах; `offsetLag` — отставание реплики. Рост размера партиции без роста потребления подсказывает, что срок хранения не успевает очищать журнал (см. [модуль 04](../04-topics-and-retention/advanced.ru.md)).

## Метрики брокера по JMX

Метрики брокера и контроллера публикуются как JMX-объекты. **Удалённый JMX в Kafka выключен по умолчанию** (документация). Для опыта брокер запущен с переменной `JMX_PORT`:

```bash
docker run -d --name kafkaj -e JMX_PORT=9999 apache/kafka:4.3.1
```

Утилита `kafka-jmx.sh` из каталога `bin` образа читает метрики. Все клиентские утилиты в том же контейнере нужно запускать с **убранным `JMX_PORT`** (`env -u JMX_PORT …`): иначе они пытаются открыть тот же порт и падают.

```bash
docker exec kafkaj env -u JMX_PORT /opt/kafka/bin/kafka-jmx.sh \
  --jmx-url service:jmx:rmi:///jndi/rmi://localhost:9999/jmxrmi --one-time true \
  --object-name 'kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions' \
  --object-name 'kafka.controller:type=KafkaController,name=ActiveControllerCount' \
  --object-name 'kafka.server:type=ReplicaManager,name=LeaderCount'
```

```text
"time","kafka.controller:type=KafkaController,name=ActiveControllerCount:Value","kafka.server:type=ReplicaManager,name=LeaderCount:Value","kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions:Value"
1796214409865,1,0,0
```

Здоровый одиночный брокер: один активный контроллер, ноль недореплицированных партиций. После нагрузки в 50 000 записей по 200 байт (утилита `kafka-producer-perf-test.sh`):

| Метрика (MBean) | Значение |
|---|---|
| `kafka.server:type=BrokerTopicMetrics,name=MessagesInPerSec` (`Count`) | 50000 |
| `kafka.server:type=BrokerTopicMetrics,name=BytesInPerSec` (`Count`) | 10498123 |
| `kafka.network:type=RequestMetrics,name=TotalTimeMs,request=Produce` (`Mean`, `99thPercentile`) | 0,98 мс и 3,57 мс |
| `kafka.server:type=KafkaRequestHandlerPool,name=RequestHandlerAvgIdlePercent` (`OneMinuteRate`) | 0,97 |
| `kafka.network:type=SocketServer,name=NetworkProcessorAvgIdlePercent` (`Value`) | 0,40 |
| `kafka.server:type=raft-metrics` (`current-state`, `current-leader`) | `leader`, 1 |

Документация считает нормой для `RequestHandlerAvgIdlePercent` и `NetworkProcessorAvgIdlePercent` значения выше 0,3: ниже потоки перегружены ([модуль 10](../10-performance/overview.ru.md)).

## Статистика клиента

Клиент `confluent-kafka` сам считает метрики и отдаёт их JSON-строкой в `stats_cb` с периодом `statistics.interval.ms`. Колбэк вызывается из `poll`:
```python
stats = []
c = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "stats-group2", "auto.offset.reset": "earliest",
              "enable.auto.commit": False, "statistics.interval.ms": 1000,
              "stats_cb": lambda s: stats.append(json.loads(s))})
c.subscribe(["mon"])
n = 0
while n < 200:                                              # read 200 records and commit
    m = c.poll(1.0)
    if m is not None and not m.error():
        n += 1
c.commit(asynchronous=False)
c.pause(c.assignment())                                     # stop fetching, keep polling for stats
end = time.time() + 6
while time.time() < end:
    c.poll(0.5)
last = stats[-1]
parts = last["topics"]["mon"]["partitions"]
print({p: (v["committed_offset"], v["hi_offset"], v["consumer_lag"]) for p, v in sorted(parts.items()) if p != "-1"})
print("group state:", last["cgrp"]["state"], "| rebalances:", last["cgrp"]["rebalance_cnt"])
c.close()
```

```text
{'0': (-1001, 714, -1), '1': (-1001, 243, -1), '2': (200, 243, 43)}
group state: up | rebalances: 1
```

Для партиции 2 клиент показал смещение 200, конец 243 и lag 43. У партиций без зафиксированного смещения `committed_offset` равен −1001, а `consumer_lag` — −1: клиент не знает, с чего считать. Это тоже полезный сигнал: у группы нет зафиксированных смещений. `cgrp.rebalance_cnt` считает перебалансировки.

## Что тревожить

| Сигнал | Причина тревоги |
|---|---|
| lag растёт несколько минут | потребители не успевают или зависли |
| `UnderReplicatedPartitions` > 0 | реплика отстаёт или брокер недоступен |
| `ActiveControllerCount` ≠ 1 во всём кластере | нет контроллера или их два |
| `RequestHandlerAvgIdlePercent` < ~0,3 | потоки запросов перегружены |
| частые перебалансировки группы | потребители падают или не успевают вызывать `poll` |
| рост `LeaderEpoch` кворума | перевыборы лидера KRaft |

Пороги — ориентир (в документации нормы указаны для простоя потоков и числа контроллеров); подбирайте их под нагрузку.

## Лучшие практики

- Мониторить lag по группам и партициям, строить тревогу по тренду.
- Собирать метрики брокеров по JMX в систему мониторинга; закрывать JMX аутентификацией и сетью.
- Метрики клиентов (`statistics.interval.ms`, JMX Java-клиентов) собирать так же, как брокеров.
- Проверять `kafka-metadata-quorum.sh` и число активных контроллеров.
- Следить за размером партиций и срок хранения ([модуль 04](../04-topics-and-retention/basics.ru.md)).
- Тревога на недореплицированные партиции — самая ранняя, что есть у кластера.

## Частые ошибки

- ❌ Включить `JMX_PORT` на брокере и запускать утилиты в том же контейнере без `env -u JMX_PORT` → ✅ убирать переменную для клиентских утилит.
- ❌ Читать lag у группы без зафиксированных смещений как ноль → ✅ −1 и −1001 означают отсутствие смещения.
- ❌ Считать `stats_cb` вызываемым самостоятельно → ✅ колбэк срабатывает только внутри `poll`.
- ❌ JMX без аутентификации в рабочей системе → ✅ аутентификация, TLS, закрытый порт.
- ❌ Тревога по одному значению lag → ✅ тренд и максимум по партициям.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [07 · Репликация и доступность](../07-replication-and-availability/advanced.ru.md) — недореплицированные партиции
- Следующий модуль: [10 · Производительность](../10-performance/overview.ru.md)

## Источники

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: KRaft](https://kafka.apache.org/43/operations/kraft/)
- [librdkafka statistics](https://github.com/confluentinc/librdkafka/blob/master/STATISTICS.md)
