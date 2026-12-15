---
title: "The toy database: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 15-toy-database
part: 3
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# The toy database: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**What "durable" means.** `os.fsync(fd)` asks the OS to flush the file's data to the device; without it a write may sit in the OS page cache and vanish on a power failure. Here `fsync` is called before the acknowledgement of a write and before publishing a table. A real power failure cannot be tested in this environment: the experiments imitate a failure by truncating a file and corrupting a byte. ⚠️ The behavior of `fsync` depends on the OS and the file system (disk write cache, barriers).

**The directory.** After `os.replace` of a new file one should `fsync` the directory itself, otherwise the new name's entry may not survive a power failure; `ToyDB` does not do this. ⚠️ From OS documentation, not verified.

**The checksum.** CRC32 detects torn and accidentally corrupted records, but does not protect against malicious tampering and does not correct errors. Verified: corrupting one byte in the first record stopped recovery and everything after it was discarded.

**Torn versus corrupted.** A cut at the end of the log is a normal situation after a crash: only an unacknowledged record is lost. A corrupted record in the middle means media damage: here recovery stops and discards the rest; real DBMSs distinguish these cases and report an error (⚠️ from documentation).

**Idempotency.** Applying the log twice gives the same state because operations are "set a value" and "delete", not "add". If the log had an "add 1" operation, replay after a partly finished flush would double the effect; so real logs store record numbers (LSN) in pages ([module 04](../04-wal-and-recovery/expert.en.md)).

**The link to LSM.** `ToyDB` is a one-level LSM tree: memtable → immutable tables → compaction. Write amplification, read amplification and the Bloom filter are discussed in [module 03](../03-lsm/expert.en.md); the real formats (RocksDB) are there too — ⚠️ from documentation, not run.

**Extensions.** (1) Binary tables with blocks and a sparse index: reading without loading into memory. (2) A Bloom filter per table ([module 14](../14-other-index-structures/advanced.en.md)). (3) Version numbers and MVCC ([module 07](../07-mvcc/expert.en.md)). (4) Leveled compaction. (5) Locks and concurrent writes. (6) Log replication ([module 11](../11-replication/basics.en.md)).

> ⚠️ Verify: the behavior of `fsync` on a real power failure, directory `fsync`, distinguishing torn from corrupted records in real DBMSs and the RocksDB formats are described from documentation and literature; all the `ToyDB` experiments in the text were verified by running.

## Reference

| Component | What it does | File |
|---|---|---|
| WAL | a record `[length][CRC32][content]`, `fsync` | `wal.log` |
| memtable | an in-memory dict; `None` is a tombstone | — |
| SSTable | sorted JSON pairs, immutable | `sst-NNNNNN.json` |
| `flush()` | memtable → table, reset the log | — |
| `compact()` | merge tables, remove tombstones | — |

| Experiment | Result (verified) |
|---|---|
| a restart without a flush | `a = 10`, `b` deleted; the log is 104 bytes |
| the 6th record torn | `k0…k4` remained; the log truncated to 130 bytes |
| the 3rd batch torn | `from/to = 70/30`, sum 100 |
| a byte of the first record corrupted | no keys |
| 3 tables → compaction | 9 entries → 6 |
| a failure with 2 tables and a log | `k0` deleted, `k6 = 6` |

## Gotchas

### Gotcha 1. Without `fsync`, "written" does not mean "on disk"

`write()` and `flush()` hand data to the OS; `fsync` delivers it to the device. ⚠️ Not tested on a real power failure.

### Gotcha 2. Does a torn record lose acknowledged data?

No: the acknowledgement is given after `fsync`; only an unacknowledged record could be torn (verified on the cut model).

### Gotcha 3. A tombstone cannot be removed too early

While old tables exist, the tombstone hides the value; it can be removed only when all tables are compacted (verified: `k0`).

### Gotcha 4. A corrupted byte at the start kills the whole log

Recovery stops at the first bad record (verified: no keys).

### Gotcha 5. Replaying the log must be safe

Idempotent operations make a failure between publishing a table and resetting the log safe.

### Gotcha 6. Tables are entirely in memory

This is a simplification: real SSTables are read in blocks through an index.

## Code review checklist

- [ ] Every log record has a length and a checksum; the acknowledgement comes after `fsync`.
- [ ] A file is published through a temporary file, `fsync` and an atomic rename (plus a directory `fsync`).
- [ ] Replay operations are idempotent.
- [ ] There is a test for a cut at every record boundary and in the middle.
- [ ] Tombstones are removed only by a compaction that covers all older tables.
- [ ] The memtable and the log have a bounded size.

## Interview questions

**1. Why a WAL if there are tables on disk?**

<details><summary>Answer</summary>

Data in the memtable is not yet in a table; the log lets you restore it after a crash, and writing to it is a fast sequential append.

</details>

**2. Why `fsync` before the acknowledgement?**

<details><summary>Answer</summary>

Otherwise an acknowledged write may be only in the OS cache and vanish on a power failure.

</details>

**3. (Trick) (Trick) What happens if a log record is torn in the middle?**

<details><summary>Answer</summary>

Recovery stops at it (too few bytes or a CRC mismatch), the tail is truncated; the record was not acknowledged, so nothing is lost.

</details>

**4. How is batch atomicity achieved?**

<details><summary>Answer</summary>

A batch is one log record: either intact (the CRC matches) or discarded entirely.

</details>

**5. What is a tombstone and why?**

<details><summary>Answer</summary>

A delete record hiding the value in older immutable tables.

</details>

**6. (Trick) (Trick) Why can't we simply remove the key from the old table?**

<details><summary>Answer</summary>

Tables are immutable (atomic publication, lock-free reads); a delete is written as a tombstone and physically removed at compaction.

</details>

**7. Why a temporary file and `os.replace` at a flush?**

<details><summary>Answer</summary>

A reader and recovery never see a half-written table: the rename is atomic.

</details>

**8. What happens on a failure between `os.replace` and resetting the log?**

<details><summary>Answer</summary>

The log is replayed over the table with the same values: operations are idempotent, the state is the same.

</details>

**9. (Trick) (Trick) Why is an "add 1" operation in a log dangerous?**

<details><summary>Answer</summary>

It is not idempotent: a repeated replay doubles the effect; real logs store the LSN so as not to apply a record twice.

</details>

**10. What does compaction give and what does it cost?**

<details><summary>Answer</summary>

Fewer tables to read, space is freed (9 → 6 entries); the price is rewriting data (write amplification).

</details>

**11. How does `ToyDB` differ from RocksDB?**

<details><summary>Answer</summary>

Tables in memory without blocks and filters, no concurrency, levels or table checksums. ⚠️ From documentation.

</details>

**12. Why `fsync` the directory?**

<details><summary>Answer</summary>

So that the entry of the new file name after the rename survives a power failure. ⚠️ From OS documentation.

</details>

## Cheat sheet

```text
write: log [length][CRC32][content] + fsync → memtable → acknowledge
recovery: read records, stop at the first bad one, truncate the tail, apply to the memtable
flush: tmp → fsync → os.replace → reset the log; delete = tombstone; compaction removes tombstones
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [Python: os.fsync](https://docs.python.org/3/library/os.html#os.fsync)
- [Python: zlib.crc32](https://docs.python.org/3/library/zlib.html#zlib.crc32)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica 1996
- Alex Petrov. Database Internals, parts I–II (O'Reilly)
