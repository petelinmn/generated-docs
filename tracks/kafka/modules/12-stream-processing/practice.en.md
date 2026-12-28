---
title: "Practicum: stream processing"
lang: en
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

# Practicum: stream processing

🌐 [Русский](practice.ru.md) · **English**

The word count Kafka Streams application from the distribution - state, the changelog topic and resuming after a restart. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Topics and input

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

## Part 2. Running the application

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

## Part 3. A restart keeps the state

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

**Check:** the counts continued instead of starting from zero: the state was restored from the changelog topic and the offsets from the group.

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
