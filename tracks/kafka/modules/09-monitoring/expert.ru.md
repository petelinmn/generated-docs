---
title: "Мониторинг: экспертный уровень"
lang: ru
track: kafka
kind: module
doc: expert
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Мониторинг: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. «Проверено» означает наблюдалось на одном брокере Apache Kafka 4.3.1; остальное — из документации Kafka 4.3.

## Справочник

### Метрики брокера (таблица документации)

| Метрика | MBean | Норма / смысл |
|---|---|---|
| `UnderReplicatedPartitions` | `kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions` | 0 (проверено) |
| `UnderMinIsrPartitionCount` | `kafka.server:type=ReplicaManager,name=UnderMinIsrPartitionCount` | 0 (проверено) |
| `OfflineReplicaCount` | `kafka.server:type=ReplicaManager,name=OfflineReplicaCount` | 0 (проверено) |
| `OfflinePartitionsCount` | `kafka.controller:type=KafkaController,name=OfflinePartitionsCount` | 0 (проверено) |
| `ActiveControllerCount` | `kafka.controller:type=KafkaController,name=ActiveControllerCount` | ровно один брокер возвращает 1 (проверено) |
| `LeaderCount` | `kafka.server:type=ReplicaManager,name=LeaderCount` | лидеры распределены ровно |
| `IsrShrinksPerSec`, `IsrExpandsPerSec` | `kafka.server:type=ReplicaManager,name=…` | 0, кроме периодов отказов брокеров |
| `MessagesInPerSec`, `BytesInPerSec`, `BytesOutPerSec` | `kafka.server:type=BrokerTopicMetrics,name=…[,topic=…]` | нагрузка; без `topic` — по всем темам |
| `RequestHandlerAvgIdlePercent` | `kafka.server:type=KafkaRequestHandlerPool,name=…` | желательно выше 0,3 |
| `NetworkProcessorAvgIdlePercent` | `kafka.network:type=SocketServer,name=…` | желательно выше 0,3 |
| `RequestQueueSize` | `kafka.network:type=RequestChannel,name=RequestQueueSize` | очередь запросов |
| `TotalTimeMs` | `kafka.network:type=RequestMetrics,name=TotalTimeMs,request={Produce\|FetchConsumer\|FetchFollower}` | полная задержка запроса; составляющие — `RequestQueueTimeMs`, `LocalTimeMs`, `RemoteTimeMs`, `ResponseQueueTimeMs`, `ResponseSendTimeMs` |
| `UncleanLeaderElectionsPerSec` | `kafka.controller:type=ControllerStats,name=…` | 0 |
| `LogFlushRateAndTimeMs` | `kafka.log:type=LogFlushStats,name=…` | запись журнала на диск |

