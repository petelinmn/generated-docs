---
title: "Практикум: основы Kafka"
lang: ru
track: kafka
kind: module
doc: practice
slug: 01-kafka-basics
part: 1
tags: [kafka, topic, partition, offset, producer, consumer, consumer-group, log, kraft]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Практикум: основы Kafka

🌐 **Русский** · [English](practice.en.md)

Топик с разделами, отправка и чтение сообщений с ключами, группы потребителей, сброс смещений и файлы на диске. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Топик

```bash
k kafka-topics.sh $B --create --topic orders --partitions 3
k kafka-topics.sh $B --describe --topic orders
```

```text
Created topic orders.
Topic: orders	TopicId: _YGHj5l_QxGhvAMhlzNBwQ	PartitionCount: 3	ReplicationFactor: 1	Configs: min.insync.replicas=1,segment.bytes=1073741824
	Topic: orders	Partition: 0	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr:
	Topic: orders	Partition: 1	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr:
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1	Isr: 1	Elr: 	LastKnownElr:
```

## Часть 2. Отправить и прочитать

```bash
printf 'alice:order-1\nboris:order-2\nalice:order-3\nboris:order-4\nalice:order-5\n' | k kafka-console-producer.sh $B --topic orders --reader-property parse.key=true --reader-property key.separator=:
k kafka-console-consumer.sh $B --topic orders --from-beginning --max-messages 5 --timeout-ms 15000 --formatter-property print.key=true --formatter-property print.partition=true --formatter-property print.offset=true
```

```text
The consumer rebalance protocol (KIP-848) is production-ready! Set group.protocol=consumer to try it out. See https://kafka.apache.org/documentation/#consume...
Partition:0	Offset:0	alice	order-1
Partition:0	Offset:1	alice	order-3
Partition:0	Offset:2	alice	order-5
Partition:1	Offset:0	boris	order-2
Partition:1	Offset:1	boris	order-4
Processed a total of 5 messages
```

**Проверка:** сообщения с одним ключом лежат в одном разделе и идут по порядку.

## Часть 3. Группы читают независимо

```bash
k kafka-console-consumer.sh $B --topic orders --group warehouse --from-beginning --max-messages 5 --timeout-ms 15000 2>&1 | tail -1
k kafka-console-consumer.sh $B --topic orders --group billing --from-beginning --max-messages 5 --timeout-ms 15000 2>&1 | tail -1
k kafka-consumer-groups.sh $B --describe --group billing
```

```text
Processed a total of 5 messages
Processed a total of 5 messages

Consumer group 'billing' has no active members.

GROUP           TOPIC           PARTITION  CURRENT-OFFSET  LOG-END-OFFSET  LAG             CONSUMER-ID     HOST            CLIENT-ID
billing         orders          0          3               3               0               -               -               -
billing         orders          1          2               2               0               -               -               -
billing         orders          2          0               0               0               -               -               -
```

## Часть 4. Отставание и сброс смещений

```bash
echo 'alice:order-6' | k kafka-console-producer.sh $B --topic orders --reader-property parse.key=true --reader-property key.separator=:
k kafka-consumer-groups.sh $B --describe --group billing | awk '{print $2, $3, $4, $5, $6}'
k kafka-consumer-groups.sh $B --group billing --topic orders --reset-offsets --to-earliest --execute
k kafka-console-consumer.sh $B --topic orders --group billing --max-messages 6 --timeout-ms 15000 2>&1 | tail -3
```

```text
Consumer group 'billing' has no active members.

TOPIC PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
orders 0 3 4 1
orders 1 2 2 0
orders 2 0 0 0

GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          0
billing         orders          1          0
billing         orders          2          0
order-2
order-4
Processed a total of 6 messages
```

## Часть 5. Что на диске

```bash
docker exec kafka-practice sh -c 'ls -d /tmp/kraft-combined-logs/orders-*'
docker exec kafka-practice sh -c 'ls /tmp/kraft-combined-logs/orders-0'
docker exec kafka-practice sh -c '/opt/kafka/bin/kafka-dump-log.sh --print-data-log --files /tmp/kraft-combined-logs/orders-*/00000000000000000000.log' | grep -E '^\| offset' | head -4
```

```text
/tmp/kraft-combined-logs/orders-0
/tmp/kraft-combined-logs/orders-1
/tmp/kraft-combined-logs/orders-2
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
leader-epoch-checkpoint
partition.metadata
| offset: 0 CreateTime: 1798480916072 keySize: 5 valueSize: 7 sequence: 0 headerKeys: [] key: alice payload: order-1
| offset: 1 CreateTime: 1798480916088 keySize: 5 valueSize: 7 sequence: 1 headerKeys: [] key: alice payload: order-3
| offset: 2 CreateTime: 1798480916088 keySize: 5 valueSize: 7 sequence: 2 headerKeys: [] key: alice payload: order-5
| offset: 3 CreateTime: 1798480947198 keySize: 5 valueSize: 7 sequence: 0 headerKeys: [] key: alice payload: order-6
```

## Часть 6. Удаление

```bash
k kafka-topics.sh $B --delete --topic orders
k kafka-consumer-groups.sh $B --delete --group warehouse --group billing
```

```text
Deletion of requested consumer groups ('warehouse', 'billing') was successful.
```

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
