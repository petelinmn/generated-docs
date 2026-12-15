---
title: "LSM trees: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# LSM trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [B-trees](../02-btree/basics.en.md), [storage and pages](../01-storage-and-pages/basics.en.md) · **Time:** ~2 h

A B-tree updates pages "in place": each write is a search for the right page and a random write into the file. An **LSM tree** (log-structured merge-tree) does the opposite: writes accumulate in memory and are flushed to disk in **big sequential batches**, and order is restored by background merging. LevelDB, RocksDB, Cassandra and others are built on it. The module builds a simplified LSM database in Python 3.14 and measures its properties. Output is copied from a run; the examples were not run on real engines (RocksDB, Cassandra).

## The idea

A write into an LSM database goes through three steps:

1. the write goes into a **memtable** — a sorted in-memory structure (a log is written in parallel for durability, see [module 04](../04-wal-and-recovery/basics.en.md));
2. when the memtable is full, its content is flushed to disk as a new **SSTable** (sorted string table): an immutable file with sorted keys;
3. many SSTables accumulate, and a background process **merges** them (compaction) into bigger ones.

Files are never edited in place: this turns random writes into sequential ones. The price is reads: a key may be in the memtable and in any SSTable, and it must be searched **from newer to older**.

## Implementation

A Bloom filter (explained below) and the database itself:

```python
import hashlib, math

class Bloom:
    """A Bloom filter: no false negatives, a tunable rate of false positives."""
    def __init__(self, n_keys, bits_per_key=10):
        self.m = max(8, n_keys * bits_per_key)
        self.k = max(1, round(bits_per_key * math.log(2)))   # the optimal number of hash functions
        self.bits = bytearray((self.m + 7) // 8)

    def _positions(self, key):
        h = hashlib.blake2b(str(key).encode(), digest_size=16).digest()
        a, b = int.from_bytes(h[:8], "big"), int.from_bytes(h[8:], "big")
        return [(a + i * b) % self.m for i in range(self.k)]  # double hashing

    def add(self, key):
        for p in self._positions(key):
            self.bits[p // 8] |= 1 << (p % 8)

    def might_contain(self, key):
        return all(self.bits[p // 8] >> (p % 8) & 1 for p in self._positions(key))
```

```python
import bisect
TOMBSTONE = object()            # a deletion marker: the key must be hidden in older tables

class SSTable:
    """An immutable sorted run. In a real engine it is a file; here a pair of lists."""
    def __init__(self, items, bits_per_key=10):
        self.keys = [k for k, _ in items]
        self.vals = [v for _, v in items]
        self.bloom = Bloom(len(items), bits_per_key)
        for k in self.keys:
            self.bloom.add(k)
        self.lookups = 0         # how many times a binary search really ran

    def get(self, key, use_bloom=True):
        if use_bloom and not self.bloom.might_contain(key):
            return None, False   # skipped without touching the "disk"
        self.lookups += 1
        i = bisect.bisect_left(self.keys, key)
        if i < len(self.keys) and self.keys[i] == key:
            return self.vals[i], True
        return None, False

class LSM:
    def __init__(self, memtable_limit=4, bits_per_key=10):
        self.mem = {}
        self.limit = memtable_limit
        self.tables = []         # newest last
        self.bits = bits_per_key
        self.flushed = 0

    def put(self, key, value):
        self.mem[key] = value
        if len(self.mem) >= self.limit:
            self.flush()

    def delete(self, key):
        self.put(key, TOMBSTONE)   # a delete is a write of a marker

    def flush(self):
        items = sorted(self.mem.items())
        self.tables.append(SSTable(items, self.bits))
        self.mem = {}
        self.flushed += len(items)

    def get(self, key, use_bloom=True):
        if key in self.mem:
            v = self.mem[key]
            return None if v is TOMBSTONE else v
        for t in reversed(self.tables):          # newest first
            v, found = t.get(key, use_bloom)
            if found:
                return None if v is TOMBSTONE else v
        return None

    def compact(self, drop_tombstones=True):
        """Merge all tables into one; the newest value of a key wins."""
        merged = {}
        for t in self.tables:                    # oldest to newest: later ones overwrite
            for k, v in zip(t.keys, t.vals):
                merged[k] = v
        items = sorted(merged.items())
        if drop_tombstones:                      # safe only when merging down to the oldest data
            items = [(k, v) for k, v in items if v is not TOMBSTONE]
        self.tables = [SSTable(items, self.bits)] if items else []
```

