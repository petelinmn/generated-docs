---
title: "Упражнения: процедуры и триггеры"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: процедуры и триггеры

🌐 **Русский** · [English](exercises.en.md)

> Таблицы `p` и `audit` из [базовой теории](basics.ru.md).

## 1. 🟢 Функция скидки

**Задача:** inline TVF, возвращающая товары с ценой после скидки.

<details><summary>Подсказка</summary>

`RETURNS TABLE AS RETURN (...)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE FUNCTION dbo.discounted(@pct int) RETURNS TABLE AS RETURN
    (SELECT id, name, CAST(price * (100 - @pct) / 100 AS decimal(10,2)) AS price FROM p);
GO
SELECT name, price FROM dbo.discounted(10) ORDER BY id;
```

</details>

## 2. 🟡 Процедура изменения цены

**Задача:** процедура меняет цену и бросает ошибку, если товара нет.

<details><summary>Подсказка</summary>

`@@ROWCOUNT` и `THROW`.

</details>

<details><summary>Решение</summary>

```sql
CREATE PROCEDURE set_price @id int, @price decimal(10,2) AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p SET price = @price WHERE id = @id;
    IF @@ROWCOUNT = 0 THROW 50002, 'Product not found', 1;
END
GO
EXEC set_price 1, 11;
BEGIN TRY EXEC set_price 99, 1; END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH
```

</details>

## 3. 🟡 Журнал изменений

**Задача:** триггер, пишущий старую и новую цену только при изменении.

<details><summary>Подсказка</summary>

Соединить `inserted` и `deleted`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TRIGGER trg_audit ON p AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT audit SELECT i.id, d.price, i.price
    FROM inserted i JOIN deleted d ON d.id = i.id
    WHERE d.price <> i.price;
END
GO
UPDATE p SET price = price + 1;
UPDATE p SET name = name;
SELECT id, old, new FROM audit ORDER BY id;
```

</details>
