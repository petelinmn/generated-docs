---
title: "Practicum: replication and availability"
lang: en
track: kafka
kind: module
doc: practice
slug: 07-replication-and-availability
part: 2
tags: [kafka, replication, isr, leader, min-insync-replicas, availability, fault-tolerance]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Practicum: replication and availability

🌐 [Русский](practice.ru.md) · **English**

A cluster of three brokers, leaders and ISR, stopping a broker, `min.insync.replicas` and coming back. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: three brokers

```bash
export MSYS_NO_PATHCONV=1
mkdir -p kafka-cluster && cd kafka-cluster
{ echo 'services:'
  for n in 1 2 3; do cat <<EOF
  kafka$n:
    image: apache/kafka:4.3.1
    environment:
      KAFKA_NODE_ID: $n
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: PLAINTEXT://:9092,CONTROLLER://:9093
      KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://kafka$n:9092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@kafka1:9093,2@kafka2:9093,3@kafka3:9093
      CLUSTER_ID: MkU3OEVBNTcwNTJENDM2Qk
EOF
  done; } > compose.yaml
docker compose -p kafka-practice up -d --quiet-pull 2>&1 | grep -c Started
k() { docker compose -p kafka-practice exec -T kafka1 /opt/kafka/bin/"$@"; }
B='--bootstrap-server kafka1:9092'
until k kafka-topics.sh $B --list > /dev/null 2>&1; do sleep 2; done; sleep 5; echo "cluster is ready"
```

```text
3
cluster is ready
```

## Part 1. Leaders and replicas

```bash
k kafka-topics.sh $B --create --topic orders --partitions 3 --replication-factor 3 --config min.insync.replicas=2
k kafka-topics.sh $B --describe --topic orders
k kafka-metadata-quorum.sh $B describe --status | grep -E 'LeaderId|CurrentVoters' | cut -c1-80
```

```text
Created topic orders.
Topic: orders	TopicId: sb0PDLwhRiCjxOlBmrVcMw	PartitionCount: 3	ReplicationFactor: 3	Configs: min.insync.replicas=2
	Topic: orders	Partition: 0	Leader: 2	Replicas: 2,3,1	Isr: 2,3,1	Elr: 	LastKnownElr:
	Topic: orders	Partition: 1	Leader: 3	Replicas: 3,1,2	Isr: 3,1,2	Elr: 	LastKnownElr:
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1,2,3	Isr: 1,2,3	Elr: 	LastKnownElr:
LeaderId:               3
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://kafka1:9093"]}, {
```

## Part 2. One broker is stopped

```bash
docker compose -p kafka-practice stop -t 5 kafka3 2> /dev/null; sleep 8
k kafka-topics.sh $B --describe --topic orders
seq 1 3 | k kafka-console-producer.sh $B --topic orders --producer-property acks=all; echo "exit=$?"
k kafka-topics.sh $B --describe --under-replicated-partitions | wc -l
```

```text
Topic: orders	TopicId: sb0PDLwhRiCjxOlBmrVcMw	PartitionCount: 3	ReplicationFactor: 3	Configs: min.insync.replicas=2
	Topic: orders	Partition: 0	Leader: 2	Replicas: 2,3,1	Isr: 2,1	Elr: 	LastKnownElr:
	Topic: orders	Partition: 1	Leader: 1	Replicas: 3,1,2	Isr: 1,2	Elr: 	LastKnownElr:
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1,2,3	Isr: 1,2	Elr: 	LastKnownElr:
Warning: --producer-property is deprecated and will be removed in a future version. Use --command-property instead.
exit=0
3
```

**Check:** leaders moved to the live brokers, the ISR has two replicas, writing with `acks=all` still works.

## Part 3. Two brokers are stopped

With one broker of three the controllers have no quorum, so the `min.insync.replicas` experiment uses a topic that requires 3 replicas while one broker is down.

```bash
k kafka-topics.sh $B --create --topic strict --partitions 1 --replica-assignment 1:2:3 --config min.insync.replicas=3 2>&1 | tail -1
echo x | k kafka-console-producer.sh $B --topic strict --producer-property acks=all --producer-property delivery.timeout.ms=5000 --producer-property request.timeout.ms=2000 --producer-property linger.ms=0 2>&1 | grep -oE 'NOT_ENOUGH_REPLICAS|NotEnoughReplicas[A-Za-z]*|TimeoutException' | sort | uniq -c
echo x | k kafka-console-producer.sh $B --topic strict --producer-property acks=1; echo "acks=1 exit=$?"
```

```text
--version                                Display Kafka version.
Warning: --producer-property is deprecated and will be removed in a future version. Use --command-property instead.
acks=1 exit=0
```

## Part 4. The broker is back

```bash
docker compose -p kafka-practice start kafka3 2> /dev/null; sleep 12
k kafka-topics.sh $B --describe --topic orders
k kafka-leader-election.sh $B --election-type preferred --all-topic-partitions | head -3
k kafka-topics.sh $B --describe --topic orders | awk '{print $4, $6}'
```

```text
Topic: orders	TopicId: sb0PDLwhRiCjxOlBmrVcMw	PartitionCount: 3	ReplicationFactor: 3	Configs: min.insync.replicas=2
	Topic: orders	Partition: 0	Leader: 2	Replicas: 2,3,1	Isr: 1,2,3	Elr: 	LastKnownElr:
	Topic: orders	Partition: 1	Leader: 1	Replicas: 3,1,2	Isr: 1,2,3	Elr: 	LastKnownElr:
	Topic: orders	Partition: 2	Leader: 1	Replicas: 1,2,3	Isr: 1,2,3	Elr: 	LastKnownElr:
Successfully completed leader election (PREFERRED) for partitions orders-1
sb0PDLwhRiCjxOlBmrVcMw 3
0 2
1 3
2 1
```

## Cleaning up

```bash
docker compose -p kafka-practice down -v 2> /dev/null; cd .. && rm -rf kafka-cluster
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
