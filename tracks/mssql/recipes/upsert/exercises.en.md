---
title: "Exercises: upsert"
lang: en
track: mssql
kind: recipe
doc: exercises
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: upsert

🌐 [Русский](exercises.ru.md) · **English**

> The `counters` table from the [minimal solution](basics.en.md).

## 1. 🟢 Add an arbitrary amount

<details><summary>Hint</summary>

The same pattern with a parameter.

</details>

<details><summary>Solution</summary>


```sql
CREATE OR ALTER PROCEDURE add_hits @n varchar(20), @d int AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRAN;
    UPDATE counters WITH (UPDLOCK, SERIALIZABLE) SET hits += @d WHERE name = @n;
    IF @@ROWCOUNT = 0 INSERT counters VALUES (@n, @d);
    COMMIT;
END
GO
EXEC add_hits 'a', 5;
EXEC add_hits 'a', 2;
SELECT hits FROM counters WHERE name = 'a';
```

</details>

## 2. 🟡 Replace a value with MERGE

<details><summary>Hint</summary>

`HOLDLOCK` and `OUTPUT $action`.

</details>

<details><summary>Solution</summary>


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('b', 10)) AS s(name, hits) ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits)
OUTPUT $action;
```

</details>

## 3. 🟡 Insert only what is missing

<details><summary>Hint</summary>

Only the `NOT MATCHED` branch.

</details>

<details><summary>Solution</summary>


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('c', 1)) AS s(name, hits) ON t.name = s.name
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits);
SELECT name, hits FROM counters ORDER BY name;
```

</details>
