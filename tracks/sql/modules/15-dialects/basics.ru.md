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
updated: 2026-12-24
---

# Диалекты SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** любые базовые модули трека · **Время:** ~2 ч

## О чём этот модуль

Весь трек написан на PostgreSQL, но на работе встречаются и другие СУБД, и приложение нередко сначала пишут на SQLite, а потом переносят. К концу модуля читатель умеет:

- отличать стандарт SQL от диалекта и находить в запросе непереносимые места;
- переводить пагинацию, склейку строк, `NULL`-порядок и деление между PostgreSQL, SQL Server и SQLite;
- избегать ловушек, из-за которых одинаковый запрос даёт разный результат.

## Модель: язык и говоры

**Стандарт SQL** (ISO/IEC 9075) — как литературный язык, а **диалект** (dialect) — как говор: ядро общее (`SELECT`, `JOIN`, `GROUP BY`), но каждая СУБД реализует стандарт частично и добавляет свои возможности. Различия делятся на три типа: **синтаксис** (`LIMIT` или `TOP`), **семантика** (как сравниваются строки и где в сортировке стоит `NULL`) и **типы и функции** (булев тип, работа с датами). Первые различия обычно сразу видны по ошибке, вторые тихо меняют результат.

```mermaid
flowchart TB
  S["SQL standard (shared core)"] --> P["PostgreSQL"]
  S --> M["SQL Server (T-SQL)"]
  S --> L["SQLite"]
  S --> O["MySQL / Oracle"]
```

## Подготовка

Сравнение идёт между PostgreSQL 17 (основная СУБД трека), Microsoft SQL Server 2025 и SQLite 3.50.4. Для PostgreSQL и SQLite приведены реальные результаты запусков; SQLite запускается из Python (`import sqlite3`, база в памяти). Таблицы SQL Server в разделах временные (`#t`), имя сервера в сообщениях заменено на `localhost`. Для MySQL и Oracle даётся только сводка по документации, помеченная как не проверенная запуском.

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

## Сценарий: одна задача на двух диалектах

Склад с автоматическими номерами, обновлением при конфликте, проверкой типов, склейкой строк и арифметикой месяцев. Задача решена в PostgreSQL 17 (`psql`) и SQLite 3.50.4; результаты SQLite выводит скрипт на Python (модуль `sqlite3`) в виде «столбцы|значения».

### PostgreSQL

```text
-- 1. Auto-numbered keys and upsert
CREATE TABLE stock (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, item text UNIQUE NOT NULL, qty int NOT NULL);
CREATE TABLE
INSERT INTO stock (item, qty) VALUES ('pen', 10), ('book', 5);
INSERT 0 2
INSERT INTO stock (item, qty) VALUES ('pen', 3) ON CONFLICT (item) DO UPDATE SET qty = stock.qty + EXCLUDED.qty;
INSERT 0 1
SELECT id, item, qty FROM stock ORDER BY id;
 id | item | qty 
----+------+-----
  1 | pen  |  13
  2 | book |   5
(2 rows)

-- 2. A strict type check
INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
ERROR:  invalid input syntax for type integer: "many"
LINE 1: INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
                                                      ^
-- 3. String aggregation
SELECT string_agg(item, ', ' ORDER BY item) AS items FROM stock;
   items   
-----------
 book, pen
(1 row)

-- 4. Month arithmetic at the end of a month
SELECT DATE '2026-01-31' + INTERVAL '1 month' AS next_month, DATE '2026-01-31' + 7 AS plus_week;
     next_month      | plus_week  
---------------------+------------
 2026-02-28 00:00:00 | 2026-02-07
(1 row)
```

### SQLite

```text
sqlite> CREATE TABLE stock (id INTEGER PRIMARY KEY AUTOINCREMENT, item TEXT UNIQUE NOT NULL, qty INTEGER NOT NULL);
sqlite> INSERT INTO stock (item, qty) VALUES ('pen', 10), ('book', 5);
sqlite> INSERT INTO stock (item, qty) VALUES ('pen', 3) ON CONFLICT (item) DO UPDATE SET qty = qty + excluded.qty;
sqlite> SELECT id, item, qty FROM stock ORDER BY id;
id|item|qty
1|pen|13
2|book|5
sqlite> INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
sqlite> SELECT id, item, qty, typeof(qty) AS t FROM stock WHERE item = 'lamp';
id|item|qty|t
4|lamp|many|text
sqlite> SELECT group_concat(item, ', ') AS items FROM (SELECT item FROM stock ORDER BY item);
items
book, lamp, pen
sqlite> SELECT date('2026-01-31', '+1 month') AS next_month, date('2026-01-31', '+7 days') AS plus_week;
next_month|plus_week
2026-03-03|2026-02-07
```

### Разбор

