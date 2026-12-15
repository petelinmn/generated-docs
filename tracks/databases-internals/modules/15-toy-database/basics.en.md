---
title: "The toy database: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 15-toy-database
part: 3
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# The toy database: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [LSM trees](../03-lsm/basics.en.md), [WAL and recovery](../04-wal-and-recovery/basics.en.md) · **Time:** ~2 h

The best way to understand a database is to write a small one. This module has a key–value store `ToyDB` in Python 3.14 (about 90 lines): a **write-ahead log** (WAL), an in-memory table (**memtable**) and immutable sorted files (**SSTables**) — a miniature of the LSM tree from [module 03](../03-lsm/basics.en.md). Every statement below is verified by running; the output is copied from it.

## Structure

A write goes as follows:

1. The operations are serialized and appended to the **WAL**: a record is a header (the length and the CRC32 checksum of the content) plus the content.
2. The file is flushed to disk (`fsync`), and **only then** the operation is applied to memory and acknowledged.
3. When the memtable grows to the limit, it is written as a new **immutable sorted file** (`sst-NNNNNN.json`) and the log is reset.

A read: first the memtable, then the tables from newest to oldest — the first value found wins. A delete is a **tombstone** record (value `None`): it hides the value in older tables.

```python
import os, json, zlib, struct

HEADER = struct.Struct(">II")                       # record = [payload length][crc32 of payload][payload]

class ToyDB:
    """A tiny key-value store: write-ahead log + memtable + immutable sorted tables (a miniature LSM tree)."""

    def __init__(self, path, memtable_limit=4):
        self.path, self.limit = path, memtable_limit
        os.makedirs(path, exist_ok=True)
        self.mem = {}                                # memtable: key -> value, or None for a deleted key (tombstone)
        self.tables = self._load_tables()            # immutable tables, oldest first
        self._replay_wal()
        self.wal = open(self._wal_path, "ab")

    # ---------- files ----------
    @property
    def _wal_path(self):
        return os.path.join(self.path, "wal.log")

    def _load_tables(self):
        names = sorted(n for n in os.listdir(self.path) if n.startswith("sst-"))
        return [(n, dict(json.load(open(os.path.join(self.path, n))))) for n in names]

    # ---------- recovery ----------
    def _replay_wal(self):
        if not os.path.exists(self._wal_path):
            return
        data = open(self._wal_path, "rb").read()
        pos = 0
        while pos + HEADER.size <= len(data):
            length, crc = HEADER.unpack_from(data, pos)
            payload = data[pos + HEADER.size : pos + HEADER.size + length]
            if len(payload) < length or zlib.crc32(payload) != crc:
                break                                # a torn or corrupted record: everything after it is untrusted
            self._apply(json.loads(payload))
            pos += HEADER.size + length
        if pos < len(data):                          # cut the damaged tail so new records follow a valid prefix
            with open(self._wal_path, "r+b") as f:
                f.truncate(pos)

    # ---------- writes ----------
    def _apply(self, ops):
        for op in ops:
            self.mem[op[1]] = op[2] if op[0] == "put" else None

    def write(self, ops):
        """Apply a batch atomically: one WAL record is either entirely valid or entirely ignored on recovery."""
        payload = json.dumps(ops).encode()
        self.wal.write(HEADER.pack(len(payload), zlib.crc32(payload)) + payload)
        self.wal.flush()
        os.fsync(self.wal.fileno())                  # durable before we acknowledge
        self._apply(ops)
        if len(self.mem) >= self.limit:
            self.flush()

    def put(self, key, value): self.write([["put", key, value]])
    def delete(self, key): self.write([["del", key, None]])

    def flush(self):
        """Write the memtable as a sorted immutable table, then reset the log."""
        name = "sst-%06d.json" % (len(self.tables) and int(self.tables[-1][0][4:10]) + 1)
        tmp = os.path.join(self.path, name + ".tmp")
        with open(tmp, "w") as f:
            json.dump(sorted(self.mem.items()), f)
            f.flush(); os.fsync(f.fileno())
        os.replace(tmp, os.path.join(self.path, name))  # atomic publish
        self.tables.append((name, dict(self.mem)))
        self.mem = {}
        self.wal.close()
        self.wal = open(self._wal_path, "wb")        # the log is no longer needed for these writes

    # ---------- reads ----------
    def get(self, key):
        if key in self.mem:
            return self.mem[key]                     # None here means "deleted"
        for _, table in reversed(self.tables):       # newest table wins
            if key in table:
                return table[key]
        return None

    def scan(self):
        merged = {}
        for _, table in self.tables:
            merged.update(table)
        merged.update(self.mem)
        return sorted((k, v) for k, v in merged.items() if v is not None)

    def compact(self):
        """Merge all tables into one and drop tombstones (nothing older remains to hide)."""
        merged = {}
        for _, table in self.tables:
            merged.update(table)
        live = sorted((k, v) for k, v in merged.items() if v is not None)
        name = "sst-%06d.json" % (int(self.tables[-1][0][4:10]) + 1)
        with open(os.path.join(self.path, name), "w") as f:
            json.dump(live, f); f.flush(); os.fsync(f.fileno())
        for old, _ in self.tables:
            os.remove(os.path.join(self.path, old))
        self.tables = [(name, dict(live))]

    def close(self):
        self.wal.close()
```

