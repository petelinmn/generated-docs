---
title: "Quiz: modelling basics"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 02-modeling-basics
part: 1
tags: [ef-core, model, conventions]
status: draft
updated: 2026-12-15
---

# Quiz: modelling basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which columns get `NULL`?

```csharp
public required string Name { get; set; }
public string? Description { get; set; }
public decimal Price { get; set; }
public int? StockLevel { get; set; }
```

- A) `Name` and `Price`
- B) `Description` and `StockLevel`
- C) only `Description`
- D) all four

<details><summary>Answer</summary>

**B.** With nullable types enabled `string?` and `int?` give `NULL`, while `string` and `decimal` give `NOT NULL`.
→ [Basics](basics.en.md#conventions-a-model-without-configuration)

</details>

## 2. 🟢 What does EF Core throw if an entity has no key?

- A) `NullReferenceException` at `SaveChanges`
- B) `InvalidOperationException` while building the model
- C) nothing: a key is created automatically
- D) `DbUpdateException`

<details><summary>Answer</summary>

**B.** `The entity type 'A' requires a primary key to be defined...` — at the first access to the model. For entities without a key there is `HasNoKey`.
→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

## 3. 🟢 Which properties are the key by convention?

- [ ] A) `Id`
- [ ] B) `ProductId` in the class `Product`
- [ ] C) `Key`
- [ ] D) `PK`

<details><summary>Answer</summary>

**A, B.** The convention is `Id` or `<Type>Id`, case-insensitive. `Key` and `PK` must be marked with `[Key]` or `HasKey`.
→ [Basics](basics.en.md#conventions-a-model-without-configuration)

</details>

## 4. 🟢 What is the table name of the entity `Category`, which has no `DbSet`?

- A) `Categories`
- B) `Category`
- C) `Categorys`
- D) there will be no table

<details><summary>Answer</summary>

**B.** The entity is reachable through a navigation and enters the model; without a `DbSet` the table is named after the class.
→ [Basics](basics.en.md#conventions-a-model-without-configuration)

</details>

## 5. 🟡 What ends up in the model?

```csharp
[Required, MaxLength(200)] public string Title { get; set; } = "";
// OnModelCreating:
modelBuilder.Entity<Book>().Property(b => b.Title).HasMaxLength(50);
```

- A) 200
- B) 50
- C) an error: conflicting settings
- D) no limit

<details><summary>Answer</summary>

**B.** The Fluent API is stronger than an attribute. Checked by running: `(200, 50)` — before and after the Fluent API.
→ [Advanced](advanced.en.md#who-wins-a-convention-an-attribute-or-the-fluent-api)

</details>

## 6. 🟡 What does the code print?

```csharp
var device = new Device { Serial = "SN-1" };      // Guid Id
bool emptyBefore = device.Id == Guid.Empty;
context.Devices.Add(device);
Console.WriteLine((emptyBefore, device.Id != Guid.Empty));
```

<details><summary>Answer</summary>

```text
(True, True)
```

EF Core creates a `Guid` key at `Add`, before `SaveChanges`. An `int` key gets its value only after `SaveChanges`.
→ [Advanced](advanced.en.md#kinds-of-keys)

</details>

## 7. 🟡 Select all correct statements about default values

- [ ] A) `HasDefaultValue(100m)` creates a `DEFAULT` in the schema
- [ ] B) the value applies if the property holds the CLR default
- [ ] C) after `SaveChanges` the object keeps the old value `0`
- [ ] D) `HasDefaultValueSql` sets an expression on the database side

<details><summary>Answer</summary>

**A, B, D.** C is wrong: EF Core reads the generated value back (`(0, 100, 100)`).
→ [Advanced](advanced.en.md#default-values)

</details>

## 8. 🟡 What happens?

```csharp
context.OrderLines.Add(new OrderLine { OrderId = 1, LineNumber = 1, Sku = "A" });
context.SaveChanges();
context.OrderLines.Add(new OrderLine { OrderId = 1, LineNumber = 1, Sku = "C" });
```

- A) `DbUpdateException` at `Add`
- B) `InvalidOperationException` at `Add`
- C) the row is updated
- D) nothing, the error will be at `SaveChanges`

<details><summary>Answer</summary>

**B.** The first row is still tracked by this context; the tracker sees a second instance with the same composite key and throws at once. `DbUpdateException` would come in another context, at `SaveChanges`.
→ [Advanced](advanced.en.md#kinds-of-keys)

</details>

## 9. 🔴 Find the problem

```csharp
modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
// Tests run on SQLite and pass; production runs on SQL Server.
```

<details><summary>Answer</summary>

SQLite stores `decimal` as `TEXT` and does not show the precision in the script. The rounding behaviour and the `decimal(18,2)` constraints appear only on SQL Server. You need checks on a real database (Testcontainers) or at least a look at the migration generated for the production provider.
→ [Expert](expert.en.md#gotcha-3-decimal-precision-is-invisible-in-sqlite)

</details>

## 10. 🔴 Open question

When should you choose attributes and when the Fluent API?

<details><summary>Key points of a good answer</summary>

- Attributes are simpler and sit next to the property, but tie the domain to `System.ComponentModel.DataAnnotations`.
- The Fluent API can do more (indexes, composite keys, default values, precision, converters) and keeps configuration out of the domain.
- Precedence: the Fluent API overrides an attribute, which overrides a convention.
- In practice: conventions by default, settings in `IEntityTypeConfiguration<T>`; attributes if the team chose that style.

→ [Expert](expert.en.md#trade-offs-and-alternatives)

</details>
