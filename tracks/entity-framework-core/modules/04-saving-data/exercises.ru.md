---
title: "Упражнения: сохранение данных"
lang: ru
track: entity-framework-core
kind: module
doc: exercises
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, executeupdate]
status: draft
updated: 2026-12-15
---

# Упражнения: сохранение данных

🌐 **Русский** · [English](exercises.en.md)

Решения лежат в [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), тесты — в `code/Tests`; запуск: `dotnet test` в папке `code/`. Модель магазина — [Shop.cs](code/Examples/Shop.cs).

## 1. Клиент с заказами

Добавьте клиента «Alan» с двумя заказами одним `SaveChanges` и верните сгенерированные ключи.

<details><summary>Подсказка</summary>

Достаточно добавить клиента: заказы в его коллекции войдут в граф и получат внешний ключ.

</details>

<details><summary>Решение</summary>

```csharp
public static (int customerId, int[] orderIds) CustomerWithOrders(ShopDatabase db)
{
    using ShopContext context = db.CreateContext();
    var customer = new Customer
    {
        Name = "Alan",
        Orders =
        [
            new Order { PlacedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Order { PlacedAt = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc) },
        ],
    };
    context.Customers.Add(customer);
    context.SaveChanges();
    return (customer.Id, customer.Orders.Select(o => o.Id).ToArray());
}
```

</details>

## 2. Только остаток

Измените только `Stock` товара, пришедшего снаружи, не читая его из базы. В `UPDATE` должен быть один столбец.

<details><summary>Подсказка</summary>

`Attach` заглушки с ключом, затем `IsModified = true` для одного свойства.

</details>

<details><summary>Решение</summary>

```csharp
var stub = new Product { Id = productId, Name = "", CategoryId = 0 };
context.Products.Attach(stub);
stub.Stock = newStock;
context.Entry(stub).Property(p => p.Stock).IsModified = true;
context.SaveChanges();
```

В `UPDATE` попадает только `"Stock"`.

</details>

## 3. Скидка на категорию

Одной командой уменьшите цены товаров категории на заданный процент и верните число изменённых строк.

<details><summary>Подсказка</summary>

`Where` по категории + `ExecuteUpdate` + `SetProperty`.

</details>

<details><summary>Решение</summary>

```csharp
int changed = context.Products
    .Where(p => p.Category!.Name == category)
    .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price * (1 - percent / 100m)));
```

</details>

## 4. Всё или ничего

Сохраните два товара так, чтобы при ошибке второго в базе не осталось и первого. Верните, удалось ли сохранение, и число товаров в базе из свежего контекста.

<details><summary>Подсказка</summary>

`SaveChanges` атомарен: поймайте `DbUpdateException` и проверьте базу новым контекстом.

</details>

<details><summary>Решение</summary>

```csharp
context.Products.Add(new Product { Name = "First", Price = 1m, CategoryId = 1 });
context.Products.Add(new Product { Name = "Second", Price = 1m, CategoryId = secondCategoryId });
try { context.SaveChanges(); saved = true; }
catch (DbUpdateException) { saved = false; }

using ShopContext fresh = db.CreateContext();
return (saved, fresh.Products.Count());
```

С несуществующей категорией результат `(false, 6)`.

</details>
