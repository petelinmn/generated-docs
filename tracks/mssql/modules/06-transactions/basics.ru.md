---
title: "Транзакции и блокировки: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Транзакции и блокировки: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [моделирование и DDL](../03-data-modeling-ddl/basics.ru.md) · **Время:** ~3 ч

## Зачем

Транзакция объединяет несколько изменений в одно целое: либо все, либо ни одного (ACID). По умолчанию каждая инструкция — отдельная транзакция (autocommit).

```sql
CREATE TABLE acc (id int PRIMARY KEY, bal int NOT NULL CONSTRAINT ck_bal CHECK (bal >= 0));
INSERT acc VALUES (1, 100), (2, 100);
```

## Главная ловушка: ошибка не отменяет транзакцию

```sql
BEGIN TRAN;
UPDATE acc SET bal = bal - 10 WHERE id = 1;
GO
UPDATE acc SET bal = bal - 500 WHERE id = 2;   -- error 547
GO
SELECT @@TRANCOUNT;                            -- 1: still open
COMMIT;                                        -- the first update is saved: 90 and 100
```

## Правильный шаблон

`SET XACT_ABORT ON` заставляет ошибку выполнения прервать пакет и откатить транзакцию; `TRY/CATCH` даёт обработать её.

```sql
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRAN;
    UPDATE acc SET bal = bal - 10 WHERE id = 1;
    UPDATE acc SET bal = bal - 500 WHERE id = 2;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;   -- XACT_STATE() is -1 here: only rollback is possible
    THROW;
END CATCH;
```

## Блокировки в двух словах

Изменяющая транзакция держит исключительную блокировку (X) до конца. По умолчанию (`READ COMMITTED` на блокировках) читатель **ждёт** писателя. Поэтому транзакции делают короткими.

## Ошибки новичка

- ❌ Открытая транзакция, пока ждём ответа пользователя или HTTP.
- ❌ `COMMIT` без проверки ошибок и без `XACT_ABORT`.
- ❌ Проверить остаток одним запросом, списать другим без блокировки: гонка. ✅ Одна инструкция `UPDATE ... WHERE bal >= @sum` и проверка `@@ROWCOUNT`.

## Связанные материалы

- [PostgreSQL: транзакции](../../../postgresql/modules/06-transactions/overview.ru.md)

## Источники

- [Transactions](https://learn.microsoft.com/sql/t-sql/language-elements/transactions-transact-sql?view=sql-server-ver16)
- [SET XACT_ABORT](https://learn.microsoft.com/sql/t-sql/statements/set-xact-abort-transact-sql?view=sql-server-ver16)
