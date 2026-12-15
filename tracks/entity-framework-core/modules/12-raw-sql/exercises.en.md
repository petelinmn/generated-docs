---
title: "Exercises: raw SQL"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
status: draft
updated: 2026-12-15
---

# Exercises: raw SQL

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. A stock filter

Return the names of products with at least a given stock through `FromSql` with a parameter, sorted by name.

<details><summary>Hint</summary>

Interpolation: `{stock}` becomes a parameter.

</details>

<details><summary>Solution</summary>

```csharp
context.Products.FromSql($"SELECT * FROM Products WHERE Stock >= {stock}")
    .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
```

For `5`: `["C# in Depth", "Cards", "Chess", "Puzzle", "Robot"]`.

</details>

## 2. A report into a DTO

Return each customer's number of orders (including customers without orders) through `SqlQuery` into a DTO.

<details><summary>Hint</summary>

`LEFT JOIN` and `COUNT(o.Id)`; name columns like the DTO properties.

</details>

<details><summary>Solution</summary>

```csharp
context.Database.SqlQuery<CustomerOrders>($"""
    SELECT c.Name AS Name, COUNT(o.Id) AS Orders
    FROM Customers c LEFT JOIN Orders o ON o.CustomerId = c.Id
    GROUP BY c.Name ORDER BY c.Name
    """).ToArray();
```

Result: `Ada 2`, `Grace 1`, `Linus 2`.

</details>

## 3. Restocking

Set the stock of all products with zero stock in one command and return the row count.

<details><summary>Hint</summary>

`ExecuteSql($"UPDATE ... WHERE Stock = 0")`.

</details>

<details><summary>Solution</summary>

```csharp
context.Database.ExecuteSql($"UPDATE Products SET Stock = {amount} WHERE Stock = 0");
```

Result: `1` (the product `EF Core in Action`).

</details>

## 4. A whitelist

Return the name of the first product sorted by a column, rejecting unknown columns with an exception.

<details><summary>Hint</summary>

Check the column against an array of allowed values before building the SQL.

</details>

<details><summary>Solution</summary>

```csharp
string[] allowed = ["Name", "Stock"];
if (!allowed.Contains(column)) throw new ArgumentException("column is not allowed");
context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First().Name;
```

`Stock` → `EF Core in Action`; `"1; --"` → `ArgumentException`.

</details>
