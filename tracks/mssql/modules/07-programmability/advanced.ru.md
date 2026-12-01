---
title: "Процедуры, функции и триггеры: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Процедуры, функции и триггеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Обработка ошибок

`THROW` создаёт ошибку (пользовательские номера — от 50000) или в `CATCH` без аргументов повторно бросает исходную. В `CATCH` доступны `ERROR_NUMBER()`, `ERROR_MESSAGE()`, `ERROR_PROCEDURE()`, `ERROR_SEVERITY()`, `ERROR_LINE()`.

```sql
BEGIN TRY
    DECLARE @i int;
    EXEC add_product N'd', -1, @i OUTPUT;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER(), ERROR_MESSAGE(), ERROR_PROCEDURE();  -- 50001, ..., add_product
END CATCH
```

## Табличные параметры

Передать набор значений одним вызовом:

```sql
CREATE TYPE dbo.id_list AS TABLE (id int PRIMARY KEY);
GO
CREATE PROCEDURE get_many @ids dbo.id_list READONLY AS
    SELECT name FROM p WHERE id IN (SELECT id FROM @ids) ORDER BY id;
GO
DECLARE @l dbo.id_list;
INSERT @l VALUES (1), (3);
EXEC get_many @l;    -- a, c
```

## Триггеры

Триггер выполняется **один раз на инструкцию**, а не на строку. Изменённые строки лежат в псевдотаблицах `inserted` и `deleted`; пишите код для множества.

```sql
CREATE TRIGGER trg_price ON p AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT audit
    SELECT i.id, d.price, i.price FROM inserted i JOIN deleted d ON d.id = i.id
    WHERE d.price <> i.price;
END
GO
UPDATE p SET price = price + 1 WHERE id IN (1, 2);
SELECT * FROM audit ORDER BY id;     -- two rows from one statement
```

Триггер входит в транзакцию вызвавшей инструкции: `THROW` внутри отменяет изменение.

## SQL-инъекция в динамическом SQL

Не склеивайте значения со строкой запроса. Передавайте параметры через `sp_executesql`, а имена объектов экранируйте `QUOTENAME`.

```sql
DECLARE @in nvarchar(30) = N'a'' OR 1=1 --';

EXEC sp_executesql N'SELECT name FROM p WHERE name = @n', N'@n nvarchar(30)', @n = @in;   -- no rows

DECLARE @bad nvarchar(max) = N'SELECT COUNT(*) FROM p WHERE name = ''' + @in + '''';
EXEC (@bad);                      -- injected: counts every row

SELECT QUOTENAME('a]b');          -- [a]]b]
```

## Источники

- [THROW](https://learn.microsoft.com/sql/t-sql/language-elements/throw-transact-sql?view=sql-server-ver16)
- [sp_executesql](https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-executesql-transact-sql?view=sql-server-ver16)
- [CREATE TRIGGER](https://learn.microsoft.com/sql/t-sql/statements/create-trigger-transact-sql?view=sql-server-ver16)
- [Table-valued parameters](https://learn.microsoft.com/sql/relational-databases/tables/use-table-valued-parameters-database-engine?view=sql-server-ver16)

## Связанные материалы

- [Безопасность](../13-security/overview.ru.md)