У каждой скорости есть накопительный двойник с суффиксом `-total`. Полный перечень — на странице [Monitoring](https://kafka.apache.org/43/operations/monitoring/).

### Метрики KRaft и клиентов

| Метрика | Где | Что показывает |
|---|---|---|
| `current-state`, `current-leader`, `current-epoch`, `high-watermark`, `commit-latency-avg` | `kafka.server:type=raft-metrics` | роль узла в кворуме, лидер, эпоха (проверено значения `leader`, 1) |
| `records-lag-max` | `kafka.consumer:type=consumer-fetch-manager-metrics,client-id=…` | максимальный lag клиента (по документации) |
| `consumer_lag`, `committed_offset`, `hi_offset` | статистика librdkafka (`stats_cb`) | lag по партициям (проверено) |
| `cgrp.state`, `cgrp.rebalance_cnt` | статистика librdkafka | состояние и число перебалансировок (проверено) |

Для потребителя документация формулирует: чтобы он успевал, максимальный lag должен быть ниже порога, а минимальная скорость выборки — больше нуля.

### Консольные утилиты

| Команда | Назначение | Проверено |
|---|---|---|
| `kafka-consumer-groups.sh --describe --group G` | lag по партициям (`--offsets` по умолчанию) | да |
| `… --describe --group G --state` | координатор, стратегия, состояние, число участников | да |
| `… --describe --group G --members [--verbose]` | участники и число партиций (`--verbose` добавляет назначение) | `--members` — да |
| `kafka-consumer-groups.sh --list` | список групп | да |
| `kafka-consumer-groups.sh --reset-offsets` (`--to-earliest`, `--to-latest`, `--to-datetime`, `--shift-by`, `--to-offset`, `--execute`) | сдвиг смещений | не проверялось |
| `kafka-get-offsets.sh --topic T --time -1\|-2` | конец и начало журнала | да |
| `kafka-metadata-quorum.sh describe --status\|--replication` | состояние кворума | `--status` — да |
| `kafka-log-dirs.sh --describe --topic-list T` | размеры партиций | да |
| `kafka-jmx.sh --jmx-url … --object-name …` | чтение JMX | да |
| `kafka-topics.sh --describe --under-replicated-partitions` | недореплицированные партиции | см. [модуль 07](../07-replication-and-availability/expert.ru.md) |

### Состояния группы

| Состояние | Смысл |
|---|---|
| `Stable` | партиции распределены, группа работает (проверено) |
| `Empty` | участников нет, смещения хранятся |
| `PreparingRebalance`, `CompletingRebalance` | идёт перебалансировка |
| `Dead` | группа удалена или координатор потерял её |

## Внутреннее устройство

- **Lag считается между конечным смещением раздела и смещением, зафиксированным группой.** Зафиксированные смещения хранятся во внутренней теме `__consumer_offsets`, поэтому потребитель, который читает, но не фиксирует, выглядит отстающим.
- **Метрики брокера — объекты JMX** (Yammer Metrics на сервере, Kafka Metrics в Java-клиентах), доступные через подключаемые репортёры.
- **Удалённый JMX выключен по умолчанию**; включается переменной `JMX_PORT` для утилит, запускаемых скриптами; аутентификация по умолчанию не настроена — для рабочей системы задаётся системными свойствами Java (`KAFKA_JMX_OPTS`).
- **Статистика клиента** — это JSON librdkafka, вызываемый колбэком из `poll`; без `poll` колбэка не будет.
- **Конец журнала для реплицированной темы** — это high watermark: потребитель читает до него, а не до последнего записанного на лидере.

## Подвохи

### 1. Утилиты падают при заданном `JMX_PORT`

В контейнере с `JMX_PORT` каждая клиентская утилита пытается открыть тот же порт и завершается ошибкой (проверено: `kafka-producer-perf-test.sh` упал). Запускайте их через `env -u JMX_PORT`.

### 2. Отрицательные значения lag

`consumer_lag = −1` и `committed_offset = −1001` в статистике клиента означают, что у партиции нет зафиксированного смещения, а не «отрицательный lag» (проверено).

### 3. Среднее скрывает отстающую партицию

Группа из трёх партиций с lag `{0: 300, 1: 0, 2: 0}` в среднем даёт 100: следите за максимумом.

### 4. Lag без `poll`

Потребитель, который не вызывает `poll`, не читает и не фиксирует; lag растёт, хотя процесс жив (проверено: 300 → 600). Дополнительно такой потребитель выбывает из группы по `max.poll.interval.ms`.

### 5. `stats_cb` без `poll`

Статистика приходит только внутри `poll`: без него колбэк не вызывается.

### 6. Один брокер скрывает проблемы репликации

На одиночном брокере `UnderReplicatedPartitions` всегда 0: репликация здесь не проверяется. Недореплицированные партиции видны только на кластере ([модуль 07](../07-replication-and-availability/expert.ru.md)).

### 7. Нормы метрик — ориентир

Пороги `0,3` для простоя потоков взяты из документации; на вашей нагрузке разумное значение может отличаться.

## Компромиссы и альтернативы

| Выбор | Плюсы | Минусы |
|---|---|---|
| `kafka-consumer-groups.sh` | сразу доступен | вручную, без истории |
| lag из клиента (`committed` + watermark) | в коде приложения | каждый вызов — запросы к брокеру |
| JMX в систему мониторинга | история, тревоги, стандарт | экспортёр и инфраструктура |
| статистика клиента (`stats_cb`) | не нужен JMX | JSON, нужно разбирать |
| внешний сервис (Burrow, Kafka Exporter) | готовые тревоги по lag | отдельный компонент; здесь не проверялся |

## Вопросы с собеседований

<details><summary>1. Что такое consumer lag?</summary>

Разность между концом журнала партиции и смещением, зафиксированным группой: сколько записей ещё не обработано.

→ [Основы](basics.ru.md#что-такое-lag)

</details>

<details><summary>2. Подвох: lag равен нулю. Значит ли это, что группа здорова?</summary>

Не обязательно: у группы может не быть зафиксированных смещений, она может быть пустой, а у партиции, из которой читают, нечего читать. Смотрите состояние группы и число участников.

→ [Основы](basics.ru.md#утилита-kafka-consumer-groups)

</details>

<details><summary>3. Как посмотреть lag без собственного кода?</summary>

`kafka-consumer-groups.sh --describe --group G`: смещения, конец журнала и `LAG` по партициям.

→ [Основы](basics.ru.md#утилита-kafka-consumer-groups)

</details>

<details><summary>4. Как посчитать lag в коде?</summary>

Конец журнала — `get_watermark_offsets`, зафиксированное смещение — `committed`; lag — разность (для партиции без смещения — от начала журнала).

→ [Основы](basics.ru.md#lag-в-коде-приложения)

</details>

<details><summary>5. Подвох: lag растёт при живом потребителе. Причины?</summary>

Потребитель не успевает (медленная обработка), не вызывает `poll`, постоянно перебалансируется или вышел из группы.

→ [Подвох 4](#4-lag-без-poll)

</details>

<details><summary>6. Какие метрики брокера важнее всего?</summary>

`UnderReplicatedPartitions`, `UnderMinIsrPartitionCount`, `ActiveControllerCount`, простой потоков запросов и сети, задержки запросов `TotalTimeMs`.

→ [Справочник](#метрики-брокера-таблица-документации)

</details>

<details><summary>7. Подвох: `ActiveControllerCount` равен 1 на одном брокере и 0 на остальных. Это ошибка?</summary>

Нет: в кластере ровно один брокер возвращает 1, остальные — 0; тревога — если сумма не равна 1.

→ [Справочник](#метрики-брокера-таблица-документации)

</details>

<details><summary>8. Как включить JMX на брокере?</summary>

Переменной `JMX_PORT` (для процессов, запущенных скриптами Kafka) или системными свойствами Java; в рабочей системе — с аутентификацией (`KAFKA_JMX_OPTS`).

→ [Продвинутая теория](advanced.ru.md#метрики-брокера-по-jmx)

</details>

<details><summary>9. Подвох: после включения `JMX_PORT` утилита `kafka-topics.sh` в контейнере падает. Почему?</summary>

Она наследует переменную и пытается открыть тот же JMX-порт; запускайте её через `env -u JMX_PORT`.

→ [Подвох 1](#1-утилиты-падают-при-заданном-jmx_port)

</details>

<details><summary>10. Что показывает `kafka-metadata-quorum.sh describe --status`?</summary>

Лидера KRaft, эпоху, high watermark, отставание фолловеров и состав голосующих узлов.

→ [Продвинутая теория](advanced.ru.md#кворум-контроллеров)

</details>

<details><summary>11. Как получить метрики клиента без JMX?</summary>

В librdkafka — `statistics.interval.ms` и `stats_cb`: JSON с lag, задержками, состоянием группы; колбэк вызывается из `poll`.

→ [Продвинутая теория](advanced.ru.md#статистика-клиента)

</details>

<details><summary>12. На что строить тревоги?</summary>

Недореплицированные партиции, число контроллеров, простой потоков, тренд lag, частые перебалансировки; пороги — под нагрузку.

→ [Продвинутая теория](advanced.ru.md#что-тревожить)

</details>

## Шпаргалка

```text
lag      : kafka-consumer-groups.sh --describe --group G   (LAG = LOG-END-OFFSET - CURRENT-OFFSET)
offsets  : kafka-get-offsets.sh --topic T --time -1 (end) | -2 (start)
quorum   : kafka-metadata-quorum.sh describe --status
jmx      : JMX_PORT=9999 on the broker; client tools: env -u JMX_PORT ...
alert    : UnderReplicatedPartitions>0, ActiveControllerCount!=1, idle<0.3, lag trend, rebalances
```

- Смотрите lag по партициям и тренд.
- Клиентские утилиты в контейнере с JMX — без `JMX_PORT`.

## Связанные материалы

- Предыдущий уровень: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Kafka Connect](../08-kafka-connect/expert.ru.md)
- Следующий модуль: [10 · Производительность](../10-performance/overview.ru.md)

## Источники

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations](https://kafka.apache.org/43/operations/basic-kafka-operations/)
- [Apache Kafka: KRaft](https://kafka.apache.org/43/operations/kraft/)
