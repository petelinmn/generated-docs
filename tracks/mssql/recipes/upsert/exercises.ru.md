---
title: "Упражнения: upsert"
lang: ru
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

# Упражнения: upsert

🌐 **Русский** · [English](exercises.en.md)

> Таблица `counters` из [минимального решения](basics.ru.md).

## 1. 🟢 Прибавить произвольное число

<details><summary>Подсказка</summary>

Тот же шаблон с параметром.

</details>

<details><summary>Решение</summary>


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

## 2. 🟡 Заменить значение через MERGE

<details><summary>Подсказка</summary>

`HOLDLOCK` и `OUTPUT $action`.

</details>

<details><summary>Решение</summary>


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('b', 10)) AS s(name, hits) ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits)
OUTPUT $action;
```

</details>

## 3. 🟡 Вставить только отсутствующее

<details><summary>Подсказка</summary>

Только ветвь `NOT MATCHED`.

</details>

<details><summary>Решение</summary>


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('c', 1)) AS s(name, hits) ON t.name = s.name
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits);
SELECT name, hits FROM counters ORDER BY name;
```

</details>
