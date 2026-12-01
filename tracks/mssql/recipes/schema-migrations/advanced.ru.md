---
title: "Миграции схемы: для production"
lang: ru
track: mssql
kind: recipe
doc: advanced
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Миграции схемы: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Расширить, перевести, сузить

Чтобы старая и новая версии приложения работали одновременно:

1. **Расширить:** добавить новое (столбец, таблицу), не ломая старое.
2. **Перевести:** приложение пишет в оба места; данные переносятся порциями.
3. **Сузить:** убрать старое, когда никто им не пользуется.

## Два подвоха DDL

Новый столбец нельзя использовать в том же пакете: пакет компилируется целиком. Разделяйте `GO`.


```sql
CREATE TABLE jobs (id int);
INSERT jobs VALUES (1);
GO
ALTER TABLE jobs ADD priority int NOT NULL CONSTRAINT df_prio DEFAULT 0;
GO
SELECT COUNT(*) FROM jobs WHERE priority = 0;   -- 1
```

Столбец с ограничением по умолчанию нельзя удалить, пока оно есть (ошибки 5074, 4922):


```sql
ALTER TABLE jobs DROP CONSTRAINT df_prio;
ALTER TABLE jobs DROP COLUMN priority;
```

Именуйте ограничения сами, иначе в скрипте придётся искать сгенерированное имя.

## Заполнение порциями


```sql
DECLARE @rows int = 1;
WHILE @rows > 0
BEGIN
    UPDATE TOP (1000) jobs SET id = id WHERE id < 0;   -- the condition selects rows not yet migrated
    SET @rows = @@ROWCOUNT;
END
```

## Источники

- [ALTER TABLE](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Блокировки](../../modules/06-transactions/overview.ru.md)
