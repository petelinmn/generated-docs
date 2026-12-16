---
title: "Упражнения: multitenant и обновления"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
status: draft
updated: 2026-12-16
---

# Упражнения: multitenant и обновления

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Новая PDB

Создайте и откройте PDB.

<details><summary>Подсказка</summary>

`FILE_NAME_CONVERT`.

</details>

<details><summary>Решение</summary>

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

</details>

## 2. Клон

Клонируйте PDB и проверьте данные.

<details><summary>Подсказка</summary>

`FROM`.

</details>

<details><summary>Решение</summary>

```sql
CREATE PLUGGABLE DATABASE learnclone FROM learnpdb
  FILE_NAME_CONVERT = ('learnpdb', 'learnclone');
ALTER PLUGGABLE DATABASE learnclone OPEN;
ALTER SESSION SET CONTAINER = learnclone;
SELECT COUNT(*) AS rows_in_clone FROM app.t;
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

</details>

## 3. Переезд

Отключите PDB и подключите под другим именем.

<details><summary>Подсказка</summary>

`UNPLUG`, `USING`.

</details>

<details><summary>Решение</summary>

```sql
ALTER PLUGGABLE DATABASE learnclone CLOSE IMMEDIATE;
ALTER PLUGGABLE DATABASE learnclone UNPLUG INTO '/tmp/learnclone.xml';
DROP PLUGGABLE DATABASE learnclone KEEP DATAFILES;
SELECT COUNT(*) AS plugged FROM v$pdbs WHERE name = 'LEARNCLONE';
CREATE PLUGGABLE DATABASE learnmoved USING '/tmp/learnclone.xml' NOCOPY TEMPFILE REUSE;
ALTER PLUGGABLE DATABASE learnmoved OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNMOVED';
```

</details>
