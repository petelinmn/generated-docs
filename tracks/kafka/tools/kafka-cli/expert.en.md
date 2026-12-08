---
title: "Kafka CLI: expert"
lang: en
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

# Kafka CLI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Load, moving partitions and diagnostics.

## A load test

```console
$ kafka-producer-perf-test.sh --bootstrap-server localhost:9092 --topic perf --num-records 20000 --record-size 200 --throughput -1 --command-property acks=all
20000 records sent, N records/sec (N MB/sec), N ms avg latency, N ms max latency, N ms Nth, N ms Nth, N ms Nth, N ms NthN
```

The numbers are replaced with `N`: they depend on the machine and mean little for one containerised broker. There is `kafka-consumer-perf-test.sh` too. Never run tests against production topics.

## Moving partitions

```console
$ kafka-reassign-partitions.sh --bootstrap-server localhost:9092 --topics-to-move-json-file /tmp/move.json --broker-list 1 --generate
Current partition replica assignment
{"version":1,"partitions":[{"topic":"orders","partition":0,"replicas":[1],"log_dirs":["/tmp/kafka-logs"]},{"topic":"orders","partition":1,"replicas":[ ...
Proposed partition reassignment configuration
{"version":1,"partitions":[{"topic":"orders","partition":0,"replicas":[1],"log_dirs":["any"]},{"topic":"orders","partition":1,"replicas":[1],"log_dirs ...
```

`--generate` only proposes a plan; apply it with `--execute` and check with `--verify`. Limit the transfer rate with `--throttle`; running `--verify` after completion removes the limit.

> ⚠️ Check: executing a reassignment was not tested: the cluster has one broker.

## Diagnostics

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

| Tool | Purpose |
|---|---|
| `kafka-dump-log.sh` | segment and index contents |
| `kafka-metadata-quorum.sh` | KRaft quorum state |
| `kafka-features.sh` | feature versions and upgrades |
| `kafka-transactions.sh` | hanging transactions |
| `kafka-leader-election.sh` | preferred leader election |
| `kafka-acls.sh` | permissions (an authorizer must be configured) |
| `kafka-storage.sh` | formatting a KRaft directory |
| `kafka-groups.sh` | all group kinds, share groups included |

## Secured clusters and gotchas

```properties
security.protocol=SASL_SSL
sasl.mechanism=SCRAM-SHA-512
sasl.jaas.config=org.apache.kafka.common.security.scram.ScramLoginModule required username="ops" password="<secret>";
ssl.truststore.location=/path/to/truststore.jks
ssl.truststore.password=<secret>
```

The file is passed as `--command-config client.properties`; keep it out of git.

- A console consumer without `--group` creates a temporary group and reads from the end each time.
- A typo in a topic name may make the console producer create a new topic if auto-creation is on.
- Git Bash on Windows rewrites paths like `/opt/kafka`; set `MSYS_NO_PATHCONV=1`.
- Many flags were renamed: `--reader-property` and `--formatter-property` replace `--property`, `--command-config` replaces `--producer.config` and `--consumer.config`.

> ⚠️ Check: the SASL_SSL settings were not tested: the broker runs without security.

## Interview questions

<details><summary>1. What does `Isr` show?</summary>

The in-sync replicas.

→ [basics](basics.en.md#topics)

</details>

<details><summary>2. How to send a keyed message?</summary>

`parse.key` and `key.separator`.

→ [basics](basics.en.md#producing)

</details>

<details><summary>3. When does `--from-beginning` apply?</summary>

When the group has no position.

→ [basics](basics.en.md#consuming)

</details>

<details><summary>4. What is LAG?</summary>

Records the group has not read.

→ [basics](basics.en.md#consumer-groups)

</details>

<details><summary>5. Can an active group's offsets be reset?</summary>

No.

→ [advanced](advanced.en.md#resetting-offsets)

</details>

<details><summary>6. Can the partition count be reduced?</summary>

No.

→ [advanced](advanced.en.md#altering-a-topic)

</details>

<details><summary>7. What does `--delete-config` do?</summary>

Restores the default.

→ [advanced](advanced.en.md#configuration)

</details>

<details><summary>8. What does `--generate` do?</summary>

Only proposes a plan.

→ [expert](expert.en.md#moving-partitions)

</details>

<details><summary>9. How to pass SASL settings?</summary>

`--command-config`.

→ [expert](expert.en.md#secured-clusters-and-gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Kafka basics](../../modules/01-kafka-basics/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [09 · Monitoring](../../modules/09-monitoring/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [Linux: text processing and pipes](../../../linux/modules/05-text-processing/overview.en.md)

## Sources

- [Basic Kafka operations](https://kafka.apache.org/43/documentation/#basic_ops)
- [Kafka quickstart](https://kafka.apache.org/43/documentation/#quickstart)
- [Security: client configuration](https://kafka.apache.org/43/documentation/#security_configclients)
