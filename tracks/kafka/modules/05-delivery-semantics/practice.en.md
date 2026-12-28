---
title: "Practicum: delivery semantics"
lang: en
track: kafka
kind: module
doc: practice
slug: 05-delivery-semantics
part: 2
tags: [kafka, delivery-semantics, at-least-once, exactly-once, transactions, idempotence]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Practicum: delivery semantics

🌐 [Русский](practice.ru.md) · **English**

What happens to offsets depending on the order of committing, the idempotent producer and reading transactional records. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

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

## Part 1. Reading again

```bash
k kafka-topics.sh $B --create --topic pay --partitions 1
seq 1 4 | k kafka-console-producer.sh $B --topic pay
k kafka-console-consumer.sh $B --topic pay --group billing --from-beginning --max-messages 4 --timeout-ms 15000 --command-property enable.auto.commit=false 2>/dev/null
k kafka-console-consumer.sh $B --topic pay --group billing --from-beginning --max-messages 4 --timeout-ms 15000 --command-property enable.auto.commit=false 2>/dev/null
```

```text
Created topic pay.
1
2
3
4
1
2
3
4
```

**Check:** without committing offsets the group gets the same messages again: at-least-once.

## Part 2. With commits

```bash
k kafka-console-consumer.sh $B --topic pay --group shipping --from-beginning --max-messages 4 --timeout-ms 15000 2>/dev/null
k kafka-console-consumer.sh $B --topic pay --group shipping --timeout-ms 5000 2>&1 | grep Processed
```

```text
1
2
3
4
Processed a total of 0 messages
```

## Part 3. The idempotent producer

```bash
k kafka-producer-perf-test.sh --topic pay --num-records 1000 --record-size 50 --throughput -1 --command-property bootstrap.servers=localhost:9092 enable.idempotence=true acks=all | tail -1
docker exec kafka-practice sh -c '/opt/kafka/bin/kafka-dump-log.sh --files /tmp/kraft-combined-logs/pay-0/00000000000000000000.log' | grep -o 'producerId: [0-9-]* producerEpoch: [0-9-]* partitionLeaderEpoch: [0-9]*' | tail -2
```

```text
1000 records sent, 1647.446458 records/sec (0.08 MB/sec), 31.80 ms avg latency, 576.00 ms max latency, 29 ms 50th, 52 ms 95th, 57 ms 99th, 576 ms 99.9th.
producerId: 1 producerEpoch: 0 partitionLeaderEpoch: 0
producerId: 1 producerEpoch: 0 partitionLeaderEpoch: 0
```

## Part 4. Transactions

The console producer does not commit transactions itself; the records are created by the load tool with `--transactional-id`.

```bash
k kafka-topics.sh $B --create --topic tx --partitions 1
k kafka-producer-perf-test.sh --topic tx --num-records 6 --record-size 10 --throughput -1 --transactional-id demo --transaction-duration-ms 1000 --command-property bootstrap.servers=localhost:9092 | tail -1
k kafka-get-offsets.sh $B --topic tx
k kafka-console-consumer.sh $B --topic tx --from-beginning --isolation-level read_committed --timeout-ms 5000 2>&1 | grep Processed
docker exec kafka-practice sh -c '/opt/kafka/bin/kafka-dump-log.sh --files /tmp/kraft-combined-logs/tx-0/00000000000000000000.log' | grep -c 'isControl: true'
k kafka-transactions.sh $B list | head -3
```

```text
Created topic tx.
6 records sent, 53.097345 records/sec (0.00 MB/sec), 56.17 ms avg latency, 80.00 ms max latency, 52 ms 50th, 80 ms 95th, 80 ms 99th, 80 ms 99.9th.
tx:0:7
Processed a total of 6 messages
1
TransactionalId	Coordinator	ProducerId	TransactionState
demo           	1          	2         	CompleteCommit
```

**Check:** the end offset is larger than the number of messages: transaction markers take offsets too.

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
