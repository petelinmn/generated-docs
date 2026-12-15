---
title: "Saving data: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, attach, executeupdate, executedelete, atomicity]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Saving data: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): `SaveChanges` and entity states.

## Objects from "outside": Update and Attach

A web request delivers an object that is not in the tracker (a disconnected entity). There are two ways to save its changes.

**`Update`** marks the object `Modified` as a whole — all columns go into the `UPDATE`:

```csharp
context.Products.Update(new Product { Id = 3, Name = "Robot", Price = 26m, Stock = 7, CategoryId = 2 });
```

```text
UPDATE "Products" SET "CategoryId" = @p0, "Name" = @p1, "Price" = @p2, "Stock" = @p3 WHERE "Id" = @p4 RETURNING 1;
```

**`Attach` + `IsModified`** touches only the chosen column:

```csharp
var stub = new Product { Id = 3, Name = "Robot", CategoryId = 2 };
context.Products.Attach(stub);
stub.Price = 26m;
context.Entry(stub).Property(p => p.Price).IsModified = true;
```

```text
UPDATE "Products" SET "Price" = @p0 WHERE "Id" = @p1 RETURNING 1;
```

`Update` decides by the key: if it is set, the state is `Modified`, if not (`0`) — `Added`; the result is `(Modified, Added)`. For graphs there is `ChangeTracker.TrackGraph`: a rule is applied to every node, for example "with a key — `Unchanged`, without — `Added`"; for a graph of an order and two lines the result was `Unchanged | Unchanged | Added`. Code: [Ex04_Disconnected.cs](code/Examples/Ex04_Disconnected.cs).

In practice: so as not to overwrite someone else's changes, accept a DTO from the client, load the entity and copy the needed fields — or protect the update with a concurrency token ([module 09](../../overview.en.md#part-2-advanced-topics)).

## ExecuteUpdate and ExecuteDelete

Bulk changes without loading objects:

```csharp
int affected = context.Products
    .Where(p => p.CategoryId == 2)
    .ExecuteUpdate(s => s.SetProperty(p => p.Price, p => p.Price + 1m));   // 1 command, 2 rows

int deleted = context.Products.Where(p => p.Stock == 0).ExecuteDelete();   // 1
```

Properties:

- they run **immediately**, without `SaveChanges`, and return the number of rows;
- they **do not touch the tracker**: an object loaded earlier keeps its old value (in the example `25` in memory and `100` in the database until `Reload` is called);
- they do not take part in the `SaveChanges` transaction: wrap them in an explicit transaction ([module 10](../../overview.en.md#part-2-advanced-topics));
- `SaveChanges` interceptors do not fire for them.

Comparison with the classic way for two rows: `ExecuteUpdate` is one command, while the loop "load — change — `SaveChanges`" is one `SELECT` and an `UPDATE` per row (in the example 2 commands for saving). Code: [Ex05_BulkOperations.cs](code/Examples/Ex05_BulkOperations.cs).

## Atomicity and errors

`SaveChanges` runs all commands in one transaction. If the second write violates a foreign key, the first one is rolled back too:

```csharp
context.Products.AddRange(good, bad);   // bad has CategoryId = 999
context.SaveChanges();                  // DbUpdateException
```

The result: `DbUpdateException`, the database still has 6 products, and `good` in the original context stayed `Added`. Fix the cause and call `SaveChanges` again, or clear the tracker (`ChangeTracker.Clear()`). Code: [Ex06_Atomicity.cs](code/Examples/Ex06_Atomicity.cs).

## Batching

A provider may combine several commands into one network call. SQLite does not: ten inserts are ten commands (checked). SQL Server and other providers send batches; the size is limited by `MaxBatchSize`.

## Best practices

- One `SaveChanges` per unit of work.
- For outside objects — a DTO + loading, or `Attach` with explicit `IsModified`.
- Bulk changes by condition — `ExecuteUpdate`/`ExecuteDelete`.
- Handle `DbUpdateException`; for retries see execution strategies ([module 10](../../overview.en.md#part-2-advanced-topics)).

## Common mistakes

- ❌ `Update` on a partial object → ✅ it will zero the fields that did not arrive; use `Attach` and `IsModified`.
- ❌ Reading an object after `ExecuteUpdate` without `Reload` → ✅ the tracker is stale.
- ❌ Going on with a context after a failed `SaveChanges` → ✅ fix it or `Clear()`.
- ❌ Assuming `ExecuteDelete` updates the tracker in cascade → ✅ it does not.

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced theory](../../../csharp/modules/15-ef-core/advanced.en.md)

## Sources

- [Disconnected Entities](https://learn.microsoft.com/en-us/ef/core/saving/disconnected-entities)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Efficient Updating](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating)
