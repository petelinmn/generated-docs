---
title: "SQL"
lang: ru
track: sql
kind: track
doc: overview
slug: sql
tags: [sql, relational, query, joins, window-functions]
versions: "SQL:2023, PostgreSQL 17"
default_level: 4
status: draft
updated: 2026-12-15
---

# SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

SQL — декларативный язык запросов к реляционным базам: вы описываете, какие данные нужны, а СУБД сама выбирает, как их получить. Общий трек даёт то, что одинаково для всех СУБД: модель данных, соединения, агрегацию, оконные функции, индексы, транзакции и проектирование схемы. Примеры идут на PostgreSQL, а различия с другими СУБД собраны в отдельном модуле.

**Пререквизиты:** нет; полезно уметь запускать контейнер ([Docker](../docker/overview.ru.md)).

## Окружение

| Что | Инструмент |
|---|---|
| СУБД для примеров | PostgreSQL 17 в контейнере `postgres:17-alpine` |
| Клиент | `psql` или любой клиент с поддержкой PostgreSQL |
| Код модуля | уровни 1–4 без `code/`; SQL внутри документов |

## Дорожная карта

Прогресс изучения — в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без кода), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Реляционная модель](modules/01-relational-model/overview.ru.md) — таблицы, ключи, `NULL` и трёхзначная логика, нормализация вкратце
- [02 · SELECT](modules/02-select/overview.ru.md) — выборка, фильтрация, сортировка, пагинация, выражения
- [03 · Соединения](modules/03-joins/overview.ru.md) — inner, outer, cross, self join, semi- и anti-join, типичные ошибки
- [04 · Агрегация](modules/04-aggregation/overview.ru.md) — `GROUP BY`, `HAVING`, `FILTER`, `DISTINCT`, `GROUPING SETS`
- [05 · Изменение данных](modules/05-data-modification/overview.ru.md) — `INSERT`, `UPDATE`, `DELETE`, `MERGE`, `RETURNING`, upsert
- [06 · Схема и ограничения](modules/06-ddl-and-constraints/overview.ru.md) — типы данных, `CREATE` и `ALTER`, первичные и внешние ключи, `UNIQUE`, `CHECK`

### Часть 2. Продвинутые темы

- [07 · Подзапросы и CTE](modules/07-subqueries-and-cte/overview.ru.md) — коррелированные подзапросы, `EXISTS`, `WITH`, рекурсивные CTE
- [08 · Оконные функции](modules/08-window-functions/overview.ru.md) — `OVER`, `PARTITION BY`, ранжирование, фреймы, `LAG` и `LEAD`
- [09 · Множества и условные выражения](modules/09-set-operations-and-conditionals/overview.ru.md) — `UNION`, `INTERSECT`, `EXCEPT`, `CASE`, `COALESCE`, `LATERAL`
- [10 · Индексы](modules/10-indexes/overview.ru.md) — B-tree, составные, покрывающие, частичные; когда не помогают
- [11 · Планы запросов](modules/11-query-plans/overview.ru.md) — `EXPLAIN`, стоимость, статистика, приёмы оптимизации
- [12 · Транзакции и изоляция](modules/12-transactions-and-isolation/overview.ru.md) — ACID, аномалии, уровни изоляции, блокировки

### Часть 3. Темы для опытных

- [13 · Проектирование схемы](modules/13-schema-design/overview.ru.md) — нормальные формы, денормализация, иерархии и временные данные
- [14 · Сложные запросы](modules/14-advanced-queries/overview.ru.md) — gaps and islands, top-N в группе, pivot, графы
- [15 · Диалекты](modules/15-dialects/overview.ru.md) — различия PostgreSQL, SQL Server, MySQL и SQLite, переносимый SQL
- [16 · SQL в приложениях](modules/16-sql-in-applications/overview.ru.md) — параметры, ORM против SQL, миграции, N+1, безопасность

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [PostgreSQL](../postgresql/overview.ru.md) — сервер и его возможности
- [Oracle Database](../oracle/overview.ru.md) — сервер Oracle
- [PL/SQL](../plsql/overview.ru.md) — процедурный язык Oracle
- [Microsoft SQL Server](../mssql/overview.ru.md) — T-SQL
- [ClickHouse](../clickhouse/overview.ru.md) — SQL для аналитики
- [Устройство баз данных](../databases-internals/overview.ru.md) — как СУБД выполняет запросы
- [Entity Framework Core](../entity-framework-core/overview.ru.md) — ORM поверх SQL
- [Безопасность приложений](../application-security/overview.ru.md) — SQL-инъекции
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [MongoDB](../mongodb/overview.ru.md)

## Источники

- [PostgreSQL documentation: SQL language](https://www.postgresql.org/docs/current/sql.html)
- [PostgreSQL documentation: Performance tips](https://www.postgresql.org/docs/current/performance-tips.html)
