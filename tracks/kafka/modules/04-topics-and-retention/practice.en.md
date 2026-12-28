---
title: "Practicum: topics and retention"
lang: en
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

# Practicum: topics and retention

🌐 [Русский](practice.ru.md) · **English**

Topic settings, deleting records, time-based retention and compaction by key. The broker cleans on a schedule, so the parts with waiting take about a minute. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Topic settings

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

## Part 2. Deleting records up to an offset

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

## Part 3. Retention by time

The broker checks retention every 5 minutes (`log.retention.check.interval.ms`), so the experiment needs a broker that checks often.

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

**Check:** the earliest offset has caught up with the latest: old records are gone and numbering does not restart.

## Part 4. Compaction by key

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

**Check:** only the latest value is left for each key; the offsets have gaps.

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
