---
title: "Upsert: production-ready"
lang: en
track: mssql
kind: recipe
doc: advanced
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## MERGE

`MERGE` combines update and insert but does not by itself prevent the race: add `HOLDLOCK`.


```sql
MERGE counters WITH (HOLDLOCK) AS t
USING (VALUES ('a', 1)) AS s(name, hits) ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = t.hits + s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits)
OUTPUT $action, inserted.hits;
```

`$action` says what happened.

## A batch of rows

The `MERGE` source must be unique by key: duplicates in the source violate the key on insert (2627). Aggregate first:


```sql
DECLARE @in TABLE (name varchar(20), hits int);
INSERT @in VALUES ('z', 1), ('z', 1);

MERGE counters WITH (HOLDLOCK) AS t
USING (SELECT name, SUM(hits) AS hits FROM @in GROUP BY name) AS s ON t.name = s.name
WHEN MATCHED THEN UPDATE SET hits = t.hits + s.hits
WHEN NOT MATCHED THEN INSERT (name, hits) VALUES (s.name, s.hits);
```

## Retries

Range locking can lead to deadlocks: retry the call after 1205.

## Sources

- [MERGE](https://learn.microsoft.com/sql/t-sql/statements/merge-transact-sql?view=sql-server-ver16)

## Related materials

- [Programmability](../../modules/07-programmability/overview.en.md)
