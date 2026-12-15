---
title: "Storage and pages: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Storage and pages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The PostgreSQL page header.** The first 24 bytes (`PageHeaderData`): the LSN of the last WAL record that changed the page, a checksum, flags, `pd_lower`, `pd_upper`, `pd_special`, page size and version, a hint for `VACUUM`. The LSN is needed for the WAL rule: a page cannot be flushed to disk before the log record with this LSN is flushed ([module 04](../04-wal-and-recovery/expert.en.md)).

**The slot (`ItemIdData`).** 4 bytes: offset (15 bits), flags (2 bits) and length (15 bits). Flags: 0 — unused, 1 — normal row, 2 — redirect (a HOT chain), 3 — dead. That is why a page is limited to 32 KB by addressability.

**The row header.** 23 bytes (`t_xmin`, `t_xmax`, `t_cid`, `t_ctid`, `t_infomask`, `t_infomask2`, `t_hoff`) plus alignment to 8 bytes: on a bare row `t_hoff = 24` (verified above). So narrow rows are expensive: 33 bytes for a row of an `int` and a short `text`.

**Alignment.** Columns are stored in declaration order, each aligned to its type (`int` to 4, `bigint` to 8), and padding is inserted between them. Ordering columns from large to small saves bytes.

**Files.** A table is a file in the database directory, split into 1 GB segments (in a standard build). Next to it lie a free space map (`_fsm`) and a visibility map (`_vm`). The buffer pool is shared memory of `shared_buffers` pages; the default is 128 MB, and the OS kernel additionally caches files in its page cache, so data may be in memory twice.

**Writes.** A changed page is marked "dirty" and stays in the pool; the background writer and the checkpoint flush it to disk ([module 04](../04-wal-and-recovery/expert.en.md)). Without `full_page_writes` a torn page write may leave half old and half new bytes; after a checkpoint the first change of a page writes its full image to WAL.

## Reference

| DBMS | Page size | Note |
|---|---|---|
| PostgreSQL | 8 KB | changes only at server build (verified: `block_size = 8192`) |
| SQL Server | 8 KB | 8 pages form a 64 KB extent |
| MySQL (InnoDB) | 16 KB | the `innodb_page_size` parameter |
| SQLite | 4 KB | `PRAGMA page_size`, verified: 4096 |
| Oracle | 8 KB | `db_block_size`, set at database creation |

> ⚠️ Verify: the SQL Server, InnoDB and Oracle sizes come from documentation; only PostgreSQL and SQLite were run in this environment.

| Field | Size | Where |
|---|---|---|
| Page header | 24 bytes | start of a PostgreSQL page |
| Slot (line pointer) | 4 bytes | array after the header |
| Row header | 23 bytes, aligned to 24 | start of every row |
| TOAST threshold | about 2 KB | a longer row is compressed and moved out |
| File segment | 1 GB | standard build |

## Gotchas

### Gotcha 1. `DELETE` does not shrink the file

Slots are freed but the file does not shrink (verified with `pageinspect`): a plain `VACUUM` returns space inside the table and truncates only empty pages at the end of the file, the rest is shrunk by `VACUUM FULL`.

### Gotcha 2. `ctid` is not an identifier

After `UPDATE` a row has a new `ctid` (verified): do not store it as a reference.

### Gotcha 3. `relpages` goes stale

Right after an insert `relpages` does not reflect the real size until `ANALYZE` runs (verified): the real size is `pg_relation_size`.

### Gotcha 4. A scan evicts hot pages in LRU

A 300-page scan evicted all 100 hot pages from a 200-frame pool (verified on the model).

### Gotcha 5. `fillfactor = 50` doubles the table

345 pages against 173 for the same data (verified).

### Gotcha 6. Data in memory twice

A page can sit both in `shared_buffers` and in the OS file system cache: the pool size is not the total cache volume.

## Code review checklist

- [ ] Column order does not create extra alignment (large types first).
- [ ] Wide columns (`text`, `jsonb`) are not selected where not needed: `SELECT *` reads TOAST.
- [ ] `fillfactor` is thought through for frequently updated tables.
- [ ] Table size is compared via `pg_relation_size`, not `relpages`.
- [ ] Large one-off scans are not started at peak hours without need.
- [ ] No logic depends on `ctid`.

## Interview questions

**1. What is a page and why is it needed?**

<details><summary>Answer</summary>

A fixed-size block (8 KB in PostgreSQL) — the unit of I/O, caching, locking and recovery: a disk reads in blocks, and one byte costs as much as a whole block.

</details>

**2. How is a slotted page laid out?**

<details><summary>Answer</summary>

A header and a slot array at the start, rows written from the end, free space between; a row address is a slot number, so rows can be moved inside the page.

</details>

**3. (Trick) (Trick) Does `DELETE` free disk space?**

<details><summary>Answer</summary>

No: the slot stays (with `t_xmax`), `VACUUM` returns space for reuse inside the table, and the file does not shrink (verified).

</details>

**4. What is `ctid` and why can't it be stored?**

<details><summary>Answer</summary>

The address of a row version (page, slot); `UPDATE` creates a new version with a new `ctid` (verified).

</details>

**5. What does the buffer pool do?**

<details><summary>Answer</summary>

Keeps a limited number of pages in memory; a hit avoids a disk read, and on a miss one of the pages is evicted.

</details>

**6. (Trick) (Trick) Why does LRU handle a full scan badly?**

<details><summary>Answer</summary>

Scan pages are the "freshest", they evict hot ones though they will not be needed again (on the model: 100 re-read pages).

</details>

**7. How does clock-sweep differ from LRU?**

<details><summary>Answer</summary>

An approximation without list reshuffling: a counter per frame and a "hand" that decrements counters and evicts a frame with zero.

</details>

**8. What is `fillfactor` for?**

<details><summary>Answer</summary>

Leaves a reserve on a page so a new row version fits on the same page; the cost is a bigger table (double at 50).

</details>

**9. What is TOAST?**

<details><summary>Answer</summary>

A mechanism for storing long values: compression and moving them to a separate table in chunks, with a pointer left in the main one.

</details>

**10. (Trick) (Trick) Why can't PostgreSQL's page size be changed by a setting?**

<details><summary>Answer</summary>

It is a build constant (`block_size`), file and index formats depend on it; changing it needs a server rebuild and a new cluster.

</details>

**11. Why page checksums?**

<details><summary>Answer</summary>

To detect on-disk corruption, including a torn page write.

</details>

**12. How does page size affect performance?**

<details><summary>Answer</summary>

A larger page is better for sequential reads but writes more on point updates; a smaller one is the opposite.

</details>

## Cheat sheet

```text
8 KB page: 24-byte header + 4-byte slots, rows from the end
ctid = (page, slot), changes on UPDATE
DELETE: the slot stays until VACUUM; the file does not shrink
buffer pool: LRU / clock-sweep; seq scan through a ring
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: TOAST](https://www.postgresql.org/docs/17/storage-toast.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pg_buffercache](https://www.postgresql.org/docs/17/pgbuffercache.html)
- [PostgreSQL 17: Storage Parameters (fillfactor)](https://www.postgresql.org/docs/17/sql-createtable.html#RELOPTION-FILLFACTOR)
- [SQLite: PRAGMA page_size](https://www.sqlite.org/pragma.html#pragma_page_size)
- [SQLite: Database file format](https://www.sqlite.org/fileformat2.html)
- Alex Petrov. Database Internals, part I (O'Reilly)
