---
title: "The toy database: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 15-toy-database
part: 3
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# The toy database: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Flushing the memtable and tables

The memtable limit is set by `memtable_limit`. When it is reached, `flush()` writes the sorted pairs to a **temporary file**, flushes it to disk and **atomically renames** it (`os.replace`) — a reader will never see a half-written table. Only after that is the log reset.

```python
# (ToyDB from above)
import tempfile
p = tempfile.mkdtemp()
db = ToyDB(p, memtable_limit=3)
for i in range(7):
    db.put(f"user{i}", f"v{i}")
print("files after 7 writes (limit 3):", sorted(os.listdir(p)))
print("wal size:", os.path.getsize(p + "/wal.log"), "bytes, memtable keys:", sorted(db.mem))
db.delete("user1"); db.put("user2", "NEW")
print("get user1:", db.get("user1"), " get user2:", db.get("user2"), " get user3:", db.get("user3"))
print("tables before compaction:", [n for n, _ in db.tables], " entries:", sum(len(t) for _, t in db.tables))
db.compact()
print("tables after compaction :", [n for n, _ in db.tables], " entries:", sum(len(t) for _, t in db.tables))
print("files:", sorted(os.listdir(p)))
print("scan:", db.scan())
```

```text
files after 7 writes (limit 3): ['sst-000000.json', 'sst-000001.json', 'wal.log']
wal size: 32 bytes, memtable keys: ['user6']
get user1: None  get user2: NEW  get user3: v3
tables before compaction: ['sst-000000.json', 'sst-000001.json', 'sst-000002.json']  entries: 9
tables after compaction : ['sst-000003.json']  entries: 6
files: ['sst-000003.json', 'wal.log']
scan: [('user0', 'v0'), ('user2', 'NEW'), ('user3', 'v3'), ('user4', 'v4'), ('user5', 'v5'), ('user6', 'v6')]
```

Seven writes with a limit of 3 produced two `sst-…` files and a log of 32 bytes with one key `user6` in the memtable. Deleting `user1` and overwriting `user2` together with `user6` filled the memtable again, and a third file was created. Reading `user1` returned `None` (the tombstone hid the old value), `user2` — `NEW` (the newer table wins), `user3` — `v3` (found in an older table).

## Compaction

Three tables contained **9 entries**, but there are **6** live keys: some entries are overwritten old values and a tombstone. `compact()` merges the tables keeping the latest value of each key and **drops tombstones** — there is nothing left to hide. One table with 6 entries remained and the old files are deleted. This is the same idea as in LSM trees ([module 03](../03-lsm/advanced.en.md)): reads get cheaper (fewer tables to look at), space is freed, but writes are reread and rewritten during compaction (write amplification).

## A failure with several files

Consider the case where the disk holds both tables and a non-empty log:

```python
# (ToyDB from above)
import tempfile
p = tempfile.mkdtemp()
db = ToyDB(p, memtable_limit=3)
for i in range(7):
    db.put(f"k{i}", i)                                                  # two flushes happened, one key is in the log
db.delete("k0")                                                         # tombstone in the memtable hides the value in an older table
del db                                                                  # "crash": no close(), nothing but the files remains
db2 = ToyDB(p, memtable_limit=3)
print("tables:", [n for n, _ in db2.tables], " memtable (from WAL):", db2.mem)
print("k0:", db2.get("k0"), " k6:", db2.get("k6"), " keys:", [k for k, _ in db2.scan()])
```

```text
tables: ['sst-000000.json', 'sst-000001.json']  memtable (from WAL): {'k6': 6, 'k0': None}
k0: None  k6: 6  keys: ['k1', 'k2', 'k3', 'k4', 'k5', 'k6']
```

After seven writes and the deletion of `k0` there were two tables, and the log held `k6` and the tombstone of `k0`. The "crash" (the object deleted without `close()`) left only files on disk. The new instance loaded the tables, replayed the log into the memtable (`{'k6': 6, 'k0': None}`) and answered correctly: `k0` — `None` (deleted by the tombstone although the value is in a table), `k6` — 6.

## Order of steps and why it matters

| Step | If a failure follows right after | Result |
|---|---|---|
| write to the log and `fsync` | the record is intact | recovered on restart |
| the log record is torn | an incomplete record | discarded, never acknowledged |
| the table is written to a temporary file | `.tmp` without a rename | ignored (the name does not match `sst-`) |
| `os.replace` done, log not reset | the table and the log hold the same data | replaying the log reapplies the same values — safe (idempotent) |
| the log is reset | everything is in the table | the log is empty, data intact |

The key property: **replaying the log again gives the same state** (idempotency), so the order "table first, then reset the log" is safe.

## What is missing compared with a real database

- Tables are entirely in memory: real SSTables have blocks, a sparse index and a Bloom filter ([module 03](../03-lsm/expert.en.md), [module 14](../14-other-index-structures/advanced.en.md)).
- No concurrency: one process, one thread; no transactions with reads ([module 06](../06-transactions-and-acid/basics.en.md), [module 07](../07-mvcc/basics.en.md)).
- No table checksums and no directory `fsync` after the rename (⚠️ from OS documentation: without it the rename itself may not survive a power failure).
- Compaction is blocking and one-shot; there are no levels.
- JSON instead of a binary format, keys are only strings.
- No replication and sharding ([module 11](../11-replication/basics.en.md), [module 12](../12-partitioning-and-sharding/basics.en.md)).

## A checklist for building your own store

- Log: a length and a checksum in each record, `fsync` before the acknowledgement.
- Recovery stops at the first bad record and truncates the tail.
- Any file publication: a temporary file → `fsync` → an atomic rename.
- Every replay operation is idempotent.
- A crash test: cut the file at every boundary and in the middle of a record.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Python: os.fsync](https://docs.python.org/3/library/os.html#os.fsync)
- [Python: zlib.crc32](https://docs.python.org/3/library/zlib.html#zlib.crc32)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica 1996
- Alex Petrov. Database Internals, parts I–II (O'Reilly)
