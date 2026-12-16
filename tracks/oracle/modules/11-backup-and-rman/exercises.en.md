---
title: "Exercises: backup and RMAN"
lang: en
track: oracle
kind: module
doc: exercises
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
status: draft
updated: 2026-12-16
---

# Exercises: backup and RMAN

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A PDB backup

Back up the PDB with logs and list the result.

<details><summary>Hint</summary>

`PLUS ARCHIVELOG`.

</details>

<details><summary>Solution</summary>

```text
BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;
```

```text
LIST BACKUP SUMMARY;
```

</details>

## 2. Recover

Bring back a lost tablespace.

<details><summary>Hint</summary>

`RESTORE`, `RECOVER`.

</details>

<details><summary>Solution</summary>

```text
RESTORE TABLESPACE FREEPDB1:users;
RECOVER TABLESPACE FREEPDB1:users;
```

</details>

## 3. A schema copy

Export a schema and load it into another.

<details><summary>Hint</summary>

`remap_schema`.

</details>

<details><summary>Solution</summary>

```text
expdp system@//localhost:1521/FREEPDB1 schemas=learn directory=dp_dir dumpfile=learn.dmp logfile=exp.log reuse_dumpfiles=yes
```

```text
impdp system@//localhost:1521/FREEPDB1 directory=dp_dir dumpfile=learn.dmp logfile=imp.log remap_schema=learn:learn_copy
```

</details>
