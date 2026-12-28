---
title: "Practicum: monitoring"
lang: en
track: kafka
kind: module
doc: practice
slug: 09-monitoring
part: 2
tags: [kafka, monitoring, consumer-lag, jmx, metrics, operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Practicum: monitoring

🌐 [Русский](practice.ru.md) · **English**

Group lag, problem partitions, log sizes and the cluster state - the indicators to watch first. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The broker runs in its own container `kafka-practice` with no published ports, and all commands use the tools inside it, so neither Kafka nor any library has to be installed.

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

## Part 1. Consumer lag

```bash
k kafka-topics.sh $B --create --topic orders-mon --partitions 3
seq 1 900 | k kafka-console-producer.sh $B --topic orders-mon
k kafka-console-consumer.sh $B --topic orders-mon --group shipping --from-beginning --max-messages 500 --timeout-ms 15000 2>&1 | tail -1
k kafka-consumer-groups.sh $B --describe --group shipping | awk '{print $2, $3, $4, $5, $6}'
seq 1 300 | k kafka-console-producer.sh $B --topic orders-mon
k kafka-consumer-groups.sh $B --describe --group shipping | awk 'NR>2 && NF {lag += $6} END {print "total lag:", lag}'
```

```text
Created topic orders-mon.
Processed a total of 500 messages

Consumer group 'shipping' has no active members.

TOPIC PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
orders-mon 0 500 900 400
orders-mon 1 0 0 0
orders-mon 2 0 0 0

Consumer group 'shipping' has no active members.
total lag: 700
```

**Check:** while nobody is reading, the lag grows with the writes.

## Part 2. Groups and their state

```bash
k kafka-consumer-groups.sh $B --list
k kafka-consumer-groups.sh $B --describe --group shipping --state
```

```text
shipping

Consumer group 'shipping' has no active members.

GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
shipping        localhost:9092  (1)       -                    Empty                0
```

## Part 3. Problem partitions

```bash
k kafka-topics.sh $B --describe --under-replicated-partitions | wc -l
k kafka-topics.sh $B --describe --unavailable-partitions | wc -l
k kafka-topics.sh $B --describe --under-min-isr-partitions | wc -l
```

```text
0
0
0
```

## Part 4. Disk size and offsets

```bash
k kafka-log-dirs.sh $B --describe --topic-list orders-mon | tail -1 | grep -oE '"partition":"[^"]+","size":[0-9]+'
k kafka-get-offsets.sh $B --topic orders-mon
```

```text
"partition":"orders-mon-0","size":9789
"partition":"orders-mon-1","size":0
"partition":"orders-mon-2","size":3189
orders-mon:0:900
orders-mon:1:0
orders-mon:2:300
```

## Part 5. The cluster and JMX metrics

```bash
k kafka-metadata-quorum.sh $B describe --status | cut -c1-90
k kafka-broker-api-versions.sh $B | head -1
```

```text
ClusterId:              5L6g3nShT-eMCtK--X86sw
LeaderId:               1
LeaderEpoch:            1
HighWatermark:          170
MaxFollowerLag:         0
MaxFollowerLagTimeMs:   0
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://localhost:9093"]}]
CurrentObservers:       []
localhost:9092 (id: 1 rack: null isFenced: false) -> (
```

Broker metrics (`UnderReplicatedPartitions`, request latencies) are exposed over JMX; in production they are collected with the JMX exporter and Prometheus.

## Cleaning up

```bash
docker rm -f -v kafka-practice
```

```text
kafka-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
