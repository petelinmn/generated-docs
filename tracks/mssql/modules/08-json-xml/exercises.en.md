---
title: "Exercises: JSON and XML"
lang: en
track: mssql
kind: module
doc: exercises
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: JSON and XML

🌐 [Русский](exercises.ru.md) · **English**

> The `o` table from [basics](basics.en.md).

## 1. 🟢 A total from documents

**Task:** sum all `total` values.

<details><summary>Hint</summary>

Do not forget `CAST`.

</details>

<details><summary>Solution</summary>

```sql
SELECT SUM(CAST(JSON_VALUE(doc, '$.total') AS decimal(10,2))) AS total FROM o;
```

</details>

## 2. 🟡 From JSON into a table

**Task:** insert an array of orders with one statement.

<details><summary>Hint</summary>

`OPENJSON ... WITH (... AS JSON)`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE @batch nvarchar(max) = N'[{"customer":"Eve","total":5},{"customer":"Kim","total":8}]';
INSERT o (doc)
SELECT value FROM OPENJSON(@batch);
SELECT COUNT(*) FROM o;
```

Each array element arrives in the `value` column.

</details>

## 3. 🟡 An index on a property

<details><summary>Hint</summary>

A computed column.

</details>

<details><summary>Solution</summary>

```sql
ALTER TABLE o ADD total_value AS CAST(JSON_VALUE(doc, '$.total') AS decimal(10,2));
GO
CREATE INDEX ix_total ON o (total_value);
GO
SELECT id, total_value FROM o WHERE total_value > 60;
```

</details>

## 4. 🔴 Change every document

**Task:** add a `currency` property to all orders.

<details><summary>Hint</summary>

`UPDATE` with `JSON_MODIFY`.

</details>

<details><summary>Solution</summary>

```sql
UPDATE o SET doc = JSON_MODIFY(doc, '$.currency', 'EUR');
SELECT TOP (1) doc FROM o ORDER BY id;
```

</details>
