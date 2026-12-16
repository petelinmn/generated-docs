---
title: "Exercises: multitenant and upgrades"
lang: en
track: oracle
kind: module
doc: exercises
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
status: draft
updated: 2026-12-16
---

# Exercises: multitenant and upgrades

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A new PDB

Create and open a PDB.

<details><summary>Hint</summary>

`FILE_NAME_CONVERT`.

</details>

<details><summary>Solution</summary>

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

</details>

## 2. A clone

Clone a PDB and check the data.

<details><summary>Hint</summary>

`FROM`.

</details>

<details><summary>Solution</summary>

```sql
CREATE PLUGGABLE DATABASE learnclone FROM learnpdb
  FILE_NAME_CONVERT = ('learnpdb', 'learnclone');
ALTER PLUGGABLE DATABASE learnclone OPEN;
ALTER SESSION SET CONTAINER = learnclone;
SELECT COUNT(*) AS rows_in_clone FROM app.t;
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

</details>

## 3. Moving

Unplug a PDB and plug it under another name.

<details><summary>Hint</summary>

`UNPLUG`, `USING`.

</details>

<details><summary>Solution</summary>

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