`put` writes to the memtable; when it fills, `flush` creates an SSTable. `get` looks into the memtable first, then the tables from newest to oldest. Try it:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=3)
for k, v in [("a", 1), ("b", 2), ("c", 3), ("d", 4), ("a", 10), ("e", 5)]:
    db.put(k, v)
print("memtable:", db.mem)
for i, t in enumerate(db.tables):
    print(f"sstable {i}:", list(zip(t.keys, t.vals)))
print("get a:", db.get("a"), " get e:", db.get("e"), " get zz:", db.get("zz"))
```

```text
memtable: {}
sstable 0: [('a', 1), ('b', 2), ('c', 3)]
sstable 1: [('a', 10), ('d', 4), ('e', 5)]
get a: 10  get e: 5  get zz: None
```

Six writes with `memtable_limit = 3` gave two SSTables. Key `a` was written twice: value 1 in the first table, 10 in the second. `get a` returned 10: the new version shadows the old one. The old record stays on disk, though — it disappears only on merging.

## A delete is a write

An SSTable is immutable, so a key cannot be crossed out. A delete writes a special marker — a **tombstone**. A reader that meets it before the old value treats the key as deleted:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=3)
for k, v in [("a", 1), ("b", 2), ("c", 3)]:
    db.put(k, v)                    # flushed into sstable 0
db.delete("b")
db.put("x", 9); db.put("y", 8)      # the tombstone is flushed into sstable 1
print("get b:", db.get("b"))
print("sstable 0 still holds b:", "b" in db.tables[0].keys)
total = sum(len(t.keys) for t in db.tables)
db.compact()
print("entries before compaction:", total, " after:", sum(len(t.keys) for t in db.tables))
print("keys after compaction:", db.tables[0].keys)
```

```text
get b: None
sstable 0 still holds b: True
entries before compaction: 6  after: 4
keys after compaction: ['a', 'c', 'x', 'y']
```

After `delete("b")` `get` returned `None`, although the old `b` still lies in the first table. Only the merge removed both the value and the tombstone: out of six records four are left.

## Reading and the Bloom filter

A key may be in any of dozens of tables, and for a missing key **all** must be checked. To avoid opening a table needlessly, each gets a **Bloom filter** — a compact bit array that answers "definitely not" or "maybe". There are no false negatives, false positives happen with a tunable probability:

```python
# (class Bloom from above)
import random, math
random.seed(3)
n = 10_000
for bits in (4, 8, 10, 16):
    f = Bloom(n, bits)
    for k in range(n):
        f.add(k)
    misses = sum(f.might_contain(k) for k in range(n, n + 100_000))
    theory = (1 - math.exp(-f.k * n / f.m)) ** f.k
    print(f"bits/key={bits:>2} hashes={f.k} measured false positives={misses / 100_000:.3%} theory={theory:.3%}")
print("false negatives:", sum(not f.might_contain(k) for k in range(n)))
```

```text
bits/key= 4 hashes=3 measured false positives=14.696% theory=14.689%
bits/key= 8 hashes=6 measured false positives=2.128% theory=2.158%
bits/key=10 hashes=7 measured false positives=0.833% theory=0.819%
bits/key=16 hashes=11 measured false positives=0.044% theory=0.046%
false negatives: 0
```

At 10 bits per key the false positive rate is about 0.8%, at 16 — about 0.04%; the measured values match the theory `(1 − e^(−kn/m))^k`. The more bits, the more precise the filter and the more memory it takes.

The effect on reading missing keys: twenty tables, a thousand lookups:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=500)
for k in range(10_000):
    db.put(k, k)                     # 20 sstables of 500 keys; keys are disjoint
print("sstables:", len(db.tables))
def probes(use_bloom):
    for t in db.tables:
        t.lookups = 0
    for k in range(20_000, 21_000):  # 1000 lookups of keys that do not exist
        db.get(k, use_bloom)
    return sum(t.lookups for t in db.tables)
print("searches over 1000 missing keys, no bloom filters:  ", probes(False))
print("searches over 1000 missing keys, with bloom filters:", probes(True))
```

```text
sstables: 20
searches over 1000 missing keys, no bloom filters:   20000
searches over 1000 missing keys, with bloom filters: 180
```

Without filters every table was checked on every lookup (20 × 1000 binary searches), with filters — 180. That is the point of filters: most searches for nonexistent keys never reach the disk.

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
