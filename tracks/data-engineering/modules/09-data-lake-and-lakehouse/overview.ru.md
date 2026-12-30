---
title: "Data lake и lakehouse"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 09-data-lake-and-lakehouse
part: 3
levels: [1, 2, 3, 4]
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake и lakehouse

🌐 **Русский** · [English](overview.en.md)

## Коротко

Озеро данных — файлы в дешёвом объектном хранилище. Само по себе оно не даёт транзакций. Табличные форматы (Delta Lake, Apache Iceberg, Apache Hudi) добавляют журнал, благодаря которому набор файлов ведёт себя как таблица.

## Ключевые идеи

- Таблица — это файлы плюс журнал, какие из них действующие.
- Изменение строки переписывает файл.
- Старые версии читаются, пока файлы не удалены.
- Мелкие файлы нужно объединять.

## Минимальный пример

```python
write_deltalake(path, table, mode="append")
```

## Когда это нужно

- ✅ Большие объёмы, разные движки над одними данными.
- ❌ Небольшие данные и частые точечные изменения — обычная база.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | озеро данных, табличные форматы, версии, компакция |
| [2. Продвинутая теория](advanced.ru.md) | слияние, очистка, партиционирование, каталоги |
| [3. Экспертная теория](expert.ru.md) | протокол журнала, конфликты, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 09-data-lake-and-lakehouse level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 09-data-lake-and-lakehouse level 6` |

## Связанные материалы

- Раньше: [02 · Форматы файлов](../02-file-formats/overview.ru.md)
- Дальше: [10 · Качество данных](../10-data-quality/overview.ru.md)
- [Облака](../../../cloud/overview.ru.md)
