---
title: "Практикум: репликация и доступность"
lang: ru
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

# Практикум: репликация и доступность

🌐 **Русский** · [English](practice.en.md)

Кластер из трёх брокеров, лидеры и ISR, остановка брокера, `min.insync.replicas` и возвращение. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: три брокера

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

## Часть 1. Лидеры и реплики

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

## Часть 2. Один брокер остановлен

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

**Проверка:** лидеры переехали на живые брокеры, в ISR две реплики, запись с `acks=all` проходит.

## Часть 3. Два брокера остановлены

С одним брокером из трёх нет кворума контроллеров, поэтому для опыта с `min.insync.replicas` берётся топик с требованием 3 при одном остановленном брокере.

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

## Часть 4. Брокер вернулся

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

## Убрать за собой

```bash
docker compose -p kafka-practice down -v 2> /dev/null; cd .. && rm -rf kafka-cluster
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
