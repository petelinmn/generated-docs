---
title: "Kafka CLI: basics"
lang: en
track: kafka
kind: library
doc: basics
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Kafka CLI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Run the commands inside the broker container or from an unpacked distribution (on Windows: `bin\windows\*.bat`).

## Topics

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --create --topic orders --partitions 3 --replication-factor 1
Created topic orders.
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --list
orders
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --describe --topic orders
Topic: orders	PartitionCount: 3	ReplicationFactor: 1	Configs: min.insync.replicas=1
	Topic: orders	Partition: 0	Leader: 1	Replicas: 1	Isr: 1
	Topic: orders	Partition: 1	Leader: 1	Replicas: 1	Isr: 1
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1	Isr: 1
```

`Leader`, `Replicas` and `Isr` are broker ids.

## Producing

```console
$ printf 'ann:order-1\nbob:order-2\nann:order-3\n' | kafka-console-producer.sh --bootstrap-server localhost:9092 --topic orders \
    --reader-property parse.key=true --reader-property key.separator=:
```

Each line is one message. Without `parse.key` there is no key.

## Consuming

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --from-beginning --max-messages 3 --formatter-property print.key=true --formatter-property print.partition=true --formatter-property print.offset=true
Partition:0	Offset:0	bob	order-2
Partition:2	Offset:0	ann	order-1
Partition:2	Offset:1	ann	order-3
Processed a total of 3 messages
```

Ordering is guaranteed only within a partition. `--from-beginning` applies when the group has no stored position. A specific record is read like this:

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --partition 2 --offset 1 --max-messages 1
order-3
Processed a total of 1 messages
```

## Consumer groups

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic orders --group billing --from-beginning --max-messages 3
order-2
order-1
order-3
Processed a total of 3 messages
```

Then two more records were added to the topic:

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing
GROUP    TOPIC   PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
billing  orders  0         1              2              1
billing  orders  1         0              0              0
billing  orders  2         2              3              1
Consumer group 'billing' has no active members.
```

`LAG` is how many records the group has not processed yet: the log end minus the committed offset.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Kafka basics](../../modules/01-kafka-basics/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [09 · Monitoring](../../modules/09-monitoring/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [Linux: text processing and pipes](../../../linux/modules/05-text-processing/overview.en.md)

## Sources

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
