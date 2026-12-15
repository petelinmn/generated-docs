---
title: "LSM-деревья: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# LSM-деревья: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [B-деревья](../02-btree/basics.ru.md), [хранение и страницы](../01-storage-and-pages/basics.ru.md) · **Время:** ~2 ч

B-дерево обновляет страницы «на месте»: каждая запись — это поиск нужной страницы и случайная запись в файл. **LSM-дерево** (log-structured merge-tree) поступает наоборот: записи накапливаются в памяти и сбрасываются на диск **большими последовательными порциями**, а порядок наводит фоновое слияние. На этом построены LevelDB, RocksDB, Cassandra и другие. Модуль строит упрощённую LSM-базу на Python 3.14 и измеряет её свойства. Вывод скопирован из запуска; на реальных движках (RocksDB, Cassandra) примеры не запускались.

## Идея

Запись в LSM-базу проходит три шага:

1. запись попадает в **memtable** — отсортированную структуру в памяти (для надёжности параллельно пишется журнал, см. [модуль 04](../04-wal-and-recovery/basics.ru.md));
2. когда memtable заполнена, её содержимое сбрасывается (flush) на диск как новый **SSTable** (sorted string table): неизменяемый файл с отсортированными ключами;
3. SSTable'ов накапливается много, и фоновый процесс **сливает** их (compaction) в более крупные.

Файлы никогда не редактируются на месте: это превращает случайную запись в последовательную. Цена — чтение: ключ может быть в memtable и в любом SSTable, и искать его нужно **от новых к старым**.

## Реализация

Фильтр Блума (объяснён ниже) и сама база:

```python
import hashlib, math

class Bloom:
    """A Bloom filter: no false negatives, a tunable rate of false positives."""
    def __init__(self, n_keys, bits_per_key=10):
        self.m = max(8, n_keys * bits_per_key)
        self.k = max(1, round(bits_per_key * math.log(2)))   # the optimal number of hash functions
        self.bits = bytearray((self.m + 7) // 8)

    def _positions(self, key):
        h = hashlib.blake2b(str(key).encode(), digest_size=16).digest()
        a, b = int.from_bytes(h[:8], "big"), int.from_bytes(h[8:], "big")
        return [(a + i * b) % self.m for i in range(self.k)]  # double hashing

    def add(self, key):
        for p in self._positions(key):
            self.bits[p // 8] |= 1 << (p % 8)

    def might_contain(self, key):
        return all(self.bits[p // 8] >> (p % 8) & 1 for p in self._positions(key))
```

```python
import bisect
TOMBSTONE = object()            # a deletion marker: the key must be hidden in older tables

class SSTable:
    """An immutable sorted run. In a real engine it is a file; here a pair of lists."""
    def __init__(self, items, bits_per_key=10):
        self.keys = [k for k, _ in items]
        self.vals = [v for _, v in items]
        self.bloom = Bloom(len(items), bits_per_key)
        for k in self.keys:
            self.bloom.add(k)
        self.lookups = 0         # how many times a binary search really ran

    def get(self, key, use_bloom=True):
        if use_bloom and not self.bloom.might_contain(key):
            return None, False   # skipped without touching the "disk"
        self.lookups += 1
        i = bisect.bisect_left(self.keys, key)
        if i < len(self.keys) and self.keys[i] == key:
            return self.vals[i], True
        return None, False

class LSM:
    def __init__(self, memtable_limit=4, bits_per_key=10):
        self.mem = {}
        self.limit = memtable_limit
        self.tables = []         # newest last
        self.bits = bits_per_key
        self.flushed = 0

    def put(self, key, value):
        self.mem[key] = value
        if len(self.mem) >= self.limit:
            self.flush()

    def delete(self, key):
        self.put(key, TOMBSTONE)   # a delete is a write of a marker

    def flush(self):
        items = sorted(self.mem.items())
        self.tables.append(SSTable(items, self.bits))
        self.mem = {}
        self.flushed += len(items)

    def get(self, key, use_bloom=True):
        if key in self.mem:
            v = self.mem[key]
            return None if v is TOMBSTONE else v
        for t in reversed(self.tables):          # newest first
            v, found = t.get(key, use_bloom)
            if found:
                return None if v is TOMBSTONE else v
        return None

    def compact(self, drop_tombstones=True):
        """Merge all tables into one; the newest value of a key wins."""
        merged = {}
        for t in self.tables:                    # oldest to newest: later ones overwrite
            for k, v in zip(t.keys, t.vals):
                merged[k] = v
        items = sorted(merged.items())
        if drop_tombstones:                      # safe only when merging down to the oldest data
            items = [(k, v) for k, v in items if v is not TOMBSTONE]
        self.tables = [SSTable(items, self.bits)] if items else []
```

`put` пишет в memtable; при заполнении `flush` создаёт SSTable. `get` смотрит сначала memtable, затем таблицы от новых к старым. Попробуем:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=3)
for k, v in [("a", 1), ("b", 2), ("c", 3), ("d", 4), ("a", 10), ("e", 5)]:
    db.put(k, v)
print("memtable:", db.mem)
for i, t in enumerate(db.tables):
    print(f"sstable {i}:", list(zip(t.keys, t.vals)))
