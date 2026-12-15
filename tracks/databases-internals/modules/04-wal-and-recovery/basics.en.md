---
title: "WAL and recovery: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 04-wal-and-recovery
part: 1
tags: [wal, write-ahead-log, crash-recovery, checkpoint, aries, fsync, full-page-writes, group-commit, lsn, steal-no-force]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# WAL and recovery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [storage and pages](../01-storage-and-pages/basics.en.md), [B-trees](../02-btree/basics.en.md) · **Time:** ~2 h

A database changes pages in memory and flushes them to disk later. If power is lost in the middle of a change, the data is in an undefined state: some pages are written, some are not, and `COMMIT` may already have returned "success". The **write-ahead log** (WAL) solves this. The module builds a recovery model in Python 3.14 and shows real WAL records and crash recovery on PostgreSQL 17.5. Output is copied from a run.

## The log rule

Before a page is changed on disk, a record of the change is appended to the log, and the log is flushed to disk **first**. A transaction counts as committed when its `COMMIT` record is on disk in the log — the data pages themselves can be written any time later. The log is written only at the end, that is sequentially and cheaply; pages, by contrast, are scattered across files.

Two buffer pool policies define what recovery must be able to do:

- **steal** — a dirty page may reach disk before its transaction's `COMMIT` (the pool has to be freed); so after a crash the disk holds changes of unfinished transactions, and they must be **rolled back** (undo);
- **no-force** — `COMMIT` does not force pages to be written; so after a crash the disk lacks changes of committed transactions, and they must be **repeated** (redo).

## The model

```python
import json

class ToyDB:
    """Pages on 'disk', a buffer in memory, a log. Policy: STEAL (dirty pages may reach disk
    before commit) and NO-FORCE (a commit does not write pages, only the log)."""
    def __init__(self):
        self.disk = {}            # page_id -> (value, page_lsn)   durable
        self.log_disk = []        # flushed log records            durable
        self.log_tail = []        # log records still in memory    lost on a crash
        self.buf = {}             # page_id -> [value, page_lsn, dirty]   lost on a crash
        self.lsn = 0
        self.active = set()

    def _append(self, rec):
        self.lsn += 1
        rec["lsn"] = self.lsn
        self.log_tail.append(rec)
        return self.lsn

    def flush_log(self):
        self.log_disk += self.log_tail
        self.log_tail = []

    def _page(self, pid):
        if pid not in self.buf:
            v, l = self.disk.get(pid, (0, 0))
            self.buf[pid] = [v, l, False]
        return self.buf[pid]

    def begin(self, tx):
        self.active.add(tx)
        self._append({"type": "begin", "tx": tx})

    def write(self, tx, pid, new):
        page = self._page(pid)
        lsn = self._append({"type": "update", "tx": tx, "page": pid, "old": page[0], "new": new})
        page[0], page[1], page[2] = new, lsn, True      # pageLSN remembers the last change

    def commit(self, tx):
        self._append({"type": "commit", "tx": tx})
        self.flush_log()                                # WAL rule: the commit record is durable first
        self.active.discard(tx)

    def steal(self, pid):
        """The buffer manager evicts a dirty page: the log up to its pageLSN must be flushed first."""
        value, lsn, _ = self.buf[pid]
        self.flush_log()
        self.disk[pid] = (value, lsn)
        del self.buf[pid]

    def crash(self):
        self.buf, self.log_tail, self.active = {}, [], set()   # memory is gone

    def recover(self):
        log = self.log_disk
        committed = {r["tx"] for r in log if r["type"] == "commit"}
        started = {r["tx"] for r in log if r["type"] == "begin"}
        losers = started - committed
        redone = undone = 0
        for r in log:                                   # REDO: repeat history, only where needed
            if r["type"] == "update":
                v, l = self.disk.get(r["page"], (0, 0))
                if l < r["lsn"]:
                    self.disk[r["page"]] = (r["new"], r["lsn"])
                    redone += 1
        for r in reversed(log):                         # UNDO: roll losers back, newest first
            if r["type"] == "update" and r["tx"] in losers:
                self.disk[r["page"]] = (r["old"], self.disk[r["page"]][1])
                undone += 1
        return sorted(committed), sorted(losers), redone, undone
```

Each log record has a number `lsn` (log sequence number), and a page stores `page_lsn` — the number of the last record that changed it. This is needed so that recovery repeats only what has not been applied yet.

## A committed transaction survives a crash

