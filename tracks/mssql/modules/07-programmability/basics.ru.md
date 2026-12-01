---
title: "Процедуры, функции и триггеры: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Процедуры, функции и триггеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции](../06-transactions/basics.ru.md) · **Время:** ~3 ч

```sql
CREATE TABLE p (id int IDENTITY PRIMARY KEY, name nvarchar(30), price decimal(10,2));
CREATE TABLE audit (id int, old decimal(10,2), new decimal(10,2));
INSERT p VALUES (N'a', 10), (N'b', 20);
```

## Хранимая процедура

Именованный набор инструкций на сервере с параметрами, в том числе выходными (`OUTPUT`).

```sql
CREATE OR ALTER PROCEDURE add_product @name nvarchar(30), @price decimal(10,2), @id int OUTPUT AS
BEGIN
    SET NOCOUNT ON;
    IF @price < 0 THROW 50001, 'Price must be non-negative', 1;
    INSERT p VALUES (@name, @price);
    SET @id = SCOPE_IDENTITY();
END
GO
DECLARE @i int;
EXEC add_product N'c', 5, @i OUTPUT;
SELECT @i;   -- 3
```

`SCOPE_IDENTITY()` возвращает значение, созданное в текущей области, а не триггером.

## Функции

| Вид | Возвращает | Использование |
|---|---|---|
| скалярная | одно значение | `SELECT dbo.f(x)` |
| встроенная табличная (inline TVF) | результат одного `SELECT` | в `FROM`, как представление с параметрами |
| многоинструкционная табличная | таблицу, заполненную кодом | в `FROM`; оптимизатору хуже |

```sql
CREATE FUNCTION dbo.with_tax(@p decimal(10,2)) RETURNS decimal(10,2) AS BEGIN RETURN @p * 1.2 END
GO
CREATE FUNCTION dbo.cheaper(@max decimal(10,2)) RETURNS TABLE
AS RETURN (SELECT id, name, price FROM p WHERE price < @max)
GO
SELECT dbo.with_tax(10);                    -- 12.00
SELECT name FROM dbo.cheaper(15) ORDER BY id;  -- a, c
```

## Ошибки новичка

- ❌ Скалярная функция без схемы `dbo.` при вызове.
- ❌ Забытый `SET NOCOUNT ON`: лишние сообщения о числе строк.
- ❌ Префикс `sp_` у своих процедур: так называются системные.

## Источники

- [CREATE PROCEDURE](https://learn.microsoft.com/sql/t-sql/statements/create-procedure-transact-sql?view=sql-server-ver16)
- [CREATE FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/create-function-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: представления и функции](../../../postgresql/modules/07-views-functions/overview.ru.md)
