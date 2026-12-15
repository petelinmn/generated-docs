---
title: "Упражнения: сырой SQL"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
status: draft
updated: 2026-12-15
---

# Упражнения: сырой SQL

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Фильтр по остатку

Верните названия товаров с остатком не меньше заданного через `FromSql` с параметром, отсортированные по имени.

<details><summary>Подсказка</summary>

Интерполяция: `{stock}` станет параметром.

</details>

<details><summary>Решение</summary>

```csharp
context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {stock}")
    .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
```

Для `5`: `["C# in Depth", "Cards", "Chess", "Puzzle", "Robot"]`.

</details>

## 2. Отчёт в DTO

Верните число заказов каждого клиента (включая клиентов без заказов) через `SqlQuery` в DTO.

<details><summary>Подсказка</summary>

`LEFT JOIN` и `COUNT(o.Id)`; столбцы называйте как свойства DTO.

</details>

<details><summary>Решение</summary>

```csharp
context.Database.SqlQuery<CustomerOrders>($"""
    SELECT c.Name AS Name, COUNT(o.Id) AS Orders
    FROM Customers c LEFT JOIN Orders o ON o.CustomerId = c.Id
    GROUP BY c.Name ORDER BY c.Name
    """).ToArray();
```

Результат: `Ada 2`, `Grace 1`, `Linus 2`.

</details>

## 3. Пополнение остатков

Одной командой установите остаток для всех товаров с нулевым остатком и верните число строк.

<details><summary>Подсказка</summary>

`ExecuteSql($"UPDATE ... WHERE Stock = 0")`.

</details>

<details><summary>Решение</summary>

```csharp
context.Database.ExecuteSql($"UPDATE Products SET Stock = {amount} WHERE Stock = 0");
```

Результат: `1` (товар `EF Core in Action`).

</details>

## 4. Белый список

Первым по сортировке по столбцу верните название товара, отвергая неизвестные столбцы исключением.

<details><summary>Подсказка</summary>

Проверьте столбец по массиву допустимых значений до построения SQL.

</details>

<details><summary>Решение</summary>

```csharp
string[] allowed = ["Name", "Stock"];
if (!allowed.Contains(column)) throw new ArgumentException("column is not allowed");
context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First().Name;
```

`Stock` → `EF Core in Action`; `"1; --"` → `ArgumentException`.

</details>
