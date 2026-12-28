---
title: "Практикум: продюсеры"
lang: ru
track: kafka
kind: module
doc: practice
slug: 02-producers
part: 1
tags: [kafka, producer, partitioning, message-key, acks, delivery-report]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Практикум: продюсеры

🌐 **Русский** · [English](practice.en.md)

Как ключ выбирает раздел, подтверждения `acks`, предел размера сообщения, сжатие и пачки. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Ключ и раздел

```bash
k kafka-topics.sh $B --create --topic keys --partitions 3
for round in 1 2; do printf 'alice:x\nboris:x\nerin:x\nolga:x\n' | k kafka-console-producer.sh $B --topic keys --reader-property parse.key=true --reader-property key.separator=: ; done
k kafka-console-consumer.sh $B --topic keys --from-beginning --max-messages 8 --timeout-ms 15000 --formatter-property print.key=true --formatter-property print.partition=true 2>/dev/null | sort
```

```text
Created topic keys.
Partition:0	alice	x
Partition:0	alice	x
Partition:1	boris	x
Partition:1	boris	x
Partition:1	olga	x
Partition:1	olga	x
Partition:2	erin	x
Partition:2	erin	x
```

**Проверка:** каждый ключ оба раза попал в один и тот же раздел.

## Часть 2. Подтверждения acks

```bash
for acks in 0 1 all; do echo "--- acks=$acks"; k kafka-producer-perf-test.sh --topic keys --num-records 20000 --record-size 100 --throughput -1 --command-property bootstrap.servers=localhost:9092 acks=$acks | tail -1; done
```

```text
--- acks=0
20000 records sent, 21598.272138 records/sec (2.06 MB/sec), 24.53 ms avg latency, 607.00 ms max latency, 19 ms 50th, 63 ms 95th, 67 ms 99th, 68 ms 99.9th.
--- acks=1
20000 records sent, 18939.393939 records/sec (1.81 MB/sec), 48.53 ms avg latency, 761.00 ms max latency, 47 ms 50th, 74 ms 95th, 77 ms 99th, 80 ms 99.9th.
--- acks=all
20000 records sent, 25740.025740 records/sec (2.45 MB/sec), 29.17 ms avg latency, 469.00 ms max latency, 27 ms 50th, 57 ms 95th, 61 ms 99th, 62 ms 99.9th.
```

## Часть 3. Слишком большое сообщение

```bash
head -c 2000000 /dev/zero | tr '\0' a | k kafka-console-producer.sh $B --topic keys 2>&1 | grep -o 'RecordTooLargeException[^.]*' | head -1
k kafka-configs.sh $B --describe --topic keys --all | grep -E ' max.message.bytes='
```

```text
RecordTooLargeException: The message is 2000088 bytes when serialized which is larger than 1048576, which is the value of the max
  max.message.bytes=1048588 sensitive=false synonyms={DEFAULT_CONFIG:message.max.bytes=1048588}
```

## Часть 4. Пачки и сжатие

```bash
k kafka-topics.sh $B --create --topic plain --partitions 1
k kafka-topics.sh $B --create --topic zstd --partitions 1
k kafka-producer-perf-test.sh --topic plain --num-records 20000 --record-size 500 --throughput -1 --command-property bootstrap.servers=localhost:9092 linger.ms=0 | tail -1
k kafka-producer-perf-test.sh --topic zstd  --num-records 20000 --record-size 500 --throughput -1 --command-property bootstrap.servers=localhost:9092 linger.ms=50 compression.type=zstd | tail -1
docker exec kafka-practice sh -c 'du -sk /tmp/kraft-combined-logs/plain-0 /tmp/kraft-combined-logs/zstd-0'
```

```text
Created topic plain.
Created topic zstd.
20000 records sent, 8200.082001 records/sec (3.91 MB/sec), 727.95 ms avg latency, 1031.00 ms max latency, 817 ms 50th, 1008 ms 95th, 1027 ms 99th, 1031 ms 99...
20000 records sent, 8025.682183 records/sec (3.83 MB/sec), 276.62 ms avg latency, 823.00 ms max latency, 291 ms 50th, 395 ms 95th, 402 ms 99th, 405 ms 99.9th.
10008	/tmp/kraft-combined-logs/plain-0
6120	/tmp/kraft-combined-logs/zstd-0
```

`kafka-producer-perf-test` заполняет сообщения случайными буквами, поэтому выигрыш сжатия здесь меньше, чем на настоящем JSON.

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
