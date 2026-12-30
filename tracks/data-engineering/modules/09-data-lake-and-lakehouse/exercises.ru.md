---
title: "Упражнения: Data lake и lakehouse"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Упражнения: Data lake и lakehouse

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 История

**Задача:** вывести операции из истории таблицы.

**Ожидаемый результат:** WRITE, UPDATE, OPTIMIZE.

<details><summary>Подсказка</summary>

`history()`.

</details>

<details><summary>Решение</summary>

```python
for entry in DeltaTable(path).history():
    print(entry["version"], entry["operation"])
```

</details>

## 2. 🟡 Слияние

**Задача:** обновить строку 2 и вставить строку 9 одним `merge`.

**Ожидаемый результат:** обе видны.

<details><summary>Подсказка</summary>

Два условия `when_…`.

</details>

<details><summary>Решение</summary>

```python
dt = DeltaTable(path)
(dt.merge(rows([2, 9], "shipped"), predicate="t.id = s.id", source_alias="s", target_alias="t")
   .when_matched_update_all()
   .when_not_matched_insert_all()
   .execute())
print(sorted(zip(*dt.to_pyarrow_dataset().to_table().to_pydict().values())))
```

</details>

## 3. 🔴 Что удалит очистка

**Задача:** вывести файлы, которые удалил бы vacuum, не удаляя.

**Ожидаемый результат:** список устаревших файлов.

<details><summary>Подсказка</summary>

`dry_run=True`, срок 0 с отключённой проверкой.

</details>

<details><summary>Решение</summary>

```python
dt = DeltaTable(path)
print(len(dt.vacuum(retention_hours=0, enforce_retention_duration=False, dry_run=True)))
```

Отключать проверку срока можно только в учебной таблице без других читателей.

</details>
