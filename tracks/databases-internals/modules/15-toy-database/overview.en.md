---
title: "The toy database"
lang: en
track: databases-internals
kind: module
doc: overview
slug: 15-toy-database
part: 3
levels: [1, 2, 3, 4]
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# The toy database

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Your own key–value store in 90 lines of Python: a write-ahead log (length + CRC32 + content, `fsync` before the acknowledgement), a memtable, immutable sorted tables, tombstones and compaction. Verified: a restart, a torn write, a corrupted byte, batch atomicity, a failure with several files.

## Key ideas

- The log write and `fsync` come first, then memory and the acknowledgement.
- A log record = length + CRC32 + content; recovery stops at the first bad record.
- A batch of operations in one log record is atomic.
- The memtable is flushed into an immutable table via a temporary file and an atomic rename.
- A delete is a tombstone; it hides the value in older tables.
- Compaction merges tables and drops tombstones.
- Replaying the log is idempotent, so the order of steps is safe.

## Minimal example

```python
db = ToyDB(path)
db.put("a", 1)                # WAL record + fsync, then memory
db2 = ToyDB(path)              # a restart replays the log
print(db2.get("a"))
```

```text
1
```

## When to use and when not to

- ✅ To see in code how the log, the memtable, tables and recovery work together.
- ✅ As a basis for your own experiments: add blocks, an index, a Bloom filter, transactions.
- ❌ As a production store: no concurrency, no table index, no directory `fsync`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the `ToyDB` structure, the log and a restart, a torn write, batch atomicity |
| [2. Advanced](advanced.en.md) | memtable flush, tombstones, compaction, a failure with several files, the order of steps |
| [3. Expert](expert.en.md) | durability guarantees and `fsync`, extensions (index, Bloom filter, transactions), code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: other index structures](../14-other-index-structures/overview.en.md)
- [LSM trees](../03-lsm/overview.en.md)
- [WAL and recovery](../04-wal-and-recovery/overview.en.md)
- [Storage and pages](../01-storage-and-pages/overview.en.md)
- [Transactions and ACID](../06-transactions-and-acid/overview.en.md)
- [Replication](../11-replication/overview.en.md)
- [Track glossary](../../glossary.en.md)
