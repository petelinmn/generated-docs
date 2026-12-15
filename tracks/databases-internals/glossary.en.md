---
title: "Glossary: database internals"
lang: en
track: databases-internals
kind: track
doc: glossary
slug: databases-internals
tags: [databases-internals, glossary]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Glossary: database internals

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Page

<!-- match: page, pages -->

The unit of exchange between disk and memory (8 KB in PostgreSQL): tables and indexes consist of pages. [More](modules/01-storage-and-pages/basics.en.md)

## Buffer pool

<!-- match: buffer pool, `shared_buffers` -->

A cache of pages in server memory; it evicts unneeded pages and writes back modified ones. [More](modules/01-storage-and-pages/basics.en.md)

## Tuple

<!-- match: tuple, tuples -->

A table row together with a service header (24 bytes in PostgreSQL). [More](modules/01-storage-and-pages/basics.en.md)

## B-tree

<!-- match: B-tree, B-trees, B+tree -->

A balanced tree with high fan-out: a node is a page; supports equality, ranges and sorting. [More](modules/02-btree/basics.en.md)

## Page split

<!-- match: page split, splits -->

Dividing an overfull B-tree page into two; a separator key goes up to the parent. [More](modules/02-btree/basics.en.md)

## LSM tree

<!-- match: LSM tree, LSM trees, LSM -->

A structure where writes accumulate in memory and are flushed into immutable sorted files that are merged in the background. [More](modules/03-lsm/basics.en.md)

## Memtable

<!-- match: memtable -->

The in-memory table that accepts LSM-tree writes before they are flushed to disk. [More](modules/03-lsm/basics.en.md)

## SSTable

<!-- match: SSTable, sstable -->

An immutable sorted file of key–value pairs: the result of a memtable flush. [More](modules/03-lsm/basics.en.md)

## Compaction

<!-- match: compaction -->

Background merging of an LSM tree's immutable tables: removes stale values and tombstones, at the cost of extra writes. [More](modules/03-lsm/basics.en.md)

## Tombstone

<!-- match: tombstone, tombstones -->

A delete record hiding the value in older immutable tables until compaction. [More](modules/03-lsm/basics.en.md)

## Write amplification

<!-- match: write amplification -->

The ratio of the data actually written to the data the application wrote. [More](modules/03-lsm/basics.en.md)

## Write-ahead log (WAL)

<!-- match: write-ahead log, WAL -->

A log of changes written to disk before the data itself: the database recovers from it after a crash. [More](modules/04-wal-and-recovery/basics.en.md)

## LSN

<!-- match: LSN -->

A position number in the log (log sequence number); a page stores the LSN of the last applied change. [More](modules/04-wal-and-recovery/basics.en.md)

## Checkpoint

<!-- match: checkpoint, checkpoints -->

A moment when modified pages are flushed to disk; recovery starts from it. [More](modules/04-wal-and-recovery/basics.en.md)

## fsync

<!-- match: `fsync` -->

A system call that requires the file's data to be flushed to the device; without it a write may stay in the OS cache. [More](modules/04-wal-and-recovery/basics.en.md)

## Crash recovery

<!-- match: crash recovery, ARIES -->

Replaying the log after a restart to bring back committed changes and undo uncommitted ones. [More](modules/04-wal-and-recovery/basics.en.md)

## Volcano model

<!-- match: Volcano, iterator model -->

A query execution model: each plan operator produces one row at a time through a "next" call. [More](modules/05-query-execution/basics.en.md)

## Plan operator

<!-- match: plan operator, plan operators, `Seq Scan`, `Hash Join` -->

A node of the query plan tree: a scan, a join, a sort, an aggregation. [More](modules/05-query-execution/basics.en.md)

## ACID

<!-- match: ACID -->

Transaction properties: atomicity, consistency, isolation, durability. [More](modules/06-transactions-and-acid/basics.en.md)

## Serializability

<!-- match: serializability, serializable -->

The result of concurrent execution equals the result of some serial order. [More](modules/06-transactions-and-acid/basics.en.md)

## MVCC

<!-- match: MVCC, multiversion -->

Multiversion concurrency control: readers see a snapshot, writers create new row versions. [More](modules/07-mvcc/basics.en.md)

## Snapshot

<!-- match: snapshot, snapshots -->

The set of transactions whose changes are visible; it defines which row versions a query sees. [More](modules/07-mvcc/basics.en.md)

## VACUUM

<!-- match: VACUUM, autovacuum -->

Cleanup of dead row versions and update of visibility maps; without it a table grows (bloat). [More](modules/07-mvcc/basics.en.md)

## Bloat

<!-- match: bloat, dead tuples -->

