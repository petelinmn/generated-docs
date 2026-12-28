---
title: "LSM-деревья"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 03-lsm
part: 1
levels: [1, 2, 3, 4]
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# LSM-деревья

🌐 **Русский** · [English](overview.en.md)

## Коротко

LSM-дерево накапливает записи в memtable и сбрасывает их неизменяемыми отсортированными файлами (SSTable), а фоновое слияние (compaction) наводит порядок. Запись становится последовательной и быстрой; платой служат более сложное чтение, фильтры Блума и фоновая перезапись данных. Таким образом устроены LevelDB, RocksDB и Cassandra.

## Ключевые идеи

- Запись идёт в memtable, затем сбрасывается в неизменяемый SSTable.
- Чтение идёт от новых данных к старым.
- Удаление — это запись надгробия; место возвращает слияние.
- Фильтр Блума отвечает «точно нет» или «возможно есть»: 10 бит на ключ ≈ 1%.
- Size-tiered пишет меньше, но читает больше файлов; leveling наоборот.
- Слияние создаёт write amplification и пики нагрузки.
- RUM-гипотеза: нельзя оптимизировать запись, чтение и место одновременно.

## Минимальный пример

Flush превращает содержимое memtable в отсортированный неизменяемый файл:

```text
memtable:  b=2, a=1            (порядок записи)
SSTable:   a=1, b=2            (отсортировано по ключу)
```


## Когда применять, а когда нет

- ✅ Много записей, журналы, метрики, ключ-значение, события.
- ✅ Чтобы понять, откуда берутся пики записи на диск и «залипание» RocksDB/Cassandra.
- ❌ Нагрузка из частых точечных чтений и обновлений на месте с небольшим объёмом данных: B-дерево проще.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | memtable, SSTable, flush, чтение от новых к старым, надгробия |
| [2. Продвинутая](advanced.ru.md) | фильтр Блума, размер, ложные срабатывания |
| [3. Экспертная](expert.ru.md) | size-tiered и leveling, write/read amplification, сравнение с B-деревом |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: B-деревья](../02-btree/overview.ru.md)
- [Следующий модуль: WAL и восстановление](../04-wal-and-recovery/overview.ru.md)
- [Kafka: журнал как структура данных](../../../kafka/overview.ru.md)
- [Redis](../../../redis/overview.ru.md)
- [ClickHouse](../../../clickhouse/overview.ru.md)
- [Алгоритмы](../../../algorithms/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
