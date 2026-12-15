---
title: "Игрушечная база данных: базовая теория"
lang: ru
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

# Игрушечная база данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [LSM-деревья](../03-lsm/basics.ru.md), [WAL и восстановление](../04-wal-and-recovery/basics.ru.md) · **Время:** ~2 ч

Лучший способ понять базу данных — написать маленькую. В этом модуле — хранилище «ключ–значение» `ToyDB` на Python 3.14 (около 90 строк): **журнал упреждающей записи** (write-ahead log, WAL), таблица в памяти (**memtable**) и неизменяемые отсортированные файлы (**SSTable**) — миниатюра LSM-дерева из [модуля 03](../03-lsm/basics.ru.md). Каждое утверждение ниже проверено запуском; вывод скопирован из него.

## Устройство

Запись идёт так:

1. Операции сериализуются и дописываются в **WAL**: запись состоит из заголовка (длина и контрольная сумма CRC32 содержимого) и содержимого.
2. Файл сбрасывается на диск (`fsync`), и **только потом** операция применяется к памяти и подтверждается.
3. Когда memtable вырастает до лимита, она записывается как новый **неизменяемый отсортированный файл** (`sst-NNNNNN.json`), а журнал обнуляется.

Чтение: сначала memtable, затем таблицы от новых к старым — первое найденное значение побеждает. Удаление — это запись-**надгробие** (tombstone, значение `None`): она скрывает значение в более старых таблицах.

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

## Журнал и перезапуск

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

После четырёх записей в каталоге только `wal.log` (104 байта): memtable не достигла лимита, на диск ничего, кроме журнала, не попало. Новый экземпляр `ToyDB` на том же каталоге воспроизвёл журнал (`_replay_wal`) и получил то же состояние: `a = 10`, `b` удалён. Это и есть смысл WAL: **состояние памяти восстанавливается из журнала**.

## Сбой посреди записи

Запись в файл может прерваться на любом байте (питание, убитый процесс). Тогда последняя запись журнала окажется **оборванной**. Восстановление читает записи подряд и останавливается на первой, у которой не хватает байтов или не сходится CRC32; хвост отрезается.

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

В журнале было пять полных записей (130 байт), шестая оборвана (на диске 163 байта вместо полной длины). После перезапуска остались ключи `k0…k4`, ключ `last` пропал (его запись не была полной, значит и не подтверждена), а журнал усечён до 130 байт — следующие записи пойдут сразу после корректного префикса.

## Атомарность пакета

`write()` принимает **пакет** операций и записывает его **одной** записью журнала. Либо запись цела и применяется полностью, либо нет:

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

Перевод между `from` и `to` (сумма 100) выполнен пакетом. Третий пакет оборван — после восстановления остался второй: `70 / 30`, сумма по-прежнему 100, **половины пакета не видно**. Во втором эксперименте испорчен один байт внутри самой первой записи: CRC не сошёлся, восстановление остановилось на ней, и **всё, что за ней, отброшено** — ключей нет. Это безопасно, но дорого: так журнал защищает от неверных данных, ценой потери хвоста (в реальных СУБД для этого есть контрольные суммы страниц и репликация).

## Что запомнить

- WAL: сначала запись и `fsync` в журнал, потом память и подтверждение.
- Запись журнала = длина + CRC32 + содержимое; на сбое останавливаемся на первой плохой записи.
- Пакет в одной записи журнала атомарен.
- Журнал нужен только до тех пор, пока данные не лежат в неизменяемой таблице.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [Python: os.fsync](https://docs.python.org/3/library/os.html#os.fsync)
- [Python: zlib.crc32](https://docs.python.org/3/library/zlib.html#zlib.crc32)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica 1996
- Alex Petrov. Database Internals, parts I–II (O'Reilly)
