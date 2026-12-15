---
title: "LSM-деревья: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# LSM-деревья: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Две стратегии слияния

Слияние решает, сколько раз данные перезаписываются (write amplification) и сколько файлов нужно проверить при чтении (read amplification). Две классические политики.

**Size-tiered** (по размеру): когда накопилось несколько таблиц одного размера, они сливаются в одну в `fan` раз больше. Записей мало, читать приходится многие файлы.

**Leveling** (по уровням): каждый уровень — один отсортированный набор, уровень i в `ratio` раз больше предыдущего; переполненный уровень вливается в следующий. Файлов мало, но данные перезаписываются при каждом вливании.

Модель обеих политик с уникальными ключами (код — в блоках ниже):

```python
import random

def tiered(n_keys, memtable=100, fan=4):
    """Size-tiered: when `fan` runs of the same size exist, merge them into one bigger run."""
    runs, written = [], 0            # runs: list of sizes
    inserted = 0
    while inserted < n_keys:
        runs.append(memtable); written += memtable; inserted += memtable
        while True:
            for size in sorted(set(runs)):
                if runs.count(size) >= fan:
                    for _ in range(fan):
                        runs.remove(size)
                    runs.append(size * fan); written += size * fan
                    break
            else:
                break
    return written / inserted, len(runs)

def leveling(n_keys, memtable=100, ratio=4):
    """Leveling: every level holds ONE sorted run; a full level is merged into the next one."""
    levels, written, inserted = [], 0, 0         # levels[i]: size of the run (unique keys, no overwrites)
    while inserted < n_keys:
        inserted += memtable
        carry = memtable                         # a flushed memtable enters level 1
        i = 0
        while True:
            if i == len(levels):
                levels.append(0)
            levels[i] += carry                   # merge the carry into the run of level i
            written += levels[i]                 # the whole run is rewritten
            if levels[i] <= memtable * ratio ** (i + 1):
                break
            carry, levels[i] = levels[i], 0      # level i is full: push it down entirely
            i += 1
    return written / inserted, levels
```

```python
# (functions tiered and leveling from above)
for n in (10_000, 100_000):
    wa, runs = tiered(n)
    print(f"tiered   n={n:>7,}: write amplification {wa:.1f}, runs left {runs}")
for n in (10_000, 100_000):
    wa, sizes = leveling(n)
    print(f"leveling n={n:>7,}: write amplification {wa:.1f}, runs left {sum(1 for x in sizes if x)}")
```

```text
tiered   n= 10,000: write amplification 3.6, runs left 4
tiered   n=100,000: write amplification 4.7, runs left 10
leveling n= 10,000: write amplification 8.5, runs left 2
leveling n=100,000: write amplification 12.3, runs left 2
```

Size-tiered переписал каждый ключ в среднем 3,6–4,7 раза, leveling — 8,5–12,3 раза, и это число растёт с глубиной. Зато после слияния при leveling осталось 2 набора, которые нужно проверять при чтении, а при size-tiered — 4–10. Оценка для size-tiered `1 + log_fan(n / memtable)`:

```python
import math
# tiered: each key is rewritten once per merge level -> about log_fan(n / memtable) times
for n in (10_000, 100_000):
    print(n, "tiered estimate:", round(1 + math.log(n / 100, 4), 1))
```

```text
10000 tiered estimate: 4.3
100000 tiered estimate: 6.0
```

совпадает по порядку величины с измерением (4,3 и 6,0 против 3,6 и 4,7: последние слияния ещё не произошли). Это и есть компромисс, который описывает **RUM-гипотеза**: оптимизируя запись (write), чтение (read) и место (space), одновременно нельзя получить лучшее во всех трёх.

| Политика | Запись (перезапись данных) | Чтение (файлов на ключ) | Место |
|---|---|---|---|
| Size-tiered | меньше | больше | до 2× при слиянии |
| Leveling | больше | меньше | около 1,1× |

> ⚠️ Проверить: числа выше — результат упрощённой модели с уникальными ключами и слиянием целого уровня. Реальные движки (RocksDB) сливают отдельные файлы уровня, учитывают перезаписи и удаления, поэтому измеренные значения отличаются; сведения о них даны по документации RocksDB и не запускались.

## Фильтр Блума: как выбирать размер

Теоретически ложное срабатывание `(1 − e^(−kn/m))^k` минимально при `k = (m/n)·ln 2` хэш-функциях, где `m/n` — бит на ключ. Данные выше показывают: 4 бита — 15%, 8 бит — 2%, 10 бит — 0,8%, 16 бит — 0,04%. Выигрыш замедляется: каждые дополнительные 4–5 бит уменьшают долю ложных срабатываний примерно в 10 раз. Обычный выбор — 10 бит на ключ.

Фильтры помогают только при поиске **точного ключа**. Для диапазонов они бесполезны: нужно слить результаты по всем таблицам, пересекающим диапазон.

## Диапазоны и слияние результатов

Диапазонный запрос читает из каждой таблицы свой отсортированный фрагмент и объединяет их **k-way слиянием** (например, кучей), при совпадении ключей оставляя самую новую версию и скрывая ключи с надгробиями. Чем больше таблиц, тем дороже диапазон — поэтому слияние нужно не только для записи, но и для скорости чтения.

## Надгробия и место

Надгробие нужно хранить, пока в более старых таблицах может лежать удаляемое значение: удалить его раньше значит «воскресить» старую запись. В модели (`compact(drop_tombstones=True)`) надгробия удаляются при слиянии всех таблиц сразу. В реальных движках надгробие можно выбросить только при слиянии в самый нижний уровень, где старше данных нет. Поэтому массовое удаление не освобождает место сразу, а ещё и замедляет чтение: запрос вынужден пропускать надгробия.

## Сравнение с B-деревом

| | B-дерево ([модуль 02](../02-btree/basics.ru.md)) | LSM |
|---|---|---|
| Запись | случайная, на месте | последовательная, в конец |
| Чтение точки | одна страница на уровень | memtable + несколько таблиц (фильтры помогают) |
| Диапазон | обход листьев | слияние многих таблиц |
| Фоновая работа | `VACUUM`, деление страниц | слияние (compaction) |
| Удаление | сразу или через `VACUUM` | надгробие, место позже |
| Место | фрагментация листьев (~70–90%) | перезаписанные версии до слияния |

LSM выигрывает на нагрузке, где записей много и они не требуют мгновенного чтения старых данных (журналы, метрики, ключ-значение), B-дерево — на смешанной нагрузке с частыми точечными чтениями и обновлениями на месте.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [RocksDB Wiki: Compaction](https://github.com/facebook/rocksdb/wiki/Compaction)
- [RocksDB Wiki: Leveled Compaction](https://github.com/facebook/rocksdb/wiki/Leveled-Compaction)
- [RocksDB Wiki: Universal Compaction](https://github.com/facebook/rocksdb/wiki/Universal-Compaction)
- [LevelDB: implementation notes](https://github.com/google/leveldb/blob/main/doc/impl.md)
- O'Neil et al. The Log-Structured Merge-Tree (LSM-Tree), Acta Informatica, 1996
- Bloom. Space/Time Trade-offs in Hash Coding with Allowable Errors, CACM, 1970
- Athanassoulis et al. Designing Access Methods: The RUM Conjecture, EDBT 2016
- Alex Petrov. Database Internals, chapter 7 (O'Reilly)
