---
title: "Kafka CLI: advanced"
lang: en
track: kafka
kind: library
doc: advanced
slug: kafka-cli
part: 1
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-08
---

# Kafka CLI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Managing positions, configuration and data.

## Resetting offsets

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders --reset-offsets --to-earliest --dry-run
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          0
billing         orders          1          0
billing         orders          2          0
```

`--dry-run` changes nothing, it only shows the new positions. Executing:

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --group billing --topic orders:0 --reset-offsets --shift-by -1 --execute
GROUP           TOPIC           PARTITION  NEW-OFFSET
billing         orders          0          0
```

The group must be inactive (all consumers stopped). Other targets: `--to-latest`, `--to-offset`, `--to-datetime`, `--by-duration PT1H`.

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --list
console-consumer-86252
billing
```

```console
$ kafka-consumer-groups.sh --bootstrap-server localhost:9092 --describe --group billing --state
GROUP COORDINATOR (ID) ASSIGNMENT-STRATEGY STATE #MEMBERS
billing localhost:9092 (1) - Empty 0
Consumer group 'billing' has no active members.
```

## Altering a topic

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --alter --topic orders --partitions 4
```

```console
$ kafka-topics.sh --bootstrap-server localhost:9092 --alter --topic orders --partitions 2
Error while executing topic command : The topic orders currently has 4 partition(s); 2 would not be an increase.
```

The partition count can grow but not shrink. After growing, the same key may go to another partition, breaking per-key ordering.

## Configuration

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --alter --entity-type topics --entity-name orders --add-config retention.ms=3600000
Completed updating config for topic orders.
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --describe --entity-type topics --entity-name orders
Dynamic configs for topic orders are:
  retention.ms=3600000
```

```console
$ kafka-configs.sh --bootstrap-server localhost:9092 --alter --entity-type topics --entity-name orders --delete-config retention.ms
Completed updating config for topic orders.
```

`--add-config` overrides a value for the entity, `--delete-config` returns to the default. `--describe --all` shows every effective setting and its source.

## Offsets and deleting records

```console
$ kafka-get-offsets.sh --bootstrap-server localhost:9092 --topic orders
orders:0:2
orders:1:0
orders:2:3
orders:3:0
```

```json
{"partitions":[{"topic":"orders","partition":0,"offset":1}],"version":1}
```

```console
$ kafka-delete-records.sh --bootstrap-server localhost:9092 --offset-json-file /tmp/delete.json
Executing records delete operation
Records delete operation completed:
partition: orders-0	low_watermark: 1
```

The deletion is irreversible: records below the given offset can no longer be read.

## Related materials

- [Expert theory](expert.en.md)
- [01 · Kafka basics](../../modules/01-kafka-basics/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [09 · Monitoring](../../modules/09-monitoring/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [Linux: text processing and pipes](../../../linux/modules/05-text-processing/overview.en.md)

## Sources

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
