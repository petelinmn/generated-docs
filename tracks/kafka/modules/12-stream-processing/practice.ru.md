---
title: "Практикум: потоковая обработка"
lang: ru
track: kafka
kind: module
doc: practice
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1 (Kafka Streams 4.3.1); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Практикум: потоковая обработка

🌐 **Русский** · [English](practice.en.md)

Готовое приложение Kafka Streams из дистрибутива считает слова - состояние, changelog-топик и продолжение после перезапуска. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Топики и входные данные

```bash
docker exec -u root kafka-practice apk add --no-cache -q libstdc++          # needed by the RocksDB state store in this image
k kafka-topics.sh $B --create --topic streams-plaintext-input --partitions 1
k kafka-topics.sh $B --create --topic streams-wordcount-output --partitions 1
printf 'to be or not to be\nkafka streams keeps state\nto keep state\n' | k kafka-console-producer.sh $B --topic streams-plaintext-input
```

```text
Created topic streams-plaintext-input.
Created topic streams-wordcount-output.
```

## Часть 2. Запуск приложения

```bash
app() { docker exec -d kafka-practice sh -c 'timeout 40 /opt/kafka/bin/kafka-run-class.sh org.apache.kafka.streams.examples.wordcount.WordCountDemo > /tmp/streams.log 2>&1'; }
counts() { k kafka-console-consumer.sh $B --topic streams-wordcount-output --from-beginning --formatter-property print.key=true --formatter-property value.deserializer=org.apache.kafka.common.serialization.LongDeserializer --timeout-ms 8000 2>/dev/null; }
app; sleep 30
counts | awk '{last[$1]=$2} END {for (w in last) print w, last[w]}' | sort
k kafka-topics.sh $B --list | grep wordcount
```

```text
be 2
kafka 1
keep 1
keeps 1
not 1
or 1
state 2
streams 1
to 3
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition
streams-wordcount-output
```

## Часть 3. Перезапуск: состояние сохраняется

```bash
sleep 15                                               # the first run stops on its timeout
echo 'to state' | k kafka-console-producer.sh $B --topic streams-plaintext-input
app; sleep 30
counts | awk '{last[$1]=$2} END {print "to", last["to"]; print "state", last["state"]}'
k kafka-consumer-groups.sh $B --describe --group streams-wordcount 2>/dev/null | awk '{print $2, $3, $4, $5, $6}'
```

```text
to 4
state 3

TOPIC PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
streams-plaintext-input 0 4 4 0
streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition 0 15 15 0
```

**Проверка:** счётчики продолжились, а не начались с нуля: состояние восстановлено из changelog-топика, а смещения — из группы.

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