## The log and a restart

```python
# (ToyDB from above)
import tempfile
p = tempfile.mkdtemp()
db = ToyDB(p, memtable_limit=100)
db.put("a", 1); db.put("b", 2); db.put("a", 10); db.delete("b")
print("get a:", db.get("a"), " get b:", db.get("b"), " get missing:", db.get("zzz"))
print("files:", sorted(os.listdir(p)), " wal size:", os.path.getsize(p + "/wal.log"), "bytes")
db.close()
db2 = ToyDB(p, memtable_limit=100)                  # reopen: nothing was flushed, state comes from the log
print("after reopen -> a:", db2.get("a"), " b:", db2.get("b"))
```

```text
get a: 10  get b: None  get missing: None
files: ['wal.log']  wal size: 104 bytes
after reopen -> a: 10  b: None
```

After four writes the directory holds only `wal.log` (104 bytes): the memtable did not reach the limit, nothing but the log got to disk. A new `ToyDB` instance on the same directory replayed the log (`_replay_wal`) and got the same state: `a = 10`, `b` deleted. This is the point of a WAL: **the in-memory state is rebuilt from the log**.

## A failure in the middle of a write

A file write can be interrupted at any byte (power loss, a killed process). Then the last log record is **torn**. Recovery reads records in a row and stops at the first one that has too few bytes or whose CRC32 does not match; the tail is cut off.

```python
# (ToyDB from above)
import tempfile
p = tempfile.mkdtemp()
db = ToyDB(p, memtable_limit=100)
for i in range(5):
    db.put(f"k{i}", i)
size_ok = os.path.getsize(p + "/wal.log")
db.put("last", "important")
# simulate a crash in the middle of writing the last record: keep only part of it
with open(p + "/wal.log", "r+b") as f:
    f.truncate(os.path.getsize(p + "/wal.log") - 5)
print("log with 5 records:", size_ok, "bytes; after the 6th record is cut by 5 bytes:", os.path.getsize(p + "/wal.log"), "bytes")
db2 = ToyDB(p, memtable_limit=100)
print("recovered keys:", [k for k, _ in db2.scan()])
print("'last' present:", db2.get("last") is not None)
print("log size after recovery (damaged tail cut):", os.path.getsize(p + "/wal.log"))
```

```text
log with 5 records: 130 bytes; after the 6th record is cut by 5 bytes: 163 bytes
recovered keys: ['k0', 'k1', 'k2', 'k3', 'k4']
'last' present: False
log size after recovery (damaged tail cut): 130
```

The log had five complete records (130 bytes), the sixth was torn (163 bytes on disk instead of the full length). After a restart the keys `k0…k4` stayed, the key `last` is gone (its record was not complete, so it was never acknowledged), and the log is truncated to 130 bytes — the next records go right after the valid prefix.

## Batch atomicity

`write()` takes a **batch** of operations and writes it as **one** log record. Either the record is intact and applied entirely, or not:

```python
# (ToyDB from above)
import tempfile
p = tempfile.mkdtemp()
db = ToyDB(p, memtable_limit=100)
db.write([["put", "from", 100], ["put", "to", 0]])                     # a transfer set up
db.write([["put", "from", 70], ["put", "to", 30]])                     # one atomic batch of two updates
db.write([["put", "from", 0], ["put", "to", 100]])                     # the next batch ...
raw = open(p + "/wal.log", "rb").read()
open(p + "/wal.log", "wb").write(raw[:-3])                             # ... is torn: its last 3 bytes never reached the disk
db2 = ToyDB(p, memtable_limit=100)
print("from/to after recovery:", db2.get("from"), db2.get("to"), "  (sum", db2.get("from") + db2.get("to"), ")")
# corruption in the middle: flip a byte inside the first record
raw = bytearray(open(p + "/wal.log", "rb").read())
raw[10] ^= 0xFF
open(p + "/wal.log", "wb").write(raw)
db3 = ToyDB(p, memtable_limit=100)
print("after a corrupted first record, keys:", db3.scan())
```

```text
from/to after recovery: 70 30   (sum 100 )
after a corrupted first record, keys: []
```

A transfer between `from` and `to` (the sum is 100) is done as a batch. The third batch is torn — after recovery the second remained: `70 / 30`, the sum is still 100, **half a batch is never visible**. In the second experiment one byte inside the very first record was corrupted: the CRC did not match, recovery stopped there, and **everything after it was discarded** — there are no keys. This is safe but expensive: the log protects against wrong data at the price of losing the tail (real DBMSs have page checksums and replication for this).

## Key points

- WAL: write and `fsync` to the log first, then memory and the acknowledgement.
- A log record = length + CRC32 + content; on a failure we stop at the first bad record.
- A batch in one log record is atomic.
- The log is needed only until the data lies in an immutable table.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [Python: os.fsync](https://docs.python.org/3/library/os.html#os.fsync)
- [Python: zlib.crc32](https://docs.python.org/3/library/zlib.html#zlib.crc32)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica 1996
- Alex Petrov. Database Internals, parts I–II (O'Reilly)
