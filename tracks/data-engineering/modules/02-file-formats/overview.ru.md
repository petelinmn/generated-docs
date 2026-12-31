---
title: "Форматы файлов"
lang: ru
track: data-engineering
kind: module
doc: overview
slug: 02-file-formats
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Форматы файлов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Формат файла определяет, сколько места занимают данные, как быстро их читать и переживут ли они изменение структуры. Текстовые форматы удобны людям, двоичные со схемой — программам, колоночные — аналитике.

## Ключевые идеи

- CSV не хранит типы.
- Строчные форматы хороши для записи и передачи, колоночные — для анализа.
- Схема в файле защищает от молчаливых ошибок.
- Статистика в Parquet позволяет пропускать лишнее.

## Минимальный пример

```python
pq.write_table(table, "orders.parquet", compression="zstd")
```

## Когда это нужно

- ✅ Обмен между системами, сырой слой, озеро данных.
- ❌ Частые точечные изменения — это задача базы данных.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | CSV, JSON, Avro, Parquet, сжатие и схемы |
| [2. Продвинутая теория](advanced.ru.md) | эволюция схем, партиционирование, размер файлов |
| [3. Экспертная теория](expert.ru.md) | устройство Parquet, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn data-engineering 02-file-formats level 5` |
| 6. Тесты | ещё не создан — `/learn data-engineering 02-file-formats level 6` |

## Связанные материалы

- Раньше: [01 · Конвейеры данных](../01-data-pipelines/overview.ru.md)
- Дальше: [09 · Data lake и lakehouse](../09-data-lake-and-lakehouse/overview.ru.md)
- [ClickHouse: колоночное хранение](../../../clickhouse/overview.ru.md)
- [10 · Производительность и память (pandas)](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
