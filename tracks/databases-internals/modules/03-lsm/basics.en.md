---
title: "LSM trees: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# LSM trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [B-trees](../02-btree/basics.en.md), [storage and pages](../01-storage-and-pages/basics.en.md) · **Time:** ~2 h

A B-tree updates pages "in place": each write is a search for the right page and a random write into the file. An **LSM tree** (log-structured merge-tree) does the opposite: writes accumulate in memory and are flushed to disk in **big sequential batches**, and order is restored by background merging. LevelDB, RocksDB, Cassandra and others are built on it. The module explains how such a database works with diagrams and calculations.

## The idea

A write into an LSM database goes through three steps:

1. the write goes into a **memtable** — a sorted in-memory structure (a log is written in parallel for durability, see [module 04](../04-wal-and-recovery/basics.en.md));
2. when the memtable is full, its content is flushed to disk as a new **SSTable** (sorted string table): an immutable file with sorted keys;
3. many SSTables accumulate, and a background process **merges** them (compaction) into bigger ones.

Files are never edited in place: this turns random writes into sequential ones. The price is reads: a key may be in the memtable and in any SSTable, and it must be searched **from newer to older**.

## How it works

The database consists of a table in memory (the **memtable**) and a set of immutable sorted files on disk (**SSTables**). Each file comes with a Bloom filter (explained below).

```mermaid
flowchart TD
    P["put / delete"] --> M["memtable (in memory)"]
    M -->|full: flush| S["a new SSTable on disk"]
    G["get"] --> M
    G -->|not found| N["the newest SSTable"]
    N -->|not found| O["ever older SSTables"]
    S --> C["compaction merges tables"]
```

`put` writes to the memtable; when it fills up, `flush` creates an SSTable. `get` looks at the memtable first, then at the tables from new to old. An example with a memtable of three keys and the writes `a=1, b=2, c=3, d=4, a=10, e=5`:

| Where | Contents |
|---|---|
| memtable | empty |
| SSTable 0 (old) | a=1, b=2, c=3 |
| SSTable 1 (new) | a=10, d=4, e=5 |

| Read | Found in | Answer |
|---|---|---|
| `a` | SSTable 1 | 10 |
| `e` | SSTable 1 | 5 |
| `zz` | nowhere | no value |

Six writes produced two SSTables. Key `a` was written twice: the new version hides the old one. The old record stayed on disk — it disappears only on merging.


## A delete is a write

An SSTable is immutable, so a key cannot be crossed out. A deletion writes a special marker, a **tombstone**. A reader that finds it before the old value treats the key as deleted.

In a database with `a`, `b`, `c` in the first table, `b` is deleted and then `x` and `y` are written:

| State | SSTable 0 | SSTable 1 | `get b` | Records in total |
|---|---|---|---|---|
| before merging | a, b, c | b = tombstone, x, y | no value | 6 |
| after merging | a, c, x, y | — | no value | 4 |

After the deletion `get` finds nothing although the old `b` still lies in the first table. Only the merge removed both the value and the tombstone: four records out of six remain.


## Reading and the Bloom filter

A key can be in any of dozens of tables, and for a missing key **all** of them must be checked. So as not to open a table in vain, each one is given a **Bloom filter**, a compact bit array answering "definitely not" or "maybe". Adding a key sets `k` bits chosen by hash functions; a check looks at the same bits.

```mermaid
flowchart LR
    K["key"] --> H["k hash functions → k positions"]
    H --> B{"are all these bits 1?"}
    B -->|no| N["definitely not in the table"]
    B -->|yes| M["maybe: search the file"]
```

There are no false negatives; false positives happen with a tunable probability `(1 − e^(−kn/m))^k`, where `n` is the number of keys, `m` the number of bits, and the optimal `k ≈ (m/n) · ln 2`:

| Bits per key | Hash functions | False positives |
|---|---|---|
| 4 | 3 | 14.7% |
| 8 | 6 | 2.2% |
| 10 | 7 | 0.82% |
| 16 | 11 | 0.046% |

The more bits, the more accurate the filter and the more memory it takes.

The effect on reading missing keys: twenty tables of 500 keys each and a thousand lookups.

| Filters | Searches inside tables |
|---|---|
| none | 20,000 |
| 10 bits per key | about 180 |

Without filters every table was checked for every lookup. That is the point of the filters: most lookups of nonexistent keys never reach the disk.


## Takeaways

- An LSM turns random writes into sequential ones: a memtable, then immutable SSTables.
- Reads go from new data to old; a delete is a write of a tombstone.
- Old versions and tombstones disappear only on compaction.
- A Bloom filter saves table accesses for missing keys.
- The price of writes in an LSM is reading and the background work of merging.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [RocksDB Wiki: Compaction](https://github.com/facebook/rocksdb/wiki/Compaction)
- [RocksDB Wiki: Leveled Compaction](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
- [RocksDB Wiki: Universal Compaction](https://github.com/facebook/rocksdb/wiki/Universal-Compaction)
- [LevelDB: implementation notes](https://github.com/google/leveldb/blob/main/doc/impl.md)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica, 1996
- Bloom. Space/Time Trade-offs in Hash Coding with Allowable Errors, CACM, 1970
- Athanassoulis et al. Designing Access Methods: The RUM Conjecture, EDBT 2016
- Alex Petrov. Database Internals, chapter 7 (O'Reilly)
