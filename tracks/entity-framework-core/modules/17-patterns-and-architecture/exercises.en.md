---
title: "Exercises: patterns and architecture"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
status: draft
updated: 2026-12-15
---

# Exercises: patterns and architecture

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests are in `code/Tests`; run: `dotnet test` in the `code/` folder.

## 1. A specification "checked-out carts of a customer"

Build the condition "checked out and belongs to the customer" from two specifications and count Ada's carts when the database holds: Ada checked out, Ada open, Linus checked out.

<details><summary>Hint</summary>

`new Spec<Cart>(c => c.Status == CartStatus.CheckedOut).And(new Spec<Cart>(c => c.Customer == customer))`.

</details>

<details><summary>Solution</summary>

```csharp
var spec = new Spec<Cart>(c => c.Status == CartStatus.CheckedOut)
    .And(new Spec<Cart>(c => c.Customer == customer));
spec.Apply(context.Carts).Count();
```

Result: `1`.

</details>

## 2. Reading through Dapper

For every cart return a pair "identifier, number of items" with raw SQL on the EF Core connection.

<details><summary>Hint</summary>

`context.Database.GetDbConnection()`, `LEFT JOIN CartLines`, the row type is `record CartRow(long Id, string Customer, long Items)`.

</details>

<details><summary>Solution</summary>

```csharp
connection.Query<CartRow>(
    "SELECT c.Id, c.Customer, COUNT(l.Id) AS Items FROM Carts c LEFT JOIN CartLines l ON l.CartId = c.Id GROUP BY c.Id, c.Customer ORDER BY c.Id")
    .Select(r => (r.Id, r.Items));
```

Result: `(1, 2)`, `(2, 1)`.

</details>

## 3. The empty cart invariant

What message does `new Cart("Ada").CheckOut()` give?

<details><summary>Hint</summary>

The check is at the start of `CheckOut`.

</details>

<details><summary>Solution</summary>

```csharp
try { new Cart("Ada").CheckOut(); }
catch (InvalidOperationException e) { return e.Message; }
```

Result: `An empty cart cannot be checked out.`

</details>

## 4. The event queue

How many events does the aggregate hold after `CheckOut`, and how many after `SaveChanges` with the `DomainEventInterceptor`?

<details><summary>Hint</summary>

The interceptor clears the events after dispatching.

</details>

<details><summary>Solution</summary>

```csharp
int held = cart.Events.Count;      // before SaveChanges
context.SaveChanges();
int heldAfter = cart.Events.Count; // the interceptor cleared them
```

Result: `(1, 0)`.

</details>
