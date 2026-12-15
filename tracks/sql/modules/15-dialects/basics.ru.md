---
title: "Диалекты SQL: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# Диалекты SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** любые базовые модули трека · **Время:** ~2 ч

Единый стандарт SQL (ISO/IEC 9075) существует, но каждая СУБД реализует его частично и добавляет своё. Весь трек использует PostgreSQL; этот модуль сравнивает его с двумя другими СУБД, которые удалось **запустить**: Microsoft SQL Server 2025 (T-SQL) и SQLite 3.50.4. Для обоих сравнений приведён реальный вывод. Для MySQL и Oracle — сводка по документации, помеченная как непроверенная запуском.

Условные обозначения блоков: сначала запрос PostgreSQL, затем SQL Server, затем SQLite. Сообщения SQL Server выполнены с `SET LANGUAGE us_english`, имя сервера в сообщениях заменено на `localhost`. Таблицы в SQL Server — временные (`#t`), в SQLite — в памяти.

## Версии

```sql
SELECT version();
```

```text
                                 version
-------------------------------------------------------------------------
 PostgreSQL 17.5 on x86_64-windows, compiled by msvc-19.43.34808, 64-bit
(1 row)
```

```sql
SELECT @@VERSION AS v;
```

```text
v
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Microsoft SQL Server 2025 (RTM) - 17.0.1000.7 (X64)
	Oct 21 2025 12:05:57
	Copyright (C) 2025 Microsoft Corporation
	Standard Developer Edition (64-bit) on Windows 10 Pro 10.0 <X64> (Build 26300: ) (Hypervisor)

(1 rows affected)
```

```sql
SELECT sqlite_version() AS v;
```

```text
v
------
3.50.4
```

## Постраничный вывод

PostgreSQL и SQLite — `LIMIT ... OFFSET`:

```sql
SELECT g FROM generate_series(1,5) g ORDER BY g LIMIT 2 OFFSET 1;
```

```text
 g
---
 2
 3
(2 rows)
```

```sql
WITH v(n) AS (VALUES (1),(2),(3),(4),(5)) SELECT n FROM v ORDER BY n LIMIT 2 OFFSET 1;
```

```text
n
-
2
3
```

SQL Server не знает `LIMIT`: используется `TOP`:

```sql
SELECT TOP 2 n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n;
```

```text
n
-----------
          1
          2

(2 rows affected)
```

или стандартное `OFFSET ... FETCH` (требует `ORDER BY`):

```sql
SELECT n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
n
-----------
          2
          3

(2 rows affected)
```

`LIMIT` в SQL Server — синтаксическая ошибка, а `OFFSET` без `ORDER BY` тоже:

```sql
SELECT n FROM (VALUES (1),(2),(3)) v(n) ORDER BY n LIMIT 2;
```

```text
Msg 102, Level 15, State 1, Server localhost, Line 1
Incorrect syntax near 'LIMIT'.
```

```sql
SELECT n FROM (VALUES (1),(2),(3)) v(n) OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
Msg 102, Level 15, State 1, Server localhost, Line 1
Incorrect syntax near 'OFFSET'.
Msg 153, Level 15, State 2, Server localhost, Line 1
Invalid usage of the option NEXT in the FETCH statement.
```

Конструкция `FETCH FIRST n ROWS ONLY` из стандарта работает в PostgreSQL ([модуль 02](../02-select/basics.ru.md)) и SQL Server.

## Конкатенация и NULL

В PostgreSQL и SQLite — оператор `||`, в SQL Server — `+`. Результат конкатенации с `NULL` — `NULL`, а функция `concat` (PostgreSQL, SQL Server) пропускает `NULL`:

```sql
SELECT 'a' || 'b' AS c1, 'a' || NULL AS c2, concat('a', NULL, 'b') AS c3;
```

```text
 c1 | c2 | c3
----+----+----
 ab |    | ab
(1 row)
```

```sql
SELECT 'a' + 'b' AS c1, 'a' + CAST(NULL AS varchar(10)) AS c2, CONCAT('a', NULL, 'b') AS c3;
```

```text
c1 c2          c3
-- ----------- --
ab NULL        ab

(1 rows affected)
```

```sql
SELECT 'a' || 'b' AS c1, 'a' || NULL AS c2, 'a' || coalesce(NULL,'') || 'b' AS c3;
```

```text
c1 c2   c3
-- ---- --
ab NULL ab
```

## Деление

Целочисленное деление `7/2` даёт 3 везде; десятичные знаки — при хотя бы одном нецелом операнде:

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
 i |         d          |         d2
---+--------------------+--------------------
 3 | 3.5000000000000000 | 3.5000000000000000
(1 row)
```

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
i           d          d2
----------- ---------- ---------
          3   3.500000  3.500000

(1 rows affected)
```

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
i d   d2
- --- ---
3 3.5 3.5
```

Деление на ноль: PostgreSQL и SQL Server — ошибка, SQLite молча возвращает `NULL`:

```sql
SELECT 1/0;
```

```text
ERROR:  division by zero
```

```sql
SELECT 1/0;
```

```text
Msg 8134, Level 16, State 1, Server localhost, Line 1
Divide by zero error encountered.
```

```sql
SELECT 1/0 AS r;
```

```text
r
----
NULL
```

## Сортировка NULL

В PostgreSQL `NULL` считается **больше** любого значения (в `ORDER BY ... ASC` оказывается последним), в SQL Server и SQLite — **меньше** (первым). Явный `NULLS FIRST`/`NULLS LAST` есть в PostgreSQL и SQLite; в SQL Server его нет.

```sql
SELECT v FROM (VALUES (2),(NULL),(1)) t(v) ORDER BY v;
```

```text
 v
---
 1
 2

(3 rows)
```

```sql
SELECT v FROM (VALUES (2),(NULL),(1)) t(v) ORDER BY v;
```

```text
v
-----------
       NULL
          1
          2

(3 rows affected)
```

```sql
WITH t(v) AS (VALUES (2),(NULL),(1)) SELECT v FROM t ORDER BY v;
```

```text
v
----
NULL
1
2
```

## Регистр и пробелы в сравнениях

Результат `'a' = 'A'` зависит от правил сортировки (collation). Сервер SQL Server с настройками по умолчанию сравнивает без учёта регистра, а также игнорирует хвостовые пробелы; PostgreSQL и SQLite различают регистр и пробелы:

```sql
SELECT 'a' = 'A' AS eq, 'a ' = 'a' AS pad;
```

```text
 eq | pad
----+-----
 f  | f
(1 row)
```

```sql
SELECT CASE WHEN 'a' = 'A' THEN 'true' ELSE 'false' END AS eq, CASE WHEN 'a ' = 'a' THEN 'true' ELSE 'false' END AS pad;
```

```text
eq   pad
---- ----
true true

(1 rows affected)
```

```sql
SELECT 'a' = 'A' AS eq, 'a ' = 'a' AS pad;
```

```text
eq pad
-- ---
0  0
```

> Для SQL Server результат зависит от collation сервера/базы: здесь использован сервер с настройками по умолчанию.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
