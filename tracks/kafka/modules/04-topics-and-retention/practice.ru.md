---
title: "Практикум: топики и хранение"
lang: ru
track: kafka
kind: module
doc: practice
slug: 04-topics-and-retention
part: 1
tags: [kafka, topic, retention, log-compaction, segment, tombstone, partition]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Практикум: топики и хранение

🌐 **Русский** · [English](practice.en.md)

Настройки топика, удаление записей, очистка по времени и компакция по ключу. Очистка выполняется брокером по расписанию, поэтому части с ожиданием длятся около минуты. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Брокер запускается в своём контейнере `kafka-practice` без открытых портов, а все команды выполняются утилитами внутри него, поэтому устанавливать Kafka или библиотеки не нужно.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name kafka-practice apache/kafka:4.3.1 > /dev/null
k() { docker exec -i kafka-practice /opt/kafka/bin/"$@"; }      # run a Kafka tool inside the container
B='--bootstrap-server localhost:9092'
until k kafka-topics.sh $B --list > /dev/null 2>&1; do sleep 2; done; echo "broker is ready" 
```

```text
broker is ready
```

## Часть 1. Настройки топика

```bash
k kafka-topics.sh $B --create --topic cfg --partitions 1 --config retention.ms=86400000
k kafka-configs.sh $B --describe --topic cfg --all | grep -E ' (retention.ms|cleanup.policy|segment.bytes)='
k kafka-configs.sh $B --alter --topic cfg --add-config segment.bytes=100000 2>&1 | grep -o 'Invalid value.*' | head -1
```

```text
Created topic cfg.
  cleanup.policy=delete sensitive=false synonyms={DEFAULT_CONFIG:log.cleanup.policy=delete}
  retention.ms=86400000 sensitive=false synonyms={DYNAMIC_TOPIC_CONFIG:retention.ms=86400000}
  segment.bytes=1073741824 sensitive=false synonyms={STATIC_BROKER_CONFIG:log.segment.bytes=1073741824, DEFAULT_CONFIG:log.segment.bytes=1073741824}
Invalid value 100000 for configuration segment.bytes: Value must be at least 1048576
```

## Часть 2. Удаление записей до смещения

```bash
seq 1 10 | k kafka-console-producer.sh $B --topic cfg
k kafka-get-offsets.sh $B --topic cfg --time earliest; k kafka-get-offsets.sh $B --topic cfg --time latest
echo '{"partitions":[{"topic":"cfg","partition":0,"offset":6}],"version":1}' | docker exec -i kafka-practice sh -c 'cat > /tmp/del.json'
k kafka-delete-records.sh $B --offset-json-file /tmp/del.json | tail -1
k kafka-get-offsets.sh $B --topic cfg --time earliest
```

```text
cfg:0:0
cfg:0:10
partition: cfg-0	low_watermark: 6
cfg:0:6
```

## Часть 3. Очистка по времени

Брокер проверяет сроки раз в 5 минут (`log.retention.check.interval.ms`), поэтому для опыта нужен брокер с частой проверкой.

```bash
docker rm -f -v kafka-practice > /dev/null
docker run -d --name kafka-practice -e KAFKA_NODE_ID=1 -e KAFKA_PROCESS_ROLES=broker,controller -e KAFKA_LISTENERS=PLAINTEXT://:9092,CONTROLLER://:9093 -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://localhost:9092 -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@localhost:9093 -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 -e KAFKA_LOG_RETENTION_CHECK_INTERVAL_MS=2000 -e KAFKA_LOG_CLEANER_BACKOFF_MS=1000 apache/kafka:4.3.1 > /dev/null
until k kafka-topics.sh $B --list > /dev/null 2>&1; do sleep 2; done
k kafka-topics.sh $B --create --topic short --partitions 1 --config retention.ms=3000 --config segment.ms=1000
seq 1 5 | k kafka-console-producer.sh $B --topic short
k kafka-get-offsets.sh $B --topic short --time earliest
sleep 20
k kafka-get-offsets.sh $B --topic short --time earliest
k kafka-get-offsets.sh $B --topic short --time latest
```

```text
Created topic short.
short:0:0
short:0:5
short:0:5
```

**Проверка:** начальное смещение стало равно конечному — старые записи удалены, а номера не начинаются заново.

## Часть 4. Компакция по ключу

```bash
k kafka-topics.sh $B --create --topic profile --partitions 1 --config cleanup.policy=compact --config segment.ms=1000 --config min.cleanable.dirty.ratio=0.01
send() { printf "$1" | k kafka-console-producer.sh $B --topic profile --reader-property parse.key=true --reader-property key.separator=: ; }
send 'alice:v1\nboris:v1\nalice:v2\nalice:v3\nboris:v2\n'
sleep 3; send 'erin:v1\n'; sleep 12
k kafka-console-consumer.sh $B --topic profile --from-beginning --timeout-ms 5000 --formatter-property print.key=true --formatter-property print.offset=true 2>/dev/null
```

```text
Created topic profile.
```

**Проверка:** для каждого ключа осталось последнее значение; смещения идут с пропусками.

## Убрать за собой

```bash
docker rm -f -v kafka-practice
```

```text
kafka-practice
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
