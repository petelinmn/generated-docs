---
title: "Internals: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Internals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). KRaft, replication and the request path.

## The metadata quorum

```console
$ kafka-metadata-quorum.sh --bootstrap-server localhost:9092 describe --status
LeaderId:               1
LeaderEpoch:            1
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://localhost:9093"]}]
CurrentObservers:       []
```

Controllers form a Raft quorum; the active controller is its leader. Dedicated brokers are observers that read the metadata log and keep its state in memory; here the node combines both roles, so the observer list is empty. Fault tolerance needs 3 or 5 controllers.

## The metadata log

```console
$ kafka-dump-log.sh --cluster-metadata-decoder --files /tmp/kafka-logs/__cluster_metadata-0/00000000000000000000.log
payload: {"type":"TOPIC_RECORD","version":0,"data":{"name":"events","topicId":"syet78A1TjCtAYnEGalzUg"}}
payload: {"type":"PARTITION_RECORD","version":2,"data":{"partitionId":0,"topicId":"syet78A1TjCtAYnEGalzUg","replicas":[1],"isr":[1],"removingReplicas":[],"addingReplicas":[],"leader":1,"lead ...
```

Creating a topic, changing a leader or a setting are records in `__cluster_metadata`. A new controller does not reload everything from an external store, it already has the log; snapshots bound its size.

## Replication inside

```console
$ cat /tmp/kafka-logs/events-0/leader-epoch-checkpoint
0
1
0 2500
```

The lines are: a format version, the number of entries, then pairs of leader epoch and the offset where it starts (2500 here, because `delete_records` raised the log start). With epochs a replica recovering from a failure learns where its log diverged from the leader and truncates the tail. Consumers see records only up to the high watermark — the offset replicated to every in-sync replica.

## Why it is fast

- Sequential appends and reads: the disk does not seek.
- A write lands in the page cache; the OS flushes it. Durability comes from replication, not an `fsync` per message.
- A consumer at the log end reads from memory. A lagging one reads from disk and evicts hot pages.
- Without TLS the broker sends data from the cache to the socket with a zero-copy system call, without copying into the heap; with TLS it cannot.
- So a few gigabytes of heap are enough, and the rest of the memory belongs to the cache.

> ⚠️ Check: page cache behaviour and zero-copy were not measured in this module.

## The request path and tiered storage

Network threads (`num.network.threads`) put requests into a queue, I/O threads (`num.io.threads`) execute them. An `acks=all` request waits for replicas in "purgatory" without holding a thread; a fetch with `fetch.min.bytes` waits there too. Tiered storage moves old segments to object storage and keeps only fresh ones on the broker disk; it needs a storage plugin.

> ⚠️ Check: the request path follows the documentation; tiered storage was not enabled.

## Interview questions

<details><summary>1. What does a segment file name mean?</summary>

Its first offset.

→ [basics](basics.en.md#a-partition-on-disk)

</details>

<details><summary>2. What is on disk: messages or batches?</summary>

Batches.

→ [basics](basics.en.md#batches-not-messages)

</details>

<details><summary>3. Why is the index sparse?</summary>

Less memory, and a short scan is cheap.

→ [advanced](advanced.en.md#sparse-indexes)

</details>

<details><summary>4. Why does data outlive retention?</summary>

Only whole closed segments are deleted.

→ [advanced](advanced.en.md#deletion)

</details>

<details><summary>5. Are offsets consecutive after compaction?</summary>

No.

→ [advanced](advanced.en.md#compaction)

</details>

<details><summary>6. Where are group positions stored?</summary>

In `__consumer_offsets`.

→ [advanced](advanced.en.md#the-offsets-topic)

</details>

<details><summary>7. How many controllers survive losing one?</summary>

Three.

→ [expert](expert.en.md#the-metadata-quorum)

</details>

<details><summary>8. Why leader epochs?</summary>

To truncate a diverged log correctly.

→ [expert](expert.en.md#replication-inside)

</details>

<details><summary>9. Why does a big heap not help?</summary>

Data lives in the page cache.

→ [expert](expert.en.md#why-it-is-fast)

</details>

<details><summary>10. What disables zero-copy?</summary>

TLS.

→ [expert](expert.en.md#why-it-is-fast)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- [07 · Replication and availability](../../modules/07-replication-and-availability/overview.en.md)
- [10 · Performance](../../modules/10-performance/overview.en.md)
- [Linux: performance troubleshooting](../../../linux/modules/15-performance-troubleshooting/overview.en.md)
- [PostgreSQL: backups and WAL](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)

## Sources

- [Log implementation](https://kafka.apache.org/43/documentation/#log)
- [Design: persistence and efficiency](https://kafka.apache.org/43/documentation/#design)
- [KRaft operations](https://kafka.apache.org/43/documentation/#kraft)
- [Topic configs](https://kafka.apache.org/43/documentation/#topicconfigs)
