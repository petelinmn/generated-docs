---
title: "Upsert: minimal solution"
lang: en
track: mssql
kind: recipe
doc: basics
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions and locking](../../modules/06-transactions/basics.en.md)

## The task and the naive mistake

"Update, and insert if the row is missing". Checking `IF EXISTS` before inserting is a race: two calls both find nothing and both insert. Reproduced: error **2627**.


```sql
CREATE TABLE counters (name varchar(20) NOT NULL CONSTRAINT pk_counters PRIMARY KEY, hits int NOT NULL);
```

## The solution


```sql
CREATE OR ALTER PROCEDURE hit @n varchar(20) AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRAN;
    UPDATE counters WITH (UPDLOCK, SERIALIZABLE) SET hits += 1 WHERE name = @n;
    IF @@ROWCOUNT = 0 INSERT counters VALUES (@n, 1);
    COMMIT;
END
```

`SERIALIZABLE` locks the key range even when the row is absent, so the second call waits. Checked with two simultaneous calls: the counter is 2.

A unique key or index on the searched column is required.

## Sources

- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)

## Related materials

- [PostgreSQL: transactions](../../../postgresql/modules/06-transactions/overview.en.md)
