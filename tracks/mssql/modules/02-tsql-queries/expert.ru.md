---
title: "Запросы T-SQL: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Запросы T-SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Логический порядок обработки: `FROM` → `WHERE` → `GROUP BY` → `HAVING` → `SELECT` → `DISTINCT` → `ORDER BY` → `TOP`/`OFFSET`. Физически оптимизатор выбирает другой порядок, сохраняя результат.

## Справочник

| Конструкция | Назначение |
|---|---|
| `TOP (n) [PERCENT] [WITH TIES]` | ограничение |
| `OFFSET m ROWS FETCH NEXT n ROWS ONLY` | пагинация |
| `DISTINCT` | уникальные строки |
| `GROUP BY ROLLUP / CUBE / GROUPING SETS` | подытоги |
| `OVER (PARTITION BY ... ORDER BY ... ROWS/RANGE ...)` | окна |
| `ROW_NUMBER`, `RANK`, `DENSE_RANK`, `NTILE`, `LAG`, `LEAD`, `FIRST_VALUE` | оконные функции |
| `CASE`, `IIF`, `CHOOSE` | условные выражения |
| `COALESCE`, `ISNULL`, `NULLIF` | работа с `NULL` |
| `CONCAT`, `CONCAT_WS`, `STRING_AGG`, `STRING_SPLIT`, `TRIM` | строки |
| `CAST`, `CONVERT`, `TRY_CAST`, `TRY_CONVERT` | преобразования |
| `EXISTS`, `IN`, `ANY`, `ALL` | подзапросы |
| `CROSS APPLY`, `OUTER APPLY` | подзапрос на каждую строку |
| `PIVOT`, `UNPIVOT` | поворот |

Рамка окна по умолчанию при `ORDER BY` — `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`: строки с равным ключом считаются вместе.

## Подытоги

```sql
SELECT status, SUM(total) AS t FROM orders GROUP BY ROLLUP (status) ORDER BY status;
```

```text
status    t
NULL      190.00
canceled  70.00
new       40.00
paid      80.00
```

Строка с `NULL` — общий итог; отличить его от настоящего `NULL` помогает `GROUPING(status)`.

## Подвохи

### ISNULL обрезает, COALESCE нет

```sql
SELECT ISNULL(CAST(NULL AS varchar(2)), 'long text') AS isnull_result,
       COALESCE(CAST(NULL AS varchar(2)), 'long text') AS coalesce_result;
```

```text
isnull_result  coalesce_result
lo             long text
```

`ISNULL` берёт тип первого аргумента.

### Плюс и CONCAT

```sql
SELECT 'a' + NULL AS plus_result, CONCAT('a', NULL, 'b') AS concat_result;
SELECT 5 / 2 AS int_division, 5 / 2.0 AS decimal_division;
```

```text
plus_result  concat_result
NULL         ab

int_division  decimal_division
2             2.500000
```

### Псевдоним в WHERE

```sql
SELECT total * 2 AS dbl FROM orders WHERE dbl > 50;
```

```text
Msg 207, Level 16, State 1
Invalid column name 'dbl'.
```

## Компромиссы и альтернативы

CTE улучшает читаемость, но это не материализация: при нескольких обращениях выражение может выполняться повторно — тогда выбирают временную таблицу.

## Вопросы с собеседований

**1. Чем `WHERE` отличается от `HAVING`?**

<details><summary>Ответ</summary>

Фильтр строк до группировки против фильтра групп.

</details>

**2. `RANK` против `DENSE_RANK`?**

<details><summary>Ответ</summary>

После равных `RANK` пропускает номера, `DENSE_RANK` нет.

</details>

**3. Почему `NOT IN` вернул пусто?**

<details><summary>Ответ</summary>

В списке есть `NULL`.

</details>

**4. `ISNULL` против `COALESCE`?**

<details><summary>Ответ</summary>

`COALESCE` стандартный, принимает много аргументов и выбирает тип по приоритету; `ISNULL` берёт тип первого.

</details>

**5. Чем плох `OFFSET` на дальних страницах?**

<details><summary>Ответ</summary>

Пропущенные строки всё равно читаются.

</details>

**6. Что такое `CROSS APPLY`?**

<details><summary>Ответ</summary>

Выполняет табличное выражение для каждой строки слева.

</details>

**7. Подвох: гарантирует ли CTE однократное вычисление?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

- `TOP (n) ... ORDER BY`; `OFFSET ... FETCH`.
- Окна: `OVER (PARTITION BY ... ORDER BY ...)`.
- `NOT EXISTS` вместо `NOT IN` с `NULL`.

## Связанные материалы

- [Моделирование и DDL](../03-data-modeling-ddl/overview.ru.md)

## Источники

- [SELECT: logical processing order](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql?view=sql-server-ver16)
- [GROUP BY](https://learn.microsoft.com/sql/t-sql/queries/select-group-by-transact-sql?view=sql-server-ver16)
- [ISNULL](https://learn.microsoft.com/sql/t-sql/functions/isnull-transact-sql?view=sql-server-ver16)