Space in tables and indexes taken by dead row versions. [More](modules/07-mvcc/basics.en.md)

## HOT update

<!-- match: HOT, HOT update, HOT updates -->

An update without changing indexed columns: the new version stays on the same page and indexes are untouched. [More](modules/07-mvcc/basics.en.md)

## Lock

<!-- match: lock, locks, locking -->

A mechanism that stops concurrent transactions from changing the same resource at once; at row, table and page level. [More](modules/08-locking-and-isolation/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Transactions wait for each other in a cycle; detected as a cycle in the wait-for graph, one is aborted. [More](modules/08-locking-and-isolation/basics.en.md)

## Write skew

<!-- match: write skew -->

An anomaly: two transactions read overlapping data and write different rows, breaking a shared invariant; allowed at `REPEATABLE READ`. [More](modules/08-locking-and-isolation/basics.en.md)

## Join algorithm

<!-- match: nested loop, hash join, merge join -->

A way to join: nested loops, a hash join or a merge of sorted inputs. [More](modules/09-joins-and-optimizer/basics.en.md)

## Selectivity

<!-- match: selectivity -->

The fraction of rows that pass a condition; the optimizer estimates result size from it. [More](modules/09-joins-and-optimizer/basics.en.md)

## Cardinality estimate

<!-- match: cardinality, row estimate -->

The estimated number of rows an operator outputs; errors in it are the main cause of bad plans. [More](modules/09-joins-and-optimizer/basics.en.md)

## Columnar storage

<!-- match: columnar storage, columnar, column store -->

Storing each column's values separately: reading only needed columns and better compression. [More](modules/10-columnar-storage/basics.en.md)

## Dictionary encoding

<!-- match: dictionary encoding, RLE -->

Column compression: values are replaced by dictionary numbers; runs of equal values by (value, length) pairs (RLE). [More](modules/10-columnar-storage/basics.en.md)

## Replication

<!-- match: replication, replica, replicas -->

Keeping copies of data on several servers for fault tolerance and read scaling. [More](modules/11-replication/basics.en.md)

## Replication lag

<!-- match: replication lag -->

The delay with which a replica applies the leader's changes. [More](modules/11-replication/basics.en.md)

## Partitioning

<!-- match: partitioning, partition, partitions -->

Splitting a table into parts by a key (range, list, hash) inside one server. [More](modules/12-partitioning-and-sharding/basics.en.md)

## Sharding

<!-- match: sharding, shard, shards -->

Distributing data across different servers by a shard key. [More](modules/12-partitioning-and-sharding/basics.en.md)

## Consistent hashing

<!-- match: consistent hashing -->

A scheme where adding a node moves only a small fraction of keys (unlike `mod N`). [More](modules/12-partitioning-and-sharding/basics.en.md)

## Two-phase commit (2PC)

<!-- match: two-phase commit, 2PC -->

An atomic commit protocol across servers: voting, then a decision; blocks if the coordinator fails. [More](modules/13-distributed-transactions/basics.en.md)

## Saga

<!-- match: saga, sagas -->

A long operation of local transactions with compensating actions on failure; without isolation. [More](modules/13-distributed-transactions/basics.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

A property of an operation: a repeat gives the same result as one execution; needed with "at least once" delivery. [More](modules/13-distributed-transactions/basics.en.md)

## Outbox

<!-- match: outbox -->

A pattern: an event is written in the same local transaction as the data and delivered by a separate process. [More](modules/13-distributed-transactions/basics.en.md)

## Inverted index

<!-- match: inverted index, GIN -->

A mapping "term → list of documents"; in PostgreSQL it is implemented by GIN. [More](modules/14-other-index-structures/basics.en.md)

## GiST

<!-- match: GiST, R-tree -->

A generalized search tree for ranges, geometry and nearest neighbors; an R-tree stores bounding rectangles. [More](modules/14-other-index-structures/basics.en.md)

## BRIN

<!-- match: BRIN -->

A tiny index of minimum and maximum per page range; works if values correlate with the physical order. [More](modules/14-other-index-structures/basics.en.md)

## Bloom filter

<!-- match: Bloom filter, bloom -->

A bit array with several hashes: "maybe present" or "definitely absent"; false positives happen. [More](modules/14-other-index-structures/basics.en.md)

## Trigram

<!-- match: trigram, trigrams, `pg_trgm` -->

A sequence of three characters; a trigram index speeds up `LIKE '%…%'`. [More](modules/14-other-index-structures/basics.en.md)

## Toy database

<!-- match: ToyDB -->

The teaching key–value store with a WAL, memtable, tables and compaction, built in module 15. [More](modules/15-toy-database/basics.en.md)
