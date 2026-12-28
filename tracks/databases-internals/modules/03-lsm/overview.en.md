---
title: "LSM trees"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 03-lsm
part: 1
levels: [1, 2, 3, 4]
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# LSM trees

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An LSM tree accumulates writes in a memtable and flushes them as immutable sorted files (SSTables), while background merging (compaction) restores order. Writes become sequential and fast; the price is more complex reads, Bloom filters and background rewriting of data. LevelDB, RocksDB and Cassandra are built this way.

## Key ideas

- A write goes to a memtable, then is flushed into an immutable SSTable.
- Reads go from new data to old.
- A delete is a tombstone write; merging returns the space.
- A Bloom filter answers "definitely not" or "maybe": 10 bits per key ≈ 1%.
- Size-tiered writes less but reads more files; leveling is the opposite.
- Compaction creates write amplification and load spikes.
- RUM conjecture: writes, reads and space cannot all be optimized at once.

## Minimal example

A flush turns the contents of the memtable into a sorted immutable file:

```text
memtable:  b=2, a=1            (order of writing)
SSTable:   a=1, b=2            (sorted by key)
```


## When to use and when not to

- ✅ Many writes, logs, metrics, key-value, events.
- ✅ To understand where disk write spikes and stalls in RocksDB/Cassandra come from.
- ❌ A workload of frequent point reads and in-place updates with a small data volume: a B-tree is simpler.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | memtable, SSTable, flush, reading newest first, tombstones |
| [2. Advanced](advanced.en.md) | the Bloom filter, size, false positives |
| [3. Expert](expert.en.md) | size-tiered and leveling, write/read amplification, comparison with a B-tree |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: B-trees](../02-btree/overview.en.md)
- [Next module: WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [Kafka: the log as a data structure](../../../kafka/overview.en.md)
- [Redis](../../../redis/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
