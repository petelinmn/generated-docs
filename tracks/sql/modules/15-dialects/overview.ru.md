---
title: "Диалекты SQL"
lang: ru
track: sql
kind: module
doc: overview
slug: 15-dialects
part: 3
levels: [1, 2, 3, 4]
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# Диалекты SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стандарт SQL покрывает ядро языка, но постраничный вывод, конкатенация, порядок `NULL`, регистр сравнений, типизация, upsert и даты у PostgreSQL, SQL Server и SQLite различаются. Эти различия — источник «работает на моей СУБД» ошибок. Модуль сравнивает три реально запущенные СУБД и даёт сводку по MySQL и Oracle.

## Ключевые идеи

- `LIMIT` — PostgreSQL/SQLite, `TOP` и `OFFSET ... FETCH` — SQL Server, `FETCH FIRST` — стандарт.
- Конкатенация: `||` против `+`; с `NULL` — `NULL`, кроме функции `concat`.
- `NULL` в сортировке: последний в PostgreSQL, первый в SQL Server и SQLite.
- Регистр и пробелы в `=` зависят от collation: SQL Server по умолчанию — без регистра.
- SQLite — динамическая типизация; `1/0` даёт `NULL`.
- Upsert: `ON CONFLICT` (PostgreSQL, SQLite) против `MERGE` (SQL Server).
- Переносимость — стандартные конструкции, явные правила и изоляция диалекта в одном слое.

## Минимальный пример

```text
PostgreSQL: SELECT g FROM generate_series(1,5) g ORDER BY g LIMIT 2 OFFSET 1;
SQL Server: SELECT n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
SQLite:     WITH v(n) AS (VALUES (1),(2),(3),(4),(5)) SELECT n FROM v ORDER BY n LIMIT 2 OFFSET 1;
-- the same two rows: 2 and 3
```

## Когда применять, а когда нет

- ✅ Перед миграцией между СУБД или при поддержке нескольких СУБД.
- ✅ Когда приложение использует SQL напрямую, без ORM.
- ❌ Писать «универсальный» SQL ценой отказа от возможностей своей СУБД без нужды.
- ❌ Тестировать на SQLite код, работающий в production на PostgreSQL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | постраничный вывод, конкатенация, деление, сортировка `NULL`, регистр |
| [2. Продвинутая](advanced.ru.md) | булев тип, `GROUP BY`, агрегация строк, типизация, upsert, даты, `FULL JOIN` |
| [3. Экспертная](expert.ru.md) | DDL в транзакции, кавычки, MySQL/Oracle, переносимый SQL |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: продвинутые запросы](../14-advanced-queries/overview.ru.md)
- [Следующий модуль: SQL в приложениях](../16-sql-in-applications/overview.ru.md)
- [Операции над множествами и условные выражения](../09-set-operations-and-conditionals/overview.ru.md)
- [SQL Server (трек MSSQL)](../../../mssql/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Oracle: таблицы и типы данных](../../../oracle/modules/02-tables-and-data-types/overview.ru.md)
