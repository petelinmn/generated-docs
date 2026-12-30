---
title: "Упражнения: Форматы файлов"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 02-file-formats
part: 1
tags: [data-engineering, file-formats, parquet, avro, schema-evolution, compression]
versions: "Python 3.13; pyarrow 27; fastavro 1.15"
status: draft
updated: 2026-12-30
---

# Упражнения: Форматы файлов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Один столбец

**Задача:** прочитать из Parquet только `total` и посчитать сумму.

**Ожидаемый результат:** число; остальные столбцы не читаются.

<details><summary>Подсказка</summary>

Параметр `columns`.

</details>

<details><summary>Решение</summary>

```python
import pyarrow.compute as pc
table = pq.read_table("orders.parquet", columns=["total"])
print(pc.sum(table["total"]).as_py())
```

</details>

## 2. 🟡 Пропуск групп

**Задача:** найти, какие группы могут содержать `id = 60000`.

**Ожидаемый результат:** `[2]`.

<details><summary>Подсказка</summary>

`statistics.min` и `max`.

</details>

<details><summary>Решение</summary>

```python
meta = pq.ParquetFile("orders.parquet").metadata
print([i for i in range(meta.num_row_groups)
       if meta.row_group(i).column(0).statistics.min <= 60000 <= meta.row_group(i).column(0).statistics.max])
```

</details>

## 3. 🔴 Новое поле в Avro

**Задача:** прочитать старый файл схемой с полем `coupon` по умолчанию `""`.

**Ожидаемый результат:** у старых записей пустая строка.

<details><summary>Подсказка</summary>

Второй аргумент `reader`.

</details>

<details><summary>Решение</summary>

```python
new_schema = parse_schema({"type": "record", "name": "Order", "fields": [
    {"name": "id", "type": "long"}, {"name": "city", "type": "string"}, {"name": "total", "type": "double"},
    {"name": "coupon", "type": "string", "default": ""}]})
with open("orders.avro", "rb") as f:
    print(next(iter(reader(f, new_schema))))
```

</details>
