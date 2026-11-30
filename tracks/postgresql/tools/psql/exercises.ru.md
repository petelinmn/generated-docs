---
title: "Упражнения: psql"
lang: ru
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

# Упражнения: psql

🌐 **Русский** · [English](exercises.en.md)

> Таблица `items` — из [базовой теории](basics.ru.md).

## 1. 🟢 Только число

**Задача:** выведите количество строк без заголовка и рамок.

<details><summary>Решение</summary>

```bash
psql -XtAc "select count(*) from items"
```

</details>

## 2. 🟡 Всё или ничего

**Задача:** вставьте строку `3` и дубликат `1` одной транзакцией и проверьте, что ничего не изменилось.

<details><summary>Решение</summary>

```bash
psql -X -1 -v ON_ERROR_STOP=1 -c "insert into items values (3,'x'); insert into items values (1,'dup')"
psql -XtAc "select count(*) from items"    # 2
```

</details>

## 3. 🔴 ANALYZE для всех таблиц

**Задача:** сгенерируйте и выполните `ANALYZE` для каждой таблицы схемы `public`.

<details><summary>Решение</summary>

```sql
SELECT format('ANALYZE %I.%I', schemaname, tablename) FROM pg_tables WHERE schemaname = 'public' \gexec
```

`%I` защищает от необычных имён.

</details>
