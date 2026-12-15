---
title: "Игрушечная база данных: продвинутая теория"
lang: ru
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

# Игрушечная база данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сброс memtable и таблицы

Лимит memtable задан параметром `memtable_limit`. Достигнув его, `flush()` записывает отсортированные пары во **временный файл**, сбрасывает его на диск и **атомарно переименовывает** (`os.replace`) — читатель никогда не увидит наполовину записанную таблицу. Только после этого журнал обнуляется.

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

Семь записей при лимите 3 дали два файла `sst-…` и журнал в 32 байта с одним ключом `user6` в memtable. Удаление `user1` и перезапись `user2` вместе с `user6` снова заполнили memtable, был создан третий файл. Чтение `user1` вернуло `None` (надгробие скрыло старое значение), `user2` — `NEW` (более новая таблица побеждает), `user3` — `v3` (найдено в более старой таблице).

## Уплотнение (compaction)

Три таблицы содержали **9 записей**, но живых ключей **6**: часть записей — перекрытые старые значения и надгробие. `compact()` сливает таблицы, оставляя последнее значение каждого ключа, и **выбрасывает надгробия** — теперь скрывать нечего. Осталась одна таблица на 6 записей, а старые файлы удалены. Это та же идея, что в LSM-деревьях ([модуль 03](../03-lsm/advanced.ru.md)): чтение дешевеет (меньше таблиц просматривать), место освобождается, но запись при уплотнении перечитывается и переписывается (write amplification).

## Сбой с несколькими файлами

Разберём случай, когда на диске и таблицы, и непустой журнал:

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

После семи записей и удаления `k0` были две таблицы, а в журнале — `k6` и надгробие `k0`. «Сбой» (объект удалён без `close()`) оставил на диске только файлы. Новый экземпляр загрузил таблицы, воспроизвёл журнал в memtable (`{'k6': 6, 'k0': None}`) и ответил правильно: `k0` — `None` (удалён надгробием, хотя значение лежит в таблице), `k6` — 6.

## Порядок шагов и почему он важен

| Шаг | Если сбой сразу после него | Результат |
|---|---|---|
| запись в журнал и `fsync` | запись цела | восстановится при перезапуске |
| запись журнала оборвана | неполная запись | отброшена, не подтверждена |
| таблица записана во временный файл | `.tmp` без переименования | игнорируется (`sst-` не совпадает) |
| `os.replace` выполнен, журнал не обнулён | таблица и журнал содержат одно и то же | воспроизведение журнала повторно применяет те же значения — безопасно (идемпотентно) |
| журнал обнулён | всё в таблице | журнал пуст, данные целы |

Ключевое свойство: **повторное применение журнала даёт то же состояние** (идемпотентность), поэтому порядок «сначала таблица, потом сброс журнала» безопасен.

## Чего не хватает до настоящей базы

- Таблицы целиком в памяти: у настоящих SSTable есть блоки, разреженный индекс и фильтр Блума ([модуль 03](../03-lsm/expert.ru.md), [модуль 14](../14-other-index-structures/advanced.ru.md)).
- Нет конкурентности: один процесс, один поток; нет транзакций с чтением ([модуль 06](../06-transactions-and-acid/basics.ru.md), [модуль 07](../07-mvcc/basics.ru.md)).
- Нет контрольных сумм таблиц и `fsync` каталога после переименования (⚠️ по документации ОС: без него само переименование может не пережить сбой питания).
- Уплотнение блокирующее и одноразовое; нет уровней (levels).
- JSON вместо бинарного формата, ключи — только строки.
- Нет репликации и шардирования ([модуль 11](../11-replication/basics.ru.md), [модуль 12](../12-partitioning-and-sharding/basics.ru.md)).

## Чек-лист при разработке своего хранилища

- Журнал: длина и контрольная сумма в каждой записи, `fsync` до подтверждения.
- Восстановление останавливается на первой плохой записи и усекает хвост.
- Любая публикация файла: временный файл → `fsync` → атомарное переименование.
- Каждая операция воспроизведения идемпотентна.
- Тест на сбой: оборвать файл на каждой границе и в середине записи.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [Python: os.fsync](https://docs.python.org/3/library/os.html#os.fsync)
- [Python: zlib.crc32](https://docs.python.org/3/library/zlib.html#zlib.crc32)
- [Python: struct](https://docs.python.org/3/library/struct.html)
- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica 1996
- Alex Petrov. Database Internals, parts I–II (O'Reilly)
