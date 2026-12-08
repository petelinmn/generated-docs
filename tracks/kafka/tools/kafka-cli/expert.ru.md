---
title: "Kafka CLI: экспертная теория"
lang: ru
track: kafka
kind: library
doc: expert
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Kafka CLI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Нагрузочный тест

```console
$ kafka-producer-perf-test.sh --bootstrap-server localhost:9092 --topic perf --num-records 20000 --record-size 200 --throughput -1 --command-property acks=all
20000 records sent, N records/sec (N MB/sec), N ms avg latency, N ms max latency, N ms Nth, N ms Nth, N ms Nth, N ms NthN
```

Числа заменены на `N`: они зависят от машины и не показательны для одного брокера в контейнере. Есть и `kafka-consumer-perf-test.sh`. Не запускайте тесты на рабочих темах.

## Перемещение партиций

```console
$ kafka-reassign-partitions.sh --bootstrap-server localhost:9092 --topics-to-move-json-file /tmp/move.json --broker-list 1 --generate
Current partition replica assignment
{"version":1,"partitions":[{"topic":"orders","partition":0,"replicas":[1],"log_dirs":["/tmp/kafka-logs"]},{"topic":"orders","partition":1,"replicas":[ ...
Proposed partition reassignment configuration
{"version":1,"partitions":[{"topic":"orders","partition":0,"replicas":[1],"log_dirs":["any"]},{"topic":"orders","partition":1,"replicas":[1],"log_dirs ...
```

`--generate` только предлагает план; применяют его с `--execute`, проверяют `--verify`. Ограничивайте скорость переноса параметром `--throttle`, а `--verify` после завершения снимает ограничение.

> ⚠️ Проверить: 

## Диагностика

```console
$ kafka-broker-api-versions.sh --bootstrap-server localhost:9092
localhost:9092
Produce(0): 0 to 13 [usable: 13],
Fetch(1): 4 to 18 [usable: 18],
```

```console
$ kafka-log-dirs.sh --bootstrap-server localhost:9092 --describe --topic-list orders
{"brokers":[{"broker":1,"logDirs":[{"partitions":[{"partition":"orders-0","size":156,"offsetLag":0,"isFuture":false},{"partition":"orders-1","size":0,"offsetLag":0,"isFuture":false},{"partition":"orders-2","size":173,"offsetLag":0 ...
```

| Утилита | Назначение |
|---|---|
| `kafka-dump-log.sh` | содержимое сегментов и индексов |
| `kafka-metadata-quorum.sh` | состояние кворума KRaft |
| `kafka-features.sh` | версии возможностей и их обновление |
| `kafka-transactions.sh` | зависшие транзакции |
| `kafka-leader-election.sh` | выбор предпочтительных лидеров |
| `kafka-acls.sh` | права (нужен настроенный authorizer) |
| `kafka-storage.sh` | форматирование каталога KRaft |
| `kafka-groups.sh` | все виды групп, включая share |

## Защищённый кластер и подвохи

```properties
security.protocol=SASL_SSL
sasl.mechanism=SCRAM-SHA-512
sasl.jaas.config=org.apache.kafka.common.security.scram.ScramLoginModule required username="ops" password="<secret>";
ssl.truststore.location=/path/to/truststore.jks
ssl.truststore.password=<secret>
```

Файл передают как `--command-config client.properties`; не кладите его в git.

- Консольный потребитель без `--group` создаёт временную группу и каждый раз читает с конца.
- Консольный продюсер на опечатке в имени темы может создать новую тему, если включено автосоздание.
- В Git Bash на Windows пути вида `/opt/kafka` преобразуются; задайте `MSYS_NO_PATHCONV=1`.
- Многие флаги переименованы: вместо `--property` теперь `--reader-property` и `--formatter-property`, вместо `--producer.config` и `--consumer.config` — `--command-config`.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что показывает `Isr`?</summary>

Синхронные реплики.

→ [основы](basics.ru.md#темы)

</details>

<details><summary>2. Как отправить сообщение с ключом?</summary>

`parse.key` и `key.separator`.

→ [основы](basics.ru.md#отправка)

</details>

<details><summary>3. Когда действует `--from-beginning`?</summary>

Если у группы нет позиции.

→ [основы](basics.ru.md#чтение)

</details>

<details><summary>4. Что такое LAG?</summary>

Непрочитанные записи группы.

→ [основы](basics.ru.md#группы-потребителей)

</details>

<details><summary>5. Можно ли сбросить смещения активной группы?</summary>

Нет.

→ [продвинутая](advanced.ru.md#сброс-смещений)

</details>

<details><summary>6. Можно ли уменьшить число партиций?</summary>

Нет.

→ [продвинутая](advanced.ru.md#изменение-темы)

</details>

<details><summary>7. Что делает `--delete-config`?</summary>

Возвращает значение по умолчанию.

→ [продвинутая](advanced.ru.md#настройки)

</details>

<details><summary>8. Что делает `--generate`?</summary>

Только предлагает план.

→ [эксперт](expert.ru.md#перемещение-партиций)

</details>

<details><summary>9. Как передать параметры SASL?</summary>

`--command-config`.

→ [эксперт](expert.ru.md#защищённый-кластер-и-подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы Kafka](../../modules/01-kafka-basics/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [09 · Мониторинг](../../modules/09-monitoring/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [Linux: обработка текста и конвейеры](../../../linux/modules/05-text-processing/overview.ru.md)

## Источники

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