T1 commits, T2 does not. The pages of neither reached the disk:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.write("T1", "B", 200); db.commit("T1")
db.begin("T2"); db.write("T2", "C", 999)            # T2 never commits
print("disk before crash:", db.disk, " log on disk:", len(db.log_disk), " log in memory:", len(db.log_tail))
db.crash()
print("after the crash, nothing in memory; disk:", db.disk)
committed, losers, redone, undone = db.recover()
print("committed:", committed, "losers:", losers, "redo applied:", redone, "undo applied:", undone)
print("disk after recovery:", db.disk)
```

```text
disk before crash: {}  log on disk: 4  log in memory: 2
after the crash, nothing in memory; disk: {}
committed: ['T1'] losers: [] redo applied: 2 undo applied: 0
disk after recovery: {'A': (100, 2), 'B': (200, 3)}
```

After the crash memory is empty and the disk has nothing. Recovery reads the log: T1 is committed, so both of its changes are **repeated** (redo 2); T2 has no `commit` record, and its change did not reach the log on disk either — it was lost with memory, there is nothing to roll back. The data of the committed transaction is fully restored.

## An unfinished transaction is rolled back

Now T2's page did reach the disk (steal), while T2 itself did not commit:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.commit("T1")
db.begin("T2"); db.write("T2", "C", 999)
db.steal("C")                                       # STEAL: the uncommitted value reaches the disk
print("disk before crash:", db.disk)
db.crash()
committed, losers, redone, undone = db.recover()
print("redo applied:", redone, "undo applied:", undone)
print("disk after recovery:", db.disk)
```

```text
disk before crash: {'C': (999, 5)}
redo applied: 1 undo applied: 1
disk after recovery: {'C': (0, 5), 'A': (100, 2)}
```

The disk held `C = 999` from an uncommitted transaction. Recovery repeated the changes (redo 1: T1) and **rolled back** T2 (undo 1): `C` returned to `0`. This is why a log record stores not only the new but also the old value. Note that before writing the page `steal` flushes the log — otherwise there would be nothing to roll back with (the rule "log before data").

## Repeatable any number of times

If the server crashes during recovery, it runs again — with the same result:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100); db.commit("T1")
db.crash()
print("recovery 1:", db.recover()[2:], db.disk)
print("recovery 2:", db.recover()[2:], db.disk)       # a crash during recovery: do it again
```

```text
recovery 1: (1, 0) {'A': (100, 2)}
recovery 2: (0, 0) {'A': (100, 2)}
```

The first recovery repeated one change, the second saw that the page's `page_lsn` already equals the record number and did nothing. This property is called the **idempotence** of recovery.

## The uncommitted vanishes

The log on disk holds only what was flushed. Records left in memory are lost in a crash:

```python
# (class ToyDB from above)
db = ToyDB()
db.begin("T1"); db.write("T1", "A", 100)
db.crash()                                          # the commit was never requested: the log tail is lost
print("log on disk:", db.log_disk)
print("recover:", db.recover(), db.disk)
```

```text
log on disk: []
recover: ([], [], 0, 0) {}
```

A transaction that did not manage to `COMMIT` left no traces. As it should be: the client got no confirmation.

## The price: fsync

Writing to a file does not yet mean durability: the operating system holds data in its cache. `fsync` forces it to flush data to the device and wait for confirmation. Measure three ways to write 300 records of 100 bytes:

```python
import os, time, tempfile
path = os.path.join(tempfile.mkdtemp(), "wal.bin")
rec = b"x" * 100
N = 300

def run(mode):
    fd = os.open(path, os.O_WRONLY | os.O_CREAT | os.O_TRUNC)
    t = time.perf_counter()
    if mode == "fsync every commit":
        for _ in range(N):
            os.write(fd, rec); os.fsync(fd)
    elif mode == "group of 30 commits":
        for i in range(N):
            os.write(fd, rec)
            if i % 30 == 29:
                os.fsync(fd)
    else:                                            # no fsync at all
        for _ in range(N):
            os.write(fd, rec)
    elapsed = time.perf_counter() - t
    os.close(fd)
    return elapsed

res = {m: run(m) for m in ("fsync every commit", "group of 30 commits", "no fsync")}
for m, s in res.items():
    print(f"{m:<20} {s * 1000:8.1f} ms  ({N / s:>9,.0f} commits/s)")
```

```text
fsync every commit      266.0 ms  (    1,128 commits/s)
group of 30 commits      11.4 ms  (   26,230 commits/s)
no fsync                  1.3 ms  (  239,177 commits/s)
```

`fsync` on every commit limits speed by the number of disk synchronizations (about 1100 per second on this run), `fsync` per group of 30 commits is more than 20 times faster, no `fsync` is faster still, but data is unprotected. Combining other commits into one `fsync` is called **group commit**: real databases work this way while writing transactions wait for a common synchronization. Numbers depend on the disk and machine; the ratio is what matters.

## WAL in PostgreSQL

The settings that define the log:

```sql
SELECT name, setting FROM pg_settings WHERE name IN ('wal_level','fsync','synchronous_commit','full_page_writes','wal_segment_size','checkpoint_timeout','max_wal_size','wal_buffers') ORDER BY name;
```

```text
        name        | setting
