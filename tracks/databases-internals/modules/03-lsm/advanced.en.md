---
title: "LSM trees: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# LSM trees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Two merge strategies

Merging decides how many times data is rewritten (write amplification) and how many files must be checked on a read (read amplification). Two classic policies.

**Size-tiered**: when several tables of the same size have accumulated, they are merged into one `fan` times bigger. Fewer writes, but many files to read.

**Leveling**: each level is one sorted set, level i is `ratio` times bigger than the previous; an overfull level is poured into the next. Few files, but data is rewritten at every pour.

Both policies on one workload: unique keys, a memtable of 100 keys, a growth factor of 4.

```mermaid
flowchart TD
    subgraph T["size-tiered"]
        T1["4 runs of 100"] --> T2["1 run of 400"]
        T2 --> T3["4 runs of 400 → 1600"]
    end
    subgraph L["leveling"]
        L1["level 1: up to 400"] -->|full| L2["level 2: up to 1600"]
        L2 -->|full| L3["level 3: up to 6400"]
    end
```

| Policy | Keys | Write amplification | Runs left |
|---|---|---|---|
| size-tiered | 10,000 | 3.6 | 4 |
| size-tiered | 100,000 | 4.7 | 10 |
| leveling | 10,000 | 8.5 | 2 |
| leveling | 100,000 | 12.3 | 2 |

Size-tiered rewrote every key 3.6–4.7 times on average, leveling 8.5–12.3 times, and that number grows with depth. In return, after merging leveling leaves 2 runs to check on a read and size-tiered 4–10. The estimate for size-tiered `1 + log_fan(n / memtable)` gives 4.3 and 6.0 — the same order of magnitude as in the table (the table is lower because the last merges have not happened yet). This is the trade-off described by the **RUM conjecture**: optimizing writes, reads and space, one cannot get the best of all three at once.

| Policy | Write (data rewriting) | Read (files per key) | Space |
|---|---|---|---|
| Size-tiered | less | more | up to 2× during merge |
| Leveling | more | less | about 1.1× |

> ⚠️ Verify: the numbers above come from a simplified model with unique keys and whole-level merging. Real engines (RocksDB) merge individual files of a level and account for overwrites and deletes, so measured values differ; information about them is from RocksDB documentation and was not run.

## The Bloom filter: choosing the size

In theory the false positive rate `(1 − e^(−kn/m))^k` is minimal with `k = (m/n)·ln 2` hash functions, where `m/n` is bits per key. The data above shows: 4 bits — 15%, 8 bits — 2%, 10 bits — 0.8%, 16 bits — 0.04%. The gain slows: every extra 4–5 bits reduces the false positive share about tenfold. A common choice is 10 bits per key.

Filters help only for an **exact key** lookup. For ranges they are useless: results from all tables that intersect the range must be merged.

## Ranges and merging results

A range query reads a sorted fragment from each table and combines them with a **k-way merge** (for example with a heap), keeping the newest version when keys coincide and hiding keys with tombstones. The more tables, the costlier the range — so merging is needed not only for writes but also for read speed.

## Tombstones and space

A tombstone must be kept while older tables may hold the value being deleted: removing it earlier would "resurrect" the old record. In the model tombstones are removed on merging all tables at once. In real engines a tombstone can be dropped only on merging into the lowest level, where nothing older exists. So a mass delete does not free space immediately and also slows reads: a query has to skip tombstones.

## Comparison with a B-tree

| | B-tree ([module 02](../02-btree/basics.en.md)) | LSM |
|---|---|---|
| Write | random, in place | sequential, appended |
| Point read | a page per level | memtable + several tables (filters help) |
| Range | leaf traversal | merging many tables |
| Background work | `VACUUM`, page splits | compaction |
| Delete | at once or via `VACUUM` | a tombstone, space later |
| Space | leaf fragmentation (~70–90%) | rewritten versions until merged |

An LSM wins on workloads with many writes that do not need instant reads of old data (logs, metrics, key-value), a B-tree on mixed workloads with frequent point reads and in-place updates.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [RocksDB Wiki: Compaction](https://github.com/facebook/rocksdb/wiki/Compaction)
- [RocksDB Wiki: Leveled Compaction](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
- [RocksDB Wiki: Universal Compaction](https://github.com/facebook/rocksdb/wiki/Universal-Compaction)
- [LevelDB: implementation notes](https://github.com/google/leveldb/blob/main/doc/impl.md)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica, 1996
- Bloom. Space/Time Trade-offs in Hash Coding with Allowable Errors, CACM, 1970
- Athanassoulis et al. Designing Access Methods: The RUM Conjecture, EDBT 2016
- Alex Petrov. Database Internals, chapter 7 (O'Reilly)
