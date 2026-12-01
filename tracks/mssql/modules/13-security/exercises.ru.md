---
title: "Упражнения: безопасность"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: безопасность

🌐 **Русский** · [English](exercises.en.md)

> Начните с таблицы `sales.orders` из [базовой теории](basics.ru.md). После упражнений удалите учебный логин: `DROP LOGIN`.

## 1. 🟢 Роль только на чтение

**Задача:** пользователь без логина, читающий схему `sales`.

<details><summary>Подсказка</summary>

`CREATE USER ... WITHOUT LOGIN`.

</details>

<details><summary>Решение</summary>

```sql
CREATE USER auditor WITHOUT LOGIN;
CREATE ROLE auditors;
GRANT SELECT ON SCHEMA::sales TO auditors;
ALTER ROLE auditors ADD MEMBER auditor;
EXECUTE AS USER = 'auditor';
SELECT COUNT(*) FROM sales.orders;
REVERT;
```

</details>

## 2. 🟡 Узкое действие

**Задача:** разрешите удалить заказ по `id`, не давая `DELETE` на таблицу.

<details><summary>Подсказка</summary>

Цепочка владения.

</details>

<details><summary>Решение</summary>

```sql
CREATE PROCEDURE sales.delete_order @id int AS DELETE FROM sales.orders WHERE id = @id;
GO
CREATE USER clerk WITHOUT LOGIN;
GRANT EXECUTE ON sales.delete_order TO clerk;
EXECUTE AS USER = 'clerk';
EXEC sales.delete_order 2;
REVERT;
SELECT COUNT(*) FROM sales.orders;
```

</details>

## 3. 🟡 Скрыть столбец

<details><summary>Подсказка</summary>

`DENY` на столбец.

</details>

<details><summary>Решение</summary>

```sql
CREATE USER support WITHOUT LOGIN;
GRANT SELECT ON sales.orders TO support;
DENY SELECT ON sales.orders (card) TO support;
EXECUTE AS USER = 'support';
SELECT id, tenant FROM sales.orders;
REVERT;
```

</details>
