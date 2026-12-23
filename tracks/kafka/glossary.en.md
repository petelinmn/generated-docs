---
title: "Glossary: Apache Kafka"
lang: en
track: kafka
kind: track
doc: glossary
slug: kafka
tags: [kafka, glossary]
versions: "Apache Kafka 4.3; Python confluent-kafka 2.16"
status: draft
updated: 2026-12-23
---

# Glossary: Apache Kafka

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Broker

<!-- match: broker, brokers -->

A Kafka server that stores partitions and serves clients. [More](modules/01-kafka-basics/basics.en.md)

## Topic

<!-- match: topic, topics -->

A named stream of records split into partitions. [More](modules/01-kafka-basics/basics.en.md)

## Partition

<!-- match: partition, partitions -->

An ordered log of records; order is guaranteed only within a partition. [More](modules/01-kafka-basics/basics.en.md)

## Offset

<!-- match: offset, offsets -->

The sequence number of a record within a partition. [More](modules/01-kafka-basics/basics.en.md)

## Producer

<!-- match: producer, producers -->

A client that sends records to topics. [More](modules/02-producers/basics.en.md)

## Consumer

<!-- match: consumer, consumers -->

A client that reads records from topics. [More](modules/03-consumers-and-groups/basics.en.md)

## Consumer group

<!-- match: consumer group, consumer groups -->

Consumers that share the partitions: each is read by only one member of the group. [More](modules/03-consumers-and-groups/basics.en.md)

## Rebalance

<!-- match: rebalance, rebalances, rebalancing -->

Redistributing partitions among the members of a group. [More](modules/03-consumers-and-groups/basics.en.md)

## Offset commit

<!-- match: commit, commits, offset commit -->

Saving the position from which a group will continue reading. [More](modules/03-consumers-and-groups/basics.en.md)

## Lag

<!-- match: lag, consumer lag -->

How many records of a partition a group has not processed yet. [More](modules/09-monitoring/basics.en.md)

## Record key

<!-- match: record key, message key -->

Its hash picks the partition, so records with one key keep their order. [More](modules/02-producers/basics.en.md)

## acks

<!-- match: `acks`, acks=all -->

How many acknowledgements the producer waits for: `0`, `1` or `all` (every in-sync replica). [More](modules/02-producers/basics.en.md)

## Idempotent producer

<!-- match: idempotent producer, idempotence, enable.idempotence -->

Retries do not create duplicates in a partition. [More](modules/05-delivery-semantics/basics.en.md)

## Retention

<!-- match: retention, retention.ms -->

The rule for how long or how much data a topic keeps. [More](modules/04-topics-and-retention/basics.en.md)

## Log compaction

<!-- match: compaction, log compaction -->

Keeping at least the latest value of every key instead of deleting by age. [More](modules/04-topics-and-retention/basics.en.md)

## Tombstone

<!-- match: tombstone, tombstones -->

A record with a key and a `null` value: it marks the key for removal by compaction. [More](modules/04-topics-and-retention/basics.en.md)

## Segment

<!-- match: segment, segments -->

A file chunk of a partition log; deletion and compaction work on whole segments. [More](modules/13-internals/basics.en.md)

## At-least-once

<!-- match: at-least-once -->

A record is not lost but may be processed more than once. [More](modules/05-delivery-semantics/basics.en.md)

## At-most-once

<!-- match: at-most-once -->

No repeats, but a record may be lost. [More](modules/05-delivery-semantics/basics.en.md)

## Exactly-once

<!-- match: exactly-once, EOS -->

Each record takes effect once; in Kafka, within a topic-to-topic chain using transactions. [More](modules/05-delivery-semantics/basics.en.md)

## Transaction

<!-- match: transaction, transactions -->

An atomic write to several partitions together with offset commits. [More](modules/05-delivery-semantics/basics.en.md)

## Replica

<!-- match: replica, replicas -->

A copy of a partition on another broker. [More](modules/07-replication-and-availability/basics.en.md)

## Partition leader

<!-- match: leader, leaders -->

The replica that takes writes; the others copy from it. [More](modules/07-replication-and-availability/basics.en.md)

## ISR

<!-- match: ISR, in-sync replicas -->

The replicas that keep up with the leader; a new leader is chosen from them. [More](modules/07-replication-and-availability/basics.en.md)

## min.insync.replicas

<!-- match: min.insync.replicas -->

How many in-sync replicas are needed for an `acks=all` write to be accepted. [More](modules/07-replication-and-availability/basics.en.md)

## KRaft

<!-- match: KRaft, quorum controller -->

The mode where Kafka controllers keep cluster metadata with the Raft protocol, without ZooKeeper. [More](modules/13-internals/basics.en.md)

## Serialization

<!-- match: serialization, serializer, deserialization -->

Turning an object into record bytes and back. [More](modules/06-schemas-and-serialization/basics.en.md)

## Schema Registry

<!-- match: Schema Registry, реестр схем, реестра схем -->

A service that stores message schema versions and checks their compatibility. [More](modules/06-schemas-and-serialization/basics.en.md)

## Avro

<!-- match: Avro, Protobuf -->

Compact binary formats with a schema. [More](modules/06-schemas-and-serialization/basics.en.md)

## Kafka Connect

<!-- match: Kafka Connect, Connect -->

A framework that moves data between Kafka and external systems with ready connectors. [More](modules/08-kafka-connect/basics.en.md)

## Connector

<!-- match: connector, connectors -->

A Connect plugin: a source reads a system into Kafka, a sink writes from Kafka. [More](modules/08-kafka-connect/basics.en.md)

## SASL

<!-- match: SASL, SCRAM -->

Client authentication mechanisms. [More](modules/11-security/basics.en.md)

## ACL

<!-- match: ACL -->

A permission list: who may do what with a topic or group. [More](modules/11-security/basics.en.md)

## Stream processing

<!-- match: stream processing, потоковая обработка, потоковой обработки, Kafka Streams -->

Processing records continuously as they arrive. [More](modules/12-stream-processing/basics.en.md)

## Window

<!-- match: window, windows -->
<!-- in: modules/12-stream-processing -->

A time span over which events are aggregated. [More](modules/12-stream-processing/basics.en.md)

## Backpressure

<!-- match: backpressure, обратное давление -->

Slowing the producer when the consumer cannot keep up. [More](modules/10-performance/basics.en.md)

## DLQ

<!-- match: DLQ, dead letter, dead-letter topic -->

A topic for messages that could not be processed. [More](recipes/consumer-with-retries/basics.en.md)

## Outbox

<!-- match: outbox -->

An event is written to a table in the same transaction as the data, and a separate process sends it to Kafka. [More](recipes/outbox/basics.en.md)

## Replication factor

<!-- match: replication factor -->

The number of copies of each partition kept on different brokers. [More](modules/07-replication-and-availability/basics.en.md)

## Batching (linger.ms)

<!-- match: linger.ms, batching -->

A producer groups records into batches; `linger.ms` is how long it waits to fill a batch, trading latency for throughput. [More](modules/02-producers/basics.en.md)

## Partitioner

<!-- match: partitioner -->

The logic that picks the partition for a record, by default from the hash of its key. [More](modules/02-producers/basics.en.md)

## Kafka Streams

<!-- match: Kafka Streams -->

A Java library for processing topics as streams inside an ordinary application, with state stores and windows. [More](modules/12-stream-processing/basics.en.md)
