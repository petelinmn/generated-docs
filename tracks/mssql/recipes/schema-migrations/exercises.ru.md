---
title: "Упражнения: миграции"
lang: ru
track: mssql
kind: recipe
doc: exercises
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: миграции

🌐 **Русский** · [English](exercises.en.md)

> Таблица `schema_version` из [минимального решения](basics.ru.md).

## 1. 🟢 Миграция 1

**Задача:** создайте таблицу `products` идемпотентно.

<details><summary>Подсказка</summary>

Проверка версии внутри транзакции.

</details>

<details><summary>Решение</summary>


```sql
SET XACT_ABORT ON;
BEGIN TRAN;
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
IF NOT EXISTS (SELECT 1 FROM schema_version WHERE version = 1)
BEGIN
    CREATE TABLE products (id int IDENTITY PRIMARY KEY, name nvarchar(100) NOT NULL);
    INSERT schema_version (version) VALUES (1);
END
COMMIT;
SELECT version FROM schema_version;
```

</details>

## 2. 🟡 Обязательный столбец

**Задача:** добавьте `NOT NULL` столбец `sku` с именованным default.

<details><summary>Подсказка</summary>

Имя ограничения пригодится для удаления.

</details>

<details><summary>Решение</summary>


```sql
CREATE TABLE items (id int);
GO
ALTER TABLE items ADD sku varchar(20) NOT NULL CONSTRAINT df_items_sku DEFAULT '';
GO
SELECT COL_LENGTH('items', 'sku');
```

</details>

## 3. 🟡 Откат DDL

**Задача:** убедитесь, что таблица исчезает после `ROLLBACK`.

<details><summary>Подсказка</summary>

`OBJECT_ID`.

</details>

<details><summary>Решение</summary>


```sql
BEGIN TRAN;
CREATE TABLE temp_check (i int);
ROLLBACK;
SELECT OBJECT_ID('temp_check');
```

</details>
