---
title: "Упражнения: резервное копирование и RMAN"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
status: draft
updated: 2026-12-16
---

# Упражнения: резервное копирование и RMAN

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Копия PDB

Сделайте копию PDB с журналами и выведите список.

<details><summary>Подсказка</summary>

`PLUS ARCHIVELOG`.

</details>

<details><summary>Решение</summary>

```text
BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;
```

```text
LIST BACKUP SUMMARY;
```

</details>

## 2. Восстановить

Верните потерянное табличное пространство.

<details><summary>Подсказка</summary>

`RESTORE`, `RECOVER`.

</details>

<details><summary>Решение</summary>

```text
RESTORE TABLESPACE FREEPDB1:users;
RECOVER TABLESPACE FREEPDB1:users;
```

</details>

## 3. Копия схемы

Выгрузите схему и загрузите в другую.

<details><summary>Подсказка</summary>

`remap_schema`.

</details>

<details><summary>Решение</summary>

```text
expdp system@//localhost:1521/FREEPDB1 schemas=learn directory=dp_dir dumpfile=learn.dmp logfile=exp.log reuse_dumpfiles=yes
```

```text
impdp system@//localhost:1521/FREEPDB1 directory=dp_dir dumpfile=learn.dmp logfile=imp.log remap_schema=learn:learn_copy
```

</details>
