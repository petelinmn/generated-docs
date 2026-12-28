---
title: "LSM trees: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# LSM trees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

> ⚠️ Verify: this section describes real engines (RocksDB, LevelDB, Cassandra) from their documentation; the figures on compaction policies and filters come from calculations on a simplified model and were not measured in these engines.

**The memtable.** In LevelDB and RocksDB the memtable is a skip list that allows reads during writes. A full memtable becomes immutable and is flushed by a background thread while writing continues into a new one.

**Log and manifest.** Before a write into the memtable the operation is appended to the WAL ([module 04](../04-wal-and-recovery/expert.en.md)): after a crash the memtable is restored from the log. The list of current SSTables by level is kept in the **manifest** (MANIFEST) — a log of changes of the file-set version; a read works on an immutable snapshot of a version, so merging does not block it.

**SSTable structure.** Data blocks with sorted keys (usually compressed), a block index, a Bloom filter (per table or per block), metadata. Lookup: the filter, then the block index, then a binary search inside a block.

**Leveled compaction in RocksDB.** Level 0 consists of files flushed from the memtable; they may overlap by key. Levels 1 and below are sorted non-overlapping sets, each about 10 times bigger than the previous. A compaction takes one file of a level and rewrites the overlapping files of the next. A read looks at all level-0 files and one file per level.

**Universal (size-tiered) compaction.** Less write amplification, but more space (temporarily up to 2×) and more files per read. **FIFO**: the oldest files are simply deleted, suitable for TTL data.

**Write stalls.** If compaction cannot keep up with writes, the number of level-0 files grows; the engine first slows writes, then stops them — so as not to accumulate unbounded compaction debt and make reads impossible.

**Tombstones and timing.** In Cassandra a tombstone is kept for at least `gc_grace_seconds` so that replicas that missed the delete get it on repair; otherwise the deleted value "resurrects". Mass deletes and TTLs create many tombstones and slow range queries.

**How ClickHouse differs.** MergeTree also stores immutable parts and merges them in the background, but parts are columnar and sorted by the table's sorting key ([module 10](../10-columnar-storage/overview.en.md)).

## Reference

| Concept | What it is | Where covered |
|---|---|---|
| memtable | a sorted in-memory structure | calculation |
| SSTable | an immutable sorted file | calculation |
| tombstone | a deletion marker record | calculation |
| Bloom filter, 10 bits/key | false positives 0.8% | measured |
| Bloom filter, 16 bits/key | false positives 0.04% | measured |
| Size-tiered | 3.6–4.7 rewrites per key, 4–10 sets | calculation |
| Leveling | 8.5–12.3 rewrites, 2 sets | calculation |
| Write stall | writes stop when compaction lags | documentation |
| Leveled in RocksDB | level 0 overlaps, below does not, ×10 per level | documentation |

## Gotchas

### Gotcha 1. A deleted key still lies on disk

After `delete` the old value stayed in the first table until a merge removed it.

### Gotcha 2. A Bloom filter does not help ranges

It answers only about an exact key; a range needs a merge of all intersecting tables.

### Gotcha 3. Without filters, reading a missing key is expensive

Twenty tables — 20,000 searches per thousand lookups against 180 with filters.

### Gotcha 4. Leveling rewrites data more often

8.5–12.3 times against 3.6–4.7 for size-tiered (in the worked example): the price for fewer files.

### Gotcha 5. A tombstone cannot be dropped early

If an old table still holds the key, dropping the tombstone early will "resurrect" the value.

### Gotcha 6. Compaction needs space

While old files are not deleted, new ones lie beside them: size-tiered temporarily needs up to double the volume.

## Code review checklist

- [ ] A compaction policy (size-tiered, leveled or FIFO) is chosen for the read/write ratio.
- [ ] Bloom filters are on, their size is counted in the memory estimate.
- [ ] Compaction debt, the number of level-0 files and write stalls are monitored.
- [ ] Mass deletes and TTLs are planned with tombstones in mind.
- [ ] Spare space is at least the size of the largest compaction.
- [ ] The number of tables per query is checked for range queries.

## Interview questions

**1. Why is an LSM faster than a B-tree on writes?**

<details><summary>Answer</summary>

It turns a random write into a sequential one: a memtable and a flush as a whole file, without searching for and changing a page.

</details>

**2. What is an SSTable?**

<details><summary>Answer</summary>

An immutable file with sorted keys; created by flushing a memtable or by merging.

</details>

**3. (Trick) Does `delete` free space at once?**

<details><summary>Answer</summary>

No: a tombstone is written, and the value and the tombstone disappear on merging (4 of 6 records left).

</details>

**4. How is a key read in an LSM?**

<details><summary>Answer</summary>

The memtable, then SSTables from newest to oldest; the first version found (or tombstone) wins.

</details>

**5. What does a Bloom filter do and does it have false negatives?**

<details><summary>Answer</summary>

Answers "definitely not" or "maybe"; no false negatives, false positives at about 0.8% with 10 bits/key.

</details>

**6. (Trick) Does a Bloom filter help a range query?**

<details><summary>Answer</summary>

No: it checks an exact key; a range needs merging results from many tables.

</details>

**7. How does size-tiered differ from leveling?**

<details><summary>Answer</summary>

Size-tiered merges tables of similar size: less writing, more files; leveling keeps one sorted set per level: more writing, fewer files.

</details>

**8. What is write amplification?**

<details><summary>Answer</summary>

The ratio of the volume written to disk to the volume written by the application (3.6–12.3 in the worked calculation).

</details>

**9. (Trick) Why can't a tombstone be removed on any merge?**

<details><summary>Answer</summary>

Older tables may hold the value being deleted: without the tombstone it will "resurrect".

</details>

**10. What is a write stall?**

<details><summary>Answer</summary>

A slowdown or stop of writes when compaction cannot keep up and there are too many files.

</details>

**11. What does the RUM conjecture state?**

<details><summary>Answer</summary>

Read, update and memory overheads cannot all be minimized at once: improving two worsens the third.

</details>

**12. Why does an LSM database need a log with SSTables?**

<details><summary>Answer</summary>

The memtable lives in memory: without a log (WAL) its content is lost on a crash.

</details>

## Cheat sheet

```text
write: WAL → memtable → flush → SSTable → compaction
read: memtable → SSTable (new → old) + Bloom
delete = tombstone; compaction returns the space
size-tiered: less writing, more files; leveling — the opposite
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [RocksDB Wiki: Compaction](https://github.com/facebook/rocksdb/wiki/Compaction)
- [RocksDB Wiki: Leveled Compaction](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
- [RocksDB Wiki: Universal Compaction](https://github.com/facebook/rocksdb/wiki/Universal-Compaction)
- [LevelDB: implementation notes](https://github.com/google/leveldb/blob/main/doc/impl.md)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica, 1996
- Bloom. Space/Time Trade-offs in Hash Coding with Allowable Errors, CACM, 1970
- Athanassoulis et al. Designing Access Methods: The RUM Conjecture, EDBT 2016
- Alex Petrov. Database Internals, chapter 7 (O'Reilly)
