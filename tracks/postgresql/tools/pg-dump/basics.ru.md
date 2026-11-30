---
title: "pg_dump: базовая теория"
lang: ru
track: postgresql
kind: library
doc: basics
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../../modules/01-postgresql-basics/basics.ru.md) · **Время:** ~1 ч

`pg_dump` выгружает одну базу. Общая картина резервного копирования — в [модуле 12](../../modules/12-backups-and-recovery/basics.ru.md); здесь — приёмы работы с самой утилитой.

## Выгрузка и восстановление

Нужна база `lab` с таблицей `items`, как в [psql](../psql/basics.ru.md).

```bash
export PGUSER=postgres PGDATABASE=lab
pg_dump -f lab.sql           # plain SQL: restore with psql
pg_dump -Fc -f lab.dump      # custom: restore with pg_restore
createdb lab_copy
pg_restore -d lab_copy lab.dump
```

## Ошибки новичка

- ❌ Восстанавливать custom-архив через `psql` → ✅ `pg_restore`.
- ❌ Считать, что в дампе есть роли → ✅ `pg_dumpall --roles-only`.

## Связанные материалы

- [Резервные копии](../../modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