print("get a:", db.get("a"), " get e:", db.get("e"), " get zz:", db.get("zz"))
```

```text
memtable: {}
sstable 0: [('a', 1), ('b', 2), ('c', 3)]
sstable 1: [('a', 10), ('d', 4), ('e', 5)]
get a: 10  get e: 5  get zz: None
```

Шесть записей при `memtable_limit = 3` дали два SSTable. Ключ `a` записан дважды: в первой таблице значение 1, во второй — 10. `get a` вернул 10: новая версия закрывает старую. Старая запись при этом осталась на диске — она исчезнет только при слиянии.

## Удаление — это запись

SSTable неизменяем, поэтому ключ нельзя вычеркнуть. Удаление пишет специальную метку — **tombstone** (надгробие). Читатель, найдя её раньше старого значения, считает ключ удалённым:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=3)
for k, v in [("a", 1), ("b", 2), ("c", 3)]:
    db.put(k, v)                    # flushed into sstable 0
db.delete("b")
db.put("x", 9); db.put("y", 8)      # the tombstone is flushed into sstable 1
print("get b:", db.get("b"))
print("sstable 0 still holds b:", "b" in db.tables[0].keys)
total = sum(len(t.keys) for t in db.tables)
db.compact()
print("entries before compaction:", total, " after:", sum(len(t.keys) for t in db.tables))
print("keys after compaction:", db.tables[0].keys)
```

```text
get b: None
sstable 0 still holds b: True
entries before compaction: 6  after: 4
keys after compaction: ['a', 'c', 'x', 'y']
```

После `delete("b")` `get` вернул `None`, хотя старый `b` всё ещё лежит в первой таблице. Только слияние удалило и значение, и надгробие: из шести записей осталось четыре.

## Чтение и фильтр Блума

Ключ может быть в любой из десятков таблиц, а для отсутствующего ключа нужно проверить **все**. Чтобы не открывать таблицу зря, к каждой прикладывают **фильтр Блума** — компактный битовый массив, который отвечает «точно нет» или «возможно есть». Ложноотрицательных ответов не бывает, ложноположительные случаются с настраиваемой вероятностью:

```python
# (class Bloom from above)
import random, math
random.seed(3)
n = 10_000
for bits in (4, 8, 10, 16):
    f = Bloom(n, bits)
    for k in range(n):
        f.add(k)
    misses = sum(f.might_contain(k) for k in range(n, n + 100_000))
    theory = (1 - math.exp(-f.k * n / f.m)) ** f.k
    print(f"bits/key={bits:>2} hashes={f.k} measured false positives={misses / 100_000:.3%} theory={theory:.3%}")
print("false negatives:", sum(not f.might_contain(k) for k in range(n)))
```

```text
bits/key= 4 hashes=3 measured false positives=14.696% theory=14.689%
bits/key= 8 hashes=6 measured false positives=2.128% theory=2.158%
bits/key=10 hashes=7 measured false positives=0.833% theory=0.819%
bits/key=16 hashes=11 measured false positives=0.044% theory=0.046%
false negatives: 0
```

При 10 битах на ключ ложных срабатываний около 0,8%, при 16 — около 0,04%; измеренные значения совпадают с теорией `(1 − e^(−kn/m))^k`. Чем больше бит, тем точнее фильтр и тем больше памяти он занимает.

Эффект на чтение отсутствующих ключей: двадцать таблиц, тысяча запросов:

```python
# (classes Bloom, SSTable, LSM from above)
db = LSM(memtable_limit=500)
for k in range(10_000):
    db.put(k, k)                     # 20 sstables of 500 keys; keys are disjoint
print("sstables:", len(db.tables))
def probes(use_bloom):
    for t in db.tables:
        t.lookups = 0
    for k in range(20_000, 21_000):  # 1000 lookups of keys that do not exist
        db.get(k, use_bloom)
    return sum(t.lookups for t in db.tables)
print("searches over 1000 missing keys, no bloom filters:  ", probes(False))
print("searches over 1000 missing keys, with bloom filters:", probes(True))
```

```text
sstables: 20
searches over 1000 missing keys, no bloom filters:   20000
searches over 1000 missing keys, with bloom filters: 180
```

Без фильтров каждая таблица проверялась на каждый запрос (20 × 1000 бинарных поисков), с фильтрами — 180. Это и есть смысл фильтров: большинство поисков по несуществующим ключам не доходят до диска.

## Что запомнить

- LSM превращает случайные записи в последовательные: memtable, затем неизменяемые SSTable.
- Чтение идёт от новых данных к старым; удаление — это запись надгробия.
- Старые версии и надгробия исчезают только при слиянии (compaction).
- Фильтр Блума экономит обращения к таблицам для отсутствующих ключей.
- Цена записи в LSM — чтение и фоновая работа слияния.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [RocksDB Wiki: Compaction](https://github.com/facebook/rocksdb/wiki/Compaction)
- [RocksDB Wiki: Leveled Compaction](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
- [RocksDB Wiki: Universal Compaction](https://github.com/facebook/rocksdb/wiki/Universal-Compaction)
- [LevelDB: implementation notes](https://github.com/google/leveldb/blob/main/doc/impl.md)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica, 1996
- Bloom. Space/Time Trade-offs in Hash Coding with Allowable Errors, CACM, 1970
- Athanassoulis et al. Designing Access Methods: The RUM Conjecture, EDBT 2016
- Alex Petrov. Database Internals, chapter 7 (O'Reilly)
