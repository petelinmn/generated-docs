---
title: "Упражнения: резервные копии"
lang: ru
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

# Упражнения: резервные копии

🌐 **Русский** · [English](exercises.en.md)

> Только на учебном контейнере. Начните с таблицы из [базовой теории](basics.ru.md) и модели `FULL`.

## 1. 🟢 Копия и проверка

<details><summary>Подсказка</summary>

`BACKUP DATABASE`, затем `VERIFYONLY`.

</details>

<details><summary>Решение</summary>

```sql
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/ex.bak' WITH INIT, CHECKSUM;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/ex.bak' WITH CHECKSUM;
```

</details>

## 2. 🟡 Восстановить рядом

**Задача:** восстановите копию в базу `ex_copy`.

<details><summary>Подсказка</summary>

`MOVE` для обоих файлов; имена — из `FILELISTONLY`.

</details>

<details><summary>Решение</summary>

```sql
RESTORE DATABASE ex_copy FROM DISK = '/var/opt/mssql/data/ex.bak'
    WITH MOVE 'lab' TO '/var/opt/mssql/data/ex_copy.mdf',
         MOVE 'lab_log' TO '/var/opt/mssql/data/ex_copy.ldf', REPLACE;
SELECT COUNT(*) FROM ex_copy.dbo.t;
GO
DROP DATABASE ex_copy;
```

</details>

## 3. 🟡 Копия журнала

<details><summary>Подсказка</summary>

`BACKUP LOG`.

</details>

<details><summary>Решение</summary>

```sql
BACKUP LOG lab TO DISK = '/var/opt/mssql/data/ex.trn' WITH INIT, CHECKSUM;
SELECT log_reuse_wait_desc FROM sys.databases WHERE name = 'lab';
```

</details>
