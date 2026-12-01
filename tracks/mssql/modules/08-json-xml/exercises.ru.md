---
title: "Упражнения: JSON и XML"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: JSON и XML

🌐 **Русский** · [English](exercises.en.md)

> Таблица `o` из [базовой теории](basics.ru.md).

## 1. 🟢 Сумма из документов

**Задача:** посчитайте общую сумму `total`.

<details><summary>Подсказка</summary>

Не забудьте `CAST`.

</details>

<details><summary>Решение</summary>

```sql
SELECT SUM(CAST(JSON_VALUE(doc, '$.total') AS decimal(10,2))) AS total FROM o;
```

</details>

## 2. 🟡 Из JSON в таблицу

**Задача:** вставьте массив заказов одной инструкцией.

<details><summary>Подсказка</summary>

`OPENJSON ... WITH (... AS JSON)`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE @batch nvarchar(max) = N'[{"customer":"Eve","total":5},{"customer":"Kim","total":8}]';
INSERT o (doc)
SELECT value FROM OPENJSON(@batch);
SELECT COUNT(*) FROM o;
```

Каждый элемент массива приходит в столбце `value`.

</details>

## 3. 🟡 Индекс по свойству

<details><summary>Подсказка</summary>

Вычисляемый столбец.

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE o ADD total_value AS CAST(JSON_VALUE(doc, '$.total') AS decimal(10,2));
GO
CREATE INDEX ix_total ON o (total_value);
GO
SELECT id, total_value FROM o WHERE total_value > 60;
```

</details>

## 4. 🔴 Изменить во всех документах

**Задача:** добавьте свойство `currency` всем заказам.

<details><summary>Подсказка</summary>

`UPDATE` с `JSON_MODIFY`.

</details>

<details><summary>Решение</summary>

```sql
UPDATE o SET doc = JSON_MODIFY(doc, '$.currency', 'EUR');
SELECT TOP (1) doc FROM o ORDER BY id;
```

</details>
