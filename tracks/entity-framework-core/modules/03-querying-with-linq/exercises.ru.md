---
title: "Упражнения: запросы LINQ"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, iqueryable]
status: draft
updated: 2026-12-15
---

# Упражнения: запросы LINQ

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами; они же запускаются из [code/Solutions/](code/Solutions/), а тесты к ним лежат в [code/Tests/](code/Tests/). Данные — модель магазина из [Shop.cs](code/Examples/Shop.cs).

## 1. 🟢 Самый дорогой товар категории

**Задача:** для каждой категории верните строку `Категория: Товар` с самым дорогим товаром, категории по алфавиту.

**Ожидаемый результат:** `["Books: EF Core in Action", "Games: Chess", "Toys: Robot"]`.

<details><summary>Подсказка</summary>

Начните с `context.Categories` и для каждой категории возьмите `c.Products.OrderByDescending(p => p.Price).Select(p => p.Name).First()` внутри `Select`.

</details>

<details><summary>Решение</summary>

```csharp
public static List<string> TopPerCategory(ShopContext context) =>
    context.Categories
        .OrderBy(c => c.Name)
        .Select(c => c.Name + ": " + c.Products.OrderByDescending(p => p.Price).Select(p => p.Name).First())
        .ToList();
```

</details>

## 2. 🟡 Универсальная постраничность

**Задача:** напишите метод `Page<T>(IOrderedQueryable<T> query, int page, int size)`, который возвращает страницу. Параметр должен быть именно `IOrderedQueryable<T>`, чтобы нельзя было забыть сортировку.

**Ожидаемый результат:** для товаров по цене, страница 1 из 2 — `["Cards", "Puzzle"]`.

<details><summary>Подсказка</summary>

`Skip((page - 1) * size).Take(size).ToList()`.

</details>

<details><summary>Решение</summary>

```csharp
public static List<T> Page<T>(IOrderedQueryable<T> query, int page, int size) =>
    query.Skip((page - 1) * size).Take(size).ToList();
```

Тип `IOrderedQueryable<T>` превращает правило «страницы только после `OrderBy`» в ошибку компиляции.

</details>

## 3. 🟡 Покупатели категории

**Задача:** верните имена клиентов, которые заказывали хотя бы один товар заданной категории, без повторов, по алфавиту.

**Ожидаемый результат:** для `Books` — `["Ada", "Grace", "Linus"]`, для `Toys` — `["Ada"]`.

<details><summary>Подсказка</summary>

Начинайте с `Customers` и проверяйте `Orders.Any(o => o.Lines.Any(l => ...))`: `Any` не создаёт дубликатов, в отличие от `JOIN`.

</details>

<details><summary>Решение</summary>

```csharp
public static List<string> BuyersOfCategory(ShopContext context, string category) =>
    context.Customers
        .Where(c => c.Orders.Any(o => o.Lines.Any(l => l.Product!.Category!.Name == category)))
        .OrderBy(c => c.Name)
        .Select(c => c.Name)
        .ToList();
```

</details>

## 4. 🔴 Заказы с именами клиентов без N+1

**Задача:** верните список строк `Имя #НомерЗаказа` для всех заказов и число SQL-команд, потраченных на это. Нужна ровно одна команда.

**Ожидаемый результат:** пять строк и `1`.

<details><summary>Подсказка</summary>

Не загружайте заказы целиком и не обращайтесь к `Customer` в цикле: сделайте проекцию `Select(o => o.Customer!.Name + " #" + o.Id)`. Счётчик команд — `LogTo` с `RelationalEventId.CommandExecuted`.

</details>

<details><summary>Решение</summary>

```csharp
public static (List<string> rows, int commands) OrdersWithCustomer(ShopDatabase db)
{
    int commands = 0;
    using ShopContext context = db.CreateContext(_ => commands++);
    List<string> rows = context.Orders
        .OrderBy(o => o.Id)
        .Select(o => o.Customer!.Name + " #" + o.Id)
        .ToList();
    return (rows, commands);
}
```

Проекция превращает обращение к `Customer` в `JOIN` внутри одного запроса. Файл: [Solutions.cs](code/Solutions/Solutions.cs).

</details>
