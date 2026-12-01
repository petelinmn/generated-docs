---
title: "Upsert: минимальное решение"
lang: ru
track: mssql
kind: recipe
doc: basics
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Upsert: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции и блокировки](../../modules/06-transactions/basics.ru.md)

## Задача и наивная ошибка

«Обновить, а если строки нет — вставить». Проверка `IF EXISTS` перед вставкой — гонка: два вызова одновременно не находят строку и оба вставляют. Воспроизведено: ошибка **2627**.


```sql
CREATE TABLE counters (name varchar(20) NOT NULL CONSTRAINT pk_counters PRIMARY KEY, hits int NOT NULL);
```

## Решение


```sql
CREATE OR ALTER PROCEDURE hit @n varchar(20) AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRAN;
    UPDATE counters WITH (UPDLOCK, SERIALIZABLE) SET hits += 1 WHERE name = @n;
    IF @@ROWCOUNT = 0 INSERT counters VALUES (@n, 1);
    COMMIT;
END
```

`SERIALIZABLE` блокирует диапазон ключа даже когда строки нет, поэтому второй вызов ждёт. Проверено двумя одновременными вызовами: счётчик равен 2.

Нужны уникальный ключ или индекс по столбцу поиска.

## Источники

- [Table hints](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: транзакции](../../../postgresql/modules/06-transactions/overview.ru.md)