--------------------+----------
 checkpoint_timeout | 300
 fsync              | on
 full_page_writes   | on
 max_wal_size       | 1024
 synchronous_commit | on
 wal_buffers        | 512
 wal_level          | replica
 wal_segment_size   | 16777216
(8 rows)
```

`wal_level = replica` — the log holds enough for replication; `wal_segment_size` — 16 MB (16,777,216); `fsync = on` and `full_page_writes = on` are safe defaults that must not be turned off on a production database.

See what is really written. After `CHECKPOINT` insert two rows one at a time and look at the log records between positions (LSNs) through `pg_walinspect`:

```sql
CHECKPOINT;
SELECT pg_current_wal_lsn() AS lsn0 \gset
INSERT INTO acct VALUES (11, 100);
SELECT pg_current_wal_lsn() AS lsn1 \gset
INSERT INTO acct VALUES (12, 100);
SELECT pg_current_wal_lsn() AS lsn2 \gset
SELECT start_lsn >= :'lsn1' AS second_stmt, resource_manager, record_type, record_length, fpi_length
FROM pg_get_wal_records_info(:'lsn0', :'lsn2') ORDER BY start_lsn;
```

```text
 second_stmt | resource_manager | record_type | record_length | fpi_length
-------------+------------------+-------------+---------------+------------
 f           | Heap             | INSERT      |           474 |        420
 f           | Btree            | INSERT_LEAF |           313 |        260
 f           | Transaction      | COMMIT      |            34 |          0
 t           | Heap             | INSERT      |            63 |          0
 t           | Btree            | INSERT_LEAF |            64 |          0
 t           | Transaction      | COMMIT      |            34 |          0
(6 rows)
```

Each insert is three records: `Heap INSERT` (a row in the table), `Btree INSERT_LEAF` (a key in the index, [module 02](../02-btree/basics.en.md)) and `Transaction COMMIT`. The `COMMIT` record is 34 bytes: its flush to disk is what makes the transaction durable. But the first insert has records of 474 and 313 bytes and the second 63 and 64: the first must also write a page image (the `fpi_length` column), the reason is explained at the advanced level.

## Crash recovery

Check on a real server. A table is created, two rows are committed and a checkpoint is flushed, one more row is committed, and in a parallel connection a transaction opens with an insert of a fourth row that is not committed. Then the server is stopped in `immediate` mode (as on power loss: without flushing pages) and started again. In the server log:

```text
LOG:  database system was not properly shut down; automatic recovery in progress
LOG:  redo starts at 0/880D7DF8
LOG:  redo done at 0/880D7FB0 system usage: CPU: user: 0.00 s, system: 0.00 s, elapsed: 0.00 s
LOG:  database system is ready to accept connections
```

The server realized the shutdown was not clean, found the `redo starts at` position — the start of replay from the last checkpoint — and replayed the log to the end (`redo done`). What is left in the table:

```sql
SELECT id, note FROM crashdemo ORDER BY id;
```

```text
 id |            note
----+----------------------------
  1 | committed
  2 | committed
  3 | committed after checkpoint
(3 rows)
```

All three committed rows are in place, and the row `never committed` is gone. Row 3, committed after the checkpoint, existed only in the log — and was restored by replay.

## Takeaways

- The log is written before data; a `COMMIT` is durable when its record is flushed to disk (`fsync`).
- The steal and no-force policies require both repeating (redo) and rolling back (undo) on recovery.
- Recovery is idempotent: `page_lsn` prevents applying a record twice.
- `fsync` is expensive: group commit splits its cost among transactions.
- In PostgreSQL every page change (of a table and of an index) is a WAL record.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Reliability and the Write-Ahead Log](https://www.postgresql.org/docs/17/wal.html)
- [PostgreSQL 17: WAL Configuration](https://www.postgresql.org/docs/17/wal-configuration.html)
- [PostgreSQL 17: pg_walinspect](https://www.postgresql.org/docs/17/pgwalinspect.html)
- [PostgreSQL 17: Asynchronous Commit](https://www.postgresql.org/docs/17/wal-async-commit.html)
- [PostgreSQL 17: Write Ahead Log settings (full_page_writes, wal_level)](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- Mohan et al. ARIES: A Transaction Recovery Method Supporting Fine-Granularity Locking, TODS, 1992
- Alex Petrov. Database Internals, chapter 5 (O'Reilly)
