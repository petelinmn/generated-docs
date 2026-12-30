---
title: "Exercises: Data lake and lakehouse"
lang: en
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

# Exercises: Data lake and lakehouse

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 History

**Task:** print operations from the table history.

**Expected result:** WRITE, UPDATE, OPTIMIZE.

<details><summary>Hint</summary>

`history()`.

</details>

<details><summary>Solution</summary>

```python
for entry in DeltaTable(path).history():
    print(entry["version"], entry["operation"])
```

</details>

## 2. 🟡 A merge

**Task:** update row 2 and insert row 9 with one `merge`.

**Expected result:** both visible.

<details><summary>Hint</summary>

Two `when_…` conditions.

</details>

<details><summary>Solution</summary>

```python
dt = DeltaTable(path)
(dt.merge(rows([2, 9], "shipped"), predicate="t.id = s.id", source_alias="s", target_alias="t")
   .when_matched_update_all()
   .when_not_matched_insert_all()
   .execute())
print(sorted(zip(*dt.to_pyarrow_dataset().to_table().to_pydict().values())))
```

</details>

## 3. 🔴 What cleanup would delete

**Task:** print the files vacuum would delete, without deleting.

**Expected result:** the number of obsolete files.

<details><summary>Hint</summary>

`dry_run=True`, retention 0 with the check disabled.

</details>

<details><summary>Solution</summary>

```python
dt = DeltaTable(path)
print(len(dt.vacuum(retention_hours=0, enforce_retention_duration=False, dry_run=True)))
```

The retention check may be disabled only on a practice table with no other readers.

</details>