- Ключи и upsert: PostgreSQL использует `GENERATED ALWAYS AS IDENTITY` и `ON CONFLICT ... DO UPDATE SET qty = stock.qty + EXCLUDED.qty`; SQLite — `INTEGER PRIMARY KEY AUTOINCREMENT` и `qty = qty + excluded.qty`. Результат одинаков: у `pen` стало 13. В SQLite у `lamp` номер 4, а не 3: попытка вставки `pen` израсходовала значение 3.
- Типы: PostgreSQL отклонил `'many'` для столбца `integer`. SQLite принял строку в столбец `INTEGER` и сохранил её как `text`: это следствие «гибкой» типизации SQLite (аффинность типов), строгие таблицы включаются отдельно (`STRICT`).
- Склейка строк: `string_agg(item, ', ' ORDER BY item)` в PostgreSQL и `group_concat(item, ', ')` в SQLite; порядок в SQLite задан подзапросом с `ORDER BY`, но стандарт его не гарантирует. Так как в SQLite уже есть `lamp`, список длиннее.
- Месяцы: `31 января + 1 месяц` PostgreSQL округляет до последнего дня февраля (`2026-02-28`), а SQLite нормализует несуществующую дату `2026-02-31` в `2026-03-03`. Одинаковые на вид выражения дают разные даты.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| приложение работает с одной СУБД | её диалект и расширения целиком | принудительная «переносимость» |
| нужна смена СУБД в будущем | стандартные конструкции, ORM, тесты на целевой СУБД | десятки нестандартных функций в SQL |
| прототип, тесты без сервера | SQLite | SQLite в тестах как замена PostgreSQL: поведение разное |
| пагинация | `FETCH FIRST n ROWS ONLY` (стандарт) | `LIMIT` или `TOP`, если нужна переносимость |
| склейка с `NULL` | `concat` или `coalesce` | `||` / `+` без защиты от `NULL` |
| сортировка с `NULL` | явное `NULLS FIRST/LAST` (PostgreSQL, SQLite) | расчёт на порядок по умолчанию |
| строгость типов | PostgreSQL или SQLite `STRICT` | обычные таблицы SQLite |

Сравнение с аналогами: Таблица основных различий (PostgreSQL, SQL Server, SQLite проверены запуском в разделах и сценарии; MySQL и Oracle — по документации):

| Возможность | PostgreSQL | SQL Server | SQLite | MySQL / Oracle |
|---|---|---|---|---|
| первые N строк | `LIMIT`, `FETCH FIRST` | `TOP`, `OFFSET … FETCH` | `LIMIT` | MySQL: `LIMIT`; Oracle: `FETCH FIRST` ⚠️ |
| склейка строк | `\|\|`, `concat` | `+`, `CONCAT` | `\|\|` | MySQL: `CONCAT`; Oracle: `\|\|` ⚠️ |
| `NULL` в `ORDER BY ASC` | в конце | в начале | в начале | MySQL: в начале; Oracle: в конце ⚠️ |
| `1/0` | ошибка | ошибка | `NULL` | MySQL: `NULL` ⚠️ |
| регистр в `=` | различает | не различает по умолчанию | различает | MySQL: не различает по умолчанию ⚠️ |

> ⚠️ Проверить: ячейки для MySQL и Oracle записаны по документации и не проверены запуском.

Подробнее об отдельных СУБД — в треках [PostgreSQL](../../../postgresql/overview.ru.md), [SQL Server](../../../mssql/overview.ru.md) и [Oracle](../../../oracle/overview.ru.md). Диалект запросов к документным базам совсем иной, см. [MongoDB](../../../mongodb/overview.ru.md).

## Попробуйте сами

1. Как получить первые 5 строк в SQL Server и в PostgreSQL?
2. Почему `'a' || NULL` в PostgreSQL даёт `NULL`, а `concat('a', NULL)` — `a`?
3. К чему приведёт замена PostgreSQL на SQLite в тестах приложения?

<details>
<summary>Ответы</summary>

1. SQL Server: `SELECT TOP 5 ...` или `OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY` (нужен `ORDER BY`); PostgreSQL: `LIMIT 5` или `FETCH FIRST 5 ROWS ONLY` (раздел «Пагинация»).
2. Оператор `||` при любом `NULL`-операнде возвращает `NULL`, а функция `concat` пропускает `NULL` (раздел «Склейка и NULL»).
3. Поведение расходится: SQLite хранит строку в столбце `INTEGER` без ошибки и по-другому считает месяцы; тесты могут проходить там, где PostgreSQL отклонит данные (сценарий).

</details>

## Итоги

- Ядро SQL общее, различия — в синтаксисе, семантике и типах.
- `LIMIT`, `TOP` и `FETCH FIRST` решают одну задачу; из них переносим только стандартный `FETCH FIRST`.
- Одинаковые на вид запросы расходятся по `NULL`: склейка, порядок сортировки, деление на ноль.
- SQLite по умолчанию мягко типизирован, PostgreSQL — строго.
- Тестировать нужно на той СУБД, которая работает в проде.

**Дальше:** остаётся вопрос, как всё это вызывается из программы: подключение, параметры и защита от инъекций — в [модуле 16](../16-sql-in-applications/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
