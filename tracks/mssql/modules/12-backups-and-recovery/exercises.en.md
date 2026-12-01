---
title: "Exercises: backups"
lang: en
track: mssql
kind: module
doc: exercises
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: backups

🌐 [Русский](exercises.ru.md) · **English**

> On the learning container only. Start with the table from [basics](basics.en.md) and the `FULL` model.

## 1. 🟢 Back up and verify

<details><summary>Hint</summary>

`BACKUP DATABASE`, then `VERIFYONLY`.

</details>

<details><summary>Solution</summary>

```sql
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/ex.bak' WITH INIT, CHECKSUM;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/ex.bak' WITH CHECKSUM;
```

</details>

## 2. 🟡 Restore alongside

**Task:** restore the backup into database `ex_copy`.

<details><summary>Hint</summary>

`MOVE` for both files; names come from `FILELISTONLY`.

</details>

<details><summary>Solution</summary>

```sql
RESTORE DATABASE ex_copy FROM DISK = '/var/opt/mssql/data/ex.bak'
    WITH MOVE 'lab' TO '/var/opt/mssql/data/ex_copy.mdf',
         MOVE 'lab_log' TO '/var/opt/mssql/data/ex_copy.ldf', REPLACE;
SELECT COUNT(*) FROM ex_copy.dbo.t;
GO
DROP DATABASE ex_copy;
```

</details>

## 3. 🟡 A log backup

<details><summary>Hint</summary>

`BACKUP LOG`.

</details>

<details><summary>Solution</summary>

```sql
BACKUP LOG lab TO DISK = '/var/opt/mssql/data/ex.trn' WITH INIT, CHECKSUM;
SELECT log_reuse_wait_desc FROM sys.databases WHERE name = 'lab';
```

</details>
