---
title: "Упражнения: транзакции"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
status: draft
updated: 2026-12-15
---

# Упражнения: транзакции

🌐 **Русский** · [English](exercises.en.md)

Решения — в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`.

## 1. Продажа товара

В одной транзакции уменьшите остаток товара и сохраните; если остатка не хватает — откатите и верните `false`.

<details><summary>Подсказка</summary>

Проверьте остаток до изменения и вызовите `Rollback()` в ветке отказа.

</details>

<details><summary>Решение</summary>

```csharp
using var transaction = context.Database.BeginTransaction();
Product p = context.Products.Single(x => x.Name == product);
if (p.Stock < quantity)
{
    transaction.Rollback();
    return (false, p.Stock);
}

p.Stock -= quantity;
context.SaveChanges();
transaction.Commit();
return (true, p.Stock);
```

`Robot`, 1: `(true, 6)`; `Chess`, 9: `(false, 5)`.

</details>

## 2. Сохранить только первый

Добавьте два товара; второй невалиден. С помощью точки сохранения оставьте первый и верните имена сохранённых.

<details><summary>Подсказка</summary>

`CreateSavepoint` после первого `SaveChanges`, `RollbackToSavepoint` в `catch`.

</details>

<details><summary>Решение</summary>

```csharp
transaction.CreateSavepoint("first");
context.Products.Add(new Product { Name = "Second", CategoryId = 999 });
try { context.SaveChanges(); }
catch (DbUpdateException) { transaction.RollbackToSavepoint("first"); }
transaction.Commit();
```

Результат: `["First"]`.

</details>

## 3. Единица с повтором

Выполните единицу работы через стратегию с повтором на `TimeoutException` и верните число попыток.

<details><summary>Подсказка</summary>

Не забудьте `ChangeTracker.Clear()` в начале делегата.

</details>

<details><summary>Решение</summary>

```csharp
strategy.Execute(() =>
{
    attempts++;
    context.ChangeTracker.Clear();
    using var tx = context.Database.BeginTransaction();
    context.Products.Add(new Product { Name = "Retried", CategoryId = 1 });
    context.SaveChanges();
    if (attempts < 3) throw new TimeoutException();
    tx.Commit();
});
```

Результат: `3` попытки, в базе один товар `Retried`.

</details>

## 4. Ничего не остаётся

Покажите, что неудачный `SaveChanges` с неверным внешним ключом по умолчанию не оставляет в базе ничего.

<details><summary>Подсказка</summary>

Добавьте `Good` и `Bad` (категория 999) и посчитайте товары новым контекстом.

</details>

<details><summary>Решение</summary>

```csharp
context.Products.Add(new Product { Name = "Good", CategoryId = 1 });
context.Products.Add(new Product { Name = "Bad", CategoryId = 999 });
try { context.SaveChanges(); } catch (DbUpdateException) { }
using ShopContext fresh = db.CreateContext();
return fresh.Products.Count() - 6;
```

Результат: `0`.

</details>
