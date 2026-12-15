---
title: "Упражнения: отслеживание изменений"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
status: draft
updated: 2026-12-15
---

# Упражнения: отслеживание изменений

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Состояния в трекере

Загрузите все товары, измените остаток у первого и верните число записей `Unchanged` и `Modified`.

<details><summary>Подсказка</summary>

Вызовите `DetectChanges()` перед подсчётом.

</details>

<details><summary>Решение</summary>

```csharp
List<Product> products = context.Products.ToList();
products[0].Stock += 1;
context.ChangeTracker.DetectChanges();
return (context.ChangeTracker.Entries().Count(e => e.State == EntityState.Unchanged),
        context.ChangeTracker.Entries().Count(e => e.State == EntityState.Modified));
```

Результат: `(5, 1)`.

</details>

## 2. Чтение для отчёта

Прочитайте товары с категориями без трекера, но с общими экземплярами категорий. Верните число товаров, число различных категорий и число записей в трекере.

<details><summary>Подсказка</summary>

`AsNoTrackingWithIdentityResolution()` + `Include`.

</details>

<details><summary>Решение</summary>

```csharp
List<Product> list = context.Products.AsNoTrackingWithIdentityResolution().Include(p => p.Category).ToList();
return (list.Count, list.Select(p => p.Category).Distinct().Count(), context.ChangeTracker.Entries().Count());
```

Результат: `(6, 3, 0)`.

</details>

## 3. DTO на сущность

Примените DTO к загруженному товару и верните имена изменённых свойств; сохраните.

<details><summary>Подсказка</summary>

`Entry(entity).CurrentValues.SetValues(dto)`, затем `Properties.Where(p => p.IsModified)`.

</details>

<details><summary>Решение</summary>

```csharp
context.Entry(entity).CurrentValues.SetValues(dto);
string[] modified = context.Entry(entity).Properties
    .Where(p => p.IsModified).Select(p => p.Metadata.Name).Order().ToArray();
context.SaveChanges();
```

Для новой цены `30` у `Robot`: `["Price"]`.

</details>

## 4. Отмена правок

Измените цену загруженного товара и отмените правку; верните цену и состояние.

<details><summary>Подсказка</summary>

`Entry(e).Reload()`.

</details>

<details><summary>Решение</summary>

```csharp
robot.Price = 1m;
context.Entry(robot).Reload();
return (robot.Price, context.Entry(robot).State);
```

Результат: `(25, Unchanged)`.

</details>
