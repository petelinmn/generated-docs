---
title: "Exercises: pg_dump"
lang: en
track: postgresql
kind: library
doc: exercises
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Exercises: pg_dump

🌐 [Русский](exercises.ru.md) · **English**

> A `lab` database with an `items` table.

## 1. 🟢 Look at the contents

**Task:** make an archive and list it.

<details><summary>Solution</summary>

```bash
pg_dump -Fc -f lab.dump lab
pg_restore -l lab.dump
```

</details>

## 2. 🟡 Restore by section

**Task:** restore structure, data and indexes in three steps.

<details><summary>Solution</summary>

```bash
createdb staged
pg_restore -d staged --section=pre-data lab.dump
pg_restore -d staged --section=data lab.dump
pg_restore -d staged --section=post-data lab.dump
```

Indexes and constraints are in `post-data` and are built after the load.

</details>

## 3. 🔴 A backup script

**Task:** a script that dumps to a dated file name and checks the archive is readable.

<details><summary>Solution</summary>

```bash
set -eu
f="lab-$(date +%F).dump"
pg_dump -Fc -f "$f" lab
pg_restore -l "$f" > /dev/null
echo "ok $f"
```

Reading the table of contents does not replace a trial restore.

</details>
