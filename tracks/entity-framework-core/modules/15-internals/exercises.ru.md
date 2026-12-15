---
title: "Упражнения: внутреннее устройство"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
status: draft
updated: 2026-12-15
---

# Упражнения: внутреннее устройство

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Динамический фильтр

Верните имена товаров, у которых выбранное по имени числовое свойство больше значения, по алфавиту.

<details><summary>Подсказка</summary>

`Expression.GreaterThan(Expression.Property(p, name), Expression.Constant(value))`.

</details>

<details><summary>Решение</summary>

```csharp
Expressions.FilterBy(context.Products, "Stock", 5).OrderBy(p => p.Name).Select(p => p.Name).ToArray();
```

Результат: `["C# in Depth", "Cards", "Puzzle", "Robot"]`.

</details>

## 2. Метаданные таблицы

Получите имя таблицы и столбцы сущности `Order` из модели.

<details><summary>Подсказка</summary>

`Model.FindEntityType(typeof(Order))`.

</details>

<details><summary>Решение</summary>

```csharp
var e = context.Model.FindEntityType(typeof(Order))!;
(e.GetTableName(), e.GetProperties().Select(p => p.Name).ToArray());
```

Результат: `Orders`, `Id, CustomerId, PlacedAt, Status`.

</details>

## 3. Отложенное выполнение

Посчитайте команды после построения запроса и после `ToList()`.

<details><summary>Подсказка</summary>

Передайте счётчик в `CreateContext(_ => n++)`.

</details>

<details><summary>Решение</summary>

```csharp
int n = 0;
using var c = db.CreateContext(_ => n++);
var q = c.Products.Where(p => p.Stock > 5).OrderBy(p => p.Name);
int afterBuild = n;
q.ToList();
```

Результат: `(0, 1)`.

</details>

## 4. Оригинал и текущее

Измените цену и покажите оригинальное и текущее значения из трекера.

<details><summary>Подсказка</summary>

`Entry(e).OriginalValues.GetValue<decimal>("Price")`.

</details>

<details><summary>Решение</summary>

```csharp
robot.Price = 99m;
var entry = c.Entry(robot);
(entry.OriginalValues.GetValue<decimal>("Price"), entry.CurrentValues.GetValue<decimal>("Price"));
```

Результат: `(25, 99)`.

</details>
