---
title: "pgAdmin: advanced"
lang: en
track: postgresql
kind: library
doc: advanced
slug: pgadmin
part: 1
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Query plans

The Query Tool has Explain and Explain Analyze: the plan is shown on the Graphical, Analysis and Statistics tabs; Explain Analyze also runs with `Shift+F7`. Explain Analyze **runs** the query: see [EXPLAIN](../../modules/09-performance-explain/overview.en.md).

"Execute script" runs the whole text or the selection, "Execute query" the statement at the cursor. Confusing them can run more than intended.

## Backups

The Backup dialog calls `pg_dump`: Custom, Tar, Plain and Directory formats, choice of sections and objects. The job runs in the background and shows on the Processes tab. In server mode the backup file goes to the user's storage on the pgAdmin server (in the container, `/var/lib/pgadmin/storage/`). The Restore dialog restores such copies, with Clean before restore and Single transaction options. What the options mean: [pg_dump](../pg-dump/overview.en.md).

## Import and export

Import/Export Data supports `csv`, `text` and `binary`: header, delimiter, `NULL` string, column list.

## ERD

The ERD Tool draws a database, schema or table and can generate SQL. Review the generated SQL before running it, especially when adding `DROP TABLE` is on.

## Common mistakes

- ❌ Changing production by clicking, leaving no trace → ✅ [migrations](../../recipes/schema-migrations/overview.en.md).
- ❌ Working as a superuser → ✅ a role with the needed rights.

## Sources

- [Backup Dialog](https://www.pgadmin.org/docs/pgadmin4/latest/backup_dialog.html)
- [Restore Dialog](https://www.pgadmin.org/docs/pgadmin4/latest/restore_dialog.html)
- [Import/Export data](https://www.pgadmin.org/docs/pgadmin4/latest/import_export_data.html)
- [ERD Tool](https://www.pgadmin.org/docs/pgadmin4/latest/erd_tool.html)
