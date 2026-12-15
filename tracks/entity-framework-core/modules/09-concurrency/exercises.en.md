---
title: "Exercises: concurrency"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
status: draft
updated: 2026-12-15
---

# Exercises: concurrency

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. Transferring money

Transfer an amount from Ada's account to Linus's in one `SaveChanges`.

<details><summary>Hint</summary>

Both changes are in one transaction: both are applied or none.

</details>

<details><summary>Solution</summary>

```csharp
ada.Balance -= amount;
linus.Balance += amount;
context.SaveChanges();
```

For `30`: `(70, 80)`.

</details>

## 2. Withdrawal with a retry

Withdraw an amount from Ada; on a conflict repeat the operation in a new context at most three times and return the balance and the attempt count.

<details><summary>Hint</summary>

A `while (true)` loop with `catch ... when (attempts < 3)`.

</details>

<details><summary>Solution</summary>

```csharp
while (true)
{
    attempts++;
    using BankContext context = db.CreateContext();
    Account ada = context.Accounts.Single(a => a.Owner == "Ada");
    ada.Balance -= amount;
    try { context.SaveChanges(); return (db.BalanceOf("Ada"), attempts); }
    catch (DbUpdateConcurrencyException) when (attempts < 3) { }
}
```

If a competitor added `5` before the first write: `(95, 2)`.

</details>

## 3. Which columns conflict

Check whether saving a stale object fails if the token column changed and if only another column changed.

<details><summary>Hint</summary>

Use two contexts and change `Balance` in the first.

</details>

<details><summary>Solution</summary>

```csharp
(bool failedNote, _) = Conflict.NonTokenColumn(db);
(string exception, _) = Conflict.SecondWriterFails(db);
return (exception == nameof(DbUpdateConcurrencyException), failedNote);
```

Result: `(true, true)` — the token is checked for any update of the row.

</details>

## 4. An atomic deposit

Add an amount to Ada's account without loading it and return the balance.

<details><summary>Hint</summary>

`ExecuteUpdate` with `SetProperty`.

</details>

<details><summary>Solution</summary>

```csharp
context.Accounts.Where(a => a.Owner == "Ada")
    .ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + amount));
```

For `25`: `125`.

</details>
