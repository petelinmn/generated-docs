---
title: "LSM trees: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# LSM trees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Two merge strategies

Merging decides how many times data is rewritten (write amplification) and how many files must be checked on a read (read amplification). Two classic policies.

**Size-tiered**: when several tables of the same size have accumulated, they are merged into one `fan` times bigger. Fewer writes, but many files to read.

**Leveling**: each level is one sorted set, level i is `ratio` times bigger than the previous; an overfull level is poured into the next. Few files, but data is rewritten at every pour.

A model of both policies with unique keys (the code is in the blocks below):

```python
import random

def tiered(n_keys, memtable=100, fan=4):
    """Size-tiered: when `fan` runs of the same size exist, merge them into one bigger run."""
    runs, written = [], 0            # runs: list of sizes
    inserted = 0
    while inserted < n_keys:
        runs.append(memtable); written += memtable; inserted += memtable
        while True:
            for size in sorted(set(runs)):
                if runs.count(size) >= fan:
                    for _ in range(fan):
                        runs.remove(size)
                    runs.append(size * fan); written += size * fan
                    break
            else:
                break
    return written / inserted, len(runs)

def leveling(n_keys, memtable=100, ratio=4):
    """Leveling: every level holds ONE sorted run; a full level is merged into the next one."""
    levels, written, inserted = [], 0, 0         # levels[i]: size of the run (unique keys, no overwrites)
    while inserted < n_keys:
        inserted += memtable
        carry = memtable                         # a flushed memtable enters level 1
        i = 0
        while True:
            if i == len(levels):
                levels.append(0)
            levels[i] += carry                   # merge the carry into the run of level i
            written += levels[i]                 # the whole run is rewritten
            if levels[i] <= memtable * ratio ** (i + 1):
                break
            carry, levels[i] = levels[i], 0      # level i is full: push it down entirely
            i += 1
    return written / inserted, levels
```

```python
# (functions tiered and leveling from above)
for n in (10_000, 100_000):
    wa, runs = tiered(n)
    print(f"tiered   n={n:>7,}: write amplification {wa:.1f}, runs left {runs}")
for n in (10_000, 100_000):
    wa, sizes = leveling(n)
    print(f"leveling n={n:>7,}: write amplification {wa:.1f}, runs left {sum(1 for x in sizes if x)}")
```

```text
tiered   n= 10,000: write amplification 3.6, runs left 4
tiered   n=100,000: write amplification 4.7, runs left 10
leveling n= 10,000: write amplification 8.5, runs left 2
leveling n=100,000: write amplification 12.3, runs left 2
```

Size-tiered rewrote each key 3.6–4.7 times on average, leveling 8.5–12.3 times, and this number grows with depth. But after merging leveling has 2 sets to check on a read, whereas size-tiered has 4–10. The estimate for size-tiered `1 + log_fan(n / memtable)`:

```python
import math
# tiered: each key is rewritten once per merge level -> about log_fan(n / memtable) times
for n in (10_000, 100_000):
    print(n, "tiered estimate:", round(1 + math.log(n / 100, 4), 1))
```

```text
10000 tiered estimate: 4.3
100000 tiered estimate: 6.0
```

agrees in order of magnitude with the measurement (4.3 and 6.0 against 3.6 and 4.7: the last merges have not happened yet). This is the trade-off described by the **RUM conjecture**: optimizing writes (write), reads (read) and space (space) at once cannot give the best in all three.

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

A tombstone must be kept while older tables may hold the value being deleted: removing it earlier would "resurrect" the old record. In the model (`compact(drop_tombstones=True)`) tombstones are removed on merging all tables at once. In real engines a tombstone can be dropped only on merging into the lowest level, where nothing older exists. So a mass delete does not free space immediately and also slows reads: a query has to skip tombstones.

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
