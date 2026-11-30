---
title: "Exercises: psql"
lang: en
track: postgresql
kind: library
doc: exercises
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Exercises: psql

🌐 [Русский](exercises.ru.md) · **English**

> The `items` table is from [basics](basics.en.md).

## 1. 🟢 Just the number

**Task:** print the row count without header or borders.

<details><summary>Solution</summary>

```bash
psql -XtAc "select count(*) from items"
```

</details>

## 2. 🟡 All or nothing

**Task:** insert row `3` and a duplicate `1` in one transaction and check nothing changed.

<details><summary>Solution</summary>

```bash
psql -X -1 -v ON_ERROR_STOP=1 -c "insert into items values (3,'x'); insert into items values (1,'dup')"
psql -XtAc "select count(*) from items"    # 2
```

</details>

## 3. 🔴 ANALYZE every table

**Task:** generate and run `ANALYZE` for every table of the `public` schema.

<details><summary>Solution</summary>

```sql
SELECT format('ANALYZE %I.%I', schemaname, tablename) FROM pg_tables WHERE schemaname = 'public' \gexec
```

`%I` protects against unusual names.

</details>
