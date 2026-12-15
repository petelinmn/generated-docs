---
title: "Exercises: saving data"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, executeupdate]
status: draft
updated: 2026-12-15
---

# Exercises: saving data

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder. The shop model is [Shop.cs](code/Examples/Shop.cs).

## 1. A customer with orders

Add a customer "Alan" with two orders in one `SaveChanges` and return the generated keys.

<details><summary>Hint</summary>

It is enough to add the customer: the orders in its collection join the graph and get the foreign key.

</details>

<details><summary>Solution</summary>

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

## 2. Stock only

Change only `Stock` of a product that came from outside, without reading it from the database. The `UPDATE` must have one column.

<details><summary>Hint</summary>

`Attach` a stub with the key, then `IsModified = true` for one property.

</details>

<details><summary>Solution</summary>

```csharp
var stub = new Product { Id = productId, Name = "", CategoryId = 0 };
context.Products.Attach(stub);
stub.Stock = newStock;
context.Entry(stub).Property(p => p.Stock).IsModified = true;
context.SaveChanges();
```

Only `"Stock"` goes into the `UPDATE`.

</details>

## 3. A category discount

With one command lower the prices of a category's products by a given percent and return the number of changed rows.

<details><summary>Hint</summary>

`Where` by category + `ExecuteUpdate` + `SetProperty`.

</details>

<details><summary>Solution</summary>

```csharp
int changed = context.Products
    .Where(p => p.Category!.Name == category)
    .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price * (1 - percent / 100m)));
```

</details>

## 4. All or nothing

Save two products so that if the second fails, the first is not left in the database either. Return whether saving succeeded and the number of products in the database from a fresh context.

<details><summary>Hint</summary>

`SaveChanges` is atomic: catch `DbUpdateException` and check the database with a new context.

</details>

<details><summary>Solution</summary>

```csharp
context.Products.Add(new Product { Name = "First", Price = 1m, CategoryId = 1 });
context.Products.Add(new Product { Name = "Second", Price = 1m, CategoryId = secondCategoryId });
try { context.SaveChanges(); saved = true; }
catch (DbUpdateException) { saved = false; }

using ShopContext fresh = db.CreateContext();
return (saved, fresh.Products.Count());
```

With a non-existent category the result is `(false, 6)`.

</details>
