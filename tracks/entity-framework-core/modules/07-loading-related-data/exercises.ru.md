---
title: "Упражнения: загрузка связанных данных"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
status: draft
updated: 2026-12-15
---

# Упражнения: загрузка связанных данных

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Продукты клиента

Загрузите клиента с заказами, строками и товарами одной командой и верните отсортированные названия его товаров и число команд.

<details><summary>Подсказка</summary>

`Include(...).ThenInclude(...).ThenInclude(...)`.

</details>

<details><summary>Решение</summary>

```csharp
Customer loaded = c.Customers
    .Include(x => x.Orders).ThenInclude(o => o.Lines).ThenInclude(l => l.Product)
    .Single(x => x.Name == customer);
products = loaded.Orders.SelectMany(o => o.Lines).Select(l => l.Product!.Name).Order().ToArray();
```

Для Ada: `["C# in Depth", "Puzzle", "Robot"]`, команд 1.

</details>

## 2. Фильтруемый Include

Загрузите у Ada только заказы со статусом, отличным от `New`, и верните их число.

<details><summary>Подсказка</summary>

`Include(c => c.Orders.Where(...))`.

</details>

<details><summary>Решение</summary>

```csharp
context.Customers
    .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
    .Single(c => c.Name == "Ada").Orders.Count;
```

Результат: `2`.

</details>

## 3. Без N+1

Верните число заказов каждого клиента (по `Id`) одной командой.

<details><summary>Подсказка</summary>

Проекция с `Orders.Count`.

</details>

<details><summary>Решение</summary>

```csharp
c.Customers.OrderBy(x => x.Id).Select(x => x.Orders.Count).ToArray();
```

Результат: `[2, 2, 1]`, одна команда.

</details>

## 4. Явная загрузка

Для первого заказа загрузите строки явно и верните их число и значение `IsLoaded`.

<details><summary>Подсказка</summary>

`Entry(order).Collection(o => o.Lines).Load()`.

</details>

<details><summary>Решение</summary>

```csharp
var entry = context.Entry(order).Collection(o => o.Lines);
entry.Load();
return (order.Lines.Count, entry.IsLoaded);
```

Результат: `(2, true)`.

</details>
